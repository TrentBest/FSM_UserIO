using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace TheSingularityWorkshop.FSM_UserIO.WindowsAudio;

/// <summary>Provides explicit endpoint discovery and finite-buffer Windows audio playback.</summary>
public sealed class WindowsAudioOutput : IDisposable
{
    private bool _disposed;

    /// <summary>Enumerates active Windows render endpoints without starting playback.</summary>
    /// <returns>Active endpoints identified by their Windows endpoint IDs.</returns>
    public IReadOnlyList<WindowsAudioOutputEndpoint> EnumerateEndpoints()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        using var enumerator = new MMDeviceEnumerator();
        string? defaultEndpointId = null;
        try
        {
            using var defaultDevice = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            defaultEndpointId = defaultDevice.ID;
        }
        catch (COMException)
        {
            // Windows can have active render endpoints without a default multimedia
            // endpoint (for example, after device removal or policy changes). Keep
            // those selectable; IsDefault remains false until Windows reports one.
        }

        var endpoints = new List<WindowsAudioOutputEndpoint>();
        foreach (var device in enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active))
        {
            try
            {
                endpoints.Add(new WindowsAudioOutputEndpoint(
                    device.ID,
                    device.FriendlyName,
                    defaultEndpointId is not null &&
                    string.Equals(device.ID, defaultEndpointId, StringComparison.OrdinalIgnoreCase)));
            }
            finally
            {
                device.Dispose();
            }
        }

        return endpoints.AsReadOnly();
    }

    /// <summary>Creates a playback session bound to one explicitly selected active endpoint.</summary>
    /// <param name="endpointId">Opaque endpoint ID returned by <see cref="EnumerateEndpoints"/>.</param>
    /// <param name="buffer">Validated finite interleaved audio samples.</param>
    /// <returns>A one-shot playback session; construction does not start playback.</returns>
    public WindowsAudioOutputSession CreateSession(string endpointId, WindowsAudioOutputBuffer buffer)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentException.ThrowIfNullOrWhiteSpace(endpointId);
        ArgumentNullException.ThrowIfNull(buffer);
        return new WindowsAudioOutputSession(endpointId, buffer);
    }

    /// <summary>Releases adapter resources. Existing sessions own their independent device handles.</summary>
    public void Dispose() => _disposed = true;
}

/// <summary>One finite playback operation on one explicitly selected Windows endpoint.</summary>
public sealed class WindowsAudioOutputSession : IAsyncDisposable
{
    private readonly MMDevice _device;
    private readonly WasapiOut _output;
    private readonly MemoryStream _sampleStream;
    private readonly RawSourceWaveStream _source;
    private readonly TaskCompletionSource<WindowsAudioPlaybackResult> _completion =
        new(TaskCreationOptions.RunContinuationsAsynchronously);
    private CancellationTokenRegistration _cancellation;
    private bool _started;
    private bool _disposed;
    private int _terminalStopStatus;
    private readonly IWindowsAudioOutputTestHandle? _testHandle;

    internal WindowsAudioOutputSession(IWindowsAudioOutputTestHandle testHandle)
    {
        _testHandle = testHandle ?? throw new ArgumentNullException(nameof(testHandle));
        _device = null!;
        _output = null!;
        _sampleStream = null!;
        _source = null!;
        _testHandle.PlaybackStopped += OnTestPlaybackStopped;
    }

    internal WindowsAudioOutputSession(string endpointId, WindowsAudioOutputBuffer buffer)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpointId);
        ArgumentNullException.ThrowIfNull(buffer);

        using var enumerator = new MMDeviceEnumerator();
        MMDevice? device = null;
        MemoryStream? sampleStream = null;
        RawSourceWaveStream? source = null;
        WasapiOut? output = null;
        try
        {
            device = enumerator.GetDevice(endpointId);
            if (device.State != DeviceState.Active)
                throw new InvalidOperationException("The selected Windows audio output endpoint is not active.");

            var waveFormat = CreateWaveFormat(buffer.Format);
            if (!device.AudioClient.IsFormatSupported(AudioClientShareMode.Shared, waveFormat))
                throw new NotSupportedException("The selected endpoint does not support the exact requested audio format.");

            sampleStream = new MemoryStream(buffer.Samples.ToArray(), writable: false);
            source = new RawSourceWaveStream(sampleStream, waveFormat);
            output = new WasapiOut(device, AudioClientShareMode.Shared, useEventSync: true, latency: 100);
            output.PlaybackStopped += OnPlaybackStopped;
            output.Init(source);

            // Publish ownership to the session only after every native initialization
            // step succeeds. The catch path below owns rollback for partial startup.
            _device = device;
            _sampleStream = sampleStream;
            _source = source;
            _output = output;
        }
        catch (Exception initializationException)
        {
            // Cleanup must never replace the initialization failure. Attempt every
            // acquired resource independently and attach any cleanup failures to
            // the original exception for diagnostics.
            var cleanupFailures = new List<Exception>();
            if (output is not null)
            {
                TryCleanup(() => output.PlaybackStopped -= OnPlaybackStopped, cleanupFailures);
                TryCleanup(output.Dispose, cleanupFailures);
            }

            if (source is not null)
                TryCleanup(source.Dispose, cleanupFailures);
            if (sampleStream is not null)
                TryCleanup(sampleStream.Dispose, cleanupFailures);
            if (device is not null)
                TryCleanup(device.Dispose, cleanupFailures);

            if (cleanupFailures.Count > 0)
            {
                initializationException.Data["WindowsAudioOutputCleanupFailures"] =
                    new AggregateException("One or more native resources failed during rollback.", cleanupFailures);
            }

            ExceptionDispatchInfo.Capture(initializationException).Throw();
            throw;
        }
    }

    private static void TryCleanup(Action cleanup, ICollection<Exception> failures)
    {
        try
        {
            cleanup();
        }
        catch (Exception exception)
        {
            failures.Add(exception);
        }
    }

    /// <summary>Completes when playback ends, fails, or is cancelled.</summary>
    public Task<WindowsAudioPlaybackResult> Completion => _completion.Task;

    /// <summary>Starts playback once. No device output occurs before this explicit call.</summary>
    /// <param name="cancellationToken">Optional cancellation signal that stops this session.</param>
    public void Start(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_started)
            throw new InvalidOperationException("A Windows audio output session can only be started once.");
        _started = true;

        if (cancellationToken.IsCancellationRequested)
        {
            _completion.TrySetResult(WindowsAudioPlaybackResult.Cancelled);
            return;
        }

        try
        {
            if (_testHandle is not null)
                _testHandle.Play();
            else
                _output.Play();
            // Register after Play so an already-cancelled token cannot stop the device
            // before the native stream has actually entered its playing state.
            _cancellation = cancellationToken.Register(static state =>
            {
                var session = (WindowsAudioOutputSession)state!;
                session.Stop(cancelled: true);
            }, this);
        }
        catch (Exception exception)
        {
            _completion.TrySetResult(WindowsAudioPlaybackResult.Failed(exception));
            _ = DisposeAsync();
            throw;
        }
    }

    /// <summary>Requests an explicit stop; repeated calls are safe.</summary>
    public void Stop() => Stop(cancelled: false);

    private void Stop(bool cancelled)
    {
        if (_disposed || !_started)
        {
            if (cancelled)
                _completion.TrySetResult(WindowsAudioPlaybackResult.Cancelled);
            return;
        }

        if (_completion.Task.IsCompleted)
            return;

        var requestedStatus = cancelled ? 2 : 1;
        if (Interlocked.CompareExchange(ref _terminalStopStatus, requestedStatus, 0) != 0)
            return;
        if (_completion.Task.IsCompleted)
            return;

        try
        {
            if (_testHandle is not null)
                _testHandle.Stop();
            else
                _output.Stop();
            _completion.TrySetResult(cancelled
                ? WindowsAudioPlaybackResult.Cancelled
                : WindowsAudioPlaybackResult.Stopped);
        }
        catch (Exception exception)
        {
            _completion.TrySetResult(WindowsAudioPlaybackResult.Failed(exception));
        }
    }

    private void OnTestPlaybackStopped(object? sender, WindowsAudioOutputTestStoppedEventArgs args)
    {
        if (args.Exception is not null)
        {
            _completion.TrySetResult(WindowsAudioPlaybackResult.Failed(args.Exception));
            return;
        }

        _completion.TrySetResult(Volatile.Read(ref _terminalStopStatus) switch
        {
            1 => WindowsAudioPlaybackResult.Stopped,
            2 => WindowsAudioPlaybackResult.Cancelled,
            _ => WindowsAudioPlaybackResult.Completed
        });
    }

    private void OnPlaybackStopped(object? sender, StoppedEventArgs args)
    {
        if (args.Exception is not null)
        {
            _completion.TrySetResult(WindowsAudioPlaybackResult.Failed(args.Exception));
            return;
        }

        _completion.TrySetResult(Volatile.Read(ref _terminalStopStatus) switch
        {
            1 => WindowsAudioPlaybackResult.Stopped,
            2 => WindowsAudioPlaybackResult.Cancelled,
            _ => WindowsAudioPlaybackResult.Completed
        });
    }

    private static WaveFormat CreateWaveFormat(WindowsAudioOutputFormat format)
    {
        if (format.Encoding == WindowsAudioSampleEncoding.IeeeFloat)
        {
            if (format.BitsPerSample != 32)
                throw new NotSupportedException("The Windows WASAPI adapter currently supports 32-bit IEEE float samples.");
            return WaveFormat.CreateIeeeFloatWaveFormat(format.SampleRateHz, format.Channels);
        }

        return new WaveFormat(format.SampleRateHz, format.BitsPerSample, format.Channels);
    }

    /// <summary>Stops active playback and releases the stream and endpoint.</summary>
    public ValueTask DisposeAsync()
    {
        if (_disposed)
            return ValueTask.CompletedTask;

        if (_started && !_completion.Task.IsCompleted)
            Stop();

        _disposed = true;
        _cancellation.Dispose();
        if (_testHandle is not null)
        {
            _testHandle.PlaybackStopped -= OnTestPlaybackStopped;
            try
            {
                _testHandle.Dispose();
            }
            finally
            {
                if (!_completion.Task.IsCompleted)
                    _completion.TrySetResult(WindowsAudioPlaybackResult.Stopped);
            }

            return ValueTask.CompletedTask;
        }

        try
        {
            _output.PlaybackStopped -= OnPlaybackStopped;
            try
            {
                _output.Dispose();
            }
            finally
            {
                try
                {
                    _source.Dispose();
                }
                finally
                {
                    try
                    {
                        _sampleStream.Dispose();
                    }
                    finally
                    {
                        _device.Dispose();
                    }
                }
            }
        }
        finally
        {
            // Terminal state must be observable even when one of the native
            // cleanup operations throws. Cleanup exceptions still propagate.
            if (!_completion.Task.IsCompleted)
                _completion.TrySetResult(WindowsAudioPlaybackResult.Stopped);
        }

        return ValueTask.CompletedTask;
    }
}

/// <summary>Terminal evidence for one finite Windows audio playback operation.</summary>
public sealed record WindowsAudioPlaybackResult
{
    private WindowsAudioPlaybackResult(WindowsAudioPlaybackStatus status, Exception? exception = null)
    {
        Status = status;
        Exception = exception;
    }

    /// <summary>Gets the terminal playback status.</summary>
    public WindowsAudioPlaybackStatus Status { get; }

    /// <summary>Gets the native playback failure, if one occurred.</summary>
    public Exception? Exception { get; }

    /// <summary>Creates a successful completion result.</summary>
    public static WindowsAudioPlaybackResult Completed { get; } = new(WindowsAudioPlaybackStatus.Completed);

    /// <summary>Creates a user-requested stop result.</summary>
    public static WindowsAudioPlaybackResult Stopped { get; } = new(WindowsAudioPlaybackStatus.Stopped);

    /// <summary>Creates a cancellation result.</summary>
    public static WindowsAudioPlaybackResult Cancelled { get; } = new(WindowsAudioPlaybackStatus.Cancelled);

    /// <summary>Creates a failure result with its originating exception.</summary>
    public static WindowsAudioPlaybackResult Failed(Exception exception) =>
        new(WindowsAudioPlaybackStatus.Failed, exception ?? throw new ArgumentNullException(nameof(exception)));
}

/// <summary>Terminal states reported by a Windows audio playback session.</summary>
public enum WindowsAudioPlaybackStatus
{
    /// <summary>All finite samples were played.</summary>
    Completed,
    /// <summary>The caller explicitly stopped playback.</summary>
    Stopped,
    /// <summary>The caller cancelled playback.</summary>
    Cancelled,
    /// <summary>The native output operation failed.</summary>
    Failed
}

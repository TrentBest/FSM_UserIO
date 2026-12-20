using NAudio.CoreAudioApi;
using NAudio.Wave;
using TheSingularityWorkshop.FSM_UserIO;

namespace TheSingularityWorkshop.FSM_UserIO.WindowsAudio;

/// <summary>Captures the selected Windows microphone input endpoint using WASAPI capture.</summary>
/// <remarks>Captures system playback only. The host remains responsible for disclosure and application-level authorization.</remarks>
public sealed class WindowsMicrophoneCapture : IDisposable
{
    private readonly TimeSpan _stopTimeout;
    private readonly string? _endpointId;
    private readonly Func<string?, IWindowsMicrophoneCapture> _captureFactory;
    private readonly object _lifecycleGate = new();
    private readonly object _statusGate = new();
    private readonly object _statusNotificationGate = new();
    private bool _isDrainingStatusNotifications;
    private readonly Queue<AudioCaptureSourceStatus> _pendingStatusNotifications = new();
    private Session? _session;
    private AudioCaptureSourceStatus _status = new(AudioCaptureSourceKind.Microphone, AudioCaptureSourceState.NotRequested);
    private bool _disposed;

    /// <summary>Creates a microphone capture for the default endpoint or a selected active input endpoint ID.</summary>
    /// <param name="endpointId">Optional ID returned by <see cref="GetInputEndpoints"/>. When omitted, the default multimedia input endpoint is used.</param>
    public WindowsMicrophoneCapture(string? endpointId = null)
        : this(endpointId, WindowsMicrophoneCaptureFactory.Create, null)
    {
    }

    internal WindowsMicrophoneCapture(
        string? endpointId,
        Func<string?, IWindowsMicrophoneCapture> captureFactory,
        TimeSpan? stopTimeout = null)
    {
        if (endpointId is not null && string.IsNullOrWhiteSpace(endpointId))
            throw new ArgumentException("An endpoint ID must be nonblank when supplied.", nameof(endpointId));
        _endpointId = endpointId;
        _captureFactory = captureFactory ?? throw new ArgumentNullException(nameof(captureFactory));
        _stopTimeout = stopTimeout ?? TimeSpan.FromSeconds(5);
        if (_stopTimeout <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(stopTimeout), "The stop timeout must be positive.");
    }

    /// <summary>Lists active Windows microphone input endpoints without exposing NAudio types to callers.</summary>
    /// <exception cref="PlatformNotSupportedException">The current operating system is not Windows.</exception>
    public static IReadOnlyList<WindowsAudioInputEndpoint> GetInputEndpoints()
    {
        if (!OperatingSystem.IsWindows())
            throw new PlatformNotSupportedException("Windows input endpoint enumeration is supported only on Windows.");

        using var enumerator = new MMDeviceEnumerator();
        var defaultMultimediaId = TryGetDefaultInputEndpointId(enumerator, Role.Multimedia);
        var defaultCommunicationsId = TryGetDefaultInputEndpointId(enumerator, Role.Communications);
        var devices = enumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active);
        var endpoints = new List<WindowsAudioInputEndpoint>(devices.Count);
        try
        {
            foreach (var device in devices)
            {
                endpoints.Add(new WindowsAudioInputEndpoint(
                    device.ID,
                    device.FriendlyName,
                    string.Equals(device.ID, defaultMultimediaId, StringComparison.OrdinalIgnoreCase),
                    string.Equals(device.ID, defaultCommunicationsId, StringComparison.OrdinalIgnoreCase)));
            }
            return endpoints;
        }
        finally
        {
            foreach (var device in devices)
                device.Dispose();
        }
    }

    private static string? TryGetDefaultInputEndpointId(MMDeviceEnumerator enumerator, Role role)
    {
        try
        {
            using var endpoint = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, role);
            return endpoint.ID;
        }
        catch
        {
            // Enumeration remains useful when Windows has no default for one role.
            return null;
        }
    }

    /// <summary>Raised with a copied microphone buffer and native format metadata.</summary>
    public event EventHandler<AudioCaptureBufferEventArgs>? AudioDataAvailable;
    /// <summary>Raised when the source status changes.</summary>
    public event EventHandler<AudioCaptureSourceStatus>? StatusChanged;
    /// <summary>
    /// Raised when an <see cref="AudioDataAvailable"/> or <see cref="StatusChanged"/> subscriber throws.
    /// Exceptions thrown by subscribers to this diagnostic event are isolated and ignored.
    /// </summary>
    public event EventHandler<Exception>? SubscriberFaulted;

    /// <summary>Gets the latest source-neutral lifecycle status.</summary>
    public AudioCaptureSourceStatus Status
    {
        get { lock (_statusGate) return _status; }
    }

    /// <summary>Starts microphone input capture.</summary>
    /// <exception cref="PlatformNotSupportedException">The current operating system is not Windows.</exception>
    public AudioCaptureSourceStatus Start() => ExecuteLifecycle(StartCore);

    private AudioCaptureSourceStatus StartCore()
    {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (!OperatingSystem.IsWindows())
            {
                SetStatus(new AudioCaptureSourceStatus(AudioCaptureSourceKind.Microphone,
                    AudioCaptureSourceState.Unsupported, ErrorCode: "platform-unsupported",
                    RecoveryGuidance: "Use a Windows host with an available microphone input endpoint."));
                throw new PlatformNotSupportedException("WASAPI microphone capture is supported only on Windows.");
            }

            if (_session is { } active && Status.State == AudioCaptureSourceState.Capturing)
                return Status;

            // A naturally completed session is released before a retry. A timed-out
            // stop remains owned by this adapter and must be resolved before replacement.
            if (_session is { } previous)
            {
                if (!previous.StopSignal.Task.IsCompleted)
                    throw new InvalidOperationException("The previous capture session has not confirmed that it stopped.");
                ReleaseSession(previous);
            }

            SetStatus(Status.TransitionTo(AudioCaptureSourceState.RequestPending));
            Session? session = null;
            try
            {
                var capture = _captureFactory(_endpointId);
                var createdSession = new Session(capture);
                session = createdSession;
                createdSession.DataHandler = (_, args) => OnDataAvailable(createdSession, args);
                createdSession.StoppedHandler = (_, args) => OnRecordingStopped(createdSession, args);
                capture.DataAvailable += createdSession.DataHandler;
                capture.RecordingStopped += createdSession.StoppedHandler;
                _session = createdSession;

                SetStatus(Status.TransitionTo(AudioCaptureSourceState.Ready));
                capture.StartRecording();

                // Coordinate the start-completed transition with the native stop
                // callback. A very short capture can stop before StartRecording
                // returns; it must not be overwritten with a stale Capturing state.
                lock (createdSession.CallbackGate)
                {
                    if (!createdSession.StopSignal.Task.IsCompleted)
                        SetStatus(Status.TransitionTo(AudioCaptureSourceState.Capturing));
                }
                return Status;
            }
            catch
            {
                if (session is not null)
                {
                    session.StopSignal.TrySetResult();
                    ReleaseSession(session);
                }
                if (Status.State is AudioCaptureSourceState.RequestPending or AudioCaptureSourceState.Ready)
                    SetStatus(Status.TransitionTo(AudioCaptureSourceState.Failed,
                        errorCode: "capture-start-failed",
                        recoveryGuidance: "Check that a Windows microphone input endpoint is available, then retry."));
                throw;
            }
    }

    /// <summary>Stops active capture and releases native resources after stop confirmation.</summary>
    public void Stop() => ExecuteLifecycle(StopCore);

    private void StopCore()
    {
            var session = _session;
            if (session is null)
                return;

            if (!session.StopSignal.Task.IsCompleted && Status.State == AudioCaptureSourceState.Capturing)
            {
                try
                {
                    session.Capture.StopRecording();
                }
                catch
                {
                    SetStopFailureStatus();
                    throw;
                }
            }

            if (!session.StopSignal.Task.Wait(_stopTimeout))
            {
                SetStopFailureStatus();
                // Keep ownership of the native object. A later Stop() can observe a
                // delayed completion callback and safely finish teardown.
                throw new TimeoutException($"The Windows audio capture stop callback did not arrive within {_stopTimeout.TotalSeconds:0.###} seconds.");
            }

            ReleaseSession(session);
            if (Status.State == AudioCaptureSourceState.Capturing)
                SetStatus(Status.TransitionTo(AudioCaptureSourceState.Ready));
    }

    /// <summary>Stops capture and releases native resources.</summary>
    public void Dispose() => ExecuteLifecycle(DisposeCore);

    private void DisposeCore()
    {
            if (_disposed)
                return;

            // If native stop is not confirmed, retain the live session and leave
            // the adapter retryable rather than marking a leaked resource disposed.
            StopCore();
            _disposed = true;
            GC.SuppressFinalize(this);
    }

    private void OnDataAvailable(Session session, WaveInEventArgs args)
    {
        if (args.BytesRecorded <= 0)
            return;

        AudioCaptureBufferEventArgs data;
        lock (session.CallbackGate)
        {
            if (session.Closing)
                return;

            session.ActiveCopies++;
            try
            {
                var format = session.Capture.WaveFormat;
                var bytes = new byte[args.BytesRecorded];
                Buffer.BlockCopy(args.Buffer, 0, bytes, 0, args.BytesRecorded);
                data = new AudioCaptureBufferEventArgs(
                    bytes, format.SampleRate, format.Channels, format.BitsPerSample, format.Encoding.ToString());
            }
            finally
            {
                session.ActiveCopies--;
                if (session.ActiveCopies == 0)
                    Monitor.PulseAll(session.CallbackGate);
            }
        }

        // Never invoke consumer code while holding a lifecycle or session lock.
        NotifySubscribers(AudioDataAvailable, data);
    }

    private void OnRecordingStopped(Session session, StoppedEventArgs args)
    {
        lock (session.CallbackGate)
        {
            session.StopSignal.TrySetResult();
            if (session.Closing)
                return;
        }

        if (!ReferenceEquals(Volatile.Read(ref _session), session))
            return;

        if (args.Exception is not null)
        {
            var current = Status;
            if (current.State is AudioCaptureSourceState.Capturing or AudioCaptureSourceState.Ready)
                SetStatus(current.TransitionTo(AudioCaptureSourceState.Failed,
                    errorCode: "capture-failed",
                    recoveryGuidance: "Check the microphone input endpoint and retry the capture session."));
            return;
        }

        // A native stop callback can arrive on another thread. It never acquires
        // the lifecycle lock, because Stop() waits for this exact callback.
        var status = Status;
        if (status.State == AudioCaptureSourceState.Capturing)
            SetStatus(status.TransitionTo(AudioCaptureSourceState.Ready));
    }

    private void SetStopFailureStatus()
    {
        var status = Status;
        if (status.State == AudioCaptureSourceState.Capturing)
            SetStatus(status.TransitionTo(AudioCaptureSourceState.Failed,
                errorCode: "capture-stop-failed",
                recoveryGuidance: "The stop callback has not confirmed shutdown. Retry Stop() after the callback arrives; the native session remains retained."));
    }

    private void SetStatus(AudioCaptureSourceStatus status)
    {
        lock (_statusGate)
        {
            _status = status;
            _pendingStatusNotifications.Enqueue(status);
        }

        // Public lifecycle operations defer notifications until after releasing
        // the lifecycle gate. Native callbacks can drain immediately because
        // they never acquire that gate.
        if (!Monitor.IsEntered(_lifecycleGate))
            DrainStatusNotifications();
    }

    private void DrainStatusNotifications()
    {
        lock (_statusNotificationGate)
        {
            if (_isDrainingStatusNotifications)
                return;
            _isDrainingStatusNotifications = true;
        }

        try
        {
            while (true)
            {
                AudioCaptureSourceStatus next;
                lock (_statusGate)
                {
                    if (_pendingStatusNotifications.Count == 0)
                        break;
                    next = _pendingStatusNotifications.Dequeue();
                }

                // Never hold the queue coordination lock while invoking user code.
                // A subscriber may wait for another thread that also changes status.
                NotifySubscribers(StatusChanged, next);
            }
        }
        finally
        {
            lock (_statusNotificationGate)
                _isDrainingStatusNotifications = false;
        }

        bool hasPending;
        lock (_statusGate)
            hasPending = _pendingStatusNotifications.Count != 0;

        // Close the enqueue/drain race: a producer may have queued an item after
        // the loop observed an empty queue but before the drainer released ownership.
        if (hasPending && !Monitor.IsEntered(_lifecycleGate))
            DrainStatusNotifications();
    }

    private T ExecuteLifecycle<T>(Func<T> operation)
    {
        try
        {
            lock (_lifecycleGate)
                return operation();
        }
        finally
        {
            if (!Monitor.IsEntered(_lifecycleGate))
                DrainStatusNotifications();
        }
    }

    private void ExecuteLifecycle(Action operation)
    {
        try
        {
            lock (_lifecycleGate)
                operation();
        }
        finally
        {
            if (!Monitor.IsEntered(_lifecycleGate))
                DrainStatusNotifications();
        }
    }

    // Each consumer is isolated: a faulty handler must not escape a native callback,
    // prevent later handlers from receiving data, or mask a capture/start/stop failure.
    private void NotifySubscribers<TEventArgs>(EventHandler<TEventArgs>? handlers, TEventArgs args)
    {
        if (handlers is null)
            return;

        foreach (EventHandler<TEventArgs> handler in handlers.GetInvocationList())
        {
            try
            {
                handler(this, args);
            }
            catch (Exception exception)
            {
                NotifySubscriberFault(exception);
            }
        }
    }

    private void NotifySubscriberFault(Exception exception)
    {
        var handlers = SubscriberFaulted;
        if (handlers is null)
            return;

        foreach (EventHandler<Exception> handler in handlers.GetInvocationList())
        {
            try { handler(this, exception); }
            catch { /* Diagnostics must never destabilize native capture or cleanup. */ }
        }
    }

    private void ReleaseSession(Session session)
    {
        lock (session.CallbackGate)
            session.Closing = true;

        if (session.DataHandler is not null)
            session.Capture.DataAvailable -= session.DataHandler;
        if (session.StoppedHandler is not null)
            session.Capture.RecordingStopped -= session.StoppedHandler;

        // Wait only for the short native-buffer copy section, never for user
        // subscribers. A subscriber is therefore free to call Stop() reentrantly.
        lock (session.CallbackGate)
        {
            while (session.ActiveCopies != 0)
                Monitor.Wait(session.CallbackGate);
        }

        try
        {
            session.Capture.Dispose();
        }
        finally
        {
            if (ReferenceEquals(_session, session))
                _session = null;
        }
    }

    private sealed class Session(IWindowsMicrophoneCapture capture)
    {
        public IWindowsMicrophoneCapture Capture { get; } = capture;
        public TaskCompletionSource StopSignal { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);
        public object CallbackGate { get; } = new();
        public EventHandler<WaveInEventArgs>? DataHandler { get; set; }
        public EventHandler<StoppedEventArgs>? StoppedHandler { get; set; }
        public bool Closing { get; set; }
        public int ActiveCopies { get; set; }
    }
}

/// <summary>A copied native-format audio buffer and its reported format metadata from the microphone source.</summary>
/// <param name="Buffer">The copied capture bytes shared among subscribers for this event invocation; handlers should treat the array as read-only during dispatch.</param>
/// <param name="SampleRate">Samples per second.</param>
/// <param name="Channels">Number of interleaved channels.</param>
/// <param name="BitsPerSample">Bits per sample reported by the capture format.</param>
/// <param name="Encoding">Encoding reported by the capture format.</param>
public sealed record AudioCaptureBufferEventArgs(
    byte[] Buffer, int SampleRate, int Channels, int BitsPerSample, string Encoding);

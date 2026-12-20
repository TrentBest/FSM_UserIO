using NAudio.Wave;
using Xunit;
using TheSingularityWorkshop.FSM_UserIO;
using TheSingularityWorkshop.FSM_UserIO.WindowsAudio;

namespace FSM_UserIO.WindowsAudio.Tests;

public sealed class WindowsMicrophoneCaptureTests
{
    [Fact]
    public void Start_uses_injected_capture_and_reports_capturing()
    {
        var fake = new FakeCapture();
        using var adapter = new WindowsMicrophoneCapture(null, _ => fake);

        var status = adapter.Start();

        Assert.Equal(AudioCaptureSourceKind.Microphone, status.Source);
        Assert.Equal(AudioCaptureSourceState.Capturing, status.State);
        Assert.Equal(1, fake.StartCount);
        adapter.Stop();
        Assert.Equal(AudioCaptureSourceState.Ready, adapter.Status.State);
        Assert.Equal(1, fake.DisposeCount);
    }

    [Fact]
    public void Data_event_preserves_native_microphone_format_metadata_and_copies_buffer()
    {
        var fake = new FakeCapture();
        using var adapter = new WindowsMicrophoneCapture(null, _ => fake);
        AudioCaptureBufferEventArgs? received = null;
        adapter.AudioDataAvailable += (_, args) => received = args;

        adapter.Start();
        fake.RaiseData();

        Assert.NotNull(received);
        Assert.Equal(48_000, received.SampleRate);
        Assert.Equal(2, received.Channels);
        Assert.Equal(16, received.BitsPerSample);
        Assert.Equal("Pcm", received.Encoding);
        Assert.Equal(new byte[] { 1, 2, 3, 4 }, received.Buffer);
        adapter.Stop();
    }

    [Fact]
    public void Start_factory_failure_reports_failed_without_creating_a_session()
    {
        using var adapter = new WindowsMicrophoneCapture(null,
            _ => throw new InvalidOperationException("factory failure"));

        Assert.Throws<InvalidOperationException>(() => adapter.Start());

        Assert.Equal(AudioCaptureSourceState.Failed, adapter.Status.State);
        Assert.Equal("capture-start-failed", adapter.Status.ErrorCode);
    }

    [Fact]
    public void Start_recording_failure_releases_created_capture_and_reports_failed()
    {
        var fake = new FakeCapture { StartException = new InvalidOperationException("start failure") };
        using var adapter = new WindowsMicrophoneCapture(null, _ => fake);

        Assert.Throws<InvalidOperationException>(() => adapter.Start());

        Assert.Equal(1, fake.StartCount);
        Assert.Equal(1, fake.DisposeCount);
        Assert.Equal(AudioCaptureSourceState.Failed, adapter.Status.State);
        Assert.Equal("capture-start-failed", adapter.Status.ErrorCode);
    }

    [Fact]
    public void Recording_stopped_with_exception_reports_failed_and_allows_recovery()
    {
        var captures = new List<FakeCapture>();
        using var adapter = new WindowsMicrophoneCapture(null, _ =>
        {
            var capture = new FakeCapture();
            captures.Add(capture);
            return capture;
        });

        adapter.Start();
        captures[0].RaiseStopped(new InvalidOperationException("microphone removed"));

        Assert.Equal(AudioCaptureSourceState.Failed, adapter.Status.State);
        Assert.Equal("capture-failed", adapter.Status.ErrorCode);

        adapter.Start();

        Assert.Equal(2, captures.Count);
        Assert.Equal(AudioCaptureSourceState.Capturing, adapter.Status.State);
        adapter.Stop();
    }

    [Fact]
    public void Start_does_not_overwrite_a_stop_that_occurs_during_start()
    {
        var fake = new FakeCapture { StopOnStart = true };
        using var adapter = new WindowsMicrophoneCapture(null, _ => fake);

        var status = adapter.Start();

        Assert.Equal(AudioCaptureSourceState.Ready, status.State);
        Assert.Equal(AudioCaptureSourceState.Ready, adapter.Status.State);
        adapter.Stop();
        Assert.Equal(1, fake.DisposeCount);
    }

    [Fact]
    public void External_stop_returns_adapter_to_ready_and_allows_retry()
    {
        var captures = new List<FakeCapture>();
        using var adapter = new WindowsMicrophoneCapture(null, _ =>
        {
            var capture = new FakeCapture();
            captures.Add(capture);
            return capture;
        });

        adapter.Start();
        captures[0].RaiseStopped();

        Assert.Equal(AudioCaptureSourceState.Ready, adapter.Status.State);
        adapter.Start();

        Assert.Equal(2, captures.Count);
        Assert.Equal(AudioCaptureSourceState.Capturing, adapter.Status.State);
        adapter.Stop();
    }

    [Fact]
    public void Data_subscriber_failure_is_reported_without_blocking_later_subscribers()
    {
        var fake = new FakeCapture();
        using var adapter = new WindowsMicrophoneCapture(null, _ => fake);
        var laterSubscriberCalled = false;
        Exception? reported = null;
        adapter.AudioDataAvailable += (_, _) => throw new InvalidOperationException("consumer failure");
        adapter.AudioDataAvailable += (_, _) => laterSubscriberCalled = true;
        adapter.SubscriberFaulted += (_, exception) => reported = exception;

        adapter.Start();
        fake.RaiseData();

        Assert.True(laterSubscriberCalled);
        Assert.IsType<InvalidOperationException>(reported);
        adapter.Stop();
    }

    [Fact]
    public void Dispose_releases_capture_and_prevents_restart()
    {
        var fake = new FakeCapture();
        var adapter = new WindowsMicrophoneCapture(null, _ => fake);
        adapter.Start();

        adapter.Dispose();
        adapter.Dispose();

        Assert.Equal(1, fake.DisposeCount);
        Assert.Throws<ObjectDisposedException>(() => adapter.Start());
    }

    [Fact]
    public async Task Concurrent_start_calls_create_only_one_capture_session()
    {
        var fake = new FakeCapture();
        using var adapter = new WindowsMicrophoneCapture(null, _ => fake);
        using var start = new ManualResetEventSlim();

        var first = Task.Run(() => { start.Wait(); return adapter.Start(); });
        var second = Task.Run(() => { start.Wait(); return adapter.Start(); });
        start.Set();

        var statuses = await Task.WhenAll(first, second);

        Assert.All(statuses, status => Assert.Equal(AudioCaptureSourceState.Capturing, status.State));
        Assert.Equal(1, fake.StartCount);
        adapter.Stop();
    }

    [Fact]
    public void Status_changed_subscriber_can_wait_for_another_thread_to_stop_without_deadlock()
    {
        var fake = new FakeCapture();
        using var adapter = new WindowsMicrophoneCapture(null, _ => fake);
        Task? stopTask = null;
        adapter.StatusChanged += (_, status) =>
        {
            if (status.State == AudioCaptureSourceState.Capturing)
            {
                stopTask = Task.Run(adapter.Stop);
                Assert.True(stopTask.Wait(TimeSpan.FromSeconds(2)),
                    "A status subscriber must not hold the lifecycle gate while waiting for another thread.");
            }
        };

        adapter.Start();

        Assert.NotNull(stopTask);
        Assert.Equal(AudioCaptureSourceState.Ready, adapter.Status.State);
        Assert.Equal(1, fake.DisposeCount);
    }

    [Fact]
    public void Stop_timeout_retains_session_until_callback_confirms_shutdown()
    {
        var fake = new FakeCapture { RaiseStoppedOnStop = false };
        using var adapter = new WindowsMicrophoneCapture(null, _ => fake, TimeSpan.FromMilliseconds(20));
        adapter.Start();

        Assert.Throws<TimeoutException>(() => adapter.Stop());
        Assert.Equal(0, fake.DisposeCount);
        Assert.Equal(AudioCaptureSourceState.Failed, adapter.Status.State);

        fake.RaiseStopped();
        adapter.Stop();

        Assert.Equal(1, fake.DisposeCount);
        Assert.Equal(AudioCaptureSourceState.Failed, adapter.Status.State);
    }

    [Fact]
    public void Dispose_timeout_retains_session_and_can_be_retried_after_stop_confirmation()
    {
        var fake = new FakeCapture { RaiseStoppedOnStop = false };
        var adapter = new WindowsMicrophoneCapture(null, _ => fake, TimeSpan.FromMilliseconds(20));
        adapter.Start();

        Assert.Throws<TimeoutException>(() => adapter.Dispose());
        Assert.Equal(0, fake.DisposeCount);
        Assert.Throws<InvalidOperationException>(() => adapter.Start());

        fake.RaiseStopped();
        adapter.Dispose();

        Assert.Equal(1, fake.DisposeCount);
        Assert.Throws<ObjectDisposedException>(() => adapter.Start());
    }

    [Fact]
    public async Task Concurrent_stop_and_dispose_release_capture_exactly_once()
    {
        var fake = new FakeCapture();
        var adapter = new WindowsMicrophoneCapture(null, _ => fake);
        using var start = new ManualResetEventSlim();
        adapter.Start();

        var stop = Task.Run(() => { start.Wait(); adapter.Stop(); });
        var dispose = Task.Run(() => { start.Wait(); adapter.Dispose(); });
        start.Set();

        await Task.WhenAll(stop, dispose);

        Assert.Equal(1, fake.DisposeCount);
        Assert.Throws<ObjectDisposedException>(() => adapter.Start());
    }

    [Fact]
    public void Data_subscriber_can_stop_capture_reentrantly()
    {
        var fake = new FakeCapture();
        using var adapter = new WindowsMicrophoneCapture(null, _ => fake);
        adapter.AudioDataAvailable += (_, _) => adapter.Stop();

        adapter.Start();
        fake.RaiseData();

        Assert.Equal(1, fake.DisposeCount);
        Assert.Equal(AudioCaptureSourceState.Ready, adapter.Status.State);
    }

    private sealed class FakeCapture : IWindowsMicrophoneCapture
    {
        public WaveFormat WaveFormat { get; } = new(48_000, 16, 2);
        public int StartCount { get; private set; }
        public int DisposeCount { get; private set; }
        public bool RaiseStoppedOnStop { get; set; } = true;
        public bool StopOnStart { get; set; }
        public Exception? StartException { get; set; }
        public event EventHandler<WaveInEventArgs>? DataAvailable;
        public event EventHandler<StoppedEventArgs>? RecordingStopped;

        public void StartRecording()
        {
            StartCount++;
            if (StartException is not null)
                throw StartException;
            if (StopOnStart)
                RaiseStopped();
        }

        public void StopRecording()
        {
            if (RaiseStoppedOnStop)
                RaiseStopped();
        }

        public void RaiseData()
        {
            var buffer = new byte[] { 1, 2, 3, 4 };
            DataAvailable?.Invoke(this, new WaveInEventArgs(buffer, buffer.Length));
        }

        public void RaiseStopped() => RaiseStopped(null);

        public void RaiseStopped(Exception? exception) =>
            RecordingStopped?.Invoke(this, new StoppedEventArgs(exception));

        public void Dispose() => DisposeCount++;
    }
}

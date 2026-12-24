using TheSingularityWorkshop.FSM_UserIO.WindowsAudio;
using Xunit;

namespace FSM_UserIO.WindowsAudio.Tests;

public sealed class WindowsAudioOutputSessionLifecycleTests
{
    [Fact]
    public async Task Natural_completion_is_reported_and_handle_is_released()
    {
        var handle = new FakeHandle();
        await using var session = new WindowsAudioOutputSession(handle);

        session.Start();
        handle.Complete();

        Assert.Equal(WindowsAudioPlaybackStatus.Completed, (await session.Completion).Status);
        await session.DisposeAsync();
        Assert.Equal(1, handle.DisposeCount);
    }

    [Fact]
    public async Task Explicit_stop_is_reported_once()
    {
        var handle = new FakeHandle();
        await using var session = new WindowsAudioOutputSession(handle);

        session.Start();
        session.Stop();
        session.Stop();

        Assert.Equal(WindowsAudioPlaybackStatus.Stopped, (await session.Completion).Status);
        Assert.Equal(1, handle.StopCount);
    }

    [Fact]
    public async Task Stop_failure_is_reported_and_not_retried_by_repeated_stop()
    {
        var failure = new IOException("native stop failed");
        var handle = new FakeHandle { StopException = failure };
        await using var session = new WindowsAudioOutputSession(handle);

        session.Start();
        session.Stop();
        session.Stop();

        var result = await session.Completion;
        Assert.Equal(WindowsAudioPlaybackStatus.Failed, result.Status);
        Assert.Same(failure, result.Exception);
        Assert.Equal(1, handle.StopCount);
    }

    [Fact]
    public async Task Cancellation_stops_the_handle_and_reports_cancelled()
    {
        var handle = new FakeHandle();
        await using var session = new WindowsAudioOutputSession(handle);
        using var cancellation = new CancellationTokenSource();

        session.Start(cancellation.Token);
        cancellation.Cancel();

        Assert.Equal(WindowsAudioPlaybackStatus.Cancelled, (await session.Completion).Status);
        Assert.Equal(1, handle.StopCount);
    }

    [Fact]
    public async Task Start_failure_is_reported_and_releases_handle()
    {
        var handle = new FakeHandle { PlayException = new InvalidOperationException("play failed") };
        var session = new WindowsAudioOutputSession(handle);

        Assert.Throws<InvalidOperationException>(() => session.Start());
        Assert.Equal(WindowsAudioPlaybackStatus.Failed, (await session.Completion).Status);
        Assert.Equal(1, handle.DisposeCount);
        await session.DisposeAsync();
    }

    [Fact]
    public async Task Playback_callback_failure_is_preserved()
    {
        var handle = new FakeHandle();
        await using var session = new WindowsAudioOutputSession(handle);

        session.Start();
        handle.Fail(new IOException("device removed"));

        var result = await session.Completion;
        Assert.Equal(WindowsAudioPlaybackStatus.Failed, result.Status);
        Assert.IsType<IOException>(result.Exception);
    }

    [Fact]
    public async Task Dispose_failure_is_propagated_after_terminal_completion_is_recorded()
    {
        var failure = new IOException("native dispose failed");
        var handle = new FakeHandle { DisposeException = failure };
        var session = new WindowsAudioOutputSession(handle);

        var thrown = await Assert.ThrowsAsync<IOException>(async () => await session.DisposeAsync());

        Assert.Same(failure, thrown);
        Assert.Equal(WindowsAudioPlaybackStatus.Stopped, (await session.Completion).Status);
        Assert.Equal(1, handle.DisposeCount);
    }

    [Fact]
    public async Task Dispose_is_idempotent_and_stops_active_playback()
    {
        var handle = new FakeHandle();
        var session = new WindowsAudioOutputSession(handle);

        session.Start();
        await session.DisposeAsync();
        await session.DisposeAsync();

        Assert.Equal(1, handle.StopCount);
        Assert.Equal(1, handle.DisposeCount);
        Assert.Equal(WindowsAudioPlaybackStatus.Stopped, (await session.Completion).Status);
    }

    private sealed class FakeHandle : IWindowsAudioOutputTestHandle
    {
        public event EventHandler<WindowsAudioOutputTestStoppedEventArgs>? PlaybackStopped;
        public Exception? PlayException { get; init; }
        public Exception? StopException { get; init; }
        public Exception? DisposeException { get; init; }
        public int StopCount { get; private set; }
        public int DisposeCount { get; private set; }

        public void Play()
        {
            if (PlayException is not null)
                throw PlayException;
        }

        public void Stop()
        {
            StopCount++;
            if (StopException is not null)
                throw StopException;
            Complete();
        }

        public void Complete() =>
            PlaybackStopped?.Invoke(this, new WindowsAudioOutputTestStoppedEventArgs(null));

        public void Fail(Exception exception) =>
            PlaybackStopped?.Invoke(this, new WindowsAudioOutputTestStoppedEventArgs(exception));

        public void Dispose()
        {
            DisposeCount++;
            if (DisposeException is not null)
                throw DisposeException;
        }
    }
}

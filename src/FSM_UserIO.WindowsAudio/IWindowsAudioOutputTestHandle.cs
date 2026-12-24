namespace TheSingularityWorkshop.FSM_UserIO.WindowsAudio;

/// <summary>Internal native-handle seam used to exercise playback lifecycle without a physical device.</summary>
internal interface IWindowsAudioOutputTestHandle : IDisposable
{
    event EventHandler<WindowsAudioOutputTestStoppedEventArgs>? PlaybackStopped;
    void Play();
    void Stop();
}

/// <summary>Terminal notification from a fakeable playback handle.</summary>
internal sealed class WindowsAudioOutputTestStoppedEventArgs(Exception? exception) : EventArgs
{
    public Exception? Exception { get; } = exception;
}

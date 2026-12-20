namespace TheSingularityWorkshop.FSM_UserIO.WindowsAudio;

/// <summary>Metadata for a selectable active Windows audio input endpoint without exposing NAudio device types.</summary>
/// <param name="Id">Opaque endpoint identifier understood by the Windows microphone adapter.</param>
/// <param name="FriendlyName">Display name reported by Windows.</param>
/// <param name="IsDefaultMultimedia">Whether Windows reports this as the default multimedia capture endpoint.</param>
/// <param name="IsDefaultCommunications">Whether Windows reports this as the default communications capture endpoint.</param>
public sealed record WindowsAudioInputEndpoint(
    string Id,
    string FriendlyName,
    bool IsDefaultMultimedia,
    bool IsDefaultCommunications);

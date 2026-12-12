<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# WindowsSystemAudioLoopbackCapture

**Evidence:** Source-derived from the Windows adapter implementation and fake-backed lifecycle tests. This is a manually authored type reference, not a runtime trace or hardware acceptance report.

**Namespace:** `TheSingularityWorkshop.FSM_UserIO.WindowsAudio`  
**Project:** `src/FSM_UserIO.WindowsAudio` (`net10.0-windows`, separate from the platform-neutral core)  
**Implementation:** [WindowsSystemAudioLoopbackCapture.cs](../../../src/FSM_UserIO.WindowsAudio/WindowsSystemAudioLoopbackCapture.cs)  
**Tests:** [WindowsSystemAudioLoopbackCaptureTests.cs](../../../tests/FSM_UserIO.WindowsAudio.Tests/WindowsSystemAudioLoopbackCaptureTests.cs)

## Purpose and ownership

Captures system playback from a Windows render endpoint using WASAPI loopback through NAudio. It does not capture a microphone, mix sources, convert audio formats, or decide whether an application is allowed to record. The host owns disclosure, consent, retention, and application policy.

The public surface deliberately exposes FSM_UserIO status and endpoint/buffer metadata rather than NAudio or COM types. The native capture implementation, callback lifecycle, endpoint resolution, and resource disposal remain inside this Windows-only adapter.

## Public surface

- `new WindowsSystemAudioLoopbackCapture(string? endpointId = null)` selects the default multimedia render endpoint when omitted, or an active endpoint ID previously returned by `GetOutputEndpoints()`.
- `GetOutputEndpoints()` enumerates active Windows render endpoints and returns `WindowsAudioOutputEndpoint` metadata. It throws `PlatformNotSupportedException` off Windows.
- `Start()` starts capture and returns the current `AudioCaptureSourceStatus`. Repeated calls while already capturing return the current status rather than opening a second session.
- `Stop()` requests stop, waits for the native stop callback, and releases the session only after shutdown is confirmed.
- `Dispose()` performs stop and cleanup. Repeated disposal is safe after successful completion; if shutdown times out, the live session remains retained so cleanup can be retried after stop confirmation.
- `Status` returns the latest source-neutral status.
- `AudioDataAvailable` publishes copied callback bytes with native format metadata.
- `StatusChanged` publishes lifecycle status changes.
- `SubscriberFaulted` reports exceptions from data/status subscribers; failures in this diagnostic event are isolated.

The internal injected capture factory and stop timeout are test seams, not public extension points.

## Lifecycle and failure semantics

```mermaid
stateDiagram-v2
    [*] --> NotRequested
    NotRequested --> RequestPending: Start
    RequestPending --> Ready: endpoint and capture created
    Ready --> Capturing: StartRecording succeeds
    Capturing --> Ready: native stop callback / Stop
    RequestPending --> Failed: factory or start failure
    Ready --> Failed: start failure
    Capturing --> Failed: capture fault / stop timeout
    Failed --> RequestPending: retry after session resolved
    Ready --> [*]: Dispose
```

The diagram is a source-derived summary of the adapter's main lifecycle, not an exhaustive transition table. The shared [AudioCaptureSourceStatus](../Types/AudioCaptureSourceStatus.md) contract validates status edges. A stop timeout does not release or forget the native session: the adapter retains ownership until a later callback confirms shutdown, then a retry can finish cleanup.

The implementation serializes public lifecycle operations, protects status snapshots and callback coordination separately, and invokes consumer callbacks without holding the lifecycle/session locks. It also guards against a very short capture stopping before `StartRecording()` returns, so a stale `Capturing` status cannot overwrite the stop callback's `Ready` state.

## Buffer ownership and format

For each non-empty NAudio callback, the adapter copies exactly `BytesRecorded` bytes into a new array before notifying subscribers. It forwards the capture format's sample rate, channel count, bit depth, and encoding name unchanged. The event record's array remains mutable and is shared by subscribers to that event; consumers that need independent ownership must copy it.

The callback copy is O(n) in the number of recorded bytes and allocates one byte array of that size per non-empty callback. No throughput, latency, resampling, PCM normalization, queueing, or backpressure guarantee is claimed.

## Verification and limits

The fake-backed test suite exercises injected capture startup, factory/start failure, natural and exceptional stop, retry, concurrent starts, subscriber fault isolation, stop/dispose races, timeout retention, and disposal. These tests verify deterministic adapter lifecycle behavior; they do not prove physical WASAPI endpoint capture, real device enumeration, playback fidelity, hardware removal behavior, or Windows-version compatibility.

Physical Windows acceptance remains open. See [Windows system-audio loopback decision and verification gate](../../WINDOWS_SYSTEM_AUDIO_LOOPBACK.md), [audio capture contract](../../AUDIO_CAPTURE_CONTRACT.md), and the [class neighborhood](../Neighborhoods/WindowsSystemAudioLoopbackCapture.md).

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

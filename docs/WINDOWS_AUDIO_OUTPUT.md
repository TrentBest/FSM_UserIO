<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# Windows audio output adapter

The Windows-only `FSM_UserIO.WindowsAudio` project now has a first endpoint-bound finite-playback implementation on `development`.

## Ownership

- **FSM_UserIO.WindowsAudio** enumerates active Windows render endpoints, validates an explicitly selected endpoint and format, owns the WASAPI stream, and reports completion, stop, cancellation, or failure.
- **The host** chooses the endpoint, obtains user intent, decides when playback is authorized, and owns user-visible diagnostics.
- **SingularitySFX** remains the owner of synthesis and rendered-signal meaning. This adapter accepts only finite interleaved sample bytes and a declared format.
- This adapter does not parse recording packages, record, mix, resample, downmix, normalize, clip, persist, or publish media.

## Current API

```csharp
using TheSingularityWorkshop.FSM_UserIO.WindowsAudio;

using var output = new WindowsAudioOutput();
var endpoints = output.EnumerateEndpoints();
// Present endpoints to the user and retain the selected opaque endpoint ID.

var format = new WindowsAudioOutputFormat(
    sampleRateHz: 48_000,
    channels: 2,
    bitsPerSample: 16,
    encoding: WindowsAudioSampleEncoding.PcmInteger);
var buffer = new WindowsAudioOutputBuffer(format, interleavedPcmBytes);

await using var session = output.CreateSession(selectedEndpointId, buffer);
session.Start(cancellationToken);
var result = await session.Completion;
```

Construction and endpoint enumeration never start playback. Enumeration retains active render endpoints even when Windows cannot currently report a default multimedia endpoint; in that case all returned endpoints have `IsDefault = false`. The session is one-shot and binds to the selected Windows endpoint ID, not the current default device. The finite buffer is copied and capped by the existing 16 MiB contract.

## Format policy

The adapter checks the selected endpoint for the exact requested format before opening a shared-mode WASAPI stream. A closest-match format is not accepted. It currently maps integer PCM formats supported by the format contract and 32-bit IEEE float. Although the format value object can describe 64-bit IEEE float, this WASAPI adapter rejects it explicitly rather than converting it. No sample-rate conversion, channel conversion, normalization, or clipping is performed by this layer.

## Lifecycle and limits

- Call `Start` only in response to explicit host/user intent.
- Await `Completion` for terminal evidence: `Completed`, `Stopped`, `Cancelled`, or `Failed`.
- Call `Stop` for an explicit stop; dispose the session to release its stream and endpoint handle.
- Cancellation requests stop the active session.
- A session contains one finite buffer; it is not a streaming queue. The bounded-buffer contract is the memory/backpressure boundary for this first slice.
- Endpoint disappearance and device-driver failures surface as playback failures. The host should refresh endpoint enumeration and ask the user before retrying.

## Verification boundary

Native session-construction rollback now attempts each acquired resource independently and preserves the original initialization exception; any cleanup exceptions are attached to that exception under `WindowsAudioOutputCleanupFailures`. The Windows adapter also has an internal fake-handle seam for deterministic session-lifecycle tests. The test suite exercises natural completion, explicit stop, stop failure, cancellation, start failure, callback failure, idempotent disposal, and disposal failure without requiring a physical device. Session disposal now attempts each owned native cleanup stage even when an earlier stage throws, and records terminal completion in a `finally` path even when native or fake-handle cleanup fails; cleanup exceptions still propagate to the caller. These tests validate the session state machine and its handle ownership; they do not yet inject failures into native NAudio/WASAPI construction, prove endpoint disappearance during native initialization, or replace a physical-device checklist on Windows. CI cannot prove that a real speaker/headphone endpoint produces audible output.

AnyApp must continue to verify a complete `.take` package before extracting a channel and passing its samples to this adapter. The temporary WPF/default-device playback path remains interim until AnyApp consumes this endpoint-bound session and its lifecycle evidence.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

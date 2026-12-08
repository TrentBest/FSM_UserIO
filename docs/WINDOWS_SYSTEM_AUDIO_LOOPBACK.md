<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# Windows system-audio loopback: architecture decision

## Decision status

**Implemented prototype; hardware verification pending.** A Windows-targeted adapter and runnable sample now exist on `development`. The Windows CI workflow is intended to verify compilation; no real-device capture run has been claimed.

## Decision

Keep `TheSingularityWorkshop.FSM_UserIO` platform-neutral and add native loopback only in a separate Windows-specific adapter project. The adapter should use Windows Core Audio WASAPI loopback capture for the selected render endpoint, report lifecycle through `AudioCaptureSourceStatus`, and own all native/audio-library resources. The host remains responsible for source selection policy, consent UX, recording mode, and whether capture is allowed in its application.

The first adapter should capture **system playback only**. Microphone capture and mixing are separate operations; do not silently combine them.

## Why there are two paths

| Concern | Browser capture lab | Native Windows loopback |
|---|---|---|
| Source selection | Browser-controlled display/tab/window sharing flow; availability varies by browser and selected surface | Host/adapter selects or enumerates an output/render endpoint |
| Acquisition | Browser media-capture APIs and browser permission/share UI | Windows Core Audio loopback API through a Windows adapter |
| User-facing consent | Browser-controlled prompt and site permission behavior | Do not invent a universal loopback permission prompt; host must disclose capture and follow its own product/privacy policy |
| Device/surface changes | Track ended/muted events; browser-specific behavior | Endpoint changes, device removal, stream failures and format changes need explicit handling |
| Portability | Browser and HTTPS/localhost constraints | Windows only; other platforms report unsupported through a platform-neutral result |
| Verification | Manual browser matrix | Real Windows playback/capture test plus disposal and endpoint-change checks |

Neither path guarantees access to every sound. Protected content, endpoint configuration, exclusive-mode behavior, device changes, and OS/application restrictions can affect results.

## Project and dependency boundary

- Core remains the existing `net10.0` project and must not reference Windows SDK types, NAudio, WASAPI, or GUI/browser APIs.
- The adapter is a separate `net10.0-windows` project using NAudio 2.2.1. It enumerates active render endpoints and can capture either the default multimedia endpoint or an explicitly selected endpoint ID. Format conversion is not implemented; the reported native format is forwarded unchanged.
- Prefer a narrow adapter contract over exposing library-specific recorder, wave-format, endpoint, or COM types to consumers.
- Endpoint enumeration and explicit endpoint-ID selection are implemented. The adapter now uses an internal injectable capture factory; the seam is confined to the Windows adapter assembly and is not part of the public API or core contract.
- Do not add a Windows adapter reference to the core project or make the core package transitively platform-specific.

## Lifecycle and status mapping

The adapter reports one `AudioCaptureSourceStatus` for `SystemAudio`; it does not mutate status behind the host's back.

| Adapter event | Status intent |
|---|---|
| Adapter cannot run on this platform | `Unsupported` |
| Capture requested, endpoint/acquisition pending | `RequestPending` |
| A usable output endpoint and capture stream are established | `Ready` |
| Capture actively yields samples | `Capturing` |
| Caller requests cancellation | Not supported by this adapter; `Start()` is synchronous and exposes no cancellation token |
| Selected endpoint disappears or cannot yield audio | `Unavailable` or `Failed`, with a stable source-neutral error code |
| Capture stops cleanly but the source remains acquired | `Ready` if restart is supported; otherwise return to `NotRequested` according to the adapter's documented lifecycle |
| Caller disposes the capture session | Stop callbacks, stop capture, release buffers/streams and native endpoint resources; disposal must be safe to repeat |

The exact status transition must follow the shared state machine. Do not label a stream `Capturing` merely because an endpoint exists: observe successful capture/start behavior. Host-reported estimates must be marked as estimates.

## Audio format, buffering, cancellation, and cleanup

- The current adapter copies each NAudio buffer and reports the native format's sample rate, channel count, bit depth, and encoding. It does not promise PCM integer samples or a stable format across endpoints; consumers must inspect the reported encoding.
- The current event path delivers buffers directly from NAudio's capture callback and owns no queue. Consumers must return promptly. If asynchronous/queued delivery is introduced later, its queue must be bounded and its backpressure/drop policy explicit.
- Sample-rate/channel conversion remains unimplemented. If a consumer requires a stable format, implement conversion as a separate, testable stage and specify interleaving, sample type, and units before exposing it.
- Cancellation must stop acquisition and unblock pending reads; disposal must release the capture stream and all owned resources even when startup fails.
- Device removal, stream failure, cancellation, and consumer exceptions must not leak native resources or leave the session reporting `Capturing`.
- `AudioDataAvailable` and `StatusChanged` handlers are invoked independently. An exception from one handler is reported through `SubscriberFaulted`; remaining handlers still run. Exceptions thrown by `SubscriberFaulted` handlers are swallowed deliberately so diagnostics cannot escape a native callback or mask capture/cleanup failures. This is fault containment, not a substitute for consumers handling their own errors.
- `StartRecording()` is synchronous and the adapter currently exposes no cancellation token. Do not describe endpoint acquisition as cancellable; caller cancellation is not implemented by this adapter.
- Mixing with microphone input is deliberately out of scope for the first adapter. A future mixer must define clock drift, resampling, channel mapping, and per-source failure behavior.

## Privacy and authority

WASAPI loopback captures audio rendered through an output endpoint; it is not microphone capture. A separate universal OS permission prompt should not be claimed unless verified for the exact supported Windows versions and deployment model. This does not remove the application's responsibility to disclose recording, obtain any consent required by law/product policy, or respect protected-content and platform restrictions. The adapter provides technical capability, not authorization.

## Verification gate

Do not call the adapter complete until a Windows runner or manual Windows session proves all of the following:

1. Play known audio through a selected output endpoint and verify captured samples are non-empty and plausibly match playback.
2. Stop and dispose the session, then start a second session; verify no stale stream or duplicate callbacks.
3. Remove/change the selected output endpoint and verify the observed status/error and cleanup behavior.
4. Verify unsupported-platform behavior separately from Windows capture behavior.
5. Record the actual format and any limitations observed with protected/exclusive-mode content.

Unit tests can prove state mapping, cancellation orchestration, format conversion and buffer bounds without a physical endpoint. They cannot replace the real Windows playback test.

## Current evidence

The current implementation on `development` includes:

- A platform-neutral core and a separate `net10.0-windows` adapter using an internal capture-factory seam.
- Active render-endpoint enumeration, default multimedia endpoint selection, and explicit endpoint-ID selection.
- Per-session ownership of native capture objects and callback delegates.
- Serialized public `Start()`, `Stop()`, and `Dispose()` operations. Native stop callbacks do not acquire the lifecycle lock that is held while waiting for stop confirmation.
- Status notifications queued in order and delivered after public lifecycle operations release the lifecycle lock. Subscriber callbacks do not run while lifecycle or notification-coordination locks are held.
- Stop-timeout behavior that retains ownership of the native session instead of disposing a resource whose shutdown has not been confirmed. A later stop can complete teardown after the callback arrives.
- Callback coordination for the immediate-stop-during-start race, bounded native-buffer copy coordination, and isolation of consumer subscriber exceptions.
- Deterministic fake-based regression tests for concurrent starts, stop timeout and delayed confirmation, external stop and retry, data-subscriber reentrancy, status-subscriber cross-thread stopping, immediate stop during startup, subscriber-fault isolation, and idempotent disposal.

The current development head is [`eefde6535a1fca8c7e9b82320fae452822edbe25`](https://github.com/TrentBest/FSM_UserIO/commit/eefde6535a1fca8c7e9b82320fae452822edbe25). Exact-head core build/test/package/clean-consumer verification passed in [run #724](https://github.com/TrentBest/FSM_UserIO/actions/runs/47757934368), and Sith Policy passed in [run #317](https://github.com/TrentBest/FSM_UserIO/actions/runs/47757934345).

The previously recorded Windows adapter verification was [run #43](https://github.com/TrentBest/FSM_UserIO/actions/runs/47264679299) against the earlier adapter-test baseline [`7457845d4838a97c8c60d626c3451c383312aa75`](https://github.com/TrentBest/FSM_UserIO/commit/7457845d4838a97c8c60d626c3451c383312aa75). The current development history adds deterministic concurrency/timeout/re-entrancy test cases after that baseline; an exact-head Windows run for the expanded test suite still needs to be recorded. The workflow's push and pull-request path filters include `tests/FSM_UserIO.WindowsAudio.Tests/**`.

NuGet publication was skipped. The Windows workflow runs on a hosted Windows runner, but its adapter tests inject a fake capture implementation. Even a successful current Windows run would establish deterministic lifecycle evidence only; it would **not** establish that WASAPI has captured real playback from a physical Windows endpoint.

### Remaining limitations

- The sample has not yet been run against a real output endpoint. No hardware capture result is claimed.
- Caller cancellation during endpoint acquisition/startup is not implemented: `StartRecording()` is synchronous and the adapter exposes no cancellation token.
- Sample-rate/channel conversion is not implemented; native format metadata is forwarded unchanged.
- Capture buffers are copied and dispatched through events, not an adapter-owned bounded queue. Consumers should keep callbacks short and must manage their own downstream buffering.
- Real endpoint removal, protected/exclusive-mode content, long-running playback, and endpoint-specific format behavior still require observation on a real Windows machine.

The manual sample procedure in the repository README is the next integration gate. Record the Windows version, selected endpoint name, reported format, whether non-zero buffers arrived during ordinary playback, and the observed stop/restart/device-change behavior before upgrading the decision status to hardware-verified.
---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

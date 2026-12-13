<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Goal-oriented use cases

**Evidence class:** human-authored, source-linked use-case specifications. They distinguish implemented value/adapter behavior from responsibilities that remain with a consuming host. These are not claims that FSM_UserIO is an event bus, policy engine, or device-discovery framework.

## UC-01 — Interpret a source event as an application-owned semantic interaction

**Primary actor:** host application  
**Supporting actors:** source/surface adapter; user or other participating form  
**Goal:** carry a source-neutral semantic interaction to the host's own validation and authorization boundary.

**Preconditions**
- The application defines the semantic vocabulary and decides which source events are meaningful in the current context.
- The source adapter can observe an event and has enough context to construct the required correlation identifier.
- The host owns the policy and execution boundary.

**Main success path**
1. A source adapter observes a native event or receives a source report.
2. The application interprets that evidence in its own context and selects an application-owned semantic name.
3. The host constructs `SemanticIntent` and the required `InteractionContext`.
4. When useful, the host attaches `SemanticObservation`, `SemanticExpression`, and/or opaque `SemanticPayload` to a `SemanticInteraction`.
5. The host validates domain state and authorization independently of the well-formedness of the UserIO values.
6. The host performs an accepted operation through its own execution boundary, or rejects/clarifies it.
7. The host may report a `SemanticFeedback` value to its presentation surface.

**Alternatives and failures**
- **A1 — Unrecognized or irrelevant source event:** the adapter or application ignores it; no intent is required.
- **A2 — Missing/invalid semantic name or context:** construction validation fails; the host corrects or rejects the input.
- **A3 — Valid envelope, invalid domain state:** host rejects it. UserIO does not authorize or execute it.
- **A4 — Authorization denied:** host reports an appropriate rejection/clarification; no operation is performed.
- **A5 — Duplicate, delayed, or reordered source report:** no deduplication or ordering guarantee is supplied by UserIO; host/source protocol must define behavior.
- **A6 — Feedback is emitted:** it is producer-reported information, not cryptographic proof that an operation occurred.

**Postconditions**
- A source-neutral value may be available to the host.
- Any resulting domain effect remains wholly host-owned.
- Correlation metadata does not authenticate the producer or grant permission.

**Implementation evidence**
- Core constructors and validation: [API contracts](../../API_CONTRACTS.md), [core traceability](../../TEST_TRACEABILITY.md).
- Lifecycle and ownership model: [Interaction lifecycle](../../INTERACTION_LIFECYCLE.md).
- Consumer sample: [SemanticIntent host sample](../../samples/SemanticIntentHostSample/README.md).
- The published NuGet Alpha 1 package exposes only `SemanticIntent`; the wider envelope described here is a development-source contract.

## UC-02 — Capture system playback through the Windows adapter

**Primary actor:** host application  
**Supporting actors:** Windows render endpoint; NAudio/WASAPI loopback session  
**Goal:** acquire system playback bytes from a selected active render endpoint and deliver copied callback buffers to a host subscriber.

**Preconditions**
- The host runs on Windows and references the separate `FSM_UserIO.WindowsAudio` project.
- The host has handled appropriate disclosure, consent, and application policy.
- The host chooses the default multimedia endpoint or an endpoint ID returned by `GetOutputEndpoints()`.

**Main success path**
1. The host optionally calls `GetOutputEndpoints()` and presents the returned endpoint metadata for selection.
2. The host constructs `WindowsSystemAudioLoopbackCapture` with the chosen endpoint ID, or omits it to select the default multimedia render endpoint.
3. The host subscribes to `AudioDataAvailable`, `StatusChanged`, and optionally `SubscriberFaulted`.
4. The host calls `Start()`.
5. The adapter creates one capture session, subscribes to native callbacks, and reports `RequestPending`, then `Ready`, then `Capturing` when startup completes without an earlier stop callback.
6. For each non-empty native buffer, the adapter copies exactly the reported byte count and forwards the native sample-format metadata.
7. The host consumes or independently copies the event buffer as required.
8. The host calls `Stop()` or `Dispose()`; the adapter waits for native stop confirmation, detaches handlers, waits for active copy sections, and disposes the native session.

**Alternatives and failures**
- **A1 — Non-Windows host:** endpoint enumeration reports unsupported; `Start()` reports `Unsupported` and throws `PlatformNotSupportedException`.
- **A2 — No usable endpoint or factory/start failure:** the adapter reports a failed status and propagates the startup exception.
- **A3 — Native capture ends with an exception:** the adapter reports `capture-failed`; the host decides whether and when to retry.
- **A4 — Subscriber throws:** the adapter reports the subscriber exception through `SubscriberFaulted` and continues dispatch to later subscribers.
- **A5 — Stop callback does not arrive before timeout:** the adapter reports `capture-stop-failed`, throws `TimeoutException`, and retains ownership of the native session. A later stop/dispose retry is required after callback confirmation.
- **A6 — Endpoint disappears or changes:** real-device recovery behavior is not yet accepted; do not assume automatic migration to another endpoint.

**Postconditions**
- On confirmed stop, native handlers are detached and the native session is disposed.
- On timeout, the session remains retained and the adapter remains retryable; cleanup is not claimed complete.
- The host remains responsible for downstream recording, storage, mixing, transmission, retention, and authorization.

**Implementation evidence**
- [Windows adapter type reference](../Types/WindowsSystemAudioLoopbackCapture.md).
- [Source-traced callback, stop, and disposal sequences](../Sequences/WindowsLoopbackCapture.md).
- [Windows adapter fake-backed tests](../../tests/FSM_UserIO.WindowsAudio.Tests/WindowsSystemAudioLoopbackCaptureTests.cs).
- [Physical-device verification gate](../../WINDOWS_SYSTEM_AUDIO_LOOPBACK.md).

## Domain boundary summary

| Concern | Owner | UserIO guarantee |
|---|---|---|
| Native source event and endpoint access | Source adapter / OS | None in semantic core |
| Meaning assigned to an event | Application / host | Carries application-selected values |
| Correlation envelope | FSM_UserIO | Validates value shape; does not authenticate |
| Domain validation and authorization | Host / application | No authorization guarantee |
| Workflow execution | Host / FSM_Execution boundary | No execution guarantee |
| Windows playback capture | Windows audio adapter | Implements WASAPI loopback wrapper; hardware acceptance pending |
| Buffer consumer behavior | Host | Receives copied callback bytes; must define its own backpressure/retention policy |
| Feedback truth | Feedback producer / host | Carries reported feedback; does not prove execution |

---
<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

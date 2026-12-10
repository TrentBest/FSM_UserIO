<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# 06 — Input and Output Are Not Necessarily Symmetric

## 1. Intuition: a request does not guarantee a matching reply

A person may make a request that is ignored, rejected, clarified, accepted for later handling, or completed with no visible response. One request can produce several updates. A single status message can summarize many observations.

It is tempting to force every input into a request object and every output into a matching response object. Real interaction is not always that symmetrical.

## 2. Theory: separate the envelope, the evidence, and the report

The current development contracts provide several distinct value roles:

| Value | What it carries | What it does not promise |
|---|---|---|
| `SemanticInteraction` | An interpreted intent, required correlation context, optional observation, expression, and payload | Dispatch, queueing, interpretation, authorization, or execution |
| `InteractionContext` | A non-empty correlation ID and optional participant/session labels | Participant identity, session creation, session lifecycle, or distributed tracing |
| `SemanticPayload` | Opaque bytes plus application-defined media-type and schema labels | Serialization, schema validation, size limits, or safe interpretation |
| `SemanticFeedback` | Correlation, a feedback kind, and a required message | Truth, durable delivery, authorization evidence, or proof of side effects |
| `AudioCaptureSourceStatus` | Source-neutral state for one microphone or system-audio source | Device acquisition, OS permission, recording, mixing, or application authorization |

Correlation helps a host associate related values. It does not create a session. An opaque payload preserves bytes; it does not make those bytes meaningful or safe. Feedback communicates a producer's report; it does not independently verify that report.

## 3. Model: one interaction, many possible outcomes

```text
observations / expressions
          |
          v
host interpretation
          |
          v
SemanticInteraction
          |
          v
host validation and policy
    |         |          |
    v         v          v
 ignore    clarify     reject
                       |
                  accept for handling
                       |
                  execution owner
                       |
                  outcome / feedback
```

This is a conceptual model, not a mandatory state machine implemented by UserIO. A host may combine evidence, produce no intent, or choose a different feedback surface. The execution owner may be asynchronous or external.

## 4. Implementation: the value contracts and their invariants

### Correlation context

```csharp
public sealed record InteractionContext(
    Guid CorrelationId,
    string? ParticipantId = null,
    Guid? SessionId = null);
```

The correlation ID must not be `Guid.Empty`. Optional participant labels must be non-whitespace when supplied; an optional session ID must be null or non-empty. These are caller-supplied values, not verified identity or session state.

### Opaque payload

```csharp
public sealed class SemanticPayload : IEquatable<SemanticPayload>
```

The constructor requires non-whitespace media-type and schema labels and non-null bytes. It copies input bytes; the `Data` accessor returns a copy-backed read-only view. Equality compares the labels ordinally and compares bytes by value. No serializer, schema registry, maximum size, or content validator is provided.

### Feedback

```csharp
public sealed record SemanticFeedback(
    Guid CorrelationId,
    FeedbackKind Kind,
    string Message);
```

The correlation ID must be non-empty, the enum value must be defined, and the message must be non-whitespace. `Accepted`, `Completed`, and `Failed` are categories in a host report—not independently verified facts.

### Audio source status

Microphone and system/output audio are independent source kinds. The source-neutral status contract distinguishes `NotRequested`, `Unsupported`, `RequestPending`, `Denied`, `Unavailable`, `Ready`, `Capturing`, `Cancelled`, and `Failed`. `Evidence` distinguishes a direct observation from a host-reported estimate. `TransitionTo` validates allowed lifecycle transitions and returns a new immutable status.

The contract does not acquire either source. Browser capture and Windows WASAPI loopback are adapter responsibilities; see [Audio Capture Source Contract](../AUDIO_CAPTURE_CONTRACT.md) and [Windows System Audio Loopback](../WINDOWS_SYSTEM_AUDIO_LOOPBACK.md).

## 5. Evidence and limits

- [`SemanticInteraction.cs`](../../SemanticInteraction.cs) defines context, payload, feedback, and the interaction envelope.
- [`AudioCaptureSourceStatus.cs`](../../AudioCaptureSourceStatus.cs) defines source kinds, states, evidence, and transition validation.
- [`SemanticInteractionTests.cs`](../../tests/FSM_UserIO.Tests/SemanticInteractionTests.cs) covers correlation validation, payload defensive-copy/value behavior, feedback validation, and envelope behavior.
- [`AudioCaptureSourceStatusTests.cs`](../../tests/FSM_UserIO.Tests/AudioCaptureSourceStatusTests.cs) covers state transitions and invalid values.

The tests do not establish a durable event log, message ordering, retry/deduplication, replay protection, schema compatibility, secure payload handling, real-device capture, or a truthful external completion receipt.

## 6. Apply it

A visitor requests `door.open` and includes a payload describing the target door.

1. Does the correlation ID prove who sent the request? No.
2. Does the payload's schema label validate its bytes? No.
3. Does `FeedbackKind.Accepted` prove the door opened? No.
4. Could the host reject the request and still provide feedback? Yes.
5. Could the host complete the action without a matching one-to-one output message? Yes.

**Design rule:** add a shared response, session, delivery, or replay contract only when concrete consumers establish its semantics and ownership.

---

**Next:** [07 — Platform Adapters and the Minimum-Intersection Principle](07-PLATFORM-ADAPTERS-AND-MINIMUM-INTERSECTION.md) shows how device-specific behavior stays outside the portable core.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

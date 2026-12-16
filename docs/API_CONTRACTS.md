<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# API Contracts

This page documents the public contracts compiled from the current `development` source. The published NuGet package `0.1.0-alpha.1` remains the earlier `SemanticIntent`-only baseline; the new contracts below are not available to package consumers until a future release is explicitly authorized and published.

## Contract inventory

| Contract | Responsibility | Key invariant |
|---|---|---|
| `SemanticIntent` | Application-owned semantic meaning | Required non-whitespace name; optional `ulong` association |
| `SemanticInteraction` | Groups an interpreted intent, correlation context, and optional source evidence | Requires intent and context; carries values but does not dispatch or authorize |
| `InteractionCapability` / `InteractionMode` | Describe what a form can observe, express, or do | A capability is descriptive, not permission |
| `SemanticObservation` | Record a source-neutral observation | Timestamp is source-supplied; optional confidence is finite and within `[0, 1]` |
| `SemanticExpression` | Carry an expression or proposal before interpretation | Not itself an intent, authorization, or command |
| `InteractionContext` | Carry correlation and optional participant/session labels | Non-empty correlation ID; optional labels remain application-owned |
| `SemanticFeedback` / `FeedbackKind` | Carry non-authoritative feedback for an interaction | Non-empty correlation ID and message; kind does not prove execution |
| `SemanticPayload` | Carry opaque application-owned bytes with content/schema labels | Defensive byte copies and value equality; no serializer or schema registry |
| `AudioCaptureSourceStatus` | Describe one microphone or system-audio source lifecycle | Immutable validated transitions; status is not permission or resource ownership |
| `AudioCaptureSourceKind` | Distinguish microphone from system/output audio | Defined source enum values only |
| `AudioCaptureSourceState` | Describe source acquisition and capture lifecycle | Defined states and explicit transition rules |
| `AudioCaptureStateEvidence` | Distinguish direct observation from host estimate | Evidence class is explicit; estimate is not proof of acquisition |

All record contracts are immutable sealed records with value equality. `SemanticPayload` is an immutable value object with byte-wise equality and defensive copies. Constructor validation rejects invalid values instead of silently normalizing them.

## Audio capture source lifecycle

The platform-neutral `AudioCaptureSourceStatus` contract describes microphone and system/output audio independently. `AudioCaptureSourceKind` defines `Microphone` and `SystemAudio`; `AudioCaptureSourceState` defines `NotRequested`, `Unsupported`, `RequestPending`, `Denied`, `Unavailable`, `Ready`, `Capturing`, `Cancelled`, and `Failed`; `AudioCaptureStateEvidence` defines `Observed` and `HostReportedEstimate`. State transitions are validated and immutable; direct observations are distinguishable from host-reported estimates. The contract carries source-neutral error codes and recovery guidance without importing browser or OS types.

This contract does not acquire audio, manage device resources, mix sources, grant permission, or decide whether partial source availability satisfies the host's selected mode. See [Audio capture source contract](AUDIO_CAPTURE_CONTRACT.md) for the transition table and ownership rules. The [Windows system-audio loopback decision](WINDOWS_SYSTEM_AUDIO_LOOPBACK.md) records the native adapter boundary and the real-device verification gates.

## SemanticIntent

```csharp
public sealed record SemanticIntent(string Name, ulong? ProtocolId = null);
```

- `Name` is required and non-whitespace; a valid name is preserved exactly, including case and surrounding characters.
- `ProtocolId` is optional. Zero and `ulong.MaxValue` are valid values.
- Equality includes both `Name` and `ProtocolId`.
- The ID is an association only. UserIO does not allocate, resolve, namespace, authenticate, or authorize it.
- Numeric IDs are not globally unique across arbitrary protocol namespaces. If an application uses multiple namespaces, it must carry the relevant scope elsewhere; UserIO does not define that namespace model.

## Semantic interaction envelope

`SemanticInteraction` groups one interpreted `SemanticIntent` with its required `InteractionContext` and optional `SemanticObservation`, `SemanticExpression`, and `SemanticPayload` values. This gives a host a single source-neutral value to pass through its policy boundary regardless of whether the originating adapter observed a keyboard, pointer, touch surface, voice expression, accessibility control, or software message.

The envelope does not subscribe to input, map native events, infer intent, queue or dispatch interactions, validate domain rules, authorize requests, or execute commands. Adapters still own source-specific conversion; the host/application owns interpretation and policy. Optional source details are evidence supplied by the producer, not authenticated provenance.

```csharp
public sealed record SemanticInteraction(
    SemanticIntent Intent,
    InteractionContext Context,
    SemanticObservation? Observation = null,
    SemanticExpression? Expression = null,
    SemanticPayload? Payload = null);
```

## Capability and interaction mode

```csharp
public sealed record InteractionCapability(string Name, InteractionMode Mode);
public enum InteractionMode { Observe = 0, Express = 1, Act = 2 }
```

The name is application-defined and preserved exactly when valid. Undefined enum values are rejected. `Act` means the form describes itself as capable of an action; it does not grant permission or cause the action to execute. The enum describes the interaction direction, not a universal list of capabilities.

`InteractionCapability` is a descriptive value, not a live inventory of connected input devices or currently available sources. It does not enumerate keyboard, pointer, touch, gamepad, voice, or accessibility devices; detect connection/removal; negotiate a preferred source; or tell a presentation layer which control glyphs to display. The host or platform adapter discovers actual source availability and supplies source-specific events; GUI or another selected surface adapts its controls using that live host/platform information. The resulting event can then be mapped to the same source-neutral semantic interaction. Do not infer device availability from user-agent strings or treat a declared capability as proof that a device is currently present.

## Observation and expression

```csharp
public sealed record SemanticObservation(
    string Name,
    DateTimeOffset ObservedAt,
    string? Source = null,
    double? Confidence = null);

public sealed record SemanticExpression(
    string Name,
    DateTimeOffset ExpressedAt,
    string? Source = null);
```

Names are required and preserved. Timestamps are supplied by the producer and are not rewritten or validated against a global clock. An optional source label must be non-whitespace when supplied; it is metadata, not authenticated provenance. Observation confidence is optional and must be finite, between zero and one inclusive. An expression is deliberately not automatically converted into an intent: interpretation belongs to the host or adapter.

These contracts do not impose ordering, deduplication, replay protection, clock synchronization, source trust, or delivery guarantees.

## Opaque payload

```csharp
public sealed class SemanticPayload : IEquatable<SemanticPayload>
{
    public SemanticPayload(string mediaType, string schema, byte[] data);
    public string MediaType { get; }
    public string Schema { get; }
    public ReadOnlyMemory<byte> Data { get; }
}
```

The media type and schema labels are application-defined, non-whitespace strings. The byte array is copied on input, and `Data` returns a copy-backed read-only view. Equality compares media type, schema, and byte contents. Empty payload bytes are valid; a null byte array is not. UserIO does not serialize payloads, validate schema content, impose a size limit, or resolve schema identifiers. Consumers own those policies.

## Interaction context

```csharp
public sealed record InteractionContext(
    Guid CorrelationId,
    string? ParticipantId = null,
    Guid? SessionId = null);
```

`CorrelationId` must not be `Guid.Empty`. Participant and session identifiers are optional application-owned labels; if `SessionId` is supplied, it must not be `Guid.Empty`. A session ID does not create, store, expire, or manage a session. The context does not prove who produced an interaction.

## Semantic feedback

```csharp
public sealed record SemanticFeedback(
    Guid CorrelationId,
    FeedbackKind Kind,
    string Message);

public enum FeedbackKind
{
    Informational = 0,
    Accepted = 1,
    Rejected = 2,
    ClarificationRequired = 3,
    Completed = 4,
    Failed = 5
}
```

The correlation ID must not be empty, the kind must be a defined enum value, and the message must be non-whitespace. Feedback is a statement made by its producer. UserIO does not verify its truth, authenticate the producer, define a universal result protocol, or infer that `Accepted` or `Completed` grants future authority.

## Responsibility boundary

UserIO carries descriptive semantic values. The host/application still owns interpretation, domain validation, authorization, policy, execution, side effects, and decisions about whether feedback is trustworthy. Adapters own native device events and source-specific conversion. GUI owns presentation; ProtocolAi owns vocabulary/identity policy; GrammarAi owns structural composition; FSM_COS owns runtime composition; FSM_Execution owns authoritative Hub workflow execution and run state.

The core remains dependency-free and platform-neutral. It does not define transport, serialization, persistence, retries, ordering, replay, deduplication, cancellation, capability negotiation, or adapter lifecycle management.

## Runnable consumer examples

- [Published-package host sample](../samples/SemanticIntentHostSample/README.md) compiles against NuGet `0.1.0-alpha.1` and demonstrates a keyboard adapter plus independent host acceptance/rejection using the published `SemanticIntent` contract.
- [Development-source semantic interaction sample](../samples/SemanticInteractionHostSample/README.md) references the current core project and demonstrates keyboard and voice-transcript fixtures converging on the same intent, carrying observation/expression/context/payload values, and receiving host-owned `SemanticFeedback`. The voice path is a transcript fixture, not microphone capture; the sample performs no domain operation. CI compiles and runs this same sample once against the development project and again against the generated CI NuGet package, proving both source and packed-consumer paths.

These samples intentionally prove different compatibility boundaries: the first proves the published Alpha 1 package, while the second exercises the expanded development-source contracts. Neither makes UserIO the owner of native input acquisition, authorization, or execution.

## Verification and release status

Implementation: `SemanticIntent.cs`, `SemanticInteraction.cs` (including the `SemanticInteraction` envelope), and `AudioCaptureSourceStatus.cs`. Core tests: `tests/FSM_UserIO.Tests/SemanticIntentTests.cs`, `tests/FSM_UserIO.Tests/SemanticInteractionTests.cs`, and `tests/FSM_UserIO.Tests/AudioCaptureSourceStatusTests.cs`. Separate Windows adapter tests live in `tests/FSM_UserIO.WindowsAudio.Tests`; they do not belong to the platform-neutral core package. The build workflow verifies compilation, tests/coverage, the published-package consumer, the development-source semantic interaction sample, package metadata/contents, and the same semantic sample against the generated CI package. The current package version remains `0.1.0-alpha.1`; CI package versions are isolated artifacts, not releases. Only a successful run for the exact commit verifies that commit. Package version remains `0.1.0-alpha.1`; publication requires explicit owner authorization.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

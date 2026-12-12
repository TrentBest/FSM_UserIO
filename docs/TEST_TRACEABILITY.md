<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Public Contract → Source → Test Traceability

**Evidence class:** manually authored, source- and test-linked inventory.  
**Target:** `development`.  
**Purpose:** make the implemented public semantic domain auditable without implying reflection-generated completeness or a published-package surface larger than Alpha 1.

## Contract inventory

| Public contract | Source | Test evidence | What the evidence establishes |
|---|---|---|---|
| `SemanticIntent` | [SemanticIntent.cs](../SemanticIntent.cs) | [SemanticIntentTests.cs](../tests/FSM_UserIO.Tests/SemanticIntentTests.cs) | Required name, exact preservation, optional protocol ID, boundary values, case-sensitive value equality and hash behavior. |
| `InteractionCapability` | [SemanticInteraction.cs](../SemanticInteraction.cs) | [SemanticInteractionTests.cs](../tests/FSM_UserIO.Tests/SemanticInteractionTests.cs) | Required name, exact value preservation, defined mode validation, and value equality. |
| `InteractionMode` | [SemanticInteraction.cs](../SemanticInteraction.cs) | [SemanticInteractionTests.cs](../tests/FSM_UserIO.Tests/SemanticInteractionTests.cs) | Observe / Express / Act values are accepted; undefined values are rejected through capability construction. |
| `SemanticObservation` | [SemanticInteraction.cs](../SemanticInteraction.cs) | [SemanticInteractionTests.cs](../tests/FSM_UserIO.Tests/SemanticInteractionTests.cs) | Required name, producer timestamp/source preservation, optional source validation, finite confidence in inclusive [0,1], and equality. |
| `SemanticExpression` | [SemanticInteraction.cs](../SemanticInteraction.cs) | [SemanticInteractionTests.cs](../tests/FSM_UserIO.Tests/SemanticInteractionTests.cs) | Required name, source/timestamp carriage, blank-source rejection, separation from intent, and equality. |
| `InteractionContext` | [SemanticInteraction.cs](../SemanticInteraction.cs) | [SemanticInteractionTests.cs](../tests/FSM_UserIO.Tests/SemanticInteractionTests.cs) | Non-empty correlation ID, optional participant/session labels, invalid identifier rejection, and equality. |
| `SemanticFeedback` | [SemanticInteraction.cs](../SemanticInteraction.cs) | [SemanticInteractionTests.cs](../tests/FSM_UserIO.Tests/SemanticInteractionTests.cs) | Correlation, defined kind, required message, and value equality. Feedback remains producer-reported, not proof of execution. |
| `FeedbackKind` | [SemanticInteraction.cs](../SemanticInteraction.cs) | [SemanticInteractionTests.cs](../tests/FSM_UserIO.Tests/SemanticInteractionTests.cs) | Defined feedback values are accepted; undefined enum values are rejected by feedback construction. |
| `SemanticPayload` | [SemanticInteraction.cs](../SemanticInteraction.cs) | [SemanticInteractionTests.cs](../tests/FSM_UserIO.Tests/SemanticInteractionTests.cs) | Defensive copies, empty-byte allowance, null/metadata rejection, byte-wise equality, metadata-sensitive equality, and matching hash behavior. |
| `SemanticInteraction` | [SemanticInteraction.cs](../SemanticInteraction.cs) | [SemanticInteractionTests.cs](../tests/FSM_UserIO.Tests/SemanticInteractionTests.cs) | Required intent/context, optional evidence and payload grouping, absent optional fields, and value equality. |
| `AudioCaptureSourceKind` | [AudioCaptureSourceStatus.cs](../AudioCaptureSourceStatus.cs) | [AudioCaptureSourceStatusTests.cs](../tests/FSM_UserIO.Tests/AudioCaptureSourceStatusTests.cs) | Microphone and system-audio source values remain distinct. |
| `AudioCaptureSourceState` | [AudioCaptureSourceStatus.cs](../AudioCaptureSourceStatus.cs) | [AudioCaptureSourceStatusTests.cs](../tests/FSM_UserIO.Tests/AudioCaptureSourceStatusTests.cs) | Validated lifecycle transitions, retry/cancellation, denial/source-loss paths, and rejection of invalid transitions. |
| `AudioCaptureStateEvidence` | [AudioCaptureSourceStatus.cs](../AudioCaptureSourceStatus.cs) | [AudioCaptureSourceStatusTests.cs](../tests/FSM_UserIO.Tests/AudioCaptureSourceStatusTests.cs) | Direct observation is distinguishable from a host estimate; undefined values are rejected. |
| `AudioCaptureSourceStatus` | [AudioCaptureSourceStatus.cs](../AudioCaptureSourceStatus.cs) | [AudioCaptureSourceStatusTests.cs](../tests/FSM_UserIO.Tests/AudioCaptureSourceStatusTests.cs) | Immutable transition values, source-neutral diagnostics, independent source states, all-field equality, and defined enum validation. |

## Project and package boundary

The core project is [TheSingularityWorkshop.FSM_UserIO.csproj](../TheSingularityWorkshop.FSM_UserIO.csproj). It targets `net10.0`, enables nullable reference types and XML documentation, treats warnings as errors, and explicitly compiles the three core source files listed above. The Windows loopback adapter is a separate project under `src/FSM_UserIO.WindowsAudio`; its native dependencies and tests are not part of the platform-neutral core contract.

The project file declares package version `0.1.0-alpha.1`. That published package is the original `SemanticIntent`-only baseline. The expanded development contracts in this matrix must not be described as available from NuGet until a separately authorized release is published.

## Lifecycle and ownership trace

```mermaid
flowchart LR
  A["Source / surface adapter"] --> O["Observation or expression"]
  O --> H["Host interpretation"]
  H --> I["SemanticIntent + InteractionContext"]
  I --> V["Host validation / authorization"]
  V -->|accepted| X["Host-owned execution"]
  V -->|rejected| R["Host-owned rejection / clarification"]
  X --> F["Host-reported SemanticFeedback"]
  R --> F
  I -. optional evidence / payload .-> E["SemanticInteraction envelope"]
  E -. carried to policy boundary .-> V
```

The source and tests prove value construction, validation, immutability/equality behavior, and selected lifecycle transitions. They do **not** prove that UserIO discovers devices, interprets source events, authenticates provenance, orders or deduplicates events, authorizes actions, executes operations, or guarantees feedback delivery.

## Verification boundary

- Core build/test/package workflow verifies the core project, tests, package metadata/content, and configured consumer samples.
- Sith Policy verifies repository governance constraints.
- Pages workflow verifies the authored exhibits and deployment artifact.
- Windows adapter CI uses an injected fake capture source; it does not replace physical Windows endpoint acceptance.
- Browser exhibit validation is not manual browser, mobile, assistive-technology, or pointer-lock acceptance.

This page is an explicit hand-maintained traceability map. It is not generated from reflection or Roslyn, and it must be reviewed when public declarations or tests change.

## Related references

- [API contracts](API_CONTRACTS.md)
- [Interaction lifecycle](INTERACTION_LIFECYCLE.md)
- [UML inventory](UML/README.md)
- [Domain completion criteria](DOMAIN_COMPLETION_CRITERIA.md)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# UML and Source-Documentation Inventory

This is the initial source-backed inventory for FSM_UserIO, aligned with the Workshop's [Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/master/DOCUMENTATION_STANDARD.md) and its [UML view specifications](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/tree/master/docs/UML/Standard).

**Evidence status:** source-checked inventory; no repository-wide Roslyn UML generator or stale-diagram gate is claimed here. The entries below are a coverage plan and scope declaration, not evidence that diagrams have already been generated.

## Scope

- Repository: `TrentBest/FSM_UserIO`
- Initial inventory baseline: `development` at `8f8dfaa1b18f2b6ffaca0e684bd8678e7c5ec038`; individual type pages are checked incrementally against the current `development` source and link to source/test paths.
- Scope: tracked C# declarations, projects, tests, samples, public package boundary, and the current documented integration surfaces.
- Evidence methods: source/file inventory and existing tests/docs; no reflection scan or runtime trace was performed for this inventory. The inventory is not a pinned-revision generated report.
- Source declarations currently in scope span the platform-neutral core (`SemanticIntent`, `SemanticInteraction`, `AudioCaptureSourceStatus`) and the separate Windows adapter (`WindowsSystemAudioLoopbackCapture`, `WindowsAudioOutputEndpoint`). The Windows adapter is in `src/FSM_UserIO.WindowsAudio`; it is not part of the core project. Tests and samples are consumers/evidence, not automatically public package contracts.

## Required-view inventory

| View family | Status | Scope and reason |
|---|---|---|
| Class/type pages | **Required — gap** | Create a source-linked page for every in-scope declared type, including nested and generic declarations; current docs explain concepts/contracts but do not yet provide complete per-type companions. |
| Target-centered class neighborhoods | **Required — gap** | Consumers above, focal type centered, dependencies below, package/project references to the right; no complete neighborhood set is currently claimed. |
| Sequence diagrams and complexity | **Required — manual/source-derived, gap** | Prioritize intent validation/host decision and Windows loopback capture/disposal. Record source traceability and complexity only where meaningful; no numeric runtime bounds without measurement. |
| Activity/control flow | **Required where nontrivial — gap** | Cover validation, capture start/stop/disposal, and failure paths when source complexity warrants a diagram. |
| State/lifecycle | **Required where stateful — gap** | Windows capture lifecycle and source status transitions are candidates; mark stateless contracts not applicable individually. |
| Use cases | **Required — gap** | Add one goal-oriented file per use case with actor, trigger, success, failure alternatives, and evidence. |
| Architecture/components | **Required — partial** | Existing [Architecture](../ARCHITECTURE.md) and [Ownership Matrix](../OWNERSHIP_MATRIX.md) provide narrative; add a bounded component view and verify direct/transitive dependency claims. |
| Deployment/runtime topology | **Not applicable to core library; conditional for Windows integration** | Core semantic contracts have no deployment topology. Windows loopback docs should describe the actual OS/runtime boundary without implying a hosted service or network topology. |
| Data models/flow/lineage | **Required — partial** | Existing [API contracts](../API_CONTRACTS.md), [Interaction lifecycle](../INTERACTION_LIFECYCLE.md), and [Audio capture contract](../AUDIO_CAPTURE_CONTRACT.md) describe important boundaries; add source-linked data-flow views and ownership/mutability details. |
| MicroBundles/manifests | **Not applicable** | FSM_UserIO does not currently define or compose MicroBundles or manifests. Reassess if this changes. |
| Requirement/test traceability | **Required — partial** | [Requirement-to-test traceability](TEST_TRACEABILITY.md) maps the currently reviewed semantic intent, semantic interaction, payload, and audio status contracts to named tests; broader repository coverage remains open. |
| Decision/constraint records | **Required — partial** | [Theory](../THEORY.md), [Architecture](../ARCHITECTURE.md), and [Domain completion criteria](../DOMAIN_COMPLETION_CRITERIA.md) describe constraints, but a linked invariant/decision index is still needed. |

## Initial source-linked type pages

These pages are manually authored against the current source and named tests; they are not generator output:

- [\`SemanticIntent\`](Types/SemanticIntent.md) — semantic identity, validation, equality, and authority boundary.
- [\`AudioCaptureSourceStatus\`](Types/AudioCaptureSourceStatus.md) — source lifecycle states, allowed transitions, diagnostics, and tests.

The multi-type \`SemanticInteraction.cs\` file still needs one page per declared public type; these two pages are the first increment, not full type coverage.

- [InteractionCapability](Types/InteractionCapability.md) — named capability and its non-authoritative boundary.
- [InteractionMode](Types/InteractionMode.md) — Observe, Express, and Act classifications.
- [SemanticObservation](Types/SemanticObservation.md) — source-neutral observations and confidence validation.
- [SemanticExpression](Types/SemanticExpression.md) — proposals before interpretation or authorization.
- [InteractionContext](Types/InteractionContext.md) — correlation and optional participant/session metadata.
- [SemanticFeedback](Types/SemanticFeedback.md) — non-authoritative host feedback.
- [FeedbackKind](Types/FeedbackKind.md) — feedback classifications and limits.
- [SemanticPayload](Types/SemanticPayload.md) — opaque payload ownership, equality, and copy costs.
- [SemanticValueValidation](Types/SemanticValueValidation.md) — internal shared validation rules and their limits.
- [AudioCaptureSourceKind](Types/AudioCaptureSourceKind.md) — source category vocabulary.
- [AudioCaptureSourceState](Types/AudioCaptureSourceState.md) — lifecycle states and permitted transitions.
- [AudioCaptureStateEvidence](Types/AudioCaptureStateEvidence.md) — direct observation versus host estimate.
- [WindowsAudioOutputEndpoint](Types/WindowsAudioOutputEndpoint.md) — opaque endpoint selection metadata and its snapshot/authority limits.
- [AudioCaptureBufferEventArgs](Types/AudioCaptureBufferEventArgs.md) — copied native-format callback payload, mutable array ownership, and format limits.

## Initial class neighborhoods

- [SemanticInteraction neighborhood](Neighborhoods/SemanticInteraction.md) — required intent/context and optional observation/expression/payload relationships, with named constructor/value tests.
- [AudioCaptureSourceStatus neighborhood](Neighborhoods/AudioCaptureSourceStatus.md) — test consumer above the focal immutable record; validation and transition-table dependencies below.
- [WindowsSystemAudioLoopbackCapture neighborhood](Neighborhoods/WindowsSystemAudioLoopbackCapture.md) — host consumer, source-neutral status contract, endpoint metadata, NAudio/WASAPI dependencies, and separate Windows project boundary.

## Evidence and completion rules

- Label each artifact **Source-derived**, **Reflection-derived**, **Runtime-captured**, **Human-authored**, or **Conceptual**; mixed artifacts identify which statements use which evidence.
- Record target revision, analysis scope, tool/version if generated, unresolved relationships, and regeneration/check instructions.
- Do not treat source structure as a runtime trace, reflection as a complete AST, a static SVG as interactive, or a green CI run as proof of documentation coverage.
- Complexity claims must identify input-size variables, dominant operations, allocations/copies, and defensible average/worst-case bounds. Use **unknown / requires measurement** when evidence is insufficient.
- A future documentation gate must separately report declaration, relationship, use-case, and freshness coverage. This initial inventory is not that gate.

## Next coverage order

1. Complete per-type pages for the public semantic contracts and audio contracts.
2. Add source-linked class neighborhoods and key interaction/capture sequences.
3. Expand [requirement-to-test traceability](TEST_TRACEABILITY.md) to the remaining public contracts, then add use-case files.
4. Validate local links and branding, then add deterministic coverage/freshness checks only when their actual scope can be verified.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

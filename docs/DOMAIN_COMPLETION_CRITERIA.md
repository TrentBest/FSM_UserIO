<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# Domain Completion Criteria

This document defines what it means to finish FSM_UserIO as a package. “Complete” means the semantic boundary is coherent, useful, tested, and deliberately bounded—not that every possible interaction concept has become a public type.

## Completion target

**FSM_UserIO is complete when a consumer can carry an application-owned semantic intent across a source-independent boundary, understand exactly what the value guarantees, and retain full ownership of interpretation, policy, and effects.**

The published Alpha 1 package implements the original core value; current `development` implements the foundational interaction and audio-source status contracts described in the API reference. On 2026-12-17, Build/Test/Package [#877](https://github.com/TrentBest/FSM_UserIO/actions/runs/49964759262) and Sith Policy [#480](https://github.com/TrentBest/FSM_UserIO/actions/runs/49964759162) passed for exact source head [`642207c3ed7d9f96f132769547d4d9e47edbd0b2`](https://github.com/TrentBest/FSM_UserIO/commit/642207c3ed7d9f96f132769547d4d9e47edbd0b2); Windows audio adapter [#46](https://github.com/TrentBest/FSM_UserIO/actions/runs/49964759076) also passed. Pages [#316](https://github.com/TrentBest/FSM_UserIO/actions/runs/...) deployed documentation from `865b6be7a5c9577f1cabacfd665d14d202969c38`, not the later source-comment head. NuGet publication was skipped and remains separately unauthorized. The original value is:

```csharp
public sealed record SemanticIntent(string Name, ulong? ProtocolId = null);
```

A development-source consumer sample now exercises the expanded contracts alongside the existing published-package sample. Remaining work is consumer refresh, documentation/diagram reconciliation, artifact inspection, physical hardware evidence, and release readiness. Further extensions still require explicit ownership and invariant review; UserIO does not absorb platform adapters, transport, trust enforcement, authorization, or execution.

## What must be true to call the package complete

### 1. Domain and boundary are closed

- [ ] State the domain in one sentence and use it consistently across README, Theory, Architecture, API contracts, and package metadata.
- [ ] Define the semantic lifecycle and distinguish capability, observation, expression/proposal, intent, authority, and execution.
- [ ] For every neighboring concern, identify its owner and explain why it is not a UserIO core responsibility.
- [ ] Label every domain area as implemented, documentation-only, deferred pending evidence, or explicitly out of scope.
- [ ] Ensure the domain map and all diagrams visually distinguish shipped contracts from conceptual flows.

### 2. The shipped contract is exact

- [ ] Public API reference matches the compiled assembly and package XML documentation.
- [ ] Constructor behavior, null/blank handling, name preservation, optional protocol identity, and value equality are tested and documented.
- [ ] Tests cover the actual public guarantees, including negative cases; docs do not claim tests that do not exist.
- [ ] Package consumers can use the contract without a dependency on UI frameworks, devices, ProtocolAi, GrammarAi, FSM_COS, or host implementations.
- [ ] API compatibility and package versioning rules are documented before any breaking contract is introduced.

### 3. A real consumer path proves usefulness

- [x] The published-package sample compiles against NuGet Alpha 1; the expanded semantic interaction sample also compiles against the generated CI package artifact, not only a private project reference.
- [x] Host-side examples demonstrate accepted/rejected feedback without UserIO authorizing or executing an operation.
- [x] A concrete source-to-semantic mapping is clearly labeled as adapter/application code, not falsely presented as a UserIO API.
- [x] The compiled development-source sample demonstrates keyboard and voice-transcript fixtures converging on one semantic intent, a destructive keyboard intent rejected by host policy, and a synthetic planning-agent proposal carried as a distinct expression and answered with host-owned `ClarificationRequired`. This proves the sample mappings and policy separation only; it does not prove microphone capture, live model inference, authenticated source identity, protocol/grammar resolution, or a production adapter.
- [x] Record the shared intersection demonstrated by the two verified external consumers: AnyApp's host-owned SemanticIntent exchange and the historical SimpleDemos compiled keyboard/pointer fixture consumer both carry semantic intent to a separate host-policy decision. This supports the narrow semantic-value/host-policy boundary only; it does not establish shared device lifecycle, capability discovery, a reusable adapter, or a reason to broaden the core.

### 4. Ownership and interoperability are unambiguous

- [ ] Protocol identity remains a value association; vocabulary registration, symbol resolution, and deterministic identity policy belong to ProtocolAi or the application protocol owner.
- [ ] Grammar and structural composition remain GrammarAi concerns.
- [ ] Presentation remains with GUI/surfaces; native event and device details remain in adapters.
- [ ] Host/application owns domain meaning, validation, authorization, and execution.
- [ ] Transport, persistence, retries, ordering, replay, deduplication, cancellation, trust, and delivery guarantees have explicit owners; UserIO does not imply guarantees it cannot enforce.
- [ ] Any future bridge or adapter package is justified by a concrete shared contract and has its own conformance tests.

### 5. Release evidence is complete

- [ ] CI passes on the exact proposed PR head.
- [x] Tests and coverage reporting completed successfully in exact-head core workflow [#672](https://github.com/TrentBest/FSM_UserIO/actions/runs/47744667601).
- [x] CI package [0.1.0-ci.672](https://github.com/TrentBest/FSM_UserIO/actions/runs/47720177968) was created and checked for the net10.0 assembly/XML docs, metadata, required documentation, and absence of Windows adapter/test/source leakage; the same semantic sample compiled and ran against that artifact. This is CI verification, not publication.
- [ ] README sample, package version, repository metadata, license, and release workflow agree with the published artifact.
- [ ] Publication remains a separate, explicitly authorized action; a successful pack/upload job is not a NuGet publication.
- [ ] Draft review confirms no accidental runtime/API changes if the change is intended to be documentation-only.

## What is not required for completion

The following are not automatic blockers and must not be implemented merely to make a domain inventory look exhaustive:

- universal actor, user, animal, robot, or AI-agent class hierarchies;
- universal capability descriptors or capability negotiation;
- live device enumeration, connection monitoring, permission prompts, or user-agent-based input detection in the platform-neutral core;
- additional source observation/expression/proposal contracts beyond the value carriers already implemented in `development`, unless a demonstrated shared consumer contract justifies the extension;
- additional payload/session/feedback value types beyond the existing carriers, or stronger session-lifecycle, result, or error guarantees, without a stable owner and testable lifecycle;
- device-specific APIs, GUI widgets, native event types, transport clients, or runtime composition;
- authentication, authorization, execution, or delivery guarantees that belong to hosts, adapters, or transport layers.

These may become legitimate future extensions. They are not implicit promises of the current package.

## Consumer-driven requirement: adaptive input affordances

GUI's [input/output boundary decision](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/7) says GUI consumes interaction observations but does not own physical input. GUI's [semantic editor interaction requirement](https://github.com/TrentBest/TheSingularityWorkshop.GUI/issues/75) and AnyApp's [environment-authoring vertical slice](https://github.com/TrentBest/AnyApp/issues/53) add concrete needs around pointer/touch/keyboard intents, stable selection and drag lifecycle, keyboard alternatives, accessibility labels, and explicit unsupported behavior. The current GUI/Visualize handoff in [FSM_UserIO issue #4](https://github.com/TrentBest/FSM_UserIO/issues/4) additionally asks responsive experiences to adapt controls to actual available inputs.

The current FSM_UserIO contract is narrower:

- `InteractionCapability` is an application-defined name plus Observe / Express / Act mode; it does not identify a device or report live availability.
- `SemanticObservation.Source` is an optional producer-supplied label, not an authenticated source identity or device registry.
- `InteractionContext` correlates a value; it does not own input focus, session lifecycle, ordering, or device state.
- The [Source Convergence Lab](https://trentbest.github.io/FSM_UserIO/demos/source-convergence.html) illustrates independent keyboard, touch, transcript-fixture, and accessibility-switch mappings. It does not perform live discovery or browser-to-.NET transport.
- The verified SimpleDemos consumer proof for keyboard/pointer fixtures and host-owned policy is pinned to FSM_UserIO revision [`a0ae8cb`](https://github.com/TrentBest/FSM_UserIO/commit/a0ae8cb1ee34330d8e0c287b1099623f2f8b2596); it does not establish a reusable physical adapter or GUI integration. SimpleDemos `development` now also contains a candidate .NET 10 consumer sample and a workflow that checks out the current FSM_UserIO `development` ref and records its resolved SHA. No run of that new workflow or proof artifact has been located yet, so it is not counted as refreshed consumer evidence.

**Ownership decision:** host/platform adapters discover actual source availability, permission, connection loss, and native event details. GUI selects and presents controls (touch D-pad, keyboard hints, gamepad glyphs, accessibility affordances) from real capability signals and live pointer/touch state. Visualize manifests scenes; it does not own input semantics. FSM_UserIO remains the stable source-neutral semantic value boundary. Do not infer source availability from user-agent strings.

This requirement is recorded as an open consumer-driven design gap, not an automatic request to add device enumeration or a universal capability-negotiation API to FSM_UserIO. A shared core addition requires independent consumers/adapters to demonstrate the same stable source identity, availability/lifecycle semantics, ownership, and deterministic conformance tests. Editor-specific drag coordinates, selection lifecycle, focus, and control presentation remain with GUI/host contracts unless a smaller common intersection is proven.

## Evidence gates for deferred concepts

A deferred concept can be promoted to a proposed API only when all five are recorded:

1. **Consumer:** at least one concrete use case, preferably two independent consumers for a shared abstraction.
2. **Meaning:** a precise definition that does not collapse adjacent concepts.
3. **Owner:** an explicit reason the contract belongs in UserIO rather than an adapter, bridge, host, protocol, or domain package.
4. **Invariant:** observable behavior that can be tested without a physical device or production host.
5. **Evolution:** compatibility, optionality, lifecycle, and failure semantics are understood well enough to support a public contract.

If any gate is missing, retain the concept in the domain inventory as an open question.

## Current assessment

The foundational source-neutral contracts are implemented on development, and the API reference records their invariants and non-ownership boundaries. The published-package host sample proves the Alpha 1 contract; the development-source sample proves keyboard and voice-transcript convergence, host rejection of a destructive intent, and a synthetic planning-agent proposal that receives host-owned clarification without executing an operation. This is fixture-driven evidence only: it does not establish live AI inference, authenticated provenance, protocol/grammar resolution, microphone capture, or production adapters. The progressive theory path has eight chapters, including ProtocolAi/GrammarAi ownership, payload/context/feedback semantics, adapter boundaries, and a compiled source-to-host trace. The consumer-driven adaptive-input gap is now explicit: GUI/AnyApp requirements call for controls that reflect actual input availability, but FSM_UserIO's current `InteractionCapability` is only an application-defined name plus Observe / Express / Act mode. Host/platform adapters own live source discovery and lifecycle; GUI owns adaptive controls; the core does not enumerate devices or infer availability from user-agent strings. The Source Convergence Lab remains a browser fixture, not live discovery. The historical compiled SimpleDemos consumer proof demonstrates keyboard/pointer fixture mapping and host-owned policy at its recorded dependency SHA; it does not establish a reusable physical adapter or GUI integration. A newer candidate sample/workflow now exists on SimpleDemos `development`, but no successful workflow run or SHA-bearing proof artifact has been located, so the refresh remains open.

Exact-head verification is current as of 2026-12-17: Build/Test/Package [#877](https://github.com/TrentBest/FSM_UserIO/actions/runs/49964759262) and Sith Policy [#480](https://github.com/TrentBest/FSM_UserIO/actions/runs/49964759162) passed for development commit [`642207c3ed7d9f96f132769547d4d9e47edbd0b2`](https://github.com/TrentBest/FSM_UserIO/commit/642207c3ed7d9f96f132769547d4d9e47edbd0b2); Windows audio adapter [#46](https://github.com/TrentBest/FSM_UserIO/actions/runs/49964759076) passed on the same exact head. Pages [#316](https://github.com/TrentBest/FSM_UserIO/actions/runs/...) deployed the documentation from `865b6be7a5c9577f1cabacfd665d14d202969c38`; it is not evidence that the later source-comment head was deployed. NuGet publication was skipped. The five-signal Source Convergence Lab and main Pages experience are available at the deployed docs revision. These results verify source CI, package checks, adapter fake-backed tests, and the documented Pages artifact at their respective revisions; they do not establish manual browser interaction acceptance, physical-device Windows WASAPI behavior, API compatibility of expanded contracts against the published package, or release approval. AnyApp and SimpleDemos remain independent external consumer proofs of a narrow shared boundary: semantic intent carried to a separately owned host-policy decision. The verified SimpleDemos proof remains pinned to historical FSM_UserIO revision [`a0ae8cb`](https://github.com/TrentBest/FSM_UserIO/commit/a0ae8cb1ee34330d8e0c287b1099623f2f8b2596). SimpleDemos `development` now contains a candidate .NET 10 sample and current-development checkout workflow, but no successful run or proof artifact has been located; refreshing that consumer remains open until the artifact records the exact dependency SHA. This evidence paragraph records the verified baseline; the documentation-only refresh containing it must itself pass exact-head validation before its changes are considered verified.

The domain is not “unfinished” merely because deferred concepts have no types. It is unfinished only where the boundary, its evidence, or its release gates remain unresolved.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

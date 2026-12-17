<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# FSM_UserIO — Domain Definition and Implementation Roadmap

> **Implementation update (2026-12-16):** The platform-neutral core carries source-neutral semantic interaction contracts and audio-source lifecycle values. Windows system-audio loopback remains isolated in a separate `net10.0-windows` adapter using NAudio 2.2.1, with deterministic fake-backed lifecycle tests. The visitor destination includes BLACKOUT PROTOCOL, Signal Frontier, Interaction Observatory, Fourfold Signal, the creator workshop, and the Source Convergence Lab. These browser experiences are teaching models and source scaffolds; they do not load the compiled .NET package or prove production adapters. Consumer evidence distinguishes AnyApp's host-owned SemanticIntent exchange, the verified historical SimpleDemos keyboard/pointer consumer proof pinned to its recorded dependency SHA, a newer SimpleDemos development-source candidate sample/workflow with no successful run/artifact located yet, and this repository's own development-source sample. The two external consumers demonstrate a narrow shared intersection—semantic intent carried to a host-owned policy decision—without proving a reusable device adapter or adaptive capability-discovery contract. StoryBuilder coordination records the UserIO boundary and preserves StoryBuilder ownership of narrative and visitor journey. Exact-head Build/Test/Package [#868](https://github.com/TrentBest/FSM_UserIO/actions/runs/49717643593), Sith Policy [#470](https://github.com/TrentBest/FSM_UserIO/actions/runs/49717643598), and Pages build/deployment [#309](https://github.com/TrentBest/FSM_UserIO/actions/runs/49717644162) all passed for development commit [`9a7edf3184df3adceaea638c0c9de625267c602b`](https://github.com/TrentBest/FSM_UserIO/commit/9a7edf3184df3adceaea638c0c9de625267c602b); Pages #309 deployed this exact documentation revision. The five-signal Source Convergence Lab remains live. NuGet publication was skipped. The published package remains `0.1.0-alpha.1`; expanded development contracts are not published.

> **Status:** active audit. This document separates the domain already established by source and documentation from proposed contracts that still require evidence and design decisions.

## Release readiness

- **Current readiness: NOT RELEASE-READY.** The published NuGet `0.1.0-alpha.1` package remains the SemanticIntent-only baseline; the expanded source-neutral contracts are development-only. On exact development head [`9a7edf3184df3adceaea638c0c9de625267c602b`](https://github.com/TrentBest/FSM_UserIO/commit/9a7edf3184df3adceaea638c0c9de625267c602b), Build/Test/Package [#868](https://github.com/TrentBest/FSM_UserIO/actions/runs/49717643593), Sith Policy [#470](https://github.com/TrentBest/FSM_UserIO/actions/runs/49717643598), and Pages build/deployment [#309](https://github.com/TrentBest/FSM_UserIO/actions/runs/49717644162) all completed successfully The NuGet publication job was skipped. This is development verification, not package release approval. Windows adapter fake-backed tests still do not prove physical WASAPI capture or real endpoint enumeration. Manual browser/device acceptance, published-package compatibility for the expanded contracts, and remaining API/documentation audits remain open. No NuGet publication, package version change, `master` mutation, or branch deletion is authorized by this roadmap update.
- **100% means release-ready**, not published.
- Publication remains a separate action requiring explicit authorization. The workflow requires manual dispatch on `development`, `publish: true`, a package version, and successful verification, but the publish job also retains an explicit `&& false` hard gate. Those inputs cannot publish while that hard gate remains. Do not remove it or publish until the owner separately authorizes a release.

## Security and supply-chain audit

- [x] Pin all seven workflow action uses to full commit SHAs with upstream version comments; the final previously mutable `actions/upload-artifact@v7` reference was pinned in commit `4cfff96db4fadb2d0fbc7cddafcd7adbdb0b1fc7`. Exact-commit CI verification passed in [run #143](https://github.com/TrentBest/FSM_UserIO/actions/runs/39321870262).
- [x] Reconcile branch inventory with Sith policy: the live GitHub branch list on 2026-12-09 contains only `master` and `development`. Branch protection/ruleset enforcement is a separate governance question and has not been established by this branch inventory.
- [ ] Inspect the compiled assembly's referenced assemblies independently of the NuGet `.nuspec`; the manifest declares no runtime package dependencies, but that alone does not prove the binary has no unexpected references.
- [x] Verify the fully action-pinned workflow passes on the exact commit; [run #143](https://github.com/TrentBest/FSM_UserIO/actions/runs/39321870262) passed for commit `4cfff96db4fadb2d0fbc7cddafcd7adbdb0b1fc7`.
- [x] Keep default workflow permissions read-only at workflow scope and grant `id-token: write` only to the opt-in NuGet publish job.
- [x] Confirm the publish job is gated on manual dispatch, explicit `publish: true`, `development` ref, and successful completion of the verification job. The gate is not publication authorization.

## 00 — Definition of done

- [x] Establish FSM_UserIO as a platform-neutral semantic interaction boundary.
- [x] Establish `SemanticIntent` as the original Alpha 1 contract.
- [x] Add source-neutral capability, observation, expression, payload, context, and feedback contracts on `development`.
- [x] Keep the core free of runtime package dependencies and platform-specific types.
- [x] Separate capability from authority, semantic intent from domain meaning, and validation from execution.
- [x] Document the intended relationship to ProtocolAi, GrammarAi, GUI, FSM_COS, and host/application policy.
- [x] Add `docs/API_CONTRACTS.md` describing the implemented `SemanticIntent` constructor, property, equality, and non-guarantees; keep it traceable to source and tests.
- [ ] Audit every public type/member against implementation, XML docs, tests, and package metadata, including the expanded interaction contracts.
- [ ] Mark every roadmap claim as implemented, missing, intentionally out of scope, or awaiting a decision.
- [ ] Run the complete release verification sequence and preserve evidence.
- [x] Verify the packed package in a clean consumer project (run #139, exact commit above).
- [x] Audit relative Markdown links in all 12 Markdown files; no unresolved local paths were found on the current development tree. External URL reachability, badge rendering, branch references, and version claims still require separate verification.
- [x] Maintain only `master` and `development` as long-lived branches; the current live inventory contains exactly these two branches.

## 01 — Domain contract: what UserIO owns

The current domain is the **semantic interaction crossing point** between a source/surface and an application host. It carries application-owned intent without owning the source, GUI, datum, policy, authorization, or execution.

### Established contract

- [x] `SemanticIntent.Name` is required and cannot be null, empty, or whitespace.
- [x] `SemanticIntent.ProtocolId` is optional.
- [x] The intent is a value-based record.
- [x] The protocol identity is numeric and does not require a ProtocolAi assembly reference.
- [x] The package does not define device, GUI, rendering, network, or execution APIs.

### Domain vocabulary to keep consistent

- **Actor/form:** the participating human, animal, robot, virtual entity, software process, remote operator, or AI-mediated process. UserIO does not define a universal actor hierarchy.
- **Capability:** what a form can sense, express, or perform in a context. Capability is not permission.
- **Observation:** a source-derived report about a state or event.
- **Expression/proposal:** a communicated expression or proposed intent; it is not automatically trusted or executed.
- **Semantic intent:** an application-owned interaction identity represented currently by `SemanticIntent`.
- **Protocol identity:** an optional stable numeric association supplied by the application; ProtocolAi owns protocol vocabulary/resolution when used.
- **Grammar/structure:** rules for arranging symbols; GrammarAi may describe structure but does not authorize or execute.
- **Policy/authorization/validation:** host/application responsibility.
- **Datum and domain meaning:** application/domain responsibility.
- **Execution:** host/runtime responsibility.
- **Manifestation:** platform-specific presentation, sensors, devices, or transport, owned by adapters and host packages.

## 02 — Boundary and dependency rules

- [x] No runtime dependency from FSM_UserIO to ProtocolAi or GrammarAi.
- [x] No runtime dependency on GUI, WPF, Blazor, Unity, device SDKs, or FSM_COS.
- [x] Keep application-owned meaning outside the package.
- [x] Keep capability distinct from authorization and execution.
- [ ] Independently review the project-file, package metadata, and complete compiled assembly reference list to confirm they match the documented boundary.
- [x] Add a repeatable test that inspects the compiled core assembly's references and rejects known upstream-product and platform-specific assembly prefixes; CI run #183 passed. This is a guardrail, not a complete inventory of every reference.
- [x] Add an adapter guidance example showing native events translated into semantic interaction without leaking platform types into the core. The console keyboard sample is application-local example code, not a reusable native adapter.
- [ ] Confirm any future cross-package examples remain consumer/integration tests rather than upward dependencies.

## 03 — SemanticIntent contract and tests

- [x] Preserve the supplied name.
- [x] Reject blank names.
- [x] Support an omitted protocol identity.
- [x] Support an explicit protocol identity.
- [x] Verify value equality.
- [x] Test null-name behavior explicitly (including parameter name and exception contract).
- [x] Test preservation of meaningful leading/trailing whitespace; names are preserved exactly and are not silently normalized.
- [x] Test equality for same name/different protocol IDs and different names/same ID.
- [x] Document that `ProtocolId = 0` is accepted and is not reserved by the current contract; tests also cover `0` and `ulong.MaxValue`.
- [x] Document that equal numeric IDs from different protocol namespaces may be ambiguous unless the application supplies scope elsewhere; UserIO carries the number but does not define namespace scope.
- [x] Confirm record value equality over `Name` and `ProtocolId` is documented and tested, including equal-value hash-code consistency. Serialization behavior is not promised by the current contract and remains out of scope until a consumer requires it.
- [x] Expand edge-case tests for protocol-ID boundaries, explicit null identity, additional Unicode whitespace, case-sensitive names, and hash-code consistency. The expanded test set passed in [CI run 40650906380](https://github.com/TrentBest/FSM_UserIO/actions/runs/40650906380) on commit `d1ee5c3e61effc7c8129c6b6ea3da495cd3e377a`; the subsequent readiness-document edit still requires its own exact-head verification.

## 04 — Domain questions: decide before expanding the API

These are open decisions, not promises to add types.

- [x] **Observation vs. expression:** `SemanticObservation` and `SemanticExpression` now exist as separate source-neutral values; host interpretation and trust remain external.
- [x] **Opaque payload carrier:** `SemanticPayload` carries bytes with caller-defined media-type/schema labels. Serialization, schema validation, size limits, and domain interpretation remain with consumers and their chosen protocol/serialization owner.
- [x] **Correlation metadata:** `InteractionContext` carries a non-empty correlation ID and optional participant/session labels. Authentication, actor trust, and session lifecycle remain external.
- [x] **Capability description:** `InteractionCapability` and `InteractionMode` provide a deliberately small descriptive contract. A universal capability ontology, discovery, and negotiation remain deferred; do not expand the enum merely to enumerate examples.
- [ ] **Result/response:** Does output need a semantic response contract, or is presentation correctly owned by GUI/host APIs?
- [x] **Timestamp and correlation carriers:** observations carry producer-supplied timestamps and context carries correlation IDs. Sequence, ordering, deduplication, replay, and causality semantics remain undefined and outside the core.
- [ ] **Trust and provenance:** If proposals need source attribution or confidence, define the trust model outside implicit booleans and do not treat provenance as authorization.
- [ ] **Versioning:** Decide how contract evolution will be versioned before promising serialized/wire compatibility.
- [x] **Core value validation:** Constructors validate the invariants documented in [API Contracts](API_CONTRACTS.md), with invalid-input tests. Domain validation, trust checks, and authorization remain host responsibilities.
- [ ] **Adapter conformance:** Determine whether more than one real adapter can share a small, testable conformance contract.

## 05 — ProtocolAi and GrammarAi integration

- [x] Document UserIO as the carrier of semantic intent and ProtocolAi as the owner of deterministic symbol identity.
- [x] Document GrammarAi as structural composition, not semantic authority.
- [x] Preserve package independence: optional numeric identity does not require a package reference.
- [ ] Add a small integration test in a consumer repository proving a host-owned protocol symbol can be associated with a `SemanticIntent`.
- [ ] Test that a missing or mismatched protocol identity is rejected or handled by host policy where appropriate; do not make UserIO resolve protocols itself.
- [ ] Test that grammar admission does not imply authorization.
- [ ] Keep the cross-repository usage map accurate about direct package references, carrier boundaries, composition examples, and candidate integrations.
- [ ] Link this roadmap from ProtocolAi's consumer guide and keep reciprocal links current.
- [ ] Do not add ProtocolAi/GrammarAi references to FSM_UserIO's runtime dependencies merely to make the relationship more discoverable.

## 06 — Consumer and adapter demonstrations

Prioritize real, small demonstrations. Mark each one implemented only when source and tests prove it.

- [x] AnyApp carries `SemanticIntent` through its host-owned semantic exchange and manifest surface (consumer evidence must remain linked from the ecosystem map).
- [x] WebPage has a composition-level test for ProtocolAi/GrammarAi through FSM_COS; this is not, by itself, proof of a direct package reference in the main application project.
- [x] Human-facing keyboard example: console key input becomes a semantic intent; host policy independently accepts or denies it. This is a runnable teaching sample, not a reusable OS-level adapter.
- [ ] Accessibility example: alternate input produces the same semantic contract without device assumptions in core.
- [ ] Software-process example: a service/event produces a semantic interaction without pretending to be a human.
- [ ] AI-proposal example: a synthetic planning-agent proposal now remains distinct from human input and receives host-owned clarification in the compiled development sample; live model output, protocol/grammar resolution, authenticated provenance, and final authorization remain unimplemented.
- [ ] Simulated robot/agent example: capability is contextual and never implies permission.
- [ ] Negative-path example: a well-formed, grammar-admitted intent is still denied by host policy.
- [ ] Keep examples concise and executable; distinguish verified code from conceptual diagrams.

## 07 — Documentation and living examples

- [x] README introduces the boundary and links to theory, architecture, development, roadmap, and readiness documents.
- [x] Architecture explains ownership and dependency direction.
- [x] Theory explains the capability-first model and the separation from authority.
- [x] Roadmap records staged evolution and non-goals.
- [ ] Review all docs against actual public source and package contents.
- [x] Ensure diagrams illustrate contracts that exist today and label conceptual responsibility maps separately from implemented API behavior. The Gallery now includes the proposal-versus-permission diagram and a SemanticIntent test-case trace; the trace is explicitly an authored summary, not generated test output.
- [x] Add a minimal compile-tested example around the published `SemanticIntent` API. CI restores, builds, and runs the deterministic policy self-test in `samples/SemanticIntentHostSample` against NuGet `0.1.0-alpha.1`.
- [ ] Add a living integration example that uses real ProtocolAi/GrammarAi objects in a consumer project rather than simulating their behavior in a diagram.
- [ ] Avoid giant catalogues of hypothetical actors/capabilities becoming accidental normative ontology.
- [ ] Ensure the Alpha 1 / Alpha 2 readiness docs distinguish current source facts from future plans; the remaining release-candidate and evidence review is still open.
- [ ] Check all links, SVGs, alt text, badge branch names, and documentation navigation. New Gallery SVGs are now included in the NuGet package-content verification; the broader documentation and branding audit remains open.

## 08 — CI, package, and release gate

- [x] Verify restore and Release build from a clean checkout (latest CI: [39276329767](https://github.com/TrentBest/FSM_UserIO/actions/runs/39276329767)).
- [x] Verify tests pass and coverage output is produced.
- [x] Verify Codecov integration and test/coverage artifact upload are functioning as configured.
- [x] Verify package creation succeeds and required documentation paths are present in the `.nupkg`.
- [x] Inspect the exact packed package's README, license, intended documentation files, assembly presence, XML docs, metadata, target framework, and NuGet dependency metadata; artifact identity and SHA-256 are recorded above for run #139. The independent compiled assembly reference graph remains a separate open check.
- [ ] Independently inspect the packed package's dependency metadata and assembly references to verify no platform-specific assembly or unintended runtime dependency is included.
- [x] Install the packed package into a clean consumer project and compile it.
- [x] Verify the workflow triggers only on `master` and `development` for pushes and pull requests.
- [x] Verify the publication job requires manual workflow dispatch, `publish: true`, a package version, `development`, successful build/test/package verification, and the explicit `&& false` hard gate.
- [x] Keep publication untriggered until the user explicitly authorizes a release; the latest publish job was skipped as intended.
- [x] Record the exact verification run, commit, and remaining limitations; the full domain, dependency-boundary, docs/version consistency, and adapter/integration audits remain open.
- [ ] Set readiness to 100% only after all release-critical checks have evidence.

## 09 — Explicit non-goals for the core

- Physical keyboard, mouse, controller, sensor, actuator, or device APIs.
- WPF, Blazor, Unity, browser, or game-engine event types.
- GUI widgets, rendering, audio, or presentation.
- A universal actor hierarchy or capability ontology.
- Authentication, authorization, safety policy, or trust decisions.
- Domain data ownership, command execution, or application state transitions.
- Network transport, provider SDKs, model inference, prompt management, or secrets.
- A mandatory dependency on ProtocolAi, GrammarAi, FSM_COS, or GUI.
- New abstractions without a real consumer and a testable boundary.

## Recommended work order

1. Complete source/project/CI/package audit and run verification commands.
2. Align tests and XML docs with the existing `SemanticIntent` contract.
3. Verify dependency boundaries and package contents.
4. Add one real cross-package integration example and a policy-denial test in the consumer/host layer.
5. Resolve only the open domain questions demanded by real consumer evidence.
6. Polish docs and living examples, then reassess release readiness.

## Progress log

| Date | Change | Evidence | Readiness |
|---|---|---|---|
| 2026-10-19 | Expanded `SemanticIntent` tests to cover null-name exception contract, exact whitespace preservation, and equality differences across names and protocol IDs. | [SemanticIntent tests](../tests/FSM_UserIO.Tests/SemanticIntentTests.cs) · [Earlier verification](https://github.com/TrentBest/FSM_UserIO/actions/runs/39185428593) | 38% |
| 2026-10-19 | Repaired the malformed package-verification workflow and required the README, license, and API contract file at their exact package paths. The clean-consumer build and all configured checks passed on the exact commit; publish job skipped. | [CI run #133](https://github.com/TrentBest/FSM_UserIO/actions/runs/39320150039) · [Verified commit](https://github.com/TrentBest/FSM_UserIO/commit/ec44a5c517d3e5412541f402880729cf1bd3330f) | 70% |

> **Governing principle:** Define the smallest semantic boundary that serves the largest computational design space. Expand the API only when a real consumer and a test can prove the need.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

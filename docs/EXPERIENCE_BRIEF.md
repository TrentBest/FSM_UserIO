<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# FSM_UserIO — Repository Experience Brief

**Coordinator:** StoryBuilder  
**Technical authority:** FSM_UserIO  
**Status:** Owner-directed coordination. The BLACKOUT PROTOCOL first-person field, Signal Frontier, Interaction Observatory, Fourfold Signal game, semantic-envelope inspector, visitor creator workshop, and Source Convergence Lab are implemented on development. The eight-chapter theory path and consumer samples demonstrate source-neutral semantic handling while preserving host-owned interpretation and authority. Historical full-stack baseline: commit [`cc27bd8`](https://github.com/TrentBest/FSM_UserIO/commit/cc27bd8a21ac36f055e4ed45fead71ac36359cf7) passed Core Build/Test/Package [#821](https://github.com/TrentBest/FSM_UserIO/actions/runs/49014329787), Sith Policy [#419](https://github.com/TrentBest/FSM_UserIO/actions/runs/49014329804), and Pages build/exhibit validation/deployment [#263](https://github.com/TrentBest/FSM_UserIO/actions/runs/49014330177). These are historical evidence, not current-head verification. The mobile FPS control implementation is now at [`530b61c`](https://github.com/TrentBest/FSM_UserIO/commit/530b61cb64a25cba59e5f682cd3a90b0d6338da5); its exact-head CI/Pages checks and physical-device acceptance are separate gates. The exact-head core workflow completed tests/coverage, published-package host sample, visitor-generated starter, development-source semantic sample, package metadata verification, and the semantic sample against the isolated CI NuGet artifact; the NuGet publication job was skipped. Documentation now explicitly separates the 14 reviewed platform-neutral core contracts from the three public declarations in the Windows adapter, with type references and adapter test evidence. Windows adapter tests remain fake-backed; physical endpoint verification remains open. Browser/mobile/accessibility acceptance remains open. The published Alpha 1 package remains SemanticIntent-only.

**Current exact-head Pages and source evidence (2026-12-16):** the five-signal Source Convergence Lab is deployed at https://trentbest.github.io/FSM_UserIO/demos/source-convergence.html. Its source baseline, commit [9c633368d67c6ef376542258030516407cad9649](https://github.com/TrentBest/FSM_UserIO/commit/9c633368d67c6ef376542258030516407cad9649), passed Core Build/Test/Package [#859](https://github.com/TrentBest/FSM_UserIO/actions/runs/49693435950), Sith Policy [#461](https://github.com/TrentBest/FSM_UserIO/actions/runs/49693435971), and Pages build/deployment [#300](https://github.com/TrentBest/FSM_UserIO/actions/runs/49693436609). The lab compares keyboard, touch, voice-transcript, accessibility-switch, and synthetic planning-agent proposal fixtures. The proposal receives host-owned clarification; its participant label is descriptive, not authenticated identity. The browser exhibits remain teaching models, not a live .NET package connection or production adapters. The latest exact-head development revision [`9a7edf3184df3adceaea638c0c9de625267c602b`](`https://github.com/TrentBest/FSM_UserIO/commit/9a7edf3184df3adceaea638c0c9de625267c602b`) passed Build/Test/Package [#868](https://github.com/TrentBest/FSM_UserIO/actions/runs/49717643593), Sith Policy [#470](https://github.com/TrentBest/FSM_UserIO/actions/runs/49717643598), and Pages build/deployment [#309](https://github.com/TrentBest/FSM_UserIO/actions/runs/49717644162); Pages #309 deployed that exact documentation revision. NuGet publication was skipped. Manual browser/device acceptance, physical Windows endpoint verification, and release approval remain open. At the time of this 2026-12-16 snapshot, SimpleDemos still lacked a successful current-source run; that status was superseded by the 2026-12-17 consumer-proof refresh recorded below.


## First-person navigation consumer — 2026-12-18

Added [FirstPersonInteractionHostSample](../samples/FirstPersonInteractionHostSample/README.md), a compile-verified development-source consumer for keyboard/touch movement, pointer look, and a separate host-gated station-inspection intent. Keyboard and touch movement converge on the same intent; movement and look apply independently; recorded interactions replay deterministically; invalid non-finite values are rejected; and source loss produces no continued movement. The consumer owns its payload schemas and the host owns player/camera state, proximity policy, and observer snapshots. Exact-head Build/Test/Package [#904](https://github.com/TrentBest/FSM_UserIO/actions/runs/50421452931) passed on commit `4bc08ca`, including the explicit inspection assertion. The later deployment-gate-only checkpoint [`972043e`](https://github.com/TrentBest/FSM_UserIO/commit/972043e57b2748d80476f4a257a180c36ba0e919) also passed Build/Test/Package [#906](https://github.com/TrentBest/FSM_UserIO/actions/runs/50421570496). The Pages documentation validation [#332](https://github.com/TrentBest/FSM_UserIO/actions/runs/50421834232) passed its build and skipped deployment because no manual `deploy=true` authorization was supplied. No NuGet publication occurred.

## Current evidence refresh — 2026-12-17

The current `development` head is [`25f08dd4434ef746fb28ddbbf3351cba377b6bb8`](https://github.com/TrentBest/FSM_UserIO/commit/25f08dd4434ef746fb28ddbbf3351cba377b6bb8). Core Build/Test/Package [#885](https://github.com/TrentBest/FSM_UserIO/actions/runs/49981092291) and Sith Policy [#488](https://github.com/TrentBest/FSM_UserIO/actions/runs/49981092362) passed on that exact head; the NuGet publication job was skipped. Pages [#321](https://github.com/TrentBest/FSM_UserIO/actions/runs/49980851684) successfully deployed the documentation from [`f2f5101cdf23d4b98adfabeb2141f576b106cb76`](https://github.com/TrentBest/FSM_UserIO/commit/f2f5101cdf23d4b98adfabeb2141f576b106cb76). The later `25f08dd` change touched only the root README, outside the Pages `docs/**` source; the live exhibit therefore remains current without a forced redeployment.

The SimpleDemos current-source proof is now closed: [workflow run #5](https://github.com/TrentBest/SimpleDemos/actions/runs/50204941147) checked out FSM_UserIO `development` at the exact SHA above, compiled with .NET 10, and passed all seven assertions covering keyboard/pointer convergence, correlation, host accept/reject, feedback correlation, capability-not-authority, and evidence carriage. Its [SHA-bearing proof artifact](https://github.com/TrentBest/SimpleDemos/actions/runs/50204941147/artifacts/17184199492) records the same dependency SHA and passing checks. This is a compiled fixture consumer proof, not live browser transport, native device acquisition, authenticated identity, or production authorization/execution.

Remaining external acceptance gates are physical Windows WASAPI endpoint verification; real iOS Safari and Android Chrome acceptance (portrait/landscape, rotation while held, safe areas, touch ergonomics, and desktop regression); and the separately governed public API/compatibility review and owner release decision. The published `0.1.0-alpha.1` package remains unchanged.

## Identity

- **Repository:** [TrentBest/FSM_UserIO](https://github.com/TrentBest/FSM_UserIO)
- **Accountable owner:** Trent Best
- **Purpose in one sentence:** FSM_UserIO carries source-neutral semantic interaction across participating human or computational forms—capability, observation, expression, intent, context, payload, and feedback—without taking ownership of application policy, authorization, or execution.
- **Role in the Workshop:** The Interaction Threshold: the boundary where a participating human or computational form's interaction can be interpreted as application-owned meaning, while the host retains authority over what happens next.
- **Intended visitor:** Developers and system designers building applications, tools, simulations, and experiences across human-facing and computational interaction forms.
- **Primary destination:** https://trentbest.github.io/FSM_UserIO/
- **Source of truth:** This repository's `development` source, tests, API contracts, adapter decisions, and exact Actions evidence.
- **Return path:** StoryBuilder's shared archive and the Workshop front door; use the repository/source links until the public front-door route is independently verified.

## What the visitor should understand

1. A physical event is not automatically semantic meaning.
2. Observation, expression/proposal, interpreted intent, and host decision are distinct stages.
3. A form's capability does not grant application authority.
4. Correlation context and opaque payload can travel with an interaction without defining identity, trust, serialization, or execution.
5. Feedback reports what a host says happened; it is not cryptographic proof or an authorization mechanism.
6. Microphone and system-audio sources have independent acquisition/lifecycle states.
7. Native adapters own device APIs and resource lifecycle; the platform-neutral core remains free of device and UI frameworks.

## Technical domain and evidence boundary

### Implemented in development source

- `SemanticIntent`: application-owned semantic name and optional numeric protocol association.
- `InteractionCapability` and `InteractionMode`: descriptive Observe / Express / Act capability.
- `SemanticObservation` and `SemanticExpression`: source-neutral evidence and proposals.
- `SemanticInteraction`: intent plus required correlation context and optional evidence/payload.
- `InteractionContext`: correlation and optional participant/session labels.
- `SemanticPayload`: opaque application-owned bytes with defensive copies and value equality.
- `SemanticFeedback` and `FeedbackKind`: non-authoritative host-reported feedback.
- `AudioCaptureSourceStatus`: source-neutral microphone/system-audio lifecycle values and validated transitions.

### Separate implementation boundary

- `src/FSM_UserIO.WindowsAudio` is a separate `net10.0-windows` adapter using NAudio 2.2.1 for WASAPI system-output loopback.
- `tests/FSM_UserIO.WindowsAudio.Tests` exercises lifecycle, callbacks, concurrency, disposal, and failure handling through an injected fake capture source.
- The adapter does not add a Windows or NAudio dependency to the core project.
- Real-device capture, endpoint-change behavior, and hardware-specific format behavior remain verification work.

### Published-package boundary

The published NuGet `0.1.0-alpha.1` package contains only the original `SemanticIntent` contract. The expanded development API is not available to package consumers until a separately approved release. Do not present a browser simulation as execution of the .NET package.

### Runtime input adaptation boundary

A capability declaration is not a live device inventory. `InteractionCapability` currently carries an application-defined name and an Observe / Express / Act mode; it does not enumerate connected keyboards, pointers, touch surfaces, gamepads, voice sources, or accessibility switches, and it does not report permission or connection state. The host/platform adapter must discover actual source availability and lifecycle. GUI or another selected surface chooses the corresponding controls and hints from that real information and live pointer/touch signals. Each source adapter can still map its native event to the same application-owned `SemanticIntent` and `SemanticInteraction` shape. This keeps the semantic boundary stable across input modalities without teaching the core about device APIs or guessing from a user-agent string.

The Source Convergence Lab is an illustrative mapping instrument, not a runtime source detector. Its keyboard, touch, transcript-fixture, accessibility-switch, and planning-agent proposal inputs are independent browser-side fixtures. No production GUI adaptive-control integration or universal capability negotiation is claimed.

## Primary entrance: BLACKOUT PROTOCOL

[Mission and interaction brief](BLACKOUT_PROTOCOL_MISSION_BRIEF.md) · [Ship-design coordination request](https://github.com/TrentBest/SingularityShipBuilder/issues/4)

**Experience identity:** A first-person survival mission aboard a frontier military vessel bound for a remote, classified outpost near hostile alien territory. The ship is attacked en route; Engineering is hit, lighting and security fail, and the player must survive long enough to reach a massive experimental harmonic device.

**Opening sequence:** A five-beat, captioned cinematic establishes the frontier, the player's role as a marine, the alien infestation threat, the Engineering strike, and the last-resort order. The player is shown the actual first-person room briefly after entering the field. The sector then blacks out abruptly. Internal narration: *“Great. This sector just lost lighting again. Classic.”* The player receives a desktop flashlight control (also F); the scene does not prescribe restoring power as the first objective.

**Lighting progression — implemented first slice:**
- The room is visible for approximately 2.4 seconds before the blackout.
- The blackout is a scene overlay; the FPS view, movement, interaction, and mission state continue.
- A handheld flashlight can be toggled by the desktop control or F. Its focused beam is separate from the ambient darkness.
- A wearable headlamp is discoverable as an optional world object. Acquiring it provides a broader forward pool while retaining the handheld flashlight as a separate focused light.
- The headlamp is not announced as an objective. Players may continue without it, and neither lighting upgrade is tied to restoring ship power.
- A distant alien silhouette and a delayed motion warning establish that this is an incursion, not an ordinary maintenance outage. This is a visual teaching-model cue, not an enemy AI or combat system.

**Player role and stakes:** The marine's standing order is to protect every life aboard. If the player is the last marine standing, the fallback is to activate and test the doomsday device: a speculative harmonic field intended to disrupt the cellular bonds that allow alien tissue to function. If the device cannot be activated or tested, the final contingency is ship self-destruction. These are fictional mission stakes, not claims about real biology or engineering.

**The device and intended long arc:** The harmonic array is a colossal shipboard installation with a labyrinthine service interior. Its future playable sequence should involve navigating sectors, fighting hostile lifeforms, activating relays, operating physical controls (buttons, levers, hand wheels and valves), and bringing increasingly complex subsystems online. The intended complexity is comparable in presentation to commissioning a nuclear reactor, but the player should never be asked to become a programmer.

**Simple authoring, bounded execution:** The planned security-protocol instrument is a constrained, node-based intent composer, not a general-purpose code editor. Players assemble plain-language conditions and actions from nodes deliberately exposed by the current sector. For example: “WHEN motion is detected” → “AND bio-signature is unknown” → “THEN isolate this bulkhead” → “WARN crew first.” The host validates the graph against the sector's available nodes, prerequisites, and safety rules. The avatar then physically performs the accepted sequence—running to a panel, throwing a switch, turning a valve, or checking a relay—so the player sees their simplified instruction become action. Unsupported nodes, arbitrary code, and unbounded commands are not available. This future interaction must remain a host-authorized proposal/acceptance/execution flow; FSM_UserIO carries semantic interaction values and does not itself execute the protocol.

**Current playable route:** The existing corridor security nodes and green bulkhead remain the first bounded interaction. They are security-route controls, not a mandatory restoration-of-power objective. The Repository Projection Chamber remains an optional technical exhibit beyond the gate; it is not the harmonic device's completed interior or proof of combat/ship simulation.

**Cross-repository ship assets:** SingularityShipBuilder is the owner of revisioned vessel designs, hull/interior/component records, and buildability evidence. FSM_UserIO is requesting source-backed player-ship and hostile-vessel design support; StoryBuilder owns the shared narrative context and placement. Renderer / Visualize own any verified presentation path, and Physics owns physical simulation. The opening uses temporary procedural human-vessel and hostile-vessel silhouettes, and the corridor contains a static alien silhouette; these are browser teaching geometry, not imported Ship Builder designs, enemy AI, or an integrated ship runtime.

**Accessibility and evidence:** Keep Skip / Replay, captions, keyboard and touch controls, reduced-motion behavior, and a non-3D evidence route. Keep the browser scene and host-policy responses labelled as local teaching models. A successful Pages artifact does not prove browser/device acceptance, real combat, Ship Builder integration, or a .NET runtime connection.

### Mobile FPS controls — implemented in the browser scene, device acceptance pending

- A virtual thumb joystick produces a dead-zoned, clamped, normalized two-axis vector. Movement preserves partial deflection for analog speed and clamps only combined input above unit magnitude, so keyboard-plus-touch input cannot create faster diagonal travel.
- A dedicated right-side look surface owns a separate captured pointer. Look movement cannot also move the player or activate the scene; pointer-up, pointer-cancel, lost capture, and page-visibility loss release the look state. The movement stick resets on the same cancellation/visibility paths.
- Pause, page visibility loss, and window focus loss clear held keyboard/joystick/look input and release active pointer captures; the dedicated look surface explicitly suppresses browser touch gestures. These source-level guarantees are covered by the Pages exhibit validator, not substituted for physical-device acceptance.
- Thumb-reachable Use, flashlight, Pause, and transcript-fixture controls are grouped separately from the look surface. Flashlight is disabled until the blackout event; the alternate-input button opens authored transcript fixtures, not live speech recognition.
- Portrait and short-landscape layouts reserve safe-area space for the movement and action clusters and keep the look surface clear of the lower controls. Touch gesture suppression remains scoped to the gameplay canvas and touch controls; documentation and non-3D routes retain normal browser behavior.
- Automated Pages checks assert the presence of the independent look surface, pointer-capture cancellation paths, analog movement calculation, and touch action controls, and the inline JavaScript is syntax-checked. These are source/artifact contract checks—not iOS Safari or Android Chrome acceptance.
- Still required: manual iOS Safari and Android Chrome checks in portrait and landscape, including rotation while a pointer is held, safe-area overlap, scroll/zoom behavior, touch look/move independence, and desktop keyboard/mouse regression. Record exact OS/browser versions and outcomes before marking the device gate complete.

## Secondary guided instrument: Interaction Observatory

The [Interaction Observatory](interaction-observatory.html) remains the deeper inspection instrument: a five-beat silent opening with Skip, Replay, and reduced-motion summary, followed by Observe/Express/Act capability selection, an inspectable semantic pipeline, local host-policy/feedback trace, and independent microphone/system-audio state simulators. It is a browser teaching instrument, not the .NET runtime or a real device-capture path.

### Visitor creation workshop

The Observatory now includes a **Build an interaction of your own** instrument. Visitors can name an application intent, describe a form capability, select Observe / Express / Act, and define source-neutral observation and expression labels. The page generates a C# starter that constructs the corresponding `InteractionCapability`, `SemanticObservation`, `SemanticExpression`, `SemanticIntent`, `InteractionContext`, and `SemanticInteraction` values. Visitors can copy the source or download it as `Program.cs`. The default generated starter is mirrored by [`samples/InteractionCreatorStarter`](../samples/InteractionCreatorStarter/README.md), which CI compiles and runs against the development project so the take-away is backed by a real consumer build.

This is a genuine take-away creation step, not browser-side compilation or execution. The generated starter targets the expanded `development` source contracts; the published NuGet `0.1.0-alpha.1` package still contains only `SemanticIntent`. The host remains responsible for interpreting, validating, authorizing, and executing any application action. The Pages artifact validates the creator controls and generated-source function, while a separate visitor/browser acceptance pass remains necessary for clipboard and download behavior.

## Playable exhibit: The Fourfold Signal

[The Fourfold Signal](demos/fourfold-signal.html) is a self-contained, local Simon-style sequence game wrapped in a small alien origin myth. A four-light toy falls through a micro-wormhole; its first successful imitator becomes a ruler, and the pattern becomes the foundation of an absurdly elaborate civilization. The visitor watches a sequence, repeats it, and receives one additional signal after each successful round. Four named houses—Ember, Tide, Grove, and Sun—give the colors cultural meaning without making color the only cue.

The exhibit demonstrates a simple source-to-semantic mapping: a button press is named as a house signal, while the game owns sequence validation and progression. Keyboard and pointer are supported; optional tones are user-controlled and never autoplay. This is an independent browser game and teaching illustration, not a consumer of the compiled FSM_UserIO assembly. It makes no device-capture, authorization, or package-integration claim.

| Demonstration | What it shows | What it does not prove |
|---|---|---|
| [The Fourfold Signal](demos/fourfold-signal.html) | A playable Simon-style sequence game, four culturally named signals, keyboard/pointer input, and user-controlled tones | It is browser-side teaching UI; it does not load the .NET assembly or prove a production adapter |
| [Source Convergence Lab](demos/source-convergence.html) | Four human-input fixtures plus a planning-agent proposal; inspect distinct correlation IDs, C# construction, and host clarification for the proposal | It is a local browser teaching model; it does not merge/order/deduplicate events, access real devices, authorize, or execute requests |
| [Interaction Observatory](interaction-observatory.html) | A repository-specific five-beat opening, semantic lifecycle inspector, local request/host-policy trace, and simulated independent audio-source states | It is browser-side teaching UI; it does not load the .NET assembly, access real devices, or authorize real actions |
| [Habitat 07 / Interaction Studio](demos/interaction-studio.html) | A browser-side facility simulation with human choices, accepted/denied host decisions, and a simulated voice path | It does not load or execute the .NET package |
| [Audio Capture Lab](demos/audio-capture-lab.html) | Browser-side source selection, permission states, capture, playback, and download behavior | It does not prove Windows WASAPI behavior or universal browser support |
| [Development-source semantic interaction sample](../samples/SemanticInteractionHostSample/README.md) | Compiled host-side example: keyboard and voice-transcript fixtures converge on one intent; host policy returns feedback | It uses a project reference to development source; voice is a transcript fixture, not microphone capture, and no operation is executed |
| [Published-package host sample](../samples/SemanticIntentHostSample/README.md) | Runnable consumer of NuGet Alpha 1 with independent host acceptance/rejection | Alpha 1 contains only SemanticIntent |
| [Windows loopback sample](https://github.com/TrentBest/FSM_UserIO/blob/development/samples/WindowsLoopbackSample/README.md) | Runnable .NET sample for the separate Windows adapter and a real-device checklist | A fake-based CI pass is not real-device verification |

## Source Convergence Lab — cross-modal interaction experiment

[Source Convergence Lab](demos/source-convergence.html) lets a visitor emit independent keyboard, touch, voice-transcript-fixture, and accessibility-switch events against one selected application-owned semantic intent, plus a planning-agent proposal for that same candidate intent. Each event receives its own correlation ID and source-specific observation/expression values. The visitor can choose an illustrative host feedback category for human inputs; the agent proposal always receives `ClarificationRequired` in this teaching model. Visitors can inspect the record projection and copy or download a C# construction example using the current development-source contracts.

This exhibit makes an important non-guarantee visible: sharing an intent name does not merge events, establish ordering, deduplicate retries, authenticate sources, or authorize effects. Each record is a separate interaction; any grouping or policy belongs to the host/application. The page is a browser teaching model, not a .NET runtime consumer, live microphone path, or production authorization system.

## StoryBuilder coordination

- **StoryBuilder owns:** shared narrative continuity, destination placement, visitor grammar, and the relationship to the Workshop.
- **FSM_UserIO owns:** semantic contract truth, implementation, tests, technical limitations, and approval of all claims about the library or adapters.
- **CiAi owns:** the reusable Pages deployment boundary.
- **GUI / Renderer / Visualize:** may provide future presentation or visualization integrations only when their own source and test evidence establishes them. Visual resemblance is not integration.
- **Host/application:** owns interpretation policy, validation, authorization, execution, consent UX, and domain effects.

The destination is a technical instrument in the shared Workshop universe, not a fictional authority over application actions. Navigation is not integration.

## Current Pages and publication state

- The Workshop field is the repository's spatial landing experience; the new [Signal Frontier](signal-frontier.html) is its larger, dedicated semantic-boundary expedition.
- The [Interaction Observatory](interaction-observatory.html) remains the guided inspection room; [The Fourfold Signal](demos/fourfold-signal.html) remains the playable cultural exhibit; the new [Source Convergence Lab](demos/source-convergence.html) adds a cross-modal event-comparison instrument.
- Pages artifact validation requires the primary BLACKOUT PROTOCOL field, Signal Frontier, Interaction Observatory, Fourfold Signal, and Source Convergence Lab; it checks exhibit-specific contracts and each inline JavaScript program.
- The Pages workflow now publishes automatically after a successful build when documentation changes land on `development`. Pull requests remain build-only. A manual dispatch can still request a deployment explicitly.
- This automatic development-branch Pages publication is authorized for iterative owner review. It is not a NuGet release, and it does not authorize production package publication or branch deletion.
- Core build/test/package evidence is recorded in [core CI](https://github.com/TrentBest/FSM_UserIO/actions/workflows/build.yml); Pages build/deployment evidence is recorded in [Pages Actions](https://github.com/TrentBest/FSM_UserIO/actions/workflows/pages.yml). Always inspect the exact commit and the deploy job before claiming the public site is updated.
- Browser acceptance (Skip, Replay, sound-off, reduced-motion, keyboard, and touch) and real-device Windows loopback verification remain separate gates. A successful static Pages artifact does not close either gate.
- The current published NuGet version remains `0.1.0-alpha.1`; development contracts and browser exhibits are not represented as published package features.

## Acceptance record

- [x] Repository identity and technical authority are identified.
- [x] Existing demos and their limitations are distinguished.
- [x] Semantic domain and neighboring ownership boundaries are stated.
- [x] A repository-specific narrative premise and navigation model are proposed.
- [x] StoryBuilder's [destination roster](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_EXPERIENCE_ROSTER.md), [destination register](https://github.com/TrentBest/StoryBuilder/blob/development/site/destinations.json), and [coordination issue #21](https://github.com/TrentBest/StoryBuilder/issues/21) now record the destination and its evidence/limitations; broader continuity review remains ongoing.
- [x] The Signal Frontier is implemented as a dedicated orbital interaction map with six selectable responsibility nodes, evidence classifications, and direct technical-exhibit links.
- [x] A repository-specific opening and interaction instrument are implemented in `docs/interaction-observatory.html`; Pages deployment [#233](https://github.com/TrentBest/FSM_UserIO/actions/runs/48448605553) validated and deployed the current exhibit set on exact revision `e15aa1ae5a23458513cdcbf657a6922d407292b1`; browser acceptance remains pending.
- [x] A playable source-to-semantic sequence exhibit is implemented in `docs/demos/fourfold-signal.html`; Pages deployment [#233](https://github.com/TrentBest/FSM_UserIO/actions/runs/48448605553) validated the exhibit; browser acceptance remains pending.
- [x] Source Convergence Lab is implemented in `docs/demos/source-convergence.html`; Pages run [#233](https://github.com/TrentBest/FSM_UserIO/actions/runs/48448605553) passed exhibit validation, inline JavaScript syntax checking, artifact upload, and deployment on exact revision `e15aa1ae5a23458513cdcbf657a6922d407292b1`; browser acceptance remains pending.
- [x] The development-source consumer sample is compiled and exercised against both the source project and generated CI package by core run [#787](https://github.com/TrentBest/FSM_UserIO/actions/runs/48448604915); keyboard and voice-transcript fixtures converge on the same intent, and host feedback is produced without executing an operation.
- [ ] Skip, Replay, sound-off, reduced-motion, keyboard, and touch behavior are verified.
- [x] Core build/test/package/clean-consumer run [#787](https://github.com/TrentBest/FSM_UserIO/actions/runs/48448604915) passed on exact development head `e15aa1ae5a23458513cdcbf657a6922d407292b1`. Sith Policy [#383](https://github.com/TrentBest/FSM_UserIO/actions/runs/48448604907) also passed on that exact head.
- [ ] Windows adapter run [#45](https://github.com/TrentBest/FSM_UserIO/actions/runs/48000076325) passed deterministic fake-backed lifecycle tests on source commit `91f874ed222ab6ee53b246e9e3eafec3bfbb272e`; adapter source and tests remain unchanged since that run. This is not physical-device evidence.
- [ ] Real-device Windows loopback verification remains open.
- [x] Pages build and deployment run [#233](https://github.com/TrentBest/FSM_UserIO/actions/runs/48448605553) passed on exact development head `e15aa1ae5a23458513cdcbf657a6922d407292b1`; BLACKOUT PROTOCOL and Source Convergence Lab are published at the primary Pages destination.
- [x] Owner authorized iterative development-branch Pages publication after successful artifact validation; NuGet publication remains separately gated.

## BLACKOUT PROTOCOL — frontier-ship survival experience

- **Experience:** [BLACKOUT PROTOCOL](demos/blackout-protocol.html) is the primary first-person entrance. The player is a marine aboard a frontier military vessel travelling toward a remote, classified outpost near hostile alien territory.
- **Cinematic:** Five captioned beats establish the frontier, marine orders, alien infestation threat, Engineering strike, and last-resort harmonic array / self-destruct contingency. Temporary procedural human and hostile vessel silhouettes establish the scene; they are not Ship Builder assets.
- **Blackout:** After entering, the player sees the actual first-person room for approximately 2.4 seconds before the sector abruptly blacks out. Internal narration: “Great. This sector just lost lighting again. Classic.”
- **Lighting:** A desktop flashlight button and F shortcut provide a focused handheld beam. A headlamp is an optional discoverable pickup that provides broader forward illumination. Neither is tied to a mandatory power-restoration objective.
- **Alien contact:** A static corridor silhouette and delayed motion warning establish presence. Enemy AI, combat, damage, and crew rescue are not implemented.
- **Security interactions:** The existing corridor relays are framed as security nodes rather than a power-restoration tutorial. The gated bulkhead and Repository Projection Chamber remain the current bounded route and technical exhibit.
- **Repository projection:** Eight repository packages orbit above a grounded world projection. Press E near a package to inspect its role, current FSM_UserIO relationship, plausible use, and ownership/evidence boundary.
- **Semantic envelope:** Security-node, door, and repository interactions preserve observation, expression, intent, correlation context, optional payload metadata, and host-reported feedback as separate browser teaching fields.
- **Controls:** WASD/arrows move; click requests pointer lock for mouse look; E interacts; F or the desktop button toggles the flashlight; Q opens a labelled transcript fixture; Escape pauses or closes the projection. Touch-capable devices receive an analog virtual joystick, independent drag-to-look on open scene space, and larger Use / Flashlight / Pause / transcript-fixture actions. Phone layouts use the compact breakpoint; wider touch-first tablets are also detected through the coarse-pointer capability and receive the same controls. The layout accounts for safe areas and short landscape screens. Real iOS Safari and Android Chrome acceptance remains open in [FSM_UserIO issue #14](https://github.com/TrentBest/FSM_UserIO/issues/14).
- **Truth boundary:** Geometry, lighting, host-policy decisions, and repository projections are local browser teaching models. They do not load or execute the compiled .NET assembly and are not a production authorization boundary. The alien silhouette is not combat; the cinematic ships are not imported Ship Builder designs.
- **Long arc:** [BLACKOUT_PROTOCOL_MISSION_BRIEF.md](BLACKOUT_PROTOCOL_MISSION_BRIEF.md) describes the planned colossal harmonic array, labyrinthine sectors, physical controls, and bounded intent-node composer. The player assembles simple conditions/actions from exposed nodes; the host validates and authorizes; the avatar performs accepted actions. This is future work, not a current feature.
- **Ship design coordination:** [SingularityShipBuilder issue #4](https://github.com/TrentBest/SingularityShipBuilder/issues/4) requests revisioned player-vessel and hostile-vessel designs, including interior topology and the array installation. No asset import or runtime integration is claimed.
- **StoryBuilder coordination:** [StoryBuilder issue #26](https://github.com/TrentBest/StoryBuilder/issues/26) remains the shared canon and destination-placement authority. FSM_UserIO retains technical contract and implementation truth.
- **Pages evidence:** [Pages run #253](https://github.com/TrentBest/FSM_UserIO/actions/runs/48685513900) passed Jekyll build, Jazz Hands/provenance stamping, exhibit validation, artifact upload, and deployment on exact scene revision `8e4530ffbd6a2ec73e30630739d8d48076b311c5`. Subsequent changes update documentation/provenance; the scene code is unchanged.
- **Remaining gates:** Manual browser acceptance for pointer lock, keyboard/touch, blackout timing, lighting controls, reduced motion, responsive layout, and focus remains open. Physical Windows loopback verification remains open. NuGet remains 0.1.0-alpha.1; no package release is performed.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

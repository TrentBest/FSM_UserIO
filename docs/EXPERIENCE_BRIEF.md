<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# FSM_UserIO — Repository Experience Brief

**Coordinator:** StoryBuilder  
**Technical authority:** FSM_UserIO  
**Status:** Owner-directed coordination; the foundational contracts, Interaction Observatory, Fourfold Signal game, and development-source consumer sample are implemented on `development`; exact-head core and Pages artifact checks pass, while browser acceptance, real-device verification, and publication remain separate gates.

## Identity

- **Repository:** [TrentBest/FSM_UserIO](https://github.com/TrentBest/FSM_UserIO)
- **Accountable owner:** Trent Best
- **Purpose in one sentence:** FSM_UserIO carries source-neutral human-facing semantic interaction—capability, observation, expression, intent, context, payload, and feedback—without taking ownership of application policy, authorization, or execution.
- **Role in the Workshop:** The Interaction Threshold: the boundary where a person's interaction becomes application-owned meaning, while the host retains authority over what happens next.
- **Intended visitor:** Developers and system designers building applications, tools, simulations, and experiences across different human-facing forms.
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

## Opening: The Interaction Threshold (browser prototype)

**Navigation model:** Domain-specific interaction instrument / observatory. This is not an FPS or RPG destination. The visitor operates a semantic control surface and follows an interaction through its boundaries.

**Premise:** A signal enters the observatory. The visitor inspects its source and capability, distinguishes observation from expression, watches the application-owned intent take shape, and reaches a visible policy gate. The host—not the input adapter—decides whether the request proceeds.

**Target duration:** 25–35 seconds, silent by default. The current `docs/interaction-observatory.html` implements a five-beat silent opening with Skip, Replay, and a reduced-motion static summary, followed by a tabbed control cockpit: Observe/Express/Act capability selection, an inspectable semantic pipeline, a local host-policy/feedback trace, and independent microphone/system-audio state simulators covering the lifecycle vocabulary. This is a browser teaching instrument, not the .NET runtime or a real device capture path.

| Beat | Visitor sees | Purpose | Evidence classification |
|---|---|---|---|
| Threshold | A pulse arrives from one of several human-facing forms | Establish that the same meaning can have different manifestations | Illustrative |
| Separation | Observation, expression, and intent resolve into separate instruments | Reveal the actual semantic contract boundary | Source-grounded diagram; not runtime telemetry |
| Decision | A safe request and a destructive request reach a host-owned policy gate | Demonstrate capability/intent is not authorization | Browser-side simulation |
| Feedback | Accepted, rejected, clarification, completed, and failed outcomes are distinguished | Show the feedback vocabulary without claiming the host is implemented here | Source-grounded contract illustration |
| Invitation | Visitor opens the Interaction Studio, Audio Capture Lab, API contract, and tests | Hand control to the technical proof | Existing browser prototypes plus repository source/tests |

### Playback and accessibility requirements

- Skip and Replay must be available.
- Essential meaning must be visible without audio.
- No autoplay audio; any optional sound begins only after a deliberate visitor gesture.
- Respect reduced-motion preferences with a static equivalent.
- Keep keyboard and touch access to all important controls.
- Keep repository identity, build/test status, source links, and evidence classification reachable.
- Do not label a browser simulation as a live .NET package, real audio capture, or production authorization system.

## Playable exhibit: The Fourfold Signal

[The Fourfold Signal](demos/fourfold-signal.html) is a self-contained, local Simon-style sequence game wrapped in a small alien origin myth. A four-light toy falls through a micro-wormhole; its first successful imitator becomes a ruler, and the pattern becomes the foundation of an absurdly elaborate civilization. The visitor watches a sequence, repeats it, and receives one additional signal after each successful round. Four named houses—Ember, Tide, Grove, and Sun—give the colors cultural meaning without making color the only cue.

The exhibit demonstrates a simple source-to-semantic mapping: a button press is named as a house signal, while the game owns sequence validation and progression. Keyboard and pointer are supported; optional tones are user-controlled and never autoplay. This is an independent browser game and teaching illustration, not a consumer of the compiled FSM_UserIO assembly. It makes no device-capture, authorization, or package-integration claim.

| Demonstration | What it shows | What it does not prove |
|---|---|---|
| [The Fourfold Signal](demos/fourfold-signal.html) | A playable Simon-style sequence game, four culturally named signals, keyboard/pointer input, and user-controlled tones | It is browser-side teaching UI; it does not load the .NET assembly or prove a production adapter |
| [Interaction Observatory](interaction-observatory.html) | A repository-specific five-beat opening, semantic lifecycle inspector, local request/host-policy trace, and simulated independent audio-source states | It is browser-side teaching UI; it does not load the .NET assembly, access real devices, or authorize real actions |
| [Habitat 07 / Interaction Studio](demos/interaction-studio.html) | A browser-side facility simulation with human choices, accepted/denied host decisions, and a simulated voice path | It does not load or execute the .NET package |
| [Audio Capture Lab](demos/audio-capture-lab.html) | Browser-side source selection, permission states, capture, playback, and download behavior | It does not prove Windows WASAPI behavior or universal browser support |
| [Development-source semantic interaction sample](../samples/SemanticInteractionHostSample/README.md) | Compiled host-side example: keyboard and voice-transcript fixtures converge on one intent; host policy returns feedback | It uses a project reference to development source; voice is a transcript fixture, not microphone capture, and no operation is executed |
| [Published-package host sample](../samples/SemanticIntentHostSample/README.md) | Runnable consumer of NuGet Alpha 1 with independent host acceptance/rejection | Alpha 1 contains only SemanticIntent |
| [Windows loopback sample](https://github.com/TrentBest/FSM_UserIO/blob/development/samples/WindowsLoopbackSample/README.md) | Runnable .NET sample for the separate Windows adapter and a real-device checklist | A fake-based CI pass is not real-device verification |

## StoryBuilder coordination

- **StoryBuilder owns:** shared narrative continuity, destination placement, visitor grammar, and the relationship to the Workshop.
- **FSM_UserIO owns:** semantic contract truth, implementation, tests, technical limitations, and approval of all claims about the library or adapters.
- **CiAi owns:** the reusable Pages deployment boundary.
- **GUI / Renderer / Visualize:** may provide future presentation or visualization integrations only when their own source and test evidence establishes them. Visual resemblance is not integration.
- **Host/application:** owns interpretation policy, validation, authorization, execution, consent UX, and domain effects.

The destination is a technical instrument in the shared Workshop universe, not a fictional authority over application actions. Navigation is not integration.

## Current Pages and publication state

- The repository already has a Workshop-field landing experience and the Habitat 07 browser demonstration.
- The public Pages destination has previously been published; the latest confirmed deployment evidence is [Pages run #68](https://github.com/TrentBest/FSM_UserIO/actions/runs/47472947925), built from an earlier documentation revision.
- The Pages workflow now follows StoryBuilder's publication contract: pushes and pull requests build/validate the artifact; only a manual dispatch on `development` with `deploy=true` can invoke CiAi's reusable deployer.
- No new deployment is authorized by this brief.
- Core build/test/package run [#655](https://github.com/TrentBest/FSM_UserIO/actions/runs/47720177968) and Sith Policy run [#248](https://github.com/TrentBest/FSM_UserIO/actions/runs/47720178080) passed at `a2996678007748cdb64ec26cd7b8c3ce5565bfdd`. Core CI built the expanded sample against both source and generated CI package `0.1.0-ci.655`, verified package metadata/assembly/XML/docs, and executed the packaged consumer. Pages artifact run [#118](https://github.com/TrentBest/FSM_UserIO/actions/runs/47719878365) passed for docs revision `5cac8a9fcdacc9d68846050ef46609b9e28bdccf`; its deployment job was skipped. The artifact validator confirms both browser exhibits are present, checks the Fourfold Signal's cultural/keyboard affordances, and runs Node syntax checks on both inline scripts. Windows adapter fake-source workflow [#44](https://github.com/TrentBest/FSM_UserIO/actions/runs/47473013685) passed; its source and tests have not changed since. Browser acceptance and real-device loopback verification remain separate gates. The artifact validator confirms both browser exhibits are present, checks the Fourfold Signal's cultural/keyboard affordances, and runs Node syntax checks on both inline scripts. Windows adapter fake-source workflow [#44](https://github.com/TrentBest/FSM_UserIO/actions/runs/47473013685) passed; its source and tests have not changed since. Browser acceptance and real-device loopback verification remain separate gates. The artifact validator confirms both exhibits are present, checks the Fourfold Signal's core cultural/keyboard affordances, and runs Node syntax checks on both inline scripts. Windows adapter fake-source workflow [#44](https://github.com/TrentBest/FSM_UserIO/actions/runs/47473013685) passed; its source and tests have not changed since. Browser acceptance and real-device loopback verification remain separate gates.

## Acceptance record

- [x] Repository identity and technical authority are identified.
- [x] Existing demos and their limitations are distinguished.
- [x] Semantic domain and neighboring ownership boundaries are stated.
- [x] A repository-specific narrative premise and navigation model are proposed.
- [x] StoryBuilder's [destination roster](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_EXPERIENCE_ROSTER.md), [destination register](https://github.com/TrentBest/StoryBuilder/blob/development/site/destinations.json), and [coordination issue #21](https://github.com/TrentBest/StoryBuilder/issues/21) now record the destination and its evidence/limitations; broader continuity review remains ongoing.
- [x] A repository-specific opening and interaction instrument are implemented in `docs/interaction-observatory.html`; Pages artifact #115 validated the built exhibit; browser acceptance remains pending.
- [x] A playable source-to-semantic sequence exhibit is implemented in `docs/demos/fourfold-signal.html`; Pages artifact #115 validated its presence, cultural/keyboard affordances, and inline-script syntax; browser acceptance remains pending.
- [x] The development-source consumer sample is compiled and exercised against both the source project and generated CI package by core run #655; keyboard and voice-transcript fixtures converge on the same intent, and host feedback is produced without executing an operation.
- [ ] Skip, Replay, sound-off, reduced-motion, keyboard, and touch behavior are verified.
- [x] Core build/test/package run #655 passed on the exact candidate head; Windows adapter fake-source run #44 passed and adapter source/tests remain unchanged since.
- [ ] Real-device Windows loopback verification remains open.
- [x] Pages artifact run #118 passed for the current docs content; deployment was skipped.
- [ ] Owner authorizes any deployment; no deployment is implied by a passing build.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

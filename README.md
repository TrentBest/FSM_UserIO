<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# TheSingularityWorkshop.FSM_UserIO

[![Build](https://img.shields.io/github/actions/workflow/status/TrentBest/FSM_UserIO/build.yml?branch=development&style=flat-square&logo=github)](https://github.com/TrentBest/FSM_UserIO/actions/workflows/build.yml)
[![NuGet version](https://img.shields.io/nuget/v/TheSingularityWorkshop.FSM_UserIO?style=flat-square&logo=nuget&logoColor=white)](https://www.nuget.org/packages/TheSingularityWorkshop.FSM_UserIO)
[![NuGet downloads](https://img.shields.io/nuget/dt/TheSingularityWorkshop.FSM_UserIO?style=flat-square&logo=nuget&logoColor=white)](https://www.nuget.org/packages/TheSingularityWorkshop.FSM_UserIO)
[![Code coverage](https://codecov.io/gh/TrentBest/FSM_UserIO/graph/badge.svg)](https://codecov.io/gh/TrentBest/FSM_UserIO)
[![Last commit](https://img.shields.io/github/last-commit/TrentBest/FSM_UserIO/development?style=flat-square)](https://github.com/TrentBest/FSM_UserIO/commits/development)
[![License](https://img.shields.io/github/license/TrentBest/FSM_UserIO?style=flat-square)](LICENSE.txt)


[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/FSM_UserIO/actions/workflows/sith-policy.yml)

## Branch policy

This repository follows the two-branch Sith policy:

- **`development`** is the active integration branch for current source, dependency integration, builds, tests, and documentation.
- **`master`** is the release-aligned branch and preserves the last published/released state. It is not the place for ongoing development work.

Keep routine changes on `development`. Promotion to `master`, package publication, and external releases are separate governed actions. Site deployment, where configured, follows this repository's explicit workflow and does not change the roles of the two branches.
> **Platform-neutral semantic interaction contracts across participating forms.**

![FSM_UserIO semantic interaction domain map: implemented development-source contracts, the published Alpha 1 boundary, and neighboring ownership responsibilities](docs/assets/userio-domain-map.svg)

**[Explore the GitHub Pages site](https://trentbest.github.io/FSM_UserIO/)** — visitor introduction, use cases, interactive demonstrations, and developer learning paths  

**[Enter BLACKOUT PROTOCOL](https://trentbest.github.io/FSM_UserIO/demos/blackout-protocol.html)** — a cinematic WebGL first-person field experience for exploring semantic interaction, alternate input sources, and host authority (browser teaching model).

**[Create your own interaction](https://trentbest.github.io/FSM_UserIO/interaction-observatory.html#creator)** — compose a capability, observation, expression, and intent, then take away a generated C# starter (development-source scaffold).  

**[Source Convergence Lab](https://trentbest.github.io/FSM_UserIO/demos/source-convergence.html)** — emit keyboard, touch, voice-transcript, and accessibility-switch signals plus a planning-agent proposal; compare correlation IDs and see the host request clarification for the proposal.

**[First-person semantic navigation consumer](samples/FirstPersonInteractionHostSample/README.md)** — compile-verified keyboard/touch movement and pointer-look mapping, deterministic replay, and host-owned release/cancellation/focus-loss checks through FSM_UserIO.  
**[Compile-verified starter sample](samples/InteractionCreatorStarter/README.md)** — the default visitor-generated source compiled and ran against the development project in CI.

**[Windows microphone capture guide](docs/WINDOWS_MICROPHONE_CAPTURE.md)** — manual real-device verification for the separate WASAPI input adapter.  
**[Manifest-loaded host integration contract](docs/MANIFEST_HOST_INTEGRATION.md)** — shared semantic boundary and acceptance gates for AnyApp, WebApp, MyVR, ServerApp, and ConsoleApp
**[Spatial interaction adapter guidance](docs/SPATIAL_INTERACTION_GUIDANCE.md)** — why orbit, pan, zoom, and reset-view stay host-local, with a safe Mine Keeper mapping

**[GitHub Pages consumer guide: semantic input and AI-assisted experiences](docs/PAGES_CONSUMER_GUIDE.md)** — safe patterns for browser adapters, trusted hosts, assistant proposals, and cross-repository Pages integration  

**[StoryBuilder experience brief](docs/EXPERIENCE_BRIEF.md)** — the implemented Interaction Threshold destination, shared Workshop visitor journey, technical truth, and ownership boundaries

**[Gallery](docs/GALLERY.md)** — semantic maps, contract examples, and proposed executable traces

**[Start here: onboarding](docs/ONBOARDING.md)** — install the published package, run a working consumer, and distinguish released APIs from development-only contracts

**[Theory learning path](docs/THEORY/README.md)** — eight progressive chapters from semantic interaction fundamentals through a compiled source-to-host walkthrough, with evidence and limits

**[Audio Capture Lab](docs/demos/audio-capture-lab.html)** — interactive browser prototype for microphone/system-audio permissions, the green → magenta countdown → red recording border, capture, playback, and download. Requires HTTPS or localhost; source availability depends on browser and operating system.

**[Audio capture source contract](docs/AUDIO_CAPTURE_CONTRACT.md)** — source-neutral lifecycle states and transition rules.

**[Windows system-audio loopback decision](docs/WINDOWS_SYSTEM_AUDIO_LOOPBACK.md)** — adapter boundary, privacy constraints, lifecycle mapping, and verification gates.

**[Windows loopback sample](samples/WindowsLoopbackSample/README.md)** — runnable .NET 10 sample and real-device verification checklist.

**[Windows audio output adapter](docs/WINDOWS_AUDIO_OUTPUT.md)** — explicit endpoint selection, exact-format finite playback, and lifecycle limits on `development`.  

**[Audio Capture Lab verification guide](docs/demos/AUDIO_CAPTURE_TESTING.md)** — manual test matrix for normal capture, denial/cancellation, missing tracks, source loss, retries, and repeated sessions.

**[Runnable SemanticIntent host sample](samples/SemanticIntentHostSample/README.md)** — published Alpha 1 package, keyboard-to-intent mapping, and host-owned denial path.

User interaction is a capability boundary, not authority by itself. A host may collect input or present output while authorization and application decisions remain elsewhere.

```mermaid
flowchart TD
  U[User / external input] --> C[FSM_UserIO semantic interaction]
  C --> H[Host policy / FSM_Execution workflow execution]
  H --> O[Output / next interaction]
```

## 🟦 01 What

The current `development` source exposes platform-neutral semantic-interaction contracts for `SemanticIntent`, the `SemanticInteraction` envelope, descriptive capabilities, observations, expressions, opaque payloads, correlation context, and semantic feedback, plus an independent audio-capture source lifecycle contract for microphone and system audio. The audio status describes acquisition/readiness/capture states; it does not acquire devices or grant permission. The [API contract](docs/API_CONTRACTS.md) documents the invariants and non-guarantees of both areas. The published `0.1.0-alpha.1` package remains the earlier `SemanticIntent`-only baseline until a future release is explicitly authorized and published.

## 🟣 02 Why

Input and output are reusable capabilities, but capability must not be confused with authority. Separating the interaction contract from host policy makes it possible to change presentation without accidentally granting user-facing components permission to perform application actions.

## 🔺 03 How

Describe the interaction capability separately from platform-specific UI, then connect a suitable adapter or host. The package does not grant a capability permission to perform unrelated actions.

## 🟢 04 See it in a minute

Try the currently published Alpha 1 package in a clean .NET 10 console app. This demonstrates the API actually available from NuGet today; the expanded contracts are present in `development` source and will not be available to package consumers until a separately authorized release.

Create a console app and add the package:

```powershell
dotnet new console --framework net10.0
dotnet add package TheSingularityWorkshop.FSM_UserIO --version 0.1.0-alpha.1
```

Replace `Program.cs` with:

```csharp
using TheSingularityWorkshop.FSM_UserIO;

var intent = new SemanticIntent("open-settings");

Console.WriteLine(intent.Name);
Console.WriteLine(intent.ProtocolId is null ? "No protocol identity" : intent.ProtocolId);
```

Run it with `dotnet run`. Expected output:

```text
open-settings
No protocol identity
```

The optional `ProtocolId` is an association value; it does not authenticate the sender or authorize the requested action. See the [API contract](docs/API_CONTRACTS.md) for validation and equality behavior.

## 🟪 05 Documentation and theory

[The vision](#the-vision) · [Capability is the important abstraction](#capability-is-the-important-abstraction) · [Documentation](#documentation)

---

## Detailed guide

**The Singularity Workshop UserIO boundary: semantic interaction across forms, capabilities, observations, expression, and computation.**

FSM_UserIO is a platform-neutral semantic interaction boundary. It is not a human-input library, a game-engine input layer, or a GUI event abstraction.

The package begins from a more fundamental question:

> **What can the interacting form sense, express, or perform, and what semantic interaction does that capability produce?**

A human user is a central participant and may interact through a keyboard, controller, touch surface, gaze system, speech interface, or accessibility technology. A host may also deliberately map a robot, service, software process, or AI proposal into the same source-neutral semantic boundary. The common abstraction is not a particular device or a generic message bus; it is the **semantic interaction** that the application chooses to interpret.

## The vision

The Workshop does not want UserIO constrained by the conventions of Unity, WPF, Blazor, another game engine, or the human keyboard-and-mouse model.

Those are manifestations of computation.

FSM_UserIO sits at the semantic boundary beneath them:

```mermaid
flowchart TB
    A["ACTOR / FORM"] --> C["Capabilities"]
    C --> S["Sensing"]
    C --> E["Expression"]
    C --> X["Action"]
    S --> U["FSM_UserIO"]
    E --> U
    X --> U
    U --> P["Application policy"]
    P --> R["Execution"]
```

The upper limit is therefore not "what a human can do with a controller" or "what Unity exposes." The boundary is constrained by the capabilities that can be represented and by the computation that can process them.

## Why this package exists

A keyboard key, mouse movement, controller button, gaze event, voice utterance, or accessibility action is **not itself application meaning**. An AI assistant may suggest an action, but the person's response and the host's authorization remain separate.

It is an observation, expression, or proposal produced through some capability.

FSM_UserIO exists to carry the semantic interaction across that boundary without taking ownership of the source, the GUI, the datum, or execution.

```mermaid
flowchart LR
    O["Observation / expression"] --> U["FSM_UserIO"]
    U --> I["Semantic interaction"]
    I --> P["Policy / authorization / validation"]
    P --> E["Execution"]
    A["Actor / form"] -. capabilities .-> O
```

That gives the Workshop a stable separation:

| Concern | Owner |
|---|---|
| Actor/form and its real capabilities | originating system / application |
| Physical or software observation | source adapter |
| Semantic interaction | FSM_UserIO |
| Deterministic semantic identity | ProtocolAi |
| Structural composition | GrammarAi |
| Human-facing semantic presentation | GUI |
| Domain datum and domain meaning | application/domain |
| Policy, authorization, validation, execution | host/application |
| Runtime composition | FSM_COS |
| Native manifestation/rendering | platform-specific package |

## Capability is the important abstraction

Capability is broader than input.

A capability can describe what a form can **sense**, **express**, or **perform**.

Examples are intentionally illustrative rather than an ontology:

| Human interaction context | Possible modalities |
|---|---|
| Desktop application | keyboard, mouse, speech, gaze |
| Touch application | taps, gestures, voice, assistive switches |
| VR experience | controllers, hand tracking, gaze, voice |
| Accessibility interface | switches, gaze, speech, specialized controls |
| AI-assisted interface | human input, presented suggestions, human confirmation |
| Remote operator console | keyboard, touch, voice, accessible controls |

The point is **not** to encode these examples as a giant universal capability enum.

The point is to avoid making the application assume that every human user interacts through the same device or modality.

### Capability is not authority

A capability does not grant permission.

A person may be physically capable of requesting a destructive action. An AI assistant may suggest that action. A device may expose a control that expresses it. None of those facts authorizes the application to perform it.

Whether any of those interactions are meaningful, permitted, authorized, or executable belongs to application policy.

```mermaid
flowchart TB
    C["Capability"] --> O["Observation / expression"]
    O --> I["Semantic interaction"]
    I --> P["Policy / authorization / validation"]
    P --> E["Execution"]
    C -. "does not grant" .-> E
```

This separation is fundamental to the package.

## What FSM_UserIO is not

FSM_UserIO is deliberately **not**:

- a keyboard or mouse API;
- a controller abstraction;
- a WPF input framework;
- a Blazor event framework;
- a Unity input layer;
- a game-engine abstraction;
- a device SDK;
- a rendering system;
- a GUI widget library;
- an authorization system;
- an application command executor;
- a replacement for ProtocolAi or GrammarAi.

Those concerns may have adapters or bridge packages. They do not belong in the semantic core merely because one consumer happens to need them.

## Platform independence

Do **not** read "UserIO" as "human I/O."

The name describes the application boundary through which an interacting form reaches semantic interaction.

Likewise, do not assume that every platform needs a package named `WPF_IO`, `Blazor_IO`, or `Unity_IO`. A platform-specific adapter should exist only when a real shared contract justifies it.

```mermaid
flowchart TB
    W["WPF / Blazor / Unity / other platform"] --> N["Native observation or expression"]
    N --> A["Platform-specific adapter"]
    A --> U["FSM_UserIO"]
    U --> H["Application / host"]
```

If several platforms share a capability, the shared bridge belongs at the smallest boundary that actually owns that capability. This is the same minimum-intersection principle used elsewhere in the Workshop.

## The Workshop stack

FSM_UserIO does not replace the other Workshop packages. It gives them a clean boundary to meet at:

```mermaid
flowchart TB
    F["ACTOR / FORM"] --> C["Capabilities"]
    C --> A["Source / surface adapters"]
    A --> U["FSM_UserIO"]
    U --> P["ProtocolAi"]
    U --> G["GUI"]
    U --> S["Other surfaces"]
    P --> H["Host / Application"]
    G --> H
    S --> H
    H --> E["POLICY + EXECUTION"]
    E --> R["Computation"]
    R --> COS["FSM_COS"]
```

ProtocolAi can give application-owned symbols deterministic identity.

GrammarAi can describe how those identities are structurally composed.

GUI can mediate human-facing presentation and interaction with datum.

FSM_COS can compose runtime capabilities. FSM_Execution owns the authoritative workflow execution pipeline; FSM_UserIO supplies interaction primitives and does not schedule workflows or own run state. GUI is an optional presentation manifestation when the Hub chooses to present itself.

None of those relationships require FSM_UserIO to depend upward on them.

## Alpha 1

Alpha 1 deliberately starts with one semantic artifact:

```csharp
public sealed record SemanticIntent(string Name, ulong? ProtocolId = null);
```

This is intentionally small.

It establishes that an application-owned semantic interaction can have:

- a required application-defined name;
- an optional deterministic numeric identity;
- no embedded device type;
- no GUI type;
- no rendering type;
- no authorization policy;
- no execution behavior.

The package will grow only when a real boundary requires another contract and that contract can be demonstrated with tests and a consumer.

## Documentation

Start with:

- [Theory](docs/THEORY.md) — the conceptual boundary and capability model.
- [Interaction lifecycle](docs/INTERACTION_LIFECYCLE.md) — the path from observation to host policy, execution, and feedback.
- [API contracts](docs/API_CONTRACTS.md) — source contracts, validation rules, release availability, and explicit non-guarantees.
- [Gallery](docs/GALLERY.md) — semantic boundary diagrams and a tested-contract evidence trace.
- [Architecture](docs/ARCHITECTURE.md)
- [UML and source-documentation inventory](docs/UML/README.md) — required views, evidence scope, and current coverage gaps.
- [Development](docs/DEVELOPMENT.md) — contribution and design rules.
- [Roadmap](docs/ROADMAP.md) — deliberately staged API evolution.
- [Implementation roadmap](docs/IMPLEMENTATION_ROADMAP.md) — domain definition, open decisions, integration opportunities, and release checklist.
- [Release readiness checklist](docs/RELEASE_READINESS.md) — comprehensive release gate and final owner-approval criteria.
- [Alpha readiness](docs/ALPHA_READINESS.md) — the Alpha 1 release gate.
- [Alpha 2 readiness](docs/0.1.0-alpha.2-READINESS.md) — provisional next-release gates; the package version remains Alpha 1 until separately approved.
- [Domain completion criteria](docs/DOMAIN_COMPLETION_CRITERIA.md) — evidence required to call the package complete without inventing speculative API.
- [Integration walkthrough](docs/INTEGRATION_WALKTHROUGH.md) — runnable adapter → intent → host-decision example using the published Alpha 1 contract.
- [Runnable host sample](samples/SemanticIntentHostSample/README.md) — a build-verified console adapter and host-policy example using the published package.
- [Ownership matrix](docs/OWNERSHIP_MATRIX.md) — which package, adapter, or host owns each neighboring concern.
- [README badge audit](docs/BADGE_AUDIT.md) — badge order, branch alignment, applicability, and items not independently verified.

The documentation is part of the API. It exists to prevent future consumers from accidentally importing a game-engine or human-device interpretation into a package intended to remain computation-bound rather than platform-bound.

## NuGet publication

Alpha 1 (`0.1.0-alpha.1`) is published on NuGet; see the [package page](https://www.nuget.org/packages/TheSingularityWorkshop.FSM_UserIO/0.1.0-alpha.1).

Future publication is **hard-gated off** in the workflow with an explicit `&& false` condition. Ordinary pushes and pull requests build, test, measure coverage, package, and verify a clean consumer without publishing. A manual dispatch, a green CI run, or a package artifact is not publication authorization. Do not remove the hard gate unless Trent explicitly authorizes the release.

The release procedure is documented in the Workshop's [NuGet Publication Runbook](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/master/docs/RELEASING.md).

## License

MIT. See [LICENSE.txt](LICENSE.txt).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

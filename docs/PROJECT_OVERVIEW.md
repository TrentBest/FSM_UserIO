<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# Give your creations a way to come alive.

**Don't just read about interaction. Step into a world and make something happen.**

FSM_UserIO is The Singularity Workshop's source-neutral semantic interaction boundary. It helps applications separate *how a participating form interacts* from *what that interaction means*. Human operators are a central use case; a host may also map a robot, service, or AI proposal into the same boundary without turning UserIO into a generic message bus. The little habitat below is a living sandbox for that idea: move its service bot, operate the systems, and test the boundary between a request and permission.

Don't take our word for it. Try the interaction.

<p align="center">
  <a href="signal-frontier.html"><strong>Enter the Signal Frontier ↗</strong></a> ·
  <a href="interaction-observatory.html"><strong>Inspect the Observatory ↗</strong></a> ·
  <a href="demos/interaction-studio.html"><strong>Open Habitat 07 ↗</strong></a> ·
  <a href="demos/blackout-protocol.html"><strong>Enter BLACKOUT PROTOCOL ↗</strong></a> ·
  <a href="ONBOARDING.md"><strong>Build with UserIO</strong></a> ·
  <a href="https://github.com/TrentBest/FSM_UserIO"><strong>Explore the source</strong></a>
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/TheSingularityWorkshop.FSM_UserIO"><img src="https://img.shields.io/nuget/v/TheSingularityWorkshop.FSM_UserIO?style=flat-square&logo=nuget&logoColor=white" alt="NuGet version" /></a>
  <a href="https://github.com/TrentBest/FSM_UserIO/actions/workflows/build.yml"><img src="https://img.shields.io/github/actions/workflow/status/TrentBest/FSM_UserIO/build.yml?branch=development&style=flat-square&logo=github" alt="Build status" /></a>
  <a href="https://github.com/TrentBest/FSM_UserIO/blob/development/LICENSE.txt"><img src="https://img.shields.io/github/license/TrentBest/FSM_UserIO?style=flat-square" alt="MIT license" /></a>
</p>

---

## Enter Habitat 07

<iframe
  src="demos/interaction-studio.html"
  title="Habitat 07 interactive simulation: move a service bot, operate habitat systems, and test host authorization"
  width="100%"
  height="1120"
  loading="eager"
  style="border: 1px solid #34445f; border-radius: 18px; background: #080b17;"
  allow="clipboard-read; clipboard-write">
</iframe>

<p align="center"><strong>Begin with a short crew orientation, then take the first shift at a facility that needs a crew member. A staged solar-dust emergency introduces the coupled atmosphere, water-recovery, and thermal-control systems. The mission advances from monitoring to first response and stabilization without losing its objective during routine world updates. MICA-2 diagnoses and reports; you choose the repair priorities and express the maintenance intent. Repair the navigation beacon, operate systems through semantic intent, then test a destructive request and see the host refuse it.</strong></p>

Habitat 07 is a self-contained browser simulation—not the .NET package running in the browser. It is a facility-survival scenario: atmosphere, water recovery, and thermal control drift over time, and the visitor diagnoses conditions and chooses maintenance work to restore capacity. The navigation beacon remains a clear first objective. MICA-2 acts independently within its maintenance role; it does not impersonate the visitor. Accepted intent opens a functioning systems panel or performs a selected maintenance task, while a denied purge request leaves the simulation untouched. The voice path is explicitly simulated; it does not request microphone access. The companion console sample below exercises the actual published Alpha 1 API.

## Why this matters

Interfaces and devices change. Application meaning should not have to change with them.

- A key press is not inherently an instruction.
- A microphone stream is not inherently a command.
- A transcript is not a decision.
- An AI suggestion is not a person's intent or permission.
- A valid request is not authorization to execute it.

UserIO keeps semantic interaction separate from source acquisition, presentation, application policy, authorization, and execution. Human-facing presentation remains a GUI responsibility; machine telemetry and arbitrary agent messaging remain outside this boundary.

## What you can bring to life

| Your creation | The opportunity |
|---|---|
| Games, VR, and simulations | Let controllers, gestures, gaze, and other modalities reach shared application meaning |
| Desktop, web, and mobile apps | Keep framework-specific events out of domain decisions |
| Accessibility-first experiences | Offer alternative human interaction paths without multiplying application logic |
| Operator consoles and control systems | Separate operator requests from machine telemetry and control |
| Voice and multimodal interfaces | Keep capture, expression, semantic intent, and host decisions distinct |
| AI-assisted applications | Present suggestions to a person; preserve the person's response and host authorization as separate steps |

These are integration opportunities, not claims that the package ships every device adapter or framework.

## Put it into a real application

The published Alpha 1 package is deliberately small. It exposes `SemanticIntent`. The runnable consumer sample maps keyboard input to semantic intent and applies independent host policy: `open-settings` is accepted; `delete-account` is denied.

**[Run the published-package .NET sample](../samples/SemanticIntentHostSample/README.md)** · **[Follow the integration walkthrough](INTEGRATION_WALKTHROUGH.md)** · **[Install and build](ONBOARDING.md)**

The current `development` branch contains additional source-neutral contracts. They are development source, not part of the published Alpha 1 package. We keep that distinction explicit.

## More to explore

- **[The Signal Frontier](signal-frontier.html)** — an interactive orbital map of the participant-to-host semantic boundary, with evidence classifications and direct links into the technical exhibits.
- **[The Fourfold Signal](demos/fourfold-signal.html)** — play a four-signal sequence game whose alien civilization has built its customs around remembering and repeating patterns.
- **[Audio Capture Lab](demos/audio-capture-lab.html)** — a separate browser prototype for microphone and computer/tab-audio capture, permission paths, recording states, playback, and download.
- **[Use cases and integration patterns](USE_CASES.md)** — where the boundary helps and where it deliberately stops.
- **[Architecture](ARCHITECTURE.md)** and **[API contracts](API_CONTRACTS.md)** — responsibilities, invariants, and non-guarantees.
- **[Interaction lifecycle](INTERACTION_LIFECYCLE.md)** — from observation and expression to host handling.
- **[Theory learning path](THEORY/README.md)** — the conceptual foundations, with implementation evidence.
- **[Gallery](GALLERY.md)** — diagrams and contract examples.
- **[Roadmap](ROADMAP.md)** and **[contribution guide](DEVELOPMENT.md)** — help shape the boundary with a real integration scenario.

## How it fits into The Singularity Workshop

| Technology | Responsibility |
|---|---|
| **FSM_UserIO** | Source-neutral semantic interaction boundary |
| **ProtocolAi** | Deterministic identity for application vocabulary |
| **GrammarAi** | Reusable structure and composition |
| **GUI** | Human-facing presentation and interaction with application data |
| **FSM_API** | State-machine behavior |
| **FSM_COS** | Runtime composition and compute capabilities |
| **FSM_Execution** | Authoritative workflow execution where that runtime owns it |

UserIO does not become a generic agent-message bus, machine telemetry contract, authorization system, or workflow executor. The host/application retains domain meaning, validation, policy, authorization, and side effects. Device adapters own acquisition and conversion.

## Available today

**Published package:** `TheSingularityWorkshop.FSM_UserIO 0.1.0-alpha.1`, exposing the original `SemanticIntent` contract. [View on NuGet](https://www.nuget.org/packages/TheSingularityWorkshop.FSM_UserIO/0.1.0-alpha.1).

**Development source:** additional contracts for capabilities, observations, expressions, payloads, correlation context, feedback, and audio-capture status are present on [the development branch](https://github.com/TrentBest/FSM_UserIO/tree/development). They are not part of Alpha 1.

A development build or demonstration is not a published API. Package release and publication remain separately gated.

---

**Different ways to interact. Shared meaning. Your application stays in control.**

[The Singularity Workshop](https://github.com/TrentBest) · [FSM_UserIO source](https://github.com/TrentBest/FSM_UserIO) · [NuGet](https://www.nuget.org/packages/TheSingularityWorkshop.FSM_UserIO)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

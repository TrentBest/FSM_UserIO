<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# Interaction should outlive the interface.

**FSM_UserIO is the semantic interaction boundary for applications that need to understand more than clicks, keystrokes, and controller buttons.**

A person speaks. An eye tracker observes a gaze. A robot reports a sensor reading. An accessibility switch expresses a selection. An AI agent proposes an operation. These are different sources—and they can all participate in the same application-level interaction.

UserIO helps keep the meaning of that interaction independent from the device, platform, and presentation layer that produced it.

<p align="center">
  <a href="ONBOARDING.md"><strong>Get started</strong></a> ·
  <a href="USE_CASES.md"><strong>Explore what you can build</strong></a> ·
  <a href="demos/audio-capture-lab.html"><strong>Try the Audio Capture Lab</strong></a> ·
  <a href="https://github.com/TrentBest/FSM_UserIO"><strong>Explore the source</strong></a>
</p>

<p align="center">
  <a href="https://www.nuget.org/packages/TheSingularityWorkshop.FSM_UserIO"><img src="https://img.shields.io/nuget/v/TheSingularityWorkshop.FSM_UserIO?style=flat-square&logo=nuget&logoColor=white" alt="NuGet version" /></a>
  <a href="https://github.com/TrentBest/FSM_UserIO/actions/workflows/build.yml"><img src="https://img.shields.io/github/actions/workflow/status/TrentBest/FSM_UserIO/build.yml?branch=development&style=flat-square&logo=github" alt="Build status" /></a>
  <a href="https://github.com/TrentBest/FSM_UserIO/blob/development/LICENSE.txt"><img src="https://img.shields.io/github/license/TrentBest/FSM_UserIO?style=flat-square" alt="MIT license" /></a>
</p>

---

## The problem: interfaces change faster than meaning

Applications routinely confuse *how something was expressed* with *what it means*.

A button press is not inherently "approve." A microphone stream is not inherently a command. A robot sensor reading is not a decision. A model-generated proposal is not permission to act.

When application logic is coupled directly to a particular input device or UI framework, every new modality risks becoming another special case.

UserIO gives the Workshop a stable semantic boundary:

![FSM_UserIO semantic interaction domain map](assets/userio-domain-map.svg)

**The goal is not to make every device look alike. It is to let different sources express the same application meaning without forcing the application to care which source was used.**

## What can you build?

| If you're building… | UserIO helps you… |
|---|---|
| Desktop, web, or mobile applications | Separate application meaning from framework-specific events |
| Accessibility-first experiences | Let different interaction modalities reach the same semantic boundary |
| VR, games, and simulations | Keep interaction meaning separate from controllers, gestures, and engine-specific input |
| Robotics and embodied systems | Carry source-neutral observations and expressions from sensors and actuators |
| Voice and audio experiences | Keep capture-source lifecycle concepts separate from application decisions |
| AI-assisted applications | Carry a proposal as semantic interaction without treating model output as authorization |
| Distributed or automated software | Represent interaction values without assuming the source is a human or a physical device |

These are integration opportunities, not claims that UserIO ships every device adapter or application framework. See [Use cases and integration patterns](USE_CASES.md) for the boundaries and examples.

## Try something real

<box>
  <h3>Audio Capture Lab</h3>
  <p>Explore a browser-based microphone and computer/tab-audio capture prototype. Select sources, review the permission path, watch the ready → countdown → recording states, then play or download the locally captured result.</p>
  <p><a href="demos/audio-capture-lab.html"><strong>Open the interactive Audio Capture Lab →</strong></a></p>
  <p><em>Runs in a supported browser over HTTPS or localhost. The prototype keeps captured audio in the browser session; it does not upload it. This is a demonstration adapter, not a device API supplied by the UserIO core.</em></p>
</box>

### See the host make the decision

The published Alpha 1 consumer sample maps a keyboard key to a semantic intent and lets the host accept or deny it:

```text
Host accepted: open-settings
Host denied: delete-account
```

The important part is the denial: carrying an intent does not grant permission to execute it.

- [Run the published-package sample](../samples/SemanticIntentHostSample/README.md)
- [Follow the integration walkthrough](INTEGRATION_WALKTHROUGH.md)
- [Explore the Windows loopback sample](../samples/WindowsLoopbackSample/README.md)

## How UserIO fits into The Singularity Workshop

UserIO is deliberately a small, reusable boundary—not a framework that tries to own the whole application.

| Technology | What it contributes |
|---|---|
| **FSM_UserIO** | Source-neutral semantic interaction values and contracts |
| [ProtocolAi](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi) | Application vocabulary and deterministic protocol identity |
| [GrammarAi](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi) | Reusable structure and composition of semantic symbols |
| [GUI](https://github.com/TrentBest/TheSingularityWorkshop.GUI) | Human-facing presentation and interaction with application data |
| [FSM_API](https://github.com/TrentBest/FSM_API) | Finite-state-machine API for state-driven application behavior |
| [FSM_COS](https://github.com/TrentBest/FSM_COS) | Runtime composition and compute capabilities |
| [FSM_Execution](https://github.com/TrentBest/FSM_Execution) | Authoritative workflow execution where that runtime owns it |

The host/application remains responsible for domain meaning, validation, policy, authorization, and side effects. Native adapters own device-specific acquisition and conversion. Presentation is optional. UserIO does not depend upward on these technologies.

![Conceptual semantic boundary](assets/semantic-boundary.svg)

## Learn the model, then use the contracts

<box>
  <h3>01 · Understand the idea</h3>
  <p>Start with the <a href="THEORY/README.md">textbook-style theory path</a>: semantic interaction, actors and capabilities, observation and expression, then the distinction between capability and authority.</p>
</box>
<box>
  <h3>02 · Install and build</h3>
  <p>Follow <a href="ONBOARDING.md">Onboarding</a> to install the published package and run a clean consumer. The current quickstart targets .NET 10.</p>
</box>
<box>
  <h3>03 · Understand the boundary</h3>
  <p>Read the <a href="ARCHITECTURE.md">architecture</a>, <a href="API_CONTRACTS.md">API contracts</a>, and <a href="INTERACTION_LIFECYCLE.md">interaction lifecycle</a>.</p>
</box>
<box>
  <h3>04 · Explore the evidence</h3>
  <p>Visit the <a href="GALLERY.md">gallery</a> for diagrams and contract evidence. Each visual distinguishes conceptual architecture from implemented and tested behavior.</p>
</box>

## What is available today?

We keep release facts visible because trust matters more than impressive-looking diagrams.

<box>
  <h3>Published package</h3>
  <p><strong>TheSingularityWorkshop.FSM_UserIO 0.1.0-alpha.1</strong> is the current NuGet release. It exposes the original <code>SemanticIntent</code> contract.</p>
  <p><a href="https://www.nuget.org/packages/TheSingularityWorkshop.FSM_UserIO/0.1.0-alpha.1">View the published package →</a></p>
</box>
<box>
  <h3>Development source</h3>
  <p>The <code>development</code> branch contains additional source-neutral contracts for capabilities, observations, expressions, payloads, correlation context, feedback, and audio-capture status. They are not part of the published Alpha 1 package.</p>
  <p><a href="https://github.com/TrentBest/FSM_UserIO/tree/development">Inspect development source →</a></p>
</box>

A development build, sample, or diagram is not a published API. A future package release requires its own review and explicit authorization. NuGet publication remains gated off.

## Help shape the interaction boundary

The best abstractions come from real consumers. If you're building an adapter, accessibility experience, robot, simulation, AI-assisted application, or another interaction surface, bring the concrete scenario.

- [Open an issue or propose an integration](https://github.com/TrentBest/FSM_UserIO/issues)
- [Read the contribution guide](DEVELOPMENT.md)
- [Review the roadmap and open domain questions](ROADMAP.md)
- [Browse the source and tests](https://github.com/TrentBest/FSM_UserIO)

**Different forms. Different modalities. Shared meaning. Clear authority boundaries.**

---

[The Singularity Workshop](https://github.com/TrentBest) · [FSM_UserIO source](https://github.com/TrentBest/FSM_UserIO) · [NuGet](https://www.nuget.org/packages/TheSingularityWorkshop.FSM_UserIO)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# What can you build with FSM_UserIO?

FSM_UserIO is useful when an application needs to preserve **what a person's interaction means** while allowing the way it is produced or presented to change.

The examples below are integration patterns. They describe where the semantic boundary helps; they do not imply that the core package includes a browser API, a native device SDK, a speech recognizer, a GUI framework, or an authorization engine.

## One meaning, many sources

Imagine an application action named `open-settings`.

A keyboard shortcut, touch target, voice interface, gaze interaction, or accessibility switch could each be translated by its owning adapter into the same application-defined intent.

```text
keyboard shortcut ─┐
touch interaction ─┤
voice interface ───┤
gaze / switch ─────┼──> "open-settings" ──> host policy
AI proposal ───────┤
gaze / switch ─────┘
```

The host decides whether the intent is valid and permitted. The source does not get to make that decision merely by producing an interaction.

## Explore by application

### Accessible applications

Different people and contexts may call for different interaction modalities. A switch, keyboard, gaze system, or speech interface can be adapted to the same semantic operation without making the domain layer depend on each modality.

**Boundary:** the accessibility technology owns acquisition and modality-specific behavior; the application owns interpretation and policy; UserIO carries the semantic values.

### Virtual reality, games, and simulations

A controller trigger, hand pose, gaze selection, or contextual interaction can express an application-owned intent. The game or simulation can evolve its input hardware without rewriting the meaning of every action.

**Boundary:** the engine and input adapter own tracking and device events. UserIO does not become a Unity or Unreal input package, and it does not decide whether an in-world action is allowed.

### Operator consoles and control systems

A human operator may use a keyboard, touch panel, voice interface, or accessibility device to interact with a control application. UserIO helps keep the operator's semantic input separate from telemetry, hardware state, and machine-control implementation.

**Boundary:** device telemetry and control protocols belong to their owning systems. UserIO carries the human-facing interaction; the host retains validation, authorization, and control decisions.

### Voice and audio interaction

Audio capture, transcription, interpretation, and application intent are different stages. The Audio Capture Lab demonstrates a browser-side source-acquisition experience, while the source-neutral audio contract describes capture-source status separately from any particular browser or operating system.

**Try it:** [Audio Capture Lab](demos/audio-capture-lab.html) · [Audio capture contract](AUDIO_CAPTURE_CONTRACT.md) · [Windows loopback decision](WINDOWS_SYSTEM_AUDIO_LOOPBACK.md)

**Boundary:** browser/OS APIs and native adapters acquire audio; a recognizer or host interprets it; UserIO does not ship speech recognition or grant permission to act on a transcript.

### AI-assisted interfaces

An AI assistant can help a person discover options, explain controls, summarize information, or prepare a suggested action. UserIO remains the human interaction boundary: the person's response is not confused with the assistant's suggestion, and neither is confused with host authorization.

**Boundary:** the AI system owns its suggestions; the host owns validation, trust, policy, authorization, and execution. A protocol identifier is not authentication.

### Multimodal applications

A person may move between keyboard, touch, voice, gaze, and accessibility modalities during one application session. Keeping the semantic operation stable means the application does not need a different domain action for every input device. Output and feedback can likewise be presented through the surface appropriate to the user and context.

**Boundary:** each presentation surface owns its rendering and delivery behavior. UserIO does not define a GUI, transport protocol, or device SDK.

## The Workshop stack: who owns what?

| Concern | Owning technology or layer |
|---|---|
| Semantic interaction values | FSM_UserIO |
| Deterministic application vocabulary identity | ProtocolAi |
| Structural composition of symbols | [GrammarAi](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi) |
| Human-facing presentation | [GUI](https://github.com/TrentBest/TheSingularityWorkshop.GUI) |
| State-machine application behavior | [FSM_API](https://github.com/TrentBest/FSM_API) |
| Runtime composition | [FSM_COS](https://github.com/TrentBest/FSM_COS) |
| Authoritative Hub workflow execution | [FSM_Execution](https://github.com/TrentBest/FSM_Execution) |
| Human input acquisition and native events | Platform/source adapter |
| Domain meaning, policy, authorization, side effects | Host/application |

These are ownership boundaries, not a mandatory dependency chain. FSM_UserIO is the human-facing input/output boundary. It does not become an autonomous-agent messaging API, machine-telemetry contract, or workflow executor. It currently has no runtime package dependencies and must remain usable without the rest of the Workshop stack.

## Start building

1. [Install the published Alpha 1 package](ONBOARDING.md). It currently exposes `SemanticIntent`.
2. [Run the host sample](../samples/SemanticIntentHostSample/README.md) to see a source-specific event mapped to an intent and accepted or denied by host policy.
3. [Read the API contracts](API_CONTRACTS.md) before relying on development-source types.
4. [Explore the gallery](GALLERY.md) and [theory learning path](THEORY/README.md).
5. [Open an issue](https://github.com/TrentBest/FSM_UserIO/issues) with a real adapter or consumer scenario.

## A design test

When considering a new contract or adapter, ask:

- Is this a source-neutral semantic value, or does it belong to a particular device/platform?
- Does it preserve the difference between observation, expression, and intent?
- Does it accidentally imply trust, permission, or execution?
- Is there a real consumer and a testable behavior?
- Can the host remain in control of policy and side effects?

If the answer reveals a platform-specific concern, keep it in an adapter. If it grants authority or performs a domain action, keep it in the host. The semantic core should remain the smallest stable boundary shared by real consumers.

---

[Onboarding](ONBOARDING.md) · [Architecture](ARCHITECTURE.md) · [API contracts](API_CONTRACTS.md) · [Roadmap](ROADMAP.md)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

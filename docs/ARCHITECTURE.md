<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# Architecture

## Boundary statement

**FSM_UserIO is the platform-neutral semantic interaction boundary between a participating form—human or computational—and application-owned meaning.**

It is not a device framework, GUI framework, rendering framework, authorization framework, or execution framework.

The core should remain usable by any computational environment capable of producing or consuming semantic interaction.

## Ownership

| Boundary | Responsibility |
|---|---|
| Actor / form | Possesses or is granted capabilities in a particular context |
| Capability layer | Describes what the form can sense, express, or perform |
| Source / surface adapter | Converts a physical or software manifestation into an application-facing observation/expression |
| FSM_UserIO | Carries semantic interaction |
| ProtocolAi | Gives application-owned symbols deterministic identity |
| GrammarAi | Describes structure between protocol identities |
| GUI | Presents and mediates human-facing interaction with datum |
| Domain | Owns datum and domain meaning |
| Host | Applies policy, authorization, validation, and delegates execution to the owning runtime |
| FSM_Execution / Hub host | Owns the authoritative Hub workflow execution pipeline and run state |
| FSM_COS | Composes runtime capabilities; it is not a substitute for FSM_Execution's Hub workflow lifecycle |
| Platform / renderer | Provides native manifestation |

## Explore the architecture\n\nThe [Signal Frontier](signal-frontier.html) presents this responsibility model as a selectable orbital map. It is a browser-side explanation of the documented architecture, not a live trace of runtime execution.\n\n## The architectural flow

```text
                    ACTOR / FORM
                         |
                    capabilities
                         |
             +-----------+-----------+
             |           |           |
          sensing     expression   action
             |           |           |
             +-----------+-----------+
                         |
              source / surface adapter
                         |
                         v
                  FSM_UserIO
                         |
                 semantic interaction
                         |
          +--------------+--------------+
          |              |              |
          v              v              v
      ProtocolAi        GUI       other surfaces
          |              |
          +--------------+--------------+
                         |
                         v
                 host / application
                         |
              policy / authorization
                         |
                         v
              FSM_Execution / Hub workflow run
                         |
                         v
                    computation
```

The arrows describe responsibility and information flow. They do not imply direct package references.

## Dependency direction

The semantic architecture can be represented as:

```text
platform / source adapters
          |
          v
     FSM_UserIO
          |
          +----> ProtocolAi association
          |
          +----> GUI consumption
          |
          +----> other application surfaces
          |
          v
       host policy
          |
          v
  FSM_Execution / Hub workflow
          |
          v
       execution
```

The platform-neutral core project (`TheSingularityWorkshop.FSM_UserIO.csproj`) has **no runtime package dependencies**. That is intentional: ProtocolAi, GUI, FSM_COS, and FSM_Execution may consume or associate with UserIO concepts without the core depending upward on them. FSM_Execution owns Hub workflow execution; GUI is optional.

The repository also contains an explicitly separate Windows adapter project, `src/FSM_UserIO.WindowsAudio`. It targets `net10.0-windows` and references NAudio 2.2.1 to implement WASAPI system-audio loopback. That dependency belongs to the adapter only; it does not enter the platform-neutral core project or its NuGet dependency graph. The adapter has a dedicated Windows CI workflow and deterministic fake-capture tests.

## Participating form and interaction source

A participant at this boundary may be a person, robot, virtual entity, AI agent, remote operator, or software process. Its form is the modality or mechanism through which it senses, expresses, or requests action in a particular application context: keyboard, touch, speech, gaze, switch access, controller, service event, agent proposal, or another hardware/software surface.

A participant may move between forms without changing the application meaning of an interaction. A platform adapter or host mapping translates source-specific events into source-neutral UserIO values; the host interprets those values in the active application context.

A device, service, AI model, or software process can itself be an interaction participant when the host deliberately maps its output into a semantic observation, expression, or proposal. This does not make UserIO a generic message bus: raw telemetry, arbitrary agent-to-agent messaging, transport, identity/trust, and delivery guarantees remain with their owning contracts. An AI suggestion presented to a person is not that person's intent; it remains a separate proposal until the host's application policy interprets or accepts it.

FSM_UserIO does not define a universal participant, person, identity, account, or device hierarchy.

## Capability

A capability describes an interaction a participating form can support in a given application context: receiving information, expressing a value or request, or asking the application to perform an action.

Capability is intentionally contextual. A touch surface may expose controls that a voice interface does not; an accessibility switch may provide an alternate way to express the same application intent. A form's ability to express an action request does not mean the application is authorized to perform it.

Device and AI-tool capabilities belong to the systems that own those devices and tools. A host may project a selected capability into UserIO as a descriptive value; that value is not a grant of permission or evidence of a person's authorization.

Therefore capability must remain distinct from policy.

## Observation and expression

A source adapter or host mapping may translate a human or computational participant's event into a source-neutral representation. The host decides whether that representation is an observation, proposal, or application-owned intent; UserIO does not infer meaning from the source.

Examples include:

```text
keyboard selection       -> human expression
gaze selection           -> human expression
spoken request           -> human expression
AI suggestion displayed  -> presentation to the person
person confirms          -> human expression
machine telemetry        -> separate machine-data contract unless deliberately mapped as interaction evidence
```

These examples illustrate the boundary. The current `development` source now provides source-neutral contracts for capability descriptions, observations, expressions, opaque payloads, intent, correlation context, and feedback. They still do not define actor hierarchies or source-specific APIs.

## Semantic interaction

FSM_UserIO is the semantic middle.

Its responsibility is to preserve application-owned interaction meaning without importing the implementation details of the source.

The original Alpha 1 artifact is:

```csharp
public sealed record SemanticIntent(string Name, ulong? ProtocolId = null);
```

The optional numeric identity allows an application to associate the intent with a protocol symbol without requiring a ProtocolAi package reference. The expanded contracts are documented in [API Contracts](API_CONTRACTS.md); they carry values and metadata, not policy or authority.

## Platform adapters

Platform adapters are separate from the semantic core. They own native device, browser, operating-system, and framework types, then translate their supported source events into the source-neutral contracts.

**One concrete adapter exists today:** `src/FSM_UserIO.WindowsAudio` is a Windows-targeted system-output loopback adapter using WASAPI through NAudio. It captures system playback; it is not a general microphone, mixing, GUI, or human-input adapter. Its implementation boundary and remaining hardware checks are recorded in [Windows System Audio Loopback](WINDOWS_SYSTEM_AUDIO_LOOPBACK.md).

WPF, Blazor, Unity, and other human-facing UI adapters are not currently implemented merely because those frameworks expose input events.

```text
Windows WASAPI / NAudio             WPF / Blazor / Unity / other form
          |                                      |
   Windows audio adapter                future/local UI adapter
          |                                      |
          +------------------+-------------------+
                             |
                             v
                         FSM_UserIO
```

The adapter owns platform types and acquisition lifecycle.

FSM_UserIO core owns semantic interaction.

This keeps the core independent of game engines, desktop/web UI frameworks, and device SDKs.

### Do we need WPF_IO or Blazor_IO?

Not automatically.

A package should be created when a concrete shared contract exists, not because a platform name can be appended to `IO`.

There are at least three legitimate outcomes:

1. a platform adapter is useful and deserves its own package;
2. several platforms share a capability, so a capability bridge is more appropriate;
3. no reusable package boundary exists yet, so the application keeps the adapter local.

The architecture deliberately leaves that choice open until evidence exists.

## Capability bridges

If multiple platforms or forms share a semantic capability, the shared behavior should live at the smallest useful bridge.

```text
              FSM_UserIO
                   |
          +--------+--------+
          |                 |
     shared capability   platform-specific
          |                 |
       bridge        native extension
       /   \
    WPF     Blazor
```

This prevents the core from accumulating unrelated platform assumptions.

## Authority boundary

The following are separate concepts:

```text
capability != observation != intent != authority != execution
```

A form may be capable of an action.

A source may report an observation.

FSM_UserIO may carry an intent.

The host may reject it.

Only the host/application execution boundary decides what actually happens.

## Explicit non-ownership

FSM_UserIO does not own:

- Hub workflow scheduling, workflow lifecycle, or run state (FSM_Execution owns that pipeline);
- the actor/form;
- physical devices;
- device discovery;
- WPF APIs;
- Blazor APIs;
- Unity APIs;
- rendering;
- GUI widgets;
- application datum;
- authorization;
- policy;
- command execution;
- network transport;
- runtime composition.

These remain outside UserIO. A descriptive contract may name a capability or carry a proposal, but it must not implement devices, rendering, datum, authorization, policy, execution, transport, or runtime composition.

## Alpha design discipline

Before adding a contract, demonstrate:

1. a real semantic boundary that needs it;
2. at least one consumer;
3. an ownership statement;
4. platform-neutral semantics;
5. tests that can run without the physical source;
6. a reason the concept belongs in the core rather than a bridge or host.

This is how the package can remain small while supporting a very large computational design space.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# 02 — Actors, Forms, and Contextual Capabilities

## 1. Intuition: the participant is not the device

Imagine a person using a voice interface on a phone, then continuing the same task with a keyboard on a desktop. The participant has not changed, but the form through which the interaction is expressed has.

The same person might use gaze, a switch device, a game controller, or a touch surface. These are different manifestations of human interaction, not different users. The application should be able to preserve the meaning of the person's request as the modality changes.

An AI assistant may suggest an edit or recommend an operation. That suggestion is not the person's expression, intent, or authorization. It becomes a human interaction only when the person responds through a human-facing form.

The useful questions are:

- **Actor:** which participating entity or system is involved?
- **Form:** through what representation or interface is it participating here?
- **Capability:** what can that form sense, express, or perform in this context?
- **Manifestation:** which physical, virtual, or software mechanism makes that capability available?

These are related concepts, not interchangeable names for a device.

## 2. Theory: actor, form, capability, manifestation

At the UserIO boundary, the **participant** is the person whose interaction the application is receiving or presenting. A **form** is the human-facing modality or interface through which that person participates. One person can use several forms in the same session; a keyboard, voice interface, gaze system, and accessibility switch can all express the same application-owned meaning.

A device, AI model, or software service may be a source of data or a provider of suggestions, but it is not the human participant. Those systems retain their own interfaces and contracts.

A **capability** describes what a human-facing form supports:

- **Observe:** present information to the person.
- **Express:** let the person communicate a value, choice, or request.
- **Act:** let the person request an application action.

Here, `Act` describes the interaction the form can express. It does not mean that the form itself executes the operation or that the host must authorize it.

A **manifestation** is the mechanism that realizes a human-facing capability: a keyboard, touch display, microphone, gaze tracker, controller, browser surface, or accessibility switch. A sensor or AI service may provide supporting data, but it is not itself a human interaction form.

Capability is always conditional in practice. A camera may be present but unavailable; a microphone may be disconnected; an API may be reachable only in a particular session; a robot arm may be mechanically capable of movement while the environment makes movement unsafe. A capability description is therefore not a promise of present availability unless the owning system has separately established that fact.

And capability is not authority. “Can perform” does not mean “may perform now.” The host remains responsible for policy, authorization, validation, and execution.

## 3. Model: the same actor can have several forms

The following is a conceptual model, not a class diagram of public FSM_UserIO types. It shows one person changing interaction forms:

```mermaid
flowchart TD
    A[Actor / participating system] --> F1[Form A: voice surface]
    A --> F2[Form B: keyboard surface]
    A --> F3[Form C: accessibility surface]
    F1 --> C1[Express: propose a semantic value]
    F2 --> C2[Express: select or confirm]
    F3 --> C3[Express: select or confirm]
    F1 --> M1[Microphone and speech adapter]
    F2 --> M2[Keyboard and host adapter]
    F3 --> M3[Switch device and host adapter]
    C1 --> H[Host interpretation and policy]
    C2 --> H
    C3 --> H
```

This picture deliberately does not say that FSM_UserIO creates actors, registers forms, discovers devices, negotiates capabilities, or binds manifestations. Those responsibilities remain with the source system, platform adapter, and host.

The model helps prevent two common mistakes:

1. **Device identity becomes actor identity.** Replacing a keyboard with speech should not require inventing a new application participant if the actor and relevant context are unchanged.
2. **Capability becomes permission.** Listing an actuator or an “Act” capability must not bypass host policy or environmental checks.

## 4. Implementation: what the current contracts represent

The current `development` source provides this capability value:

```csharp
public sealed record InteractionCapability(string Name, InteractionMode Mode);

public enum InteractionMode
{
    Observe = 0,
    Express = 1,
    Act = 2
}
```

The contract is intentionally small:

- `Name` is a required, non-whitespace, application-defined label and is preserved as supplied.
- `Mode` must be a defined enum value.
- `Observe`, `Express`, and `Act` describe the interaction direction.
- `Act` explicitly does not imply application authorization.

The current source also provides `InteractionContext`:

```csharp
public sealed record InteractionContext(
    Guid CorrelationId,
    string? ParticipantId = null,
    Guid? SessionId = null);
```

It carries a required non-empty correlation identifier and optional application-defined participant and session labels. It does not create an actor or form, authenticate a participant, manage a session, or establish a relationship between a capability and a device.

That distinction matters: **FSM_UserIO does not currently expose an Actor class, a Form class, a capability registry, a device model, or a capability-negotiation protocol.** Actor and form are domain concepts used to reason about the boundary. The implemented contracts carry a named capability and optional correlation context; they do not implement the whole conceptual model.

The following is illustrative host-owned pseudocode, not a UserIO API:

```csharp
// Pseudocode: the host owns actor/form records and capability discovery.
var form = host.ResolveActiveForm(actorId, sessionId);

if (form.Capabilities.Contains("camera.observe"))
{
    // Availability is checked by the platform adapter.
    var observation = cameraAdapter.TryObserve();

    if (observation is not null)
        host.Interpret(observation, form.Context);
}
```

The host must still decide whether the observation is relevant, whether its source is trusted, and what application meaning—if any—follows.

The published NuGet package `0.1.0-alpha.1` remains the earlier `SemanticIntent`-only API. `InteractionCapability` and `InteractionContext` are current development-source contracts, not APIs available to Alpha 1 package consumers.

## 5. Evidence and limits

The following tests exercise the implemented value contracts:

| Claim | Evidence | Limit |
|---|---|---|
| Each defined interaction mode is accepted and preserved | `Capability_preserves_name_and_defined_mode` in [SemanticInteractionTests.cs](../../tests/FSM_UserIO.Tests/SemanticInteractionTests.cs) | Does not discover a device or prove that the capability is currently available |
| Missing or whitespace-only capability names are rejected | `Capability_rejects_invalid_name` | Does not define a universal capability vocabulary |
| Undefined interaction modes are rejected | `Capability_rejects_undefined_mode` | Does not validate whether a named capability is truthful |
| Participant and session labels can be carried as optional context | `Context_allows_optional_participant_and_session_metadata`, `Context_defaults_optional_metadata_to_null` | Does not authenticate the participant or manage the session |
| Empty correlation/session identifiers and blank participant labels are rejected | `Context_rejects_empty_correlation_and_blank_participant` | Does not provide correlation storage, ordering, or lifecycle |

These are constructor and value-contract tests. They do not establish hardware discovery, capability negotiation, device availability, participant authentication, authorization, or execution.

For the exact constructor rules and non-guarantees, see [API Contracts](../API_CONTRACTS.md). For responsibility ownership across the full lifecycle, see [Interaction Lifecycle](../INTERACTION_LIFECYCLE.md).

## 6. Apply it

A person controls a robot through a browser. The robot also has local sensors and an autonomous software process.

1. Who is the human participant at the UserIO boundary?
2. Is the browser a form or the participant?
3. Does the robot's gripper being present mean the person is allowed to use it?
4. Which system should determine whether a proposed movement is safe and permitted?
5. Does an `InteractionContext.ParticipantId` prove that the message came from that participant?

**Review answers**

- The remote operator is the actor in this example; the browser is one manifestation/form through which the operator participates.
- No. The gripper's capability is not permission to use it.
- No. A connection ending is an observation about that manifestation, not proof that the actor ceased to exist.
- The host/application and its safety and authorization boundaries decide whether movement may proceed.
- No. The participant ID is an application-defined label carried in context, not authenticated identity.

The design rule is to model actors and forms where the host needs them, describe capabilities without turning them into authority, and keep platform mechanics outside the semantic core.

---

**Next:** [03 — Observation, Expression, Interpretation, and Intent](03-OBSERVATION-EXPRESSION-INTERPRETATION-INTENT.md) will separate what a source reports from what an application decides it means.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

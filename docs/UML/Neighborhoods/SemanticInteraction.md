<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Class neighborhood: SemanticInteraction

**Evidence class:** source-derived relationship view with human-authored explanation.  
**Source:** [SemanticInteraction.cs](../../../SemanticInteraction.cs)  
**Tests:** [SemanticInteractionTests.cs](../../../tests/FSM_UserIO.Tests/SemanticInteractionTests.cs)

## Responsibility

`SemanticInteraction` is the immutable envelope a host can receive after source-specific interpretation has produced an application-owned `SemanticIntent`. It requires an intent and correlation context; observation, expression, and opaque payload are optional. It is a value carrier, not an event bus, input listener, queue, dispatcher, policy engine, or command executor.

## Neighborhood

```mermaid
classDiagram
  class SemanticInteraction {
    +SemanticIntent Intent
    +InteractionContext Context
    +SemanticObservation Observation
    +SemanticExpression Expression
    +SemanticPayload Payload
  }
  class SemanticIntent {
    +string Name
    +ulong? ProtocolId
  }
  class InteractionContext {
    +Guid CorrelationId
    +string ParticipantId
    +Guid? SessionId
  }
  class SemanticObservation {
    +string Name
    +DateTimeOffset ObservedAt
    +string Source
    +double? Confidence
  }
  class SemanticExpression {
    +string Name
    +DateTimeOffset ExpressedAt
    +string Source
  }
  class SemanticPayload {
    +string MediaType
    +string Schema
    +ReadOnlyMemory~byte~ Data
  }
  SemanticInteraction --> SemanticIntent : required
  SemanticInteraction --> InteractionContext : required
  SemanticInteraction o--> SemanticObservation : optional
  SemanticInteraction o--> SemanticExpression : optional
  SemanticInteraction o--> SemanticPayload : optional
```

## Constructor and invariants

- `Intent` and `Context` reject null with `ArgumentNullException`.
- Optional evidence and payload values may be absent.
- Record equality composes equality of the supplied member values.
- The envelope does not validate whether the intent is meaningful in a domain, whether the source evidence is trustworthy, or whether an action is authorized.
- The envelope does not own correlation-ID generation, event ordering, delivery, persistence, retry, or replay.

## Test trace

| Behavior | Test |
|---|---|
| Required intent/context | `Semantic_interaction_requires_intent_and_context` |
| Carries all optional source evidence | `Semantic_interaction_groups_intent_context_and_optional_source_evidence` |
| Optional fields may be absent | `Semantic_interaction_allows_intent_and_context_without_source_details` |
| Value equality and hash consistency | `Semantic_interaction_has_value_equality` |

The linked tests establish these constructor/value semantics only. They do not execute a host action or prove a runtime integration.

## Related contracts

- [API contracts](../../API_CONTRACTS.md)
- [Interaction lifecycle](../../INTERACTION_LIFECYCLE.md)
- [Public contract → source → test traceability](../../TEST_TRACEABILITY.md)
- [UML inventory](../README.md)

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

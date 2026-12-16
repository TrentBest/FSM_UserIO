<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# 08 — Trace an Interaction from Source to Host Decision

## 1. Intuition: follow one request without skipping ownership

A keyboard press and a voice transcript can express the same application meaning, while a software-agent proposal may carry that same candidate intent without becoming an accepted human request. The point of a source-neutral contract is not to pretend that the sources are identical or equally trusted. It is to preserve their distinct evidence while allowing the host to interpret them under its own policy.

This chapter follows the runnable development-source sample. It is deliberately explicit about what the sample executes—and what it does not.

## 2. Theory: the host performs the semantic conversion

The source adapter knows the native input. The host/application owns the vocabulary that maps that input to an intent. FSM_UserIO carries the resulting values and their correlation context. Host policy decides whether to accept the interaction. A separate execution owner would perform any domain operation.

```text
keyboard fixture ----+
                     |
voice transcript ----+--> host adapter / mapping --> SemanticInteraction
                     |                                  |
planning-agent ------+                                  v
                                                 host policy function
                                                /      |       \
                                          accepted  rejected  clarify
                                             |        |          |
                                          feedback feedback   feedback

No domain operation is executed by this sample.
```

## 3. Model: preserve source evidence while converging on intent

The development sample creates four interactions:

- A keyboard fixture for `Enter` produces observation `key.enter`, expression `Enter`, and intent `confirm-order`.
- A voice-transcript fixture for `confirm order` produces observation `speech.transcript-available`, expression `confirm order`, and the same intent `confirm-order`.
- A keyboard fixture for `Delete` produces `delete-order`, which the sample's host policy rejects.
- A planning-agent fixture proposes `confirm-order` with a distinct `proposal:` expression and participant label. The host returns `ClarificationRequired`; the proposal is not promoted to an accepted request.

Each interaction retains its own source label and correlation ID. The agent source label is descriptive metadata, not authenticated identity; the sample's clarification rule is host-owned policy.

## 4. Implementation: the compiled consumer path

Run from the repository root:

```sh
dotnet run --project samples/SemanticInteractionHostSample/SemanticInteractionHostSample.csproj
dotnet run --project samples/SemanticInteractionHostSample/SemanticInteractionHostSample.csproj -- --self-test
```

The sample uses a project reference to the current development source. Its `FromKeyboard` and `FromVoice` functions are sample-owned adapters. `CreateInteraction` constructs:

- `SemanticIntent` — the host-selected application meaning;
- `InteractionContext` — a new correlation ID and sample participant label;
- `SemanticObservation` — the source-specific report and producer timestamp;
- `SemanticExpression` — the source proposal before interpretation;
- `SemanticPayload` — opaque UTF-8 bytes with sample-owned media/schema labels.

The sample's `HostPolicy` accepts the human keyboard/voice `confirm-order` fixtures, rejects `delete-order`, and requests clarification for the agent proposal, returning `SemanticFeedback` for each. It prints the decision. It does not invoke an order service, delete an order, infer an AI proposal, authenticate a participant, or perform another domain side effect.

The separate [Interaction Creator Starter](../../samples/InteractionCreatorStarter/README.md) demonstrates the default C# scaffold produced by the visitor workshop. It compiles against development source, but it is a starter, not a production adapter or policy implementation.

## 5. Published package versus development source

The published NuGet package `0.1.0-alpha.1` contains only `SemanticIntent`. It does not expose `InteractionCapability`, `SemanticInteraction`, `SemanticObservation`, `SemanticExpression`, `InteractionContext`, `SemanticPayload`, `SemanticFeedback`, or the audio-source status contracts.

The development-source sample cannot be described as a consumer of the published Alpha 1 package. The repository's separate [Alpha 1 host sample](../../samples/SemanticIntentHostSample/README.md) is the runnable package-consumer example for that published API.

## 6. Evidence and limits

- [Development sample source](../../samples/SemanticInteractionHostSample/Program.cs) is the authoritative worked example.
- [Semantic interaction tests](../../tests/FSM_UserIO.Tests/SemanticInteractionTests.cs) exercise constructor invariants, equality, and payload ownership.
- [Core CI](https://github.com/TrentBest/FSM_UserIO/actions/workflows/build.yml) builds and runs the source sample and verifies a packed CI package consumer.
- [Domain completion criteria](../DOMAIN_COMPLETION_CRITERIA.md) records what exact-head CI proves and which release gates remain.

The sample is deterministic fixture-driven host code. It does not capture a real keyboard device, record a microphone, call a speech recognizer, run a model, authenticate a participant, authorize a real operation, or execute a domain effect. The voice path is a transcript fixture, and the agent path is a synthetic proposal, not a live AI integration.

## 7. Apply it

1. Why do the keyboard and transcript fixture retain different observations if they converge on one intent?
2. Who chooses that both sources mean `confirm-order`?
3. What does the correlation ID allow the host to associate?
4. Why does `Accepted` feedback not mean an order was submitted?
5. Which sample should a developer use to understand the published Alpha 1 package?

**Review answers**

- Source evidence remains distinct even when application meaning converges.
- The host/application owns the mapping and vocabulary.
- The host can associate related values with the interaction; UserIO does not create a session or distributed trace.
- Feedback is a report that the host accepted the interaction for further handling; the sample executes no order operation.
- Use the published-package `SemanticIntentHostSample`, not the development-source sample.

**Conclusion:** the core carries semantic values; adapters preserve source details; the host owns interpretation and policy; the execution owner owns effects. That is the full path without collapsing the responsibilities.

---

**Return to:** [Theory Learning Path](README.md) for the complete chapter sequence.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

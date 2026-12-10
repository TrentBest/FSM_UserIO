<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# 05 — Protocol Identity, Grammar, and Application Meaning

## 1. Intuition: a label is not a dictionary

Imagine two workshops both use the word `open`. In one application it means opening a document; in another it means opening a physical airlock. The text is the same, but the meaning belongs to each application.

A numeric protocol identifier can make a symbol easier to address consistently. A grammar can describe how symbols relate. Neither mechanism decides what a symbol means in a particular domain or whether an operation is allowed.

FSM_UserIO sits at the interaction boundary. It carries an application-owned intent; it does not own the application's vocabulary or the rules that connect symbols.

## 2. Theory: distinguish identity, structure, meaning, and authority

| Concern | Question | Owner |
|---|---|---|
| Semantic interaction | What interaction is being carried across the boundary? | FSM_UserIO |
| Symbol identity | Which application-defined symbol is this? | ProtocolAi / application vocabulary |
| Grammar | How may symbols be structurally related? | GrammarAi / application |
| Domain meaning | What does this symbol mean here? | Host / application domain |
| Policy and execution | May it happen, and who performs it? | Host / execution owner |

A protocol identity is an address or association, not a universal definition. A grammar is a structural description, not an interpreter. A valid structure may still describe an operation that is unknown, invalid in the current state, or unauthorized.

## 3. Model: adjacent responsibilities, not a hidden dependency chain

```text
source / form
    |
    v
FSM_UserIO
  carries SemanticIntent(Name, optional ProtocolId)
    |
    +---- ProtocolAi: application-owned symbol identity
    |
    +---- GrammarAi: structural relationships among symbols
    |
    v
host / application
  interprets meaning in domain context
  validates and authorizes
    |
    v
execution owner
```

The lines show possible collaboration and responsibility boundaries. They do not imply that FSM_UserIO references ProtocolAi or GrammarAi, nor that every interaction requires a numeric ID or grammar.

## 4. Implementation: what the contracts actually say

The current source declaration is:

```csharp
public sealed record SemanticIntent(string Name, ulong? ProtocolId = null);
```

- `Name` is required and non-whitespace; a valid value is preserved exactly.
- `ProtocolId` is optional. Both `0` and `ulong.MaxValue` are valid.
- Equality includes both values.
- UserIO does not allocate IDs, resolve them, define a registry, enforce namespace uniqueness, authenticate a sender, or authorize an operation.

The optional numeric value is deliberately modest. It can carry an association selected by the application; it is not a dependency injection point or an implicit ProtocolAi client.

GrammarAi is similarly adjacent. Grammar structure may describe relationships between symbols, but UserIO does not parse grammar, validate a grammar, or execute a graph. The current adoption decision is recorded in [FSM_UserIO issue #11](https://github.com/TrentBest/FSM_UserIO/issues/11) and [GrammarAi coordination issue #20](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/issues/20): keep the existing value boundary local and avoid a direct GrammarAi dependency until a concrete shared consumer proves one is needed; a host/adapter can translate a structural representation when appropriate.

## 5. Evidence and limits

- [`SemanticIntent.cs`](../../SemanticIntent.cs) is the source declaration.
- [`SemanticIntentTests.cs`](../../tests/FSM_UserIO.Tests/SemanticIntentTests.cs) covers optional identity, numeric boundaries, value equality, case sensitivity, and preservation of supplied names.
- [API Contracts](../API_CONTRACTS.md) documents the exact contract.
- [Ownership Matrix](../OWNERSHIP_MATRIX.md) records ProtocolAi and GrammarAi as neighboring owners, not runtime dependencies.

These tests establish value behavior only. They do not prove that an ID exists in a registry, that two applications agree on its meaning, that a grammar is valid, or that a sender is trusted.

The published NuGet package `0.1.0-alpha.1` contains only `SemanticIntent`. The broader development-source contracts remain unreleased.

## 6. Apply it

An application receives `SemanticIntent("door.open", 42)`.

1. Does `42` prove the sender is authenticated? No.
2. Does the number prove every application interprets it as `door.open`? No.
3. Does a grammar containing this symbol prove the door may open? No.
4. Which component defines the symbol and its domain meaning? The application and its protocol vocabulary.
5. Which component decides whether the door may open now? The host's policy and execution boundary.

**Design rule:** carry identity without claiming ownership of the identity system; carry meaning without claiming authority over the domain.

---

**Next:** [06 — Input and Output Are Not Necessarily Symmetric](06-INPUT-OUTPUT-ASYMMETRY.md) examines payload, context, feedback, and source lifecycle without inventing a universal response protocol.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

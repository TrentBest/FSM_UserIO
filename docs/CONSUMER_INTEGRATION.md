<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# Consumer Integration: Package, Source, and Host Boundaries

FSM_UserIO is intended to be consumed by Workshop repositories without making those repositories depend on its implementation details or moving application authority into the interaction layer.

This guide records the integration modes that are actually present in the repository ecosystem and the evidence required before calling a consumer integration complete.

## 1. Choose the dependency mode deliberately

| Mode | Reference | What the consumer receives | Current status |
|---|---|---|---|
| Published package | `TheSingularityWorkshop.FSM_UserIO 0.1.0-alpha.1` | Published `SemanticIntent` contract | Public Alpha 1 baseline |
| Repository-source development | Project reference to `FSM_UserIO/TheSingularityWorkshop.FSM_UserIO.csproj` | Current development core contracts | Used by AnyApp's repository-source build mode |
| Windows audio adapter | Project reference to `FSM_UserIO/src/FSM_UserIO.WindowsAudio/FSM_UserIO.WindowsAudio.csproj` | Windows-specific WASAPI loopback adapter | Optional, Windows-only; separate from the core |
| Consumer-local adapter | Consumer-owned code | Native event/device handling translated into UserIO values | Correct place for application- or platform-specific mappings |

Do not assume that the published package contains development-only contracts. At the time of this guide, Alpha 1 exposes `SemanticIntent`; the expanded interaction envelope, capability/observation/expression values, payload/context/feedback values, and audio source lifecycle contract are present on `development` and require a separately approved package release before they become package-consumer APIs.

## 2. Confirmed Workshop consumers and proof levels

### AnyApp — active integration surface

The current AnyApp project provides two dependency modes:

- **Package mode:** references `TheSingularityWorkshop.FSM_UserIO 0.1.0-alpha.1`.
- **Repository-source mode:** references the FSM_UserIO core project and, when present, the separate WindowsAudio adapter project.

AnyApp's `WorkshopSemanticExchange` demonstrates the intended ownership split:

1. ProtocolAi defines the host's semantic vocabulary and deterministic symbol identities.
2. GrammarAi defines which semantic symbols are structurally admitted by the host grammar.
3. FSM_UserIO carries the resulting `SemanticIntent`.
4. AnyApp owns the exchange and its host-side validation; a grammar match is not authorization or execution.

The concrete AnyApp example currently uses `SemanticIntent`. Its use of the expanded development contracts must not be inferred from the presence of a repository-source ProjectReference. A dependency reference proves availability, not that a consumer has adopted every API.

Evidence inspected for this integration:
- [AnyApp project dependency declarations](https://github.com/TrentBest/AnyApp/blob/development/AnyApp.csproj)
- [AnyApp semantic exchange](https://github.com/TrentBest/AnyApp/blob/development/WorkshopSemanticExchange.cs)

### SimpleDemos — pinned compiled consumer proof

[SimpleDemos](https://github.com/TrentBest/SimpleDemos) has a separately recorded compiled consumer proof for keyboard/pointer fixtures mapped to a shared semantic intent and evaluated by host-owned policy. The proof is pinned to FSM_UserIO development revision [`a0ae8cb`](https://github.com/TrentBest/FSM_UserIO/commit/a0ae8cb1ee34330d8e0c287b1099623f2f8b2596).

This is useful independent-consumer evidence, but it is deliberately narrower than a production adapter integration: it does not establish physical-device discovery, reusable platform adapters, GUI integration, or adoption of every current development contract. Treat it as a reproducible historical proof at the recorded dependency revision, not as evidence that SimpleDemos tracks today's development head.

### StoryBuilder — evaluated; no dependency warranted

[StoryBuilder #4](https://github.com/TrentBest/StoryBuilder/issues/4) was evaluated against a real native authoring path and closed with the decision **no FSM_UserIO dependency warranted**.

The existing path already separates presentation, semantic command identity, host dispatch, and domain mutation:

1. `StoryBuilderAuthoringSurface` projects stable GUI node IDs and StoryBuilder-owned command/value IDs into the shared semantic GUI tree.
2. GUI.WPF forwards typed command and value changes to host-supplied dispatchers.
3. AnyApp applies explicit command/control allow-lists and rejects unknown IDs before invoking StoryBuilder.
4. Passage text edits remain controller-owned drafts until the explicit Save command calls `StoryBuilderSession.UpdateManuscriptSection`; AnyApp persists only successful edits.
5. Narration proposals require explicit acceptance before the manuscript is mutated.

Evidence:
- [StoryBuilder authoring surface](https://github.com/TrentBest/StoryBuilder/blob/development/src/StoryBuilder.MicroBundle/StoryBuilderAuthoringSurface.cs)
- [StoryBuilder authoring controller](https://github.com/TrentBest/StoryBuilder/blob/development/src/StoryBuilder.MicroBundle/StoryBuilderAuthoringController.cs)
- [AnyApp host dispatch and allow-list](https://github.com/TrentBest/AnyApp/blob/development/MainWindow.xaml.cs#L298-L420)
- [Surface tests](https://github.com/TrentBest/StoryBuilder/blob/development/tests/StoryBuilder.Core.Tests/StoryBuilderAuthoringSurfaceTests.cs), including stable command IDs and rejection without projection mutation.
- [Controller tests](https://github.com/TrentBest/StoryBuilder/blob/development/tests/StoryBuilder.Core.Tests/StoryBuilderAuthoringControllerTests.cs), including draft-before-save behavior and rejection without workspace mutation.

This is an intentional non-adoption decision, not a missing integration. StoryBuilder keeps its domain command vocabulary and review/acceptance lifecycle; GUI owns the semantic control tree; AnyApp owns host dispatch and persistence. Do not add a UserIO dependency solely to wrap already-semantic StoryBuilder commands.

## First-person navigation — real consumer proof

The [First-person semantic navigation host sample](../samples/FirstPersonInteractionHostSample/README.md) is a development-source consumer that demonstrates the movement/look distinction without adding device or camera APIs to the core.

- Keyboard and touch movement adapters converge on `workshop.navigation.move`.
- Relative pointer movement maps to a separate `workshop.navigation.look` intent.
- Each interaction carries source observation, expression, correlation context, and a consumer-owned versioned JSON payload.
- The host validates finite bounded values, applies movement relative to its own yaw, wraps yaw through 360 degrees, and bounds pitch.
- Recorded interactions replay deterministically; a zero-delta source-loss observation does not continue movement.
- Inspection is a distinct `workshop.navigation.inspect` intent; the host accepts or rejects it using its own proximity/policy decision.\n- The host emits an explicit observer snapshot for the simulation.

The sample payload schema is consumer-owned, not a new UserIO public type. It does not claim to implement browser pointer lock, physical device discovery, collision/physics, or production authorization. The published Alpha 1 package remains SemanticIntent-only; the sample references the development project.

## 3. The consumer integration pattern

Keep source-specific behavior in the consumer or its adapter. Keep the host decision in the consumer. Use FSM_UserIO to carry the semantic value across that boundary.

```text
native source / UI / automation / agent
                 |
                 v
       consumer-owned adapter
                 |
        source-neutral values
                 |
                 v
             FSM_UserIO
                 |
          semantic intent
                 |
                 v
       consumer-owned host policy
                 |
        validation / authorization
                 |
                 v
        consumer-owned execution
```

A minimal published-package consumer can start with:

```csharp
using TheSingularityWorkshop.FSM_UserIO;

SemanticIntent intent = new("open.forge", protocolId: 4200);

// The consumer resolves vocabulary, validates context, authorizes,
// and performs any effect. The intent itself grants no permission.
if (HostPolicyAllows(intent))
{
    ExecuteHostOperation(intent);
}
```

`HostPolicyAllows` and `ExecuteHostOperation` above are placeholders for consumer-owned functions, not FSM_UserIO APIs.

When consuming development-source contracts, the consumer may additionally carry observation, expression, correlation context, opaque payload, feedback, and a `SemanticInteraction` envelope. The host still owns interpretation, trust, validation, authorization, and effects.

## 4. Integration acceptance checklist

A consuming repository should provide evidence for each applicable item:

- [ ] Dependency mode is explicit: published package or repository-source project reference.
- [ ] The referenced version or source commit is recorded in the consumer's build evidence.
- [ ] Native events, device SDKs, GUI events, and platform types remain outside the platform-neutral core.
- [ ] At least two different source forms can map to the same application-owned semantic intent where that is a real consumer requirement.
- [ ] The host demonstrates both acceptance and rejection paths.
- [ ] A structurally valid or recognized intent is not treated as authorization.
- [ ] Any platform adapter has its own lifecycle, failure, disposal, and device-specific tests.
- [ ] Documentation distinguishes runnable integration from illustrative fixtures and future intent.
- [ ] The consumer's CI builds against the exact dependency mode it claims to support.

Do not add a universal adapter, capability registry, transport, session manager, or authorization service to FSM_UserIO merely to simplify one consumer. A shared public contract needs a demonstrated consumer requirement, a clear owner, a testable invariant, and understood compatibility semantics.

## 5. Current ecosystem evidence and next proof

The repository search performed for this review found AnyApp as the concrete cross-repository code consumer of the package identifier. StoryBuilder is a separately evaluated non-consumer: its authoring command and semantic GUI boundaries already satisfy the traced use case, so no dependency was added. FSM_UserIO's own published-package and development-source samples remain important contract tests, but they are not independent Workshop consumers.

The next useful consumer proof is therefore not another abstract API or another duplicate fixture. AnyApp already provides a host-owned SemanticIntent exchange, and SimpleDemos provides an independent compiled keyboard/pointer fixture consumer pinned to FSM_UserIO revision `a0ae8cb`. The highest-value next step is to refresh SimpleDemos' consumer evidence against a current exact development source revision, then deepen AnyApp's integration test across its supported dependency modes while recording the selected source SHA/package version. Broader contracts—especially device lifecycle and adaptive capability discovery—must remain deferred until consumers demonstrate the same stable requirements and conformance behavior.

## 6. Release and ownership guardrails

- `development` is the active implementation and consumer-integration target.
- `master` remains the published package baseline.
- The current published package remains `0.1.0-alpha.1`.
- A successful source build, package artifact, Pages deployment, or consumer test does not authorize NuGet publication.
- Do not merge, publish, or change the published baseline as part of ordinary integration work without the required explicit approval.

See [Onboarding](ONBOARDING.md), [Integration Walkthrough](INTEGRATION_WALKTHROUGH.md), [API Contracts](API_CONTRACTS.md), and [Ownership Matrix](OWNERSHIP_MATRIX.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

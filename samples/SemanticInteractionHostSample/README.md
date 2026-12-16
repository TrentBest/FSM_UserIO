<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# Development-source semantic interaction sample

This executable demonstrates the expanded source-neutral contracts on the repository's development branch.

It deliberately uses a project reference to the repository's core project. It does not consume the published Alpha 1 package, because Alpha 1 contains only SemanticIntent.

## What it proves

- Keyboard and voice-transcript adapter examples can map to the same SemanticIntent while preserving distinct observations.
- A software-agent proposal can carry the same candidate intent while remaining a proposal; the sample host returns `ClarificationRequired` rather than treating it as an accepted human request.
- InteractionCapability describes a form's capability; it does not grant permission.
- SemanticObservation and SemanticExpression preserve source-neutral evidence and proposals.
- SemanticInteraction carries intent, correlation context, optional evidence, and opaque payload.
- The host independently accepts, rejects, or requests clarification and reports SemanticFeedback.
- A rejected interaction causes no operation to execute.

The voice path is a transcript fixture, not microphone capture. The planning-agent path is a synthetic proposal fixture, not model inference. Its producer-supplied source label is not authentication. The adapters are small application-owned mapping functions, not APIs shipped by FSM_UserIO.

## Run

```sh
dotnet run --project samples/SemanticInteractionHostSample/SemanticInteractionHostSample.csproj
```

Run the deterministic CI self-test:

```sh
dotnet run --project samples/SemanticInteractionHostSample/SemanticInteractionHostSample.csproj -- --self-test
```

The sample is built separately by the repository workflow and is intentionally not added to the core solution. The core solution remains the platform-neutral library and its tests; Windows-only projects retain their separate Windows workflow.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

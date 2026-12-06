# Development-source semantic interaction sample

This executable demonstrates the expanded source-neutral contracts on the repository's development branch.

It deliberately uses a project reference to the repository's core project. It does not consume the published Alpha 1 package, because Alpha 1 contains only SemanticIntent.

## What it proves

- Keyboard and voice-transcript adapter examples can map to the same SemanticIntent.
- InteractionCapability describes a form's capability; it does not grant permission.
- SemanticObservation and SemanticExpression preserve source-neutral evidence and proposals.
- SemanticInteraction carries intent, correlation context, optional evidence, and opaque payload.
- The host independently accepts or rejects an interaction and reports SemanticFeedback.
- A rejected interaction causes no operation to execute.

The voice path is a transcript fixture, not microphone capture. The adapters are small application-owned mapping functions, not APIs shipped by FSM_UserIO.

## Run

```sh
dotnet run --project samples/SemanticInteractionHostSample/SemanticInteractionHostSample.csproj
```

Run the deterministic CI self-test:

```sh
dotnet run --project samples/SemanticInteractionHostSample/SemanticInteractionHostSample.csproj -- --self-test
```

The sample is built separately by the repository workflow and is intentionally not added to the core solution. The core solution remains the platform-neutral library and its tests; Windows-only projects retain their separate Windows workflow.
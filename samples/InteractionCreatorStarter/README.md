# Interaction Creator Starter

This sample is the compile-verified C# counterpart of the default output from the [FSM_UserIO visitor creation workshop](https://trentbest.github.io/FSM_UserIO/interaction-observatory.html#creator).

It demonstrates how a visitor-created vocabulary can be represented using the expanded source contracts:

- `InteractionCapability` / `InteractionMode`
- `SemanticObservation`
- `SemanticExpression`
- `SemanticIntent`
- `InteractionContext`
- `SemanticInteraction`

## Run

From the repository root:

```sh
dotnet run --project samples/InteractionCreatorStarter/InteractionCreatorStarter.csproj
```

The project references the repository's `development` source. These expanded contracts are not present in the published NuGet `0.1.0-alpha.1` package.

This sample constructs and reports semantic values only. It does not authorize or execute an application action. The host owns those decisions.

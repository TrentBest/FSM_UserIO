<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TheSingularityWorkshop/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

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

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

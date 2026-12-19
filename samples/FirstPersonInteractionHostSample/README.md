<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# First-person semantic interaction host sample

This compile-verified development-source consumer demonstrates the UserIO boundary for a first-person visitor. It is deliberately a host sample, not a device driver or game engine.

## Run

```powershell
dotnet run --project samples/FirstPersonInteractionHostSample/FirstPersonInteractionHostSample.csproj -- --self-test
```

## What it demonstrates

- Keyboard and touch adapters converge on the same application-owned `workshop.navigation.move` intent.
- Pointer relative motion maps independently to `workshop.navigation.look`.
- The source observation, expression, correlation context, and typed opaque JSON payload travel in `SemanticInteraction`.
- The host validates payload media type/schema and finite bounded values, then applies movement relative to the authoritative yaw and applies look separately.
- Yaw wraps through a full 360-degree range; pitch is bounded to avoid camera inversion.
- Recorded interactions replay deterministically.
- Inspection is a separate semantic intent, and the host accepts or rejects it based on its own proximity/policy check.
- The host emits an explicit observer snapshot for a world simulation; UserIO does not own player state, camera state, collision, physics, or simulation execution.

The JSON payload schema `fsm-userio.first-person-navigation.v1` is a consumer-owned sample contract, not a new FSM_UserIO core type or a universal device protocol. Source labels are descriptive, not authenticated identity. The host remains responsible for trust, authorization, rate limits, world bounds, collision, and applying state.

The published NuGet Alpha 1 package does not contain the expanded development-source contracts used here. This sample builds against the repository's current development project reference.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

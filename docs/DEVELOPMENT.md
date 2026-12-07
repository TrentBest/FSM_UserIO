<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# Development

## Build

The repository uses the `.slnx` solution format.

```bash
dotnet restore TheSingularityWorkshop.FSM_UserIO.slnx
dotnet build TheSingularityWorkshop.FSM_UserIO.slnx --configuration Release --no-restore
```

## Test

```bash
dotnet test TheSingularityWorkshop.FSM_UserIO.slnx --configuration Release --no-build
```

## Package

```bash
dotnet pack TheSingularityWorkshop.FSM_UserIO.csproj --configuration Release --no-build --output ./artifacts
```

## Consumer samples

The published-package sample and development-source sample prove separate compatibility boundaries:

```bash
dotnet run --project samples/SemanticIntentHostSample/SemanticIntentHostSample.csproj

dotnet run --project samples/SemanticInteractionHostSample/SemanticInteractionHostSample.csproj -- --self-test
```

The first references NuGet Alpha 1. The second references the current repository core project and demonstrates source mapping, semantic interaction values, and host feedback; its voice path is a transcript fixture, not device capture. CI builds it once against the source project and again against the generated CI NuGet package by setting `UserIOPackageVersion`. Both samples are built by CI outside the core solution.

## Windows audio adapter

The core `.slnx` intentionally includes only the platform-neutral core and core tests. The Windows-only adapter and its deterministic tests are verified separately so the core build remains platform-neutral.

```bash
dotnet restore tests/FSM_UserIO.WindowsAudio.Tests/FSM_UserIO.WindowsAudio.Tests.csproj
dotnet test tests/FSM_UserIO.WindowsAudio.Tests/FSM_UserIO.WindowsAudio.Tests.csproj --configuration Release --no-restore
dotnet build samples/WindowsLoopbackSample/WindowsLoopbackSample.csproj --configuration Release
```

The dedicated [Windows audio workflow](https://github.com/TrentBest/FSM_UserIO/blob/development/.github/workflows/windows-audio.yml) runs the adapter build and deterministic tests on `windows-latest`. Those fake-source tests do not prove real-device capture; use the [Windows loopback verification checklist](WINDOWS_SYSTEM_AUDIO_LOOPBACK.md) for the remaining hardware checks.

## Coverage

Coverage is part of the normal CI verification path.

The objective is **meaningful coverage**, not a percentage manufactured by testing implementation trivia.

Every public behavior added to the package should have a test that demonstrates its intended contract.

When a branch exists because it protects a meaningful invariant, test that invariant directly.

## Design rule

Do not add a concrete device API merely because it is convenient.

Before adding a contract, answer:

1. What semantic meaning does it own?
2. Is that meaning about an actor/form, a capability, an observation, an expression, an intent, authority, or execution?
3. Which boundary is responsible for that meaning?
4. Is the behavior shared by multiple domains?
5. Could a platform adapter implement it without leaking platform types upward?
6. Can the contract be tested without a physical device?
7. Does the contract belong in the core, or is it actually a bridge/adapter/host concern?

If those answers are unclear, document the boundary before expanding the API.

## Platform independence test

When reviewing a proposed core API, mentally remove the first implementation platform.

If the type stops making sense without WPF, Blazor, Unity, a game engine, a keyboard, a mouse, or a human operator, it probably belongs below the UserIO boundary.

The inverse test also matters:

> If several unrelated forms and computational environments can use the semantic contract unchanged, that is evidence the concept belongs at the boundary.

## Capability discipline

Do not turn capability into a universal catalog.

A capability should be introduced only when the package has a demonstrated need to represent it.

Examples such as speech, grasping, gaze, biting, locomotion, network calls, or tool use are useful for testing the abstraction. They are not reasons to add one type per capability.

## Dependency discipline

FSM_UserIO should remain dependency-light.

In particular:

- ProtocolAi association must not require a ProtocolAi runtime dependency;
- GUI consumption must not require GUI as a runtime dependency;
- WPF must not enter the core;
- Blazor must not enter the core;
- Unity must not enter the core;
- FSM_COS must not become a dependency of UserIO merely because a host later composes it.

Adapters and hosts may reference the core.

The core should not reach upward into those hosts.

## Pull request expectations

A change is ready for review when:

- ownership is documented;
- the smallest useful API is implemented;
- XML documentation is complete;
- tests cover implemented behavior;
- build and test are clean;
- package contents are intentional;
- README and theory agree with the code;
- no platform-specific dependency has leaked into the core.

## Release discipline

NuGet publication is opt-in and remains a separate owner decision. The workflow only attempts publication when all of these are true:

- the workflow is manually dispatched;
- the `publish` input is explicitly set to `true`;
- the selected branch is `development`;
- the build, test, coverage, pack, package-verification, and artifact-upload job succeeds.

Ordinary pushes and pull requests build and verify the package but cannot publish it. A green CI run or package artifact is not publication authorization. Do not dispatch with `publish: true` until the owner explicitly authorizes release.

See the Workshop [NuGet Publication Runbook](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/master/docs/RELEASING.md).

## Architectural invariant

> **FSM_UserIO carries semantic interaction across actor/form capabilities; it does not own the actor, the device, the GUI, the datum, policy, or execution.**

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

![The Singularity Workshop moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# Ecosystem source evidence

FSM_UserIO includes a read-only collector for direct .NET project declarations and shared build configuration across the Workshop repositories.

## Run it

Open [Refresh ecosystem source evidence](https://github.com/TrentBest/FSM_UserIO/actions/workflows/ecosystem-evidence.yml) and choose **Run workflow**. It also runs weekly on Monday and when the collector, evaluator, workflow, project files, or shared build configuration changes on `development`.

The workflow inspects the `development` branch of each configured public repository, discovers every `.csproj`, and inventories selected shared build files (`.props`, `.targets`, `Directory.Packages.props`, `Directory.Build.props/targets`, `global.json`, and `NuGet.config`). It records:

- Declared `PackageId`, `Version`, and target frameworks
- Direct `PackageReference` and `ProjectReference` items
- Original MSBuild conditions on item groups, references, imports, and central package versions
- Shared-build imports, central `PackageVersion` declarations, and selected build properties
- Repository, branch, commit, tree, and blob provenance for each source file

When complete, download `ecosystem-source-evidence` for the cross-repository source inventory. A second artifact, `fsm-userio-msbuild-evaluation`, captures evaluated MSBuild properties and direct package/project items for the FSM_UserIO checkout, evaluated per target framework where declared.

## Evidence boundaries

The cross-repository snapshot is a source declaration inventory, not an evaluated restore graph. It records shared configuration and visible import declarations but does not execute MSBuild, resolve effective directory scope/import order, recursively evaluate custom imports, expand property expressions, or calculate transitive dependencies. Conditional references and package versions remain labelled with their source conditions rather than being treated as active together.\n\nThe evaluated MSBuild artifact is currently a proof of method for FSM_UserIO only. It executes MSBuild evaluation against the checked-out project files and records effective properties plus direct `PackageReference` and `ProjectReference` items, including imported and conditionally selected items. Multi-target projects are evaluated separately for each declared target framework. It does not run restore or build, prove NuGet feed availability, or calculate transitive package resolution. Expanding this evaluation across the other repositories is a separate step after the FSM_UserIO results are validated.

A declared version is not proof that a package is published or available on NuGet. Publication status must be checked against the feed separately.

The workflow uses read-only repository permissions, does not write to any repository, does not publish packages, and does not deploy Pages. Missing or inaccessible `development` branches are reported as skipped rather than silently substituted with `master`.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

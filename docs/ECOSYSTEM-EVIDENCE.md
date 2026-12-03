![The Singularity Workshop moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# Ecosystem source evidence

FSM_UserIO includes a read-only collector for direct .NET project declarations across the Workshop repositories.

## Run it

Open [Refresh ecosystem source evidence](https://github.com/TrentBest/FSM_UserIO/actions/workflows/ecosystem-evidence.yml) and choose **Run workflow**. It also runs weekly on Monday.

The workflow inspects the `development` branch of each configured public repository, discovers every `.csproj` in each repository tree, and records:

- Declared `PackageId`, `Version`, and target frameworks
- Direct `PackageReference` and `ProjectReference` items
- Original MSBuild conditions on item groups and references
- Repository, branch, commit, tree, and blob provenance for each project file

When complete, download the `ecosystem-source-evidence` artifact from the workflow run.

## Evidence boundaries

This is a source declaration inventory, not an evaluated restore graph. It does not expand MSBuild imports, `Directory.Build.props`, `Directory.Build.targets`, central package management, property expressions, or transitive dependencies. Conditional references remain labelled with their source conditions rather than being treated as active together.

A declared version is not proof that a package is published or available on NuGet. Publication status must be checked against the feed separately.

The workflow uses read-only repository permissions, does not write to any repository, does not publish packages, and does not deploy Pages. Missing or inaccessible `development` branches are reported as skipped rather than silently substituted with `master`.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>

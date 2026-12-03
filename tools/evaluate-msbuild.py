#!/usr/bin/env python3
"""Capture evaluated MSBuild properties and direct items for this checkout."""
from __future__ import annotations

import json
import subprocess
import sys
from datetime import datetime, timezone
from pathlib import Path

ROOT = Path.cwd()
OUTPUT = Path("artifacts/fsm-userio-msbuild-evaluation.json")
PROPERTIES = "TargetFramework,TargetFrameworks,PackageId,Version,ManagePackageVersionsCentrally"
ITEMS = "PackageReference,ProjectReference"


def run_evaluation(project: Path, framework: str | None):
    command = [
        "dotnet", "msbuild", str(project), "-nologo", "-verbosity:quiet",
        f"-getProperty:{PROPERTIES}", f"-getItem:{ITEMS}",
        "-property:EnableWindowsTargeting=true",
    ]
    if framework:
        command.append(f"-property:TargetFramework={framework}")
    completed = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=90)
    record = {
        "targetFramework": framework,
        "exitCode": completed.returncode,
        "stderr": completed.stderr.strip()[-6000:],
    }
    if completed.returncode:
        record["error"] = "MSBuild evaluation returned a non-zero exit code."
        record["stdout"] = completed.stdout.strip()[-6000:]
        return record
    try:
        record["evaluation"] = json.loads(completed.stdout)
    except json.JSONDecodeError as exc:
        record["error"] = f"MSBuild output was not valid JSON: {exc}"
        record["stdout"] = completed.stdout.strip()[-6000:]
    return record


def main():
    try:
        commit = subprocess.check_output(["git", "rev-parse", "HEAD"], text=True).strip()
    except subprocess.CalledProcessError:
        commit = None
    projects = sorted(
        p for p in ROOT.rglob("*.csproj")
        if not {".git", "bin", "obj"}.intersection(p.parts)
    )
    result = {
        "schemaVersion": 1,
        "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
        "repository": "TrentBest/FSM_UserIO",
        "branch": "development",
        "commit": commit,
        "scope": "MSBuild evaluated properties and direct PackageReference/ProjectReference items for each project in this checkout; no restore or build is performed.",
        "limitations": [
            "This records MSBuild evaluation, not package restore resolution or transitive dependency closure.",
            "Multi-target projects are evaluated once per declared target framework; outer-build evaluation is retained separately.",
            "Evaluation may fail when a project requires an unavailable SDK, workload, custom resolver, or imported file.",
        ],
        "projects": [],
    }
    for project in projects:
        item = {"projectFile": project.relative_to(ROOT).as_posix(), "evaluations": []}
        try:
            initial = run_evaluation(project, None)
            item["outerEvaluation"] = initial
            props = initial.get("evaluation", {}).get("Properties", {})
            frameworks = [x.strip() for x in props.get("TargetFrameworks", "").split(";") if x.strip()]
            if not frameworks and props.get("TargetFramework"):
                frameworks = [props["TargetFramework"]]
            if frameworks:
                for framework in frameworks:
                    item["evaluations"].append(run_evaluation(project, framework))
            else:
                item["evaluations"].append(initial)
        except (subprocess.TimeoutExpired, OSError) as exc:
            item["error"] = str(exc)
        result["projects"].append(item)

    result["summary"] = {
        "projectCount": len(projects),
        "successfulEvaluations": sum(
            1 for p in result["projects"] for e in p.get("evaluations", [])
            if e.get("exitCode") == 0 and "evaluation" in e
        ),
        "failedEvaluations": sum(
            1 for p in result["projects"] for e in p.get("evaluations", [])
            if e.get("exitCode") != 0 or "evaluation" not in e
        ) + sum("error" in p for p in result["projects"]),
    }
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    OUTPUT.write_text(json.dumps(result, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    print(json.dumps(result["summary"]))
    if result["summary"]["failedEvaluations"]:
        sys.exit(1)


if __name__ == "__main__":
    main()

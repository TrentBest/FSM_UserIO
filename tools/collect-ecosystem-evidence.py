#!/usr/bin/env python3
"""Collect source-linked .NET project metadata from the Workshop repositories.

This intentionally reads project declarations, not evaluated MSBuild output and not
NuGet publication state. Conditional references remain conditional in the output.
"""
from __future__ import annotations

import json
import os
import re
import sys
import time
import urllib.error
import urllib.request
import xml.etree.ElementTree as ET
from datetime import datetime, timezone
from pathlib import Path

OWNER = "TrentBest"
REPOSITORIES = [
    "FSM_UserIO",
    "FSM_API",
    "TheSingularityWorkshop.ProtocolAi",
    "TheSingularityWorkshop.GrammarAi",
    "TheSingularityWorkshop.GUI",
    "TheSingularityWorkshop.Renderer",
    "TheSingularityWorkshop.Physics",
    "TheSingularityWorkshop.FSM_COS",
    "TheSingularityWorkshop.FSM_Execution",
    "TheSingularityWorkshop.Experiences",
    "TheSingularityWorkshop.Hermit",
    "AnyApp",
    "TheSingularityWorkshop.DataWarehouse",
    "TheSingularityWorkshop.Ontology",
    "TheSingularityWorkshop.Gestures",
    "TheSingularityWorkshop.MicroBundleDomain",
    "TheSingularityWorkshop.Workshop",
    "TheSingularityWorkshop.MyVR",
]
BRANCH = os.environ.get("SOURCE_BRANCH", "development")
API = "https://api.github.com"
HEADERS = {
    "Accept": "application/vnd.github+json",
    "X-GitHub-Api-Version": "2022-11-28",
    "User-Agent": "FSM-UserIO-Ecosystem-Evidence",
}
TOKEN = os.environ.get("GITHUB_TOKEN")
if TOKEN:
    HEADERS["Authorization"] = f"Bearer {TOKEN}"


def get_json(url: str):
    req = urllib.request.Request(url, headers=HEADERS)
    with urllib.request.urlopen(req, timeout=45) as response:
        return json.load(response)


def get_text(url: str):
    req = urllib.request.Request(url, headers={"User-Agent": HEADERS["User-Agent"]})
    with urllib.request.urlopen(req, timeout=45) as response:
        return response.read().decode("utf-8")


def local_name(tag: str) -> str:
    return tag.rsplit("}", 1)[-1]


def parse_project(xml_text: str, repo: str, path: str, commit: str, blob: str):
    root = ET.fromstring(xml_text)
    properties = {}
    for element in root.iter():
        name = local_name(element.tag)
        if name in {"PackageId", "Version", "TargetFramework", "TargetFrameworks"}:
            value = (element.text or "").strip()
            if value:
                properties.setdefault(name, []).append(value)
    projects = []
    for group in root:
        if local_name(group.tag) != "ItemGroup":
            continue
        condition = group.attrib.get("Condition", "").strip()
        for item in group:
            kind = local_name(item.tag)
            if kind not in {"PackageReference", "ProjectReference"}:
                continue
            include = item.attrib.get("Include") or item.attrib.get("Update") or ""
            version = item.attrib.get("Version", "")
            for child in item:
                if local_name(child.tag) == "Version" and child.text:
                    version = child.text.strip()
            item_condition = item.attrib.get("Condition", "").strip()
            conditions = " ; ".join(x for x in (condition, item_condition) if x)
            projects.append({
                "kind": kind,
                "include": include,
                "version": version,
                "condition": conditions,
            })
    package_ids = properties.get("PackageId", [])
    versions = properties.get("Version", [])
    frameworks = properties.get("TargetFrameworks", []) or properties.get("TargetFramework", [])
    return {
        "projectFile": path,
        "packageId": package_ids[-1] if package_ids else None,
        "version": versions[-1] if versions else None,
        "targetFrameworks": frameworks,
        "references": projects,
        "source": {
            "repository": f"{OWNER}/{repo}",
            "branch": BRANCH,
            "commit": commit,
            "blob": blob,
            "url": f"https://github.com/{OWNER}/{repo}/blob/{commit}/{path}",
        },
    }


def main():
    result = {
        "schemaVersion": 1,
        "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
        "sourceBranch": BRANCH,
        "scope": "All .csproj files discoverable in the listed repositories at each development branch head",
        "limitations": [
            "Reads literal project-file declarations; it does not evaluate MSBuild imports, Directory.Build.props/targets, central package management, or property expansion.",
            "Conditional references are reported with their original conditions and are not treated as simultaneously active.",
            "Project versions are declarations, not proof of NuGet publication or feed availability.",
            "Only repositories with an accessible development branch are included; inaccessible or missing branches are reported as skipped.",
            "This is direct project metadata only; transitive dependency closure is not calculated.",
        ],
        "repositories": [],
    }
    for repo in REPOSITORIES:
        entry = {"name": repo, "branch": BRANCH, "projects": [], "status": "pending"}
        result["repositories"].append(entry)
        try:
            ref = get_json(f"{API}/repos/{OWNER}/{repo}/git/ref/heads/{BRANCH}")
            commit = ref["object"]["sha"]
            tree_sha = get_json(f"{API}/repos/{OWNER}/{repo}/git/commits/{commit}")["tree"]["sha"]
            tree = get_json(f"{API}/repos/{OWNER}/{repo}/git/trees/{tree_sha}?recursive=1")
            if tree.get("truncated"):
                entry["status"] = "incomplete-tree"
                entry["warning"] = "GitHub returned a truncated recursive tree."
                continue
            paths = [x for x in tree.get("tree", []) if x.get("type") == "blob" and x.get("path", "").lower().endswith(".csproj")]
            for node in paths:
                path = node["path"]
                try:
                    xml_text = get_text(f"https://raw.githubusercontent.com/{OWNER}/{repo}/{commit}/{path}")
                    entry["projects"].append(parse_project(xml_text, repo, path, commit, node["sha"]))
                except (urllib.error.URLError, ET.ParseError, KeyError, TimeoutError) as exc:
                    entry.setdefault("projectErrors", []).append({"path": path, "error": str(exc)})
            entry["status"] = "complete" if not entry.get("projectErrors") else "partial"
            entry["commit"] = commit
            entry["tree"] = tree_sha
            entry["projectCount"] = len(entry["projects"])
        except urllib.error.HTTPError as exc:
            entry["status"] = "skipped"
            entry["error"] = f"GitHub HTTP {exc.code}; branch may be missing or inaccessible."
        except Exception as exc:
            entry["status"] = "error"
            entry["error"] = str(exc)
        time.sleep(0.15)
    out = Path(os.environ.get("OUTPUT_PATH", "ecosystem-evidence.json"))
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(result, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    total = sum(len(x["projects"]) for x in result["repositories"])
    complete = sum(x["status"] == "complete" for x in result["repositories"])
    print(f"Wrote {out}: {complete}/{len(result['repositories'])} repositories complete; {total} project files.")
    if any(x["status"] in {"error", "incomplete-tree"} for x in result["repositories"]):
        sys.exit(1)


if __name__ == "__main__":
    main()

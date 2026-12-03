#!/usr/bin/env python3
"""Collect source-linked .NET project and shared-build declarations.

This inventories source XML; it does not claim to evaluate MSBuild.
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

SHARED_BUILD_NAMES = {
    "directory.build.props", "directory.build.targets",
    "directory.packages.props", "global.json", "nuget.config",
}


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


def source_record(repo: str, path: str, commit: str, blob: str):
    return {
        "repository": f"{OWNER}/{repo}",
        "branch": BRANCH,
        "commit": commit,
        "blob": blob,
        "url": f"https://github.com/{OWNER}/{repo}/blob/{commit}/{path}",
    }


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
    imports = []
    for group in root:
        group_name = local_name(group.tag)
        if group_name == "Import":
            imports.append({
                "project": group.attrib.get("Project", ""),
                "condition": group.attrib.get("Condition", "").strip(),
            })
        if group_name != "ItemGroup":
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
        "imports": imports,
        "source": source_record(repo, path, commit, blob),
    }


def parse_shared_build_file(xml_text: str, repo: str, path: str, commit: str, blob: str):
    if path.lower().endswith("global.json"):
        return {
            "path": path,
            "format": "json",
            "globalJson": json.loads(xml_text),
            "imports": [],
            "packageVersions": [],
            "buildProperties": [],
            "source": source_record(repo, path, commit, blob),
        }
    root = ET.fromstring(xml_text)
    properties, package_versions, imports = [], [], []
    for element in root.iter():
        name = local_name(element.tag)
        if name == "Import":
            imports.append({
                "project": element.attrib.get("Project", ""),
                "condition": element.attrib.get("Condition", "").strip(),
            })
        elif name == "PackageVersion":
            package_versions.append({
                "include": element.attrib.get("Include") or element.attrib.get("Update") or "",
                "version": element.attrib.get("Version", ""),
                "condition": element.attrib.get("Condition", "").strip(),
            })
        elif name in {"ManagePackageVersionsCentrally", "CentralPackageVersionOverrideEnabled", "RestorePackagesWithLockFile"}:
            properties.append({
                "name": name,
                "value": (element.text or "").strip(),
                "condition": element.attrib.get("Condition", "").strip(),
            })
    return {
        "path": path,
        "format": "xml",
        "imports": imports,
        "packageVersions": package_versions,
        "buildProperties": properties,
        "source": source_record(repo, path, commit, blob),
    }


def main():
    result = {
        "schemaVersion": 2,
        "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
        "sourceBranch": BRANCH,
        "scope": "All discoverable .csproj files and selected shared build configuration files in the listed repositories at each development branch head",
        "limitations": [
            "Inventories project XML and selected shared build files; it does not execute or evaluate MSBuild.",
            "Custom imports and imported property chains are recorded where visible, but are not recursively evaluated or expanded.",
            "Directory.Build.props/targets and Directory.Packages.props declarations are evidence only; effective directory scope, import order, conditions, and property expansion are not resolved.",
            "Conditional references and package versions retain their source conditions and are not treated as simultaneously active.",
            "Project versions are declarations, not proof of NuGet publication or feed availability.",
            "Only repositories with an accessible development branch are included; inaccessible or missing branches are reported as skipped.",
            "Only direct project metadata is collected; transitive dependency closure is not calculated.",
        ],
        "repositories": [],
    }
    for repo in REPOSITORIES:
        entry = {"name": repo, "branch": BRANCH, "projects": [], "sharedBuildFiles": [], "status": "pending"}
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
            blobs = [x for x in tree.get("tree", []) if x.get("type") == "blob"]
            projects = [x for x in blobs if x.get("path", "").lower().endswith(".csproj")]
            shared = [
                x for x in blobs
                if Path(x.get("path", "")).name.lower() in SHARED_BUILD_NAMES
                or x.get("path", "").lower().endswith((".props", ".targets"))
            ]
            for node in projects:
                path = node["path"]
                try:
                    xml_text = get_text(f"https://raw.githubusercontent.com/{OWNER}/{repo}/{commit}/{path}")
                    entry["projects"].append(parse_project(xml_text, repo, path, commit, node["sha"]))
                except (urllib.error.URLError, ET.ParseError, KeyError, TimeoutError) as exc:
                    entry.setdefault("projectErrors", []).append({"path": path, "error": str(exc)})
            for node in shared:
                path = node["path"]
                try:
                    xml_text = get_text(f"https://raw.githubusercontent.com/{OWNER}/{repo}/{commit}/{path}")
                    entry["sharedBuildFiles"].append(parse_shared_build_file(xml_text, repo, path, commit, node["sha"]))
                except (urllib.error.URLError, ET.ParseError, KeyError, TimeoutError) as exc:
                    entry.setdefault("buildFileErrors", []).append({"path": path, "error": str(exc)})
            entry["status"] = "complete" if not entry.get("projectErrors") and not entry.get("buildFileErrors") else "partial"
            entry["commit"] = commit
            entry["tree"] = tree_sha
            entry["projectCount"] = len(entry["projects"])
            entry["sharedBuildFileCount"] = len(entry["sharedBuildFiles"])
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
    shared_total = sum(len(x["sharedBuildFiles"]) for x in result["repositories"])
    complete = sum(x["status"] == "complete" for x in result["repositories"])
    print(f"Wrote {out}: {complete}/{len(result['repositories'])} repositories complete; {total} project files; {shared_total} shared build files.")
    if any(x["status"] in {"error", "incomplete-tree"} for x in result["repositories"]):
        sys.exit(1)


if __name__ == "__main__":
    main()

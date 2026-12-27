#!/usr/bin/env python3
"""Zero-dependency local & GitHub Actions CI guard for StrikeEleven Online (Unity 6)."""

from __future__ import annotations

import json
import os
import re
import subprocess
import sys
from pathlib import Path

REPO_ROOT = Path(__file__).resolve().parent.parent

FORBIDDEN_DIR_NAMES = {
    "library",
    "temp",
    "obj",
    "logs",
    "build",
    "builds",
    "usersettings",
    "memorycaptures",
    "recordings",
}

FORBIDDEN_CS_PATTERNS = [
    (r"\b_?rb\.velocity\b", "Deprecated Rigidbody.velocity (use linearVelocity)"),
    (r"\.drag\b", "Deprecated Rigidbody.drag (use linearDamping)"),
    (r"\.angularDrag\b", "Deprecated Rigidbody.angularDrag (use angularDamping)"),
    (r"\bPhysicMaterial\b", "Deprecated PhysicMaterial (use PhysicsMaterial)"),
    (r"\bPhysicMaterialCombine\b", "Deprecated PhysicMaterialCombine (use PhysicsMaterialCombine)"),
    (r"\bCinemachineVirtualCamera\b", "Cinemachine 2.x API (use CinemachineCamera)"),
    (r"using\s+Cinemachine\s*;", "Cinemachine 2.x namespace (use Unity.Cinemachine)"),
    (r"\bFindObjectOfType\b", "Deprecated FindObjectOfType (use FindFirstObjectByType)"),
    (r"\bInput\.GetKey", "Legacy Input Manager call (use UnityEngine.InputSystem)"),
    (r"\bInput\.GetAxis", "Legacy Input Manager call (use UnityEngine.InputSystem)"),
    (r'Shader\.Find\("Standard"\)', "Built-in Standard shader on URP project"),
    (r"\bStandaloneInputModule\b", "Legacy StandaloneInputModule (use InputSystemUIInputModule)"),
    (r"\bNotImplementedException\b", "Unimplemented placeholder detected"),
    (r"\bTODO\s*:", "Unresolved TODO marker detected"),
    (r"\bFIXME\s*:", "Unresolved FIXME marker detected"),
]


def strip_cs_comments_and_strings(source: str) -> str:
    """Strip C# line/block comments and string/char literals while preserving newlines."""
    out: list[str] = []
    i = 0
    n = len(source)
    while i < n:
        ch = source[i]
        nxt = source[i + 1] if i + 1 < n else ""

        # Line comment
        if ch == "/" and nxt == "/":
            i += 2
            while i < n and source[i] != "\n":
                i += 1
            continue

        # Block comment
        if ch == "/" and nxt == "*":
            i += 2
            while i + 1 < n and not (source[i] == "*" and source[i + 1] == "/"):
                if source[i] == "\n":
                    out.append("\n")
                i += 1
            i += 2
            continue

        # Verbatim string @"..."
        if ch == "@" and nxt == '"':
            i += 2
            out.append('""')
            while i < n:
                if source[i] == '"':
                    if i + 1 < n and source[i + 1] == '"':
                        i += 2
                        continue
                    i += 1
                    break
                if source[i] == "\n":
                    out.append("\n")
                i += 1
            continue

        # Normal string "..."
        if ch == '"':
            i += 1
            out.append('""')
            while i < n:
                if source[i] == "\\" and i + 1 < n:
                    if source[i + 1] == "\n":
                        out.append("\n")
                    i += 2
                    continue
                if source[i] == '"':
                    i += 1
                    break
                if source[i] == "\n":
                    out.append("\n")
                i += 1
            continue

        # Char literal '...'
        if ch == "'":
            i += 1
            out.append("''")
            while i < n:
                if source[i] == "\\" and i + 1 < n:
                    i += 2
                    continue
                if source[i] == "'":
                    i += 1
                    break
                if source[i] == "\n":
                    out.append("\n")
                i += 1
            continue

        out.append(ch)
        i += 1
    return "".join(out)


def check_docs_and_workflows(errors: list[str], notes: list[str]) -> None:
    guide = REPO_ROOT / "huongdanlamgame_fco.md"
    if not guide.is_file():
        errors.append("Missing required guide file: huongdanlamgame_fco.md")
    else:
        text = guide.read_text(encoding="utf-8")
        fences = len(re.findall(r"^```", text, flags=re.MULTILINE))
        if fences % 2 != 0:
            errors.append(f"huongdanlamgame_fco.md has unbalanced code fences ({fences})")
        else:
            notes.append(f"Guide check OK: huongdanlamgame_fco.md ({fences} balanced code fences)")

    wf_dir = REPO_ROOT / ".github" / "workflows"
    workflows = sorted(wf_dir.glob("*.yml")) if wf_dir.is_dir() else []
    if not workflows:
        errors.append("No GitHub Actions workflows found under .github/workflows/*.yml")
        return

    for wf in workflows:
        rel = wf.relative_to(REPO_ROOT).as_posix()
        content = wf.read_text(encoding="utf-8").strip()
        if not content:
            errors.append(f"Workflow file is empty: {rel}")
            continue
        for key in ("name:", "on:", "jobs:"):
            if not re.search(rf"^{re.escape(key)}", content, flags=re.MULTILINE):
                errors.append(f"{rel}: missing required top-level key '{key}'")
    notes.append(f"Workflow sanity OK: {len(workflows)} workflow file(s) checked")


def check_forbidden_tracked_files(errors: list[str], notes: list[str]) -> None:
    try:
        proc = subprocess.run(
            ["git", "ls-files"],
            cwd=REPO_ROOT,
            check=True,
            capture_output=True,
            text=True,
            encoding="utf-8",
        )
    except (OSError, subprocess.CalledProcessError):
        notes.append("INFO: git ls-files unavailable; skipped tracked-folder check")
        return

    bad: list[str] = []
    for line in proc.stdout.splitlines():
        rel = line.strip()
        if not rel:
            continue
        parts = rel.replace("\\", "/").split("/")
        lower_dirs = [p.lower() for p in parts[:-1]]
        if any(d in FORBIDDEN_DIR_NAMES for d in lower_dirs):
            bad.append(rel)
            continue
        for idx in range(len(lower_dirs) - 1):
            if lower_dirs[idx] == "assets" and lower_dirs[idx + 1] == "captures":
                bad.append(rel)
                break

    if bad:
        sample = ", ".join(bad[:10])
        errors.append(f"Forbidden generated folder files tracked in git ({len(bad)}): {sample}")
    else:
        notes.append("Git hygiene OK: no generated Unity folders tracked")


def detect_unity_project() -> Path | None:
    for candidate in (REPO_ROOT, REPO_ROOT / "StrikeElevenOnline"):
        if (candidate / "Assets").is_dir() and (candidate / "Packages" / "manifest.json").is_file():
            return candidate
    return None


def is_unity_ignored(path: Path, assets_root: Path) -> bool:
    rel_parts = path.relative_to(assets_root).parts
    return any(p.startswith(".") or p.endswith("~") for p in rel_parts)


def check_unity_meta_integrity(project_root: Path, errors: list[str], notes: list[str]) -> None:
    assets_root = project_root / "Assets"
    missing_meta: list[str] = []
    orphan_meta: list[str] = []

    for dirpath, dirnames, filenames in os.walk(assets_root):
        current = Path(dirpath)
        dirnames[:] = [d for d in dirnames if not d.startswith(".") and not d.endswith("~")]

        for d in dirnames:
            target = current / d
            if not any(target.iterdir()):
                continue
            meta = target.with_name(target.name + ".meta")
            if not meta.is_file():
                missing_meta.append(target.relative_to(project_root).as_posix())

        for f in filenames:
            if f.startswith(".") or f.endswith("~"):
                continue
            target = current / f
            if is_unity_ignored(target, assets_root):
                continue
            if f.endswith(".meta"):
                actual = target.with_name(target.name[:-5])
                if not actual.exists():
                    orphan_meta.append(target.relative_to(project_root).as_posix())
            else:
                meta = target.with_name(target.name + ".meta")
                if not meta.is_file():
                    missing_meta.append(target.relative_to(project_root).as_posix())

    clean_checkout_orphans: list[str] = []
    assets_rel = assets_root.relative_to(REPO_ROOT).as_posix()
    project_rel = project_root.relative_to(REPO_ROOT).as_posix()
    orphan_set = set(orphan_meta)
    try:
        proc = subprocess.run(
            ["git", "ls-files", "--", assets_rel],
            cwd=REPO_ROOT,
            check=True,
            capture_output=True,
            text=True,
            encoding="utf-8",
        )
    except (OSError, subprocess.CalledProcessError):
        notes.append("INFO: git ls-files unavailable; skipped clean-checkout meta parity check")
    else:
        tracked_files = {
            line.strip().replace("\\", "/")
            for line in proc.stdout.splitlines()
            if line.strip()
        }
        tracked_dirs: set[str] = set()
        assets_prefix = assets_rel + "/"
        for rel in tracked_files:
            if not rel.startswith(assets_prefix):
                continue
            parts = rel[len(assets_prefix):].split("/")
            for idx in range(1, len(parts)):
                tracked_dirs.add(assets_prefix + "/".join(parts[:idx]))

        proj_prefix = "" if project_rel == "." else project_rel + "/"
        for rel in sorted(tracked_files):
            if not rel.endswith(".meta"):
                continue
            target = rel[:-5]
            if target not in tracked_files and target not in tracked_dirs:
                proj_rel = rel[len(proj_prefix):] if proj_prefix and rel.startswith(proj_prefix) else rel
                if proj_rel not in orphan_set:
                    clean_checkout_orphans.append(rel)

    for rel in missing_meta[:20]:
        errors.append(f"Missing .meta file for: {rel}")
    for rel in orphan_meta[:20]:
        errors.append(f"Orphan .meta file without target: {rel}")
    for rel in clean_checkout_orphans[:20]:
        errors.append(f"Orphan .meta file on clean git checkout (empty dir not materialized on clone): {rel}")

    if not missing_meta and not orphan_meta and not clean_checkout_orphans:
        notes.append(f"Meta integrity OK: {project_root.name}/Assets")


def check_unity_manifest_and_scripts(project_root: Path, errors: list[str], notes: list[str]) -> None:
    manifest = project_root / "Packages" / "manifest.json"
    try:
        json.loads(manifest.read_text(encoding="utf-8"))
        notes.append(f"Manifest JSON OK: {manifest.relative_to(REPO_ROOT).as_posix()}")
    except Exception as exc:  # noqa: BLE001
        errors.append(f"Invalid Packages/manifest.json: {exc}")

    scripts_root = project_root / "Assets" / "_Project" / "Scripts"
    if not scripts_root.is_dir():
        notes.append("INFO: Assets/_Project/Scripts not present yet; skipped C# API checks")
        return

    cs_files = sorted(scripts_root.rglob("*.cs"))
    for cs in cs_files:
        rel = cs.relative_to(REPO_ROOT).as_posix()
        raw = cs.read_text(encoding="utf-8")
        cleaned = strip_cs_comments_and_strings(raw)

        # Keep literal string check for Shader.Find("Standard") on comment-free raw text
        no_line_comments = re.sub(r"//.*", "", raw)
        no_comments = re.sub(r"/\*.*?\*/", "", no_line_comments, flags=re.DOTALL)

        for pattern, message in FORBIDDEN_CS_PATTERNS:
            haystack = no_comments if 'Shader\\.Find' in pattern else cleaned
            for match in re.finditer(pattern, haystack):
                line_no = haystack.count("\n", 0, match.start()) + 1
                errors.append(f"{rel}:{line_no}: {message}")

        open_braces = cleaned.count("{")
        close_braces = cleaned.count("}")
        if open_braces != close_braces:
            errors.append(f"{rel}: unbalanced braces (open={open_braces}, close={close_braces})")

    notes.append(f"Unity 6 C# hygiene OK: {len(cs_files)} script(s) scanned")


def check_senior_architecture(project_root: Path, errors: list[str], notes: list[str]) -> None:
    forbidden_template_paths = [
        "Assets/TutorialInfo",
        "Assets/Scenes/SampleScene.unity",
        "Assets/Readme.asset",
    ]
    for rel in forbidden_template_paths:
        if (project_root / rel).exists():
            errors.append(f"Unused starter template artifact still present: {project_root.name}/{rel}")

    required_asmdefs = [
        "Assets/_Project/Scripts/StrikeEleven.Runtime.asmdef",
        "Assets/_Project/Scripts/Editor/StrikeEleven.Editor.asmdef",
        "Assets/_Project/Tests/EditMode/StrikeEleven.Tests.EditMode.asmdef",
        "Assets/_Project/Tests/PlayMode/StrikeEleven.Tests.PlayMode.asmdef",
    ]
    for rel in required_asmdefs:
        path = project_root / rel
        if not path.is_file():
            errors.append(f"Missing required asmdef: {project_root.name}/{rel}")
            continue
        try:
            json.loads(path.read_text(encoding="utf-8"))
        except Exception as exc:  # noqa: BLE001
            errors.append(f"Invalid asmdef JSON {rel}: {exc}")

    required_models = [
        "SoccerBall_32Panel.fbx",
        "GoalFrame_3D.fbx",
        "StylizedPlayer_3D.fbx",
        "StadiumStand_Canopy.fbx",
        "FloodlightTower_3D.fbx",
        "SpectatorHumanoid_3D.fbx",
        "ChampionshipTrophy_3D.fbx",
        "ChampionPodium_3D.fbx",
    ]
    for fname in required_models:
        if not (project_root / "Assets/_Project/Models" / fname).is_file():
            errors.append(f"Missing Blender FBX model: Assets/_Project/Models/{fname}")

    required_fonts = ["BeVietnamPro-Bold.ttf", "BeVietnamPro-Regular.ttf"]
    for fname in required_fonts:
        if not (project_root / "Assets/_Project/Fonts" / fname).is_file():
            errors.append(f"Missing Vietnamese font: Assets/_Project/Fonts/{fname}")

    required_prefabs = ["Ball.prefab", "Player_Home.prefab", "Player_Away.prefab"]
    for fname in required_prefabs:
        if not (project_root / "Assets/_Project/Prefabs" / fname).is_file():
            errors.append(f"Missing reusable prefab: Assets/_Project/Prefabs/{fname}")

    notes.append("Senior architecture OK: clean Assets/, 4 asmdefs, 8 FBX models, VI fonts, 3 prefabs")


def write_step_summary(errors: list[str], notes: list[str]) -> None:
    summary_path = os.environ.get("GITHUB_STEP_SUMMARY")
    if not summary_path:
        return
    status = "PASS" if not errors else "FAIL"
    lines = [f"### StrikeEleven CI Guard: **{status}**", ""]
    for note in notes:
        lines.append(f"- {note}")
    if errors:
        lines.extend(["", "#### Errors", ""])
        for err in errors:
            lines.append(f"- `{err}`")
    with open(summary_path, "a", encoding="utf-8") as fh:
        fh.write("\n".join(lines) + "\n")


def main() -> int:
    errors: list[str] = []
    notes: list[str] = []

    check_docs_and_workflows(errors, notes)
    check_forbidden_tracked_files(errors, notes)

    unity_root = detect_unity_project()
    if unity_root is None:
        notes.append("INFO: Unity project not initialized yet — skipping Unity-specific checks")
    else:
        notes.append(f"Detected Unity project at: {unity_root.relative_to(REPO_ROOT).as_posix() or '.'}")
        check_unity_meta_integrity(unity_root, errors, notes)
        check_unity_manifest_and_scripts(unity_root, errors, notes)
        check_senior_architecture(unity_root, errors, notes)

    for note in notes:
        print(f"[OK] {note}")
    for err in errors:
        print(f"[ERR] {err}", file=sys.stderr)

    write_step_summary(errors, notes)

    if errors:
        print(f"\nCI Guard FAILED with {len(errors)} error(s).", file=sys.stderr)
        return 1

    print("\nCI Guard PASSED.")
    return 0


if __name__ == "__main__":
    sys.exit(main())

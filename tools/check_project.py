"""Read-only source/readiness checks. Does not compile Unity or test a headset."""
import argparse
import json
import os
import re
import subprocess
from pathlib import Path


RENDER_METADATA_FILES = (
    'com.unity.render-pipelines.core/Editor-PrivateShared/Tools/Converter/ReadonlyMaterialConverter/ReadonlyMaterialConverter.MaterialReferenceBuilder.cs',
    'com.unity.render-pipelines.core/Editor-PrivateShared/Tools/Converter/ReadonlyMaterialConverter/ReadonlyMaterialConverter.MaterialReferenceChanger.cs',
    'com.unity.render-pipelines.universal/Tests/Editor/Tools/Converters/ReadonlyMaterialConverter/ReadonlyMaterialConverterTests.MaterialReferenceBuilder.cs',
    'com.unity.render-pipelines.universal/Tests/Editor/Tools/Converters/ReadonlyMaterialConverter/ReadonlyMaterialConverterTests.MaterialReferenceChanger.cs',
)


def extended_path(path):
    """Let the checker inspect paths that the Windows installer can truncate."""
    if os.name == 'nt' and not str(path).startswith('\\\\?\\'):
        return Path('\\\\?\\' + str(path.absolute()))
    return path


def check(root, editor_root):
    results = []

    def record(name, ok, detail):
        results.append(dict(check=name, status="PASS" if ok else "FAIL", detail=detail))

    def read(relative):
        path = root / relative
        return path.read_text(encoding="utf-8-sig") if path.is_file() else ""

    for relative in ("Assets/Scenes/DroneRoom.unity", "Packages/manifest.json",
                     "Packages/packages-lock.json", "ProjectSettings/ProjectVersion.txt"):
        record("Required file: " + relative, (root / relative).is_file(), relative)

    version = re.search(r"^m_EditorVersion:\s*(\S+)", read("ProjectSettings/ProjectVersion.txt"), re.M)
    expected = version.group(1) if version else "UNKNOWN"
    editor = editor_root / expected / "Editor" / "Unity.exe"
    record("Pinned editor installed", expected != "UNKNOWN" and editor.is_file(), str(editor))
    android = editor.parent / "Data/PlaybackEngines/AndroidPlayer"
    record("Android support directory", android.is_dir(), str(android))
    if '"com.unity.render-pipelines.universal"' in read('Packages/manifest.json'):
        builtin = extended_path(editor.parent / 'Data/Resources/PackageManager/BuiltInPackages')
        missing = [str(builtin / relative) for relative in RENDER_METADATA_FILES
                   if not (builtin / relative).is_file()
                   or not Path(str(builtin / relative) + '.meta').is_file()]
        record('Bundled render-pipeline source and metadata', not missing, missing)
    record("Force Text", bool(re.search(r"m_SerializationMode:\s*2\b", read("ProjectSettings/EditorSettings.asset"))), "Expected m_SerializationMode: 2")
    record("Visible meta files", "m_Mode: Visible Meta Files" in read("ProjectSettings/VersionControlSettings.asset"), "ProjectSettings/VersionControlSettings.asset")

    for relative in ("Packages/manifest.json", "Packages/packages-lock.json"):
        try:
            parsed = json.loads(read(relative))
            ok = isinstance(parsed.get("dependencies"), dict) and bool(parsed["dependencies"])
            record("Package JSON: " + relative, ok, "Non-empty dependency mapping required; resolution is not tested")
        except (ValueError, AttributeError) as error:
            record("Package JSON: " + relative, False, str(error))

    settings = read("ProjectSettings/EditorBuildSettings.asset")
    enabled = re.findall(r"- enabled:\s*1\s+path:\s*(.+)", settings)
    record("Enabled scenes present", bool(enabled) and all((root / p.strip()).is_file() for p in enabled), enabled)

    files = [p for p in (root / "Assets").rglob("*") if p.is_file()] if (root / "Assets").is_dir() else []
    pointers, missing_meta, duplicate_guids, invalid_meta = [], [], [], []
    guids = {}
    for path in files:
        rel = path.relative_to(root).as_posix()
        if path.suffix == ".meta":
            match = re.search(r"^guid:\s*([0-9a-f]{32})\s*$", path.read_text(encoding="utf-8-sig"), re.M)
            if not match:
                invalid_meta.append(rel)
            elif match.group(1) in guids:
                duplicate_guids.append([guids[match.group(1)], rel])
            else:
                guids[match.group(1)] = rel
        else:
            with path.open("rb") as stream:
                if stream.read(80).startswith(b"version https://git-lfs.github.com/spec/v1"):
                    pointers.append(rel)
            if not path.name.startswith(".") and not path.with_name(path.name + ".meta").is_file():
                missing_meta.append(rel)
    record("Assets populated", bool(files), len(files))
    record("No unresolved LFS pointers in Assets", not pointers, pointers)
    record("Asset files have metadata", not missing_meta, missing_meta)
    record("Metadata has valid GUIDs", not invalid_meta, invalid_meta)
    record("No duplicate metadata GUIDs", not duplicate_guids, duplicate_guids)

    try:
        sparse = subprocess.run(["git", "-C", str(root), "config", "--bool", "core.sparseCheckout"], capture_output=True, text=True)
        record("Not a sparse checkout", sparse.stdout.strip() != "true", sparse.stdout.strip() or "not enabled")
        lfs = subprocess.run(["git", "-C", str(root), "lfs", "fsck", "--pointers", "HEAD"], capture_output=True, text=True)
        record("Committed LFS pointer policy", lfs.returncode == 0, (lfs.stdout + lfs.stderr).strip())
    except OSError as error:
        record("Git/LFS available", False, str(error))
    return dict(root=str(root), editor=expected, checks=results,
                readiness="PASS" if all(r["status"] == "PASS" for r in results) else "FAIL",
                limitation="Source checks only: no package resolution, compilation, APK or headset validation.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--project", type=Path, default=Path(__file__).resolve().parents[1])
    parser.add_argument("--editor-root", type=Path, default=Path("C:/Program Files/Unity/Hub/Editor"))
    parser.add_argument("--output", type=Path)
    args = parser.parse_args()
    report = check(args.project.resolve(), args.editor_root.resolve())
    if args.output:
        args.output.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    for result in report["checks"]:
        print(result["status"] + "  " + result["check"])
    print(report["limitation"])
    raise SystemExit(0 if report["readiness"] == "PASS" else 1)

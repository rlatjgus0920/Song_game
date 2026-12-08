"""Inspect the local development tools without opening Unity or contacting GitHub."""

import json
import os
import pathlib
import subprocess
import sys


def command_result(executable, *arguments):
    try:
        result = subprocess.run(
            [str(executable), *arguments],
            capture_output=True,
            text=True,
            encoding="utf-8",
            errors="replace",
            timeout=30,
        )
        return {
            "passed": result.returncode == 0,
            "output": (result.stdout + result.stderr).strip(),
        }
    except (OSError, subprocess.TimeoutExpired) as error:
        return {"passed": False, "output": str(error)}


def main():
    root = pathlib.Path(__file__).resolve().parents[1]
    programs = pathlib.Path(os.environ.get("ProgramFiles", "C:/Program Files"))
    version_file = root / "ProjectSettings/ProjectVersion.txt"
    version = next(
        line.split(":", 1)[1].strip()
        for line in version_file.read_text(encoding="utf-8").splitlines()
        if line.startswith("m_EditorVersion:")
    )
    editor = programs / "Unity/Hub/Editor" / version / "Editor/Unity.exe"
    git = command_result(programs / "Git/cmd/git.exe", "--version")
    sdk = command_result(programs / "dotnet/dotnet.exe", "--list-sdks")
    in_venv = pathlib.Path(sys.prefix).resolve() == (root / ".venv").resolve()
    result = {
        "passed": in_venv and editor.is_file() and git["passed"] and sdk["passed"] and "10.0." in sdk["output"],
        "python_version": sys.version.split()[0],
        "project_virtual_environment": in_venv,
        "unity_version": version,
        "unity_editor_installed": editor.is_file(),
        "git": git,
        "dotnet_sdk": sdk,
        "scope": "Tool presence and execution only; does not verify Unity activation, package import, gameplay, or a Windows build.",
    }
    reports = root / "Reports"
    reports.mkdir(exist_ok=True)
    (reports / "environment.json").write_text(
        json.dumps(result, ensure_ascii=False, indent=2), encoding="utf-8"
    )
    print(json.dumps(result, ensure_ascii=True, indent=2))
    return 0 if result["passed"] else 1


if __name__ == "__main__":
    raise SystemExit(main())

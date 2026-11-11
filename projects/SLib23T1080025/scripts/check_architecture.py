#!/usr/bin/env python3
"""Check exact matrix coverage and source size; Python standard library only."""

import json
import os
from pathlib import Path
import re
import sys


PROJECT_DIR = Path(__file__).resolve().parent.parent
MATRIX_HEADING = "## 4. Feature-to-File Matrix"


def local_path(root, value):
    if not isinstance(value, str) or not value or Path(value).is_absolute():
        raise ValueError(f"Expected a relative project path, got {value!r}")
    path = (root / value).resolve()
    if not path.is_relative_to(root.resolve()):
        raise ValueError(f"Path escapes project root: {value}")
    return path


def load_config(root):
    config = json.loads((root / ".arch_config.json").read_text(encoding="utf-8"))
    if not isinstance(config, dict):
        raise ValueError("Configuration must be a JSON object")
    for key in ("source_dirs", "extensions", "exclude_dirs", "exclude_paths"):
        values = config.get(key)
        if not isinstance(values, list) or any(
            not isinstance(value, str) or not value for value in values
        ):
            raise ValueError(f"{key} must be a list of nonempty strings")
    if not config["source_dirs"] or not config["extensions"]:
        raise ValueError("source_dirs and extensions must not be empty")
    if any(not extension.startswith(".") for extension in config["extensions"]):
        raise ValueError("Extensions must start with a dot")
    limit = config.get("max_lines_default")
    if type(limit) is not int or limit < 1:
        raise ValueError("max_lines_default must be a positive integer")
    exceptions = config.get("exceptions_max_lines", {})
    if not isinstance(exceptions, dict):
        raise ValueError("exceptions_max_lines must be an object")
    for name, cap in exceptions.items():
        local_path(root, name)
        if type(cap) is not int or cap < 1:
            raise ValueError(f"Invalid line cap for {name}")
    local_path(root, config["doc_file"])
    for name in config["source_dirs"] + config["exclude_paths"]:
        local_path(root, name)
    return config


def collect_sources(root, config):
    sources = set()
    extensions = {extension.lower() for extension in config["extensions"]}
    excluded = {local_path(root, name) for name in config["exclude_paths"]}

    def ignored(path):
        resolved = path.resolve()
        return any(resolved == item or resolved.is_relative_to(item) for item in excluded)

    def walk_error(error):
        raise error

    for name in config["source_dirs"]:
        directory = local_path(root, name)
        if not directory.is_dir():
            raise ValueError(f"Configured source directory does not exist: {name}")
        if ignored(directory):
            continue
        for current, dirs, files in os.walk(directory, onerror=walk_error):
            parent = Path(current)
            dirs[:] = sorted(
                item for item in dirs
                if item not in config["exclude_dirs"]
                and not (parent / item).is_symlink()
                and not ignored(parent / item)
            )
            for item in files:
                path = parent / item
                if path.suffix.lower() in extensions and not ignored(path):
                    relative = path.relative_to(root).as_posix()
                    local_path(root, relative)
                    sources.add(relative)
    return sorted(sources)


def matrix_paths(document):
    if MATRIX_HEADING not in document:
        raise ValueError(f"Missing heading: {MATRIX_HEADING}")
    section = document.split(MATRIX_HEADING, 1)[1]
    section = re.split(r"^## ", section, maxsplit=1, flags=re.MULTILINE)[0]
    rows = [line for line in section.splitlines() if line.startswith("|")]
    if len(rows) < 3 or not re.match(r"^\|[\s:|\-]+\|$", rows[1]):
        raise ValueError("Feature-to-File Matrix must contain a Markdown table")
    return set(re.findall(r"`([^`\n]+)`", "\n".join(rows[2:])))


def check_architecture(root=PROJECT_DIR):
    root = Path(root).resolve()
    try:
        config = load_config(root)
        document = local_path(root, config["doc_file"]).read_text(encoding="utf-8")
        if not re.search(r"^```mermaid\s*$", document, flags=re.MULTILINE):
            raise ValueError("Architecture document is missing a Mermaid diagram")
        documented = matrix_paths(document)
        sources = collect_sources(root, config)
        if not sources:
            raise ValueError("No source files found; check scan configuration")
        errors = []
        for name in sources:
            if name not in documented:
                errors.append(f"Not registered by exact path in matrix: {name}")
            count = len((root / name).read_text(encoding="utf-8").splitlines())
            cap = config.get("exceptions_max_lines", {}).get(name, config["max_lines_default"])
            if count > cap:
                errors.append(f"{name}: {count} lines exceeds cap {cap}")
        for name in config.get("exceptions_max_lines", {}):
            if name not in sources:
                errors.append(f"Stale or excluded line-cap exception: {name}")
        return errors, len(sources)
    except (OSError, ValueError, KeyError, TypeError) as error:
        return [f"Configuration/document/source error: {error}"], 0


def main():
    errors, count = check_architecture()
    if errors:
        print("Architecture check FAILED:")
        for error in errors:
            print(f"  - {error}")
        return 1
    print(f"Architecture check PASSED: {count} source files, exact matrix coverage.")
    return 0


if __name__ == "__main__":
    sys.exit(main())

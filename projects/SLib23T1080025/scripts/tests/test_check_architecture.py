"""Regression checks for fail-closed configuration and exact path coverage."""

import importlib.util
import json
from pathlib import Path
import tempfile
import unittest


SPEC = importlib.util.spec_from_file_location(
    "check_architecture", Path(__file__).resolve().parents[1] / "check_architecture.py"
)
LINTER = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(LINTER)


class ArchitectureTests(unittest.TestCase):
    def setUp(self):
        self.temporary = tempfile.TemporaryDirectory()
        self.addCleanup(self.temporary.cleanup)
        self.root = Path(self.temporary.name)
        self.config = {
            "doc_file": "ARCHITECTURE.md",
            "max_lines_default": 450,
            "source_dirs": ["."],
            "extensions": [".cs", ".cshtml", ".html", ".htm", ".css", ".js", ".sql", ".py"],
            "exclude_dirs": ["bin", "obj", "__pycache__"],
            "exclude_paths": ["Web/wwwroot/lib"],
            "exceptions_max_lines": {},
        }
        self.write("Web/Views/One/Index.cshtml", "content\n")
        self.document(["Web/Views/One/Index.cshtml"])
        self.configure()

    def write(self, name, content):
        path = self.root / name
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(content, encoding="utf-8")

    def configure(self):
        self.write(".arch_config.json", json.dumps(self.config))

    def document(self, paths):
        cells = "<br>".join(f"`{path}`" for path in paths)
        self.write(
            "ARCHITECTURE.md",
            "```mermaid\nflowchart TD\n A --> B\n```\n"
            + LINTER.MATRIX_HEADING
            + "\n| Feature | Files |\n|---|---|\n| Example | " + cells + " |\n",
        )

    def test_valid_project(self):
        self.assertEqual(LINTER.check_architecture(self.root), ([], 1))

    def test_duplicate_basename_does_not_cover_another_view(self):
        self.write("Web/Views/Two/Index.cshtml", "content")
        errors, count = LINTER.check_architecture(self.root)
        self.assertEqual(count, 2)
        self.assertTrue(any("Web/Views/Two/Index.cshtml" in error for error in errors))

    def test_new_module_is_scanned(self):
        self.write("NewModule/Feature.cs", "class Feature {}")
        self.assertTrue(LINTER.check_architecture(self.root)[0])

    def test_generated_and_vendor_files_are_excluded(self):
        for name in ("Web/obj/Generated.cs", "Web/bin/Generated.cs", "Web/wwwroot/lib/vendor.js"):
            self.write(name, "vendor\n" * 500)
        self.assertEqual(LINTER.check_architecture(self.root), ([], 1))

    def test_all_owned_source_extensions_are_scanned(self):
        for extension in ("cs", "html", "htm", "css", "js", "sql", "py"):
            self.write(f"New/feature.{extension}", "content")
        errors, count = LINTER.check_architecture(self.root)
        self.assertEqual(count, 8)
        self.assertEqual(len(errors), 7)

    def test_line_cap_boundary(self):
        self.write("Web/Views/One/Index.cshtml", "line\n" * 450)
        self.assertFalse(LINTER.check_architecture(self.root)[0])
        self.write("Web/Views/One/Index.cshtml", "line\n" * 451)
        self.assertTrue(any("451" in error for error in LINTER.check_architecture(self.root)[0]))

    def test_invalid_json_fails(self):
        self.write(".arch_config.json", "{")
        self.assertTrue(LINTER.check_architecture(self.root)[0])

    def test_missing_config_fails(self):
        (self.root / ".arch_config.json").unlink()
        self.assertTrue(LINTER.check_architecture(self.root)[0])

    def test_missing_source_directory_fails(self):
        self.config["source_dirs"] = ["missing"]
        self.configure()
        self.assertTrue(LINTER.check_architecture(self.root)[0])

    def test_empty_scan_fails(self):
        self.config["extensions"] = [".java"]
        self.configure()
        self.assertTrue(LINTER.check_architecture(self.root)[0])

    def test_path_outside_project_fails(self):
        self.config["source_dirs"] = ["../"]
        self.configure()
        self.assertTrue(LINTER.check_architecture(self.root)[0])

    def test_missing_mermaid_fails(self):
        path = self.root / "ARCHITECTURE.md"
        path.write_text(path.read_text().replace("```mermaid", "```text"))
        self.assertTrue(LINTER.check_architecture(self.root)[0])

    def test_missing_matrix_table_fails(self):
        self.write("ARCHITECTURE.md", "```mermaid\nflowchart TD\n```\n" + LINTER.MATRIX_HEADING)
        self.assertTrue(LINTER.check_architecture(self.root)[0])

    def test_path_outside_matrix_does_not_count(self):
        self.document([])
        with (self.root / "ARCHITECTURE.md").open("a") as stream:
            stream.write("\n## 5. Other\n`Web/Views/One/Index.cshtml`\n")
        self.assertTrue(LINTER.check_architecture(self.root)[0])


if __name__ == "__main__":
    unittest.main()

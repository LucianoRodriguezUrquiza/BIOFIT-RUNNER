import pathlib
import sys
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT/"tools"))
from check_progress_report import missing_progress_files

class ProgressReportContracts(unittest.TestCase):
    def test_source_requires_both_reports(self):
        self.assertEqual(missing_progress_files({"Assets/BIOFIT-RUNNER/Scripts/foo.cs"}),
                         {"docs/REGISTRO_AVANCES.md","docs/ESTADO_ACTUAL.md"})

    def test_partial_report_fails(self):
        self.assertEqual(
            missing_progress_files({"tools/new.py","docs/ESTADO_ACTUAL.md"}),
            {"docs/REGISTRO_AVANCES.md"})

    def test_full_report_ok(self):
        self.assertFalse(missing_progress_files({
            "tests/test_new.py","docs/ESTADO_ACTUAL.md","docs/REGISTRO_AVANCES.md"}))

    def test_docs_only_ok(self):
        self.assertFalse(missing_progress_files({"README.md","docs/PROTOCOLO_DE_AVANCES.md"}))

    def test_tests_and_ci_require_report(self):
        for path in ("tests/test_new.py",".github/workflows/runner-preflight.yml"):
            self.assertTrue(missing_progress_files({path}))

    def test_master_context_links(self):
        master=(ROOT/"docs/INICIO_NUEVA_CONVERSACION.md").read_text(encoding="utf-8")
        readme=(ROOT/"README.md").read_text(encoding="utf-8")
        for term in ("ESTADO_ACTUAL.md","PROTOCOLO_DE_AVANCES.md"):
            self.assertIn(term,master)
            self.assertIn(term,readme)

if __name__ == "__main__":
    unittest.main()

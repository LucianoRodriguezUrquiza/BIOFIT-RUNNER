import pathlib
import unittest

ROOT=pathlib.Path(__file__).resolve().parents[1]
SRC=(ROOT/"tools/Diagnosticar-DiferenciasRunner.ps1").read_text(encoding="utf-8")

class LocalCollisionDiagnosisContracts(unittest.TestCase):
    """Estructural only: Windows PowerShell, Unity and git diff not executed here."""
    def test_three_exact_paths_and_pinned_sha(self):
        for s in [
            "Assets/BIOFIT-RUNNER.meta",
            "Assets/BIOFIT-RUNNER/Editor.meta",
            "Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs",
            "ExpectedCommit",
            "raw.githubusercontent.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/",
        ]:
            self.assertIn(s,SRC)
    def test_no_local_write_or_git_destructive_ops(self):
        for s in [
            "git init", "git add", "git commit", "git push", "git reset",
            "git clean", "git checkout", "git pull", "Move-Item", "Copy-Item",
            "Set-Content", "Out-File", "WriteAllText", "Remove-Item -LiteralPath $root",
        ]:
            self.assertNotIn(s,SRC)
        self.assertIn("Get-FileHash",SRC)
        self.assertIn("GUID local:",SRC)
        self.assertIn("GUID GitHub:",SRC)
        self.assertIn("--no-index --no-ext-diff",SRC)
        self.assertIn("System.Diagnostics.ProcessStartInfo",SRC)
        self.assertIn("core.autocrlf=false",SRC)
        self.assertIn("RedirectStandardError = $true",SRC)
        self.assertNotIn("\n      $diff=@(& git diff",SRC)
        self.assertIn("TrimEnd([char[]]@(13,10))",SRC)
        self.assertIn("DIAGNOSTICO FINALIZADO",SRC)

if __name__=="__main__":
    unittest.main()

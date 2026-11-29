import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
SCRIPT = ROOT / "tools/Actualizar-BiofitRunner.ps1"

class PowerShellUpdaterContracts(unittest.TestCase):
    """Solo prueban las restricciones estáticas; no ejecutan Windows PowerShell."""
    @classmethod
    def setUpClass(cls):
        cls.s = SCRIPT.read_text(encoding="utf-8")

    def test_pinned_commit_and_own_code_only(self):
        for term in (
            "ValidatePattern('^[0-9a-fA-F]{40}$')",
            "Assets/BIOFIT-RUNNER/(?:Editor|Scripts)",
            "raw.githubusercontent.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/",
            "Assets\\UnityTechnologies\\Endless Runner\\Scenes\\Main.unity",
            "Get-Process -Name Unity",
            "ProjectSettings",
        ):
            self.assertIn(term, self.s)

    def test_preflight_and_backup_precede_copy(self):
        self.assertLess(self.s.index("CONFLICTO:"), self.s.index("Copy-Item -LiteralPath $change.Staged"))
        self.assertLess(self.s.index("Copy-Item -LiteralPath $change.Destination -Destination $copy"),
                        self.s.index("Copy-Item -LiteralPath $change.Staged"))
        self.assertIn("sync-state.json", self.s)
        self.assertIn("Get-FileHash -Algorithm SHA256", self.s)
        self.assertIn("if ($Preview)", self.s)

    def test_no_git_destructive_commands(self):
        for term in ("git reset", "git clean", "git checkout",
                     "git push", "ProjectSettings.asset",
                     "PlayerData.NewSave(", "EditorBuildSettings.scenes ="):
            self.assertNotIn(term, self.s)

    def test_contract_is_documented(self):
        doc=(ROOT/"docs/FLUJO_AUTOMATIZADO.md").read_text(encoding="utf-8")
        for item in ("PowerShell", "mínimo", "SHA-256", "Backups",
                     "no ejecuta PowerShell", "Unity", "Android"):
            self.assertIn(item, doc)
        self.assertIn("FLUJO_UNICO_PUBLICO.md",
            (ROOT/"README.md").read_text(encoding="utf-8"))
        self.assertIn("INICIO_NUEVA_CONVERSACION.md",
            (ROOT/"README.md").read_text(encoding="utf-8"))

if __name__ == "__main__":
    unittest.main()

import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
PATH = ROOT / "Assets/BIOFIT-RUNNER/Editor/BiofitRunnerTutorialUiPatch.cs"

class TutorialUiPatchContracts(unittest.TestCase):
    """Pruebas estructurales: no compilan Unity, no prueban Android."""
    def setUp(self):
        self.code = PATH.read_text(encoding="utf-8")

    def test_diagnosis_and_patch_are_separate(self):
        for token in (
            "public static void Diagnose()",
            "public static void Apply()",
            "private static Found FindTargets(out string why)",
            'overlay.Find("TutorialText/Text")',
            'overlay.Find("BlockerTop")',
            'overlay.Find("BlockerBottom")',
            'scene.path != MainPath',
            "EditorApplication.isPlayingOrWillChangePlaymode",
            "scaler.matchWidthOrHeight, 0f",
        ):
            self.assertIn(token, self.code)

    def test_historical_patch_methods_hidden(self):
        self.assertNotIn('[MenuItem(',self.code)
        self.assertIn('public static void PolishTutorial()',self.code)
        self.assertIn('public static void HideInitialTutorialArrow()',self.code)

    def test_backup_precedes_modification(self):
        self.assertIn("SaveCurrentModifiedScenesIfUserWantsTo()", self.code)
        self.assertIn("if (scene.isDirty)", self.code)
        self.assertLess(self.code.index("File.Copy(original, backup, false);"),
                        self.code.index("Undo.RecordObjects("))
        self.assertLess(self.code.index("File.Copy(original, backup, false);"),
                        self.code.index("EditorSceneManager.SaveScene(scene)"))
        self.assertIn("if (IsPatched(x))", self.code)

    def test_expected_visual_change_only(self):
        for token in (
            "new Vector2(540f, 100f)",
            "new Vector2(0f, -100f)",
            "x.text.fontSize = 32;",
            "MaxTopAlpha = 0.50f",
            "MaxBottomAlpha = 0.65f",
            "x.text.raycastTarget = false;",
        ):
            self.assertIn(token, self.code)
        for forbidden in (
            "PlayerData.NewSave(", "tutorialDone =", ".SetActive(",
            "DestroyImmediate(", "AssetDatabase.DeleteAsset(",
            "EditorBuildSettings.scenes =", "trackManager.laneOffset =",
        ):
            self.assertNotIn(forbidden, self.code)

    def test_docs_are_explicit_on_limits(self):
        d = (ROOT / "docs/TUTORIAL_UI_R03.md").read_text(encoding="utf-8")
        for phrase in ("PowerShell", "Backups", "9:16", "9:20",
                       "no compilan Unity", "no redistribuye"):
            self.assertIn(phrase, d)

if __name__ == "__main__":
    unittest.main()

import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
SCRIPT = ROOT / "Assets/BIOFIT-RUNNER/Editor/BiofitRunnerTutorialUiPatch.cs"

class TutorialArrowContracts(unittest.TestCase):
    """Contratos de seguridad ESTÁTICOS: no se compila Unity ni se prueba APK."""

    @classmethod
    def setUpClass(cls):
        cls.script = SCRIPT.read_text(encoding="utf-8")
        a = cls.script.index("public static void HideInitialTutorialArrow()")
        b = cls.script.index("[MenuItem(\"BIOFIT RUNNER/3.",a)
        cls.body = cls.script[a:b]

    def test_menu_and_strict_target(self):
        for t in (
            'BIOFIT RUNNER/6. Ocultar flecha pre-tutorial (backup previo)',
            "if (!IsPolished(x))",
            'textGroup.Find("Image")',
            'arrow.GetComponent<Image>()',
            'arrow.GetComponent<Animator>()',
            'arrow.GetComponent<Button>() != null',
            'arrowImage.enabled = false;',
            'arrowAnimator.enabled = false;',
        ):
            self.assertIn(t,self.script)

    def test_backup_before_edit(self):
        s=self.body
        self.assertIn("SaveCurrentModifiedScenesIfUserWantsTo()",s)
        self.assertIn("if (scene.isDirty)",s)
        self.assertLess(s.index("File.Copy(original, backup, false);"),
                        s.index("arrowImage.enabled = false;"))
        self.assertLess(s.index("File.Copy(original, backup, false);"),
                        s.index("EditorSceneManager.SaveScene(scene)"))
        self.assertIn("if (!arrowImage.enabled &&",s)
        self.assertIn("Main_SinFlecha_",s)
        self.assertIn("EditorSceneManager.SaveScene(scene)",s)

    def test_no_runner_logic_or_deletion(self):
        for forbidden in (
            'SetActive(', 'Destroy(', 'DestroyImmediate(', 'AssetDatabase.DeleteAsset(',
            'PlayerData.', 'tutorialDone =', 'runButton.', 'trackManager.',
            'x.top.', 'x.bottom.', 'x.text.text =',
            'EditorBuildSettings.scenes =',
        ):
            self.assertNotIn(forbidden,self.body)

    def test_docs_and_project_method(self):
        doc=(ROOT/"docs/TUTORIAL_UI_R05.md").read_text(encoding="utf-8")
        for t in ("PowerShell","9:16","9:20","backup","no compilan Unity","RUN!","R0.5"):
            self.assertIn(t,doc)
        self.assertIn("TUTORIAL_UI_R05.md",
            (ROOT/"README.md").read_text(encoding="utf-8"))

if __name__=="__main__":
    unittest.main()

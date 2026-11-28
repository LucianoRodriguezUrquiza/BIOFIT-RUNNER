import pathlib
import unittest

ROOT=pathlib.Path(__file__).resolve().parents[1]
SCRIPT=ROOT/"Assets/BIOFIT-RUNNER/Editor/BiofitRunnerTutorialUiPatch.cs"

class TutorialPolishContracts(unittest.TestCase):
    """Pruebas estaticas; NO ejecutan Unity, Android ni pruebas visuales."""
    @classmethod
    def setUpClass(cls):
        cls.s=SCRIPT.read_text(encoding="utf-8")

    def test_menu_and_idempotence(self):
        for term in (
            'BIOFIT RUNNER/5. Mejorar pantalla pre-tutorial (backup previo)',
            'private static bool IsPolished(Found x)',
            'if (IsPolished(x))',
            'if (!IsPatched(x))',
            'EditorApplication.isPlayingOrWillChangePlaymode',
            'scene.path != MainPath',
        ):
            self.assertIn(term, self.s)

    def test_visual_contrast_and_text(self):
        for term in (
            'x.text.text = "TAP RUN! TO START\\nTUTORIAL";',
            'x.text.fontSize = 38;',
            'new Vector2(0f, -145f)',
            'new Vector2(560f, 104f)',
            'Undo.AddComponent<Outline>(x.text.gameObject)',
            'outline.effectColor',
            'x.text.raycastTarget = false;',
            'SetAlpha(x.top, 0f)',
            'SetAlpha(x.bottom, 0f)',
        ):
            self.assertIn(term, self.s)

    def test_backup_precedes_edit_and_preserves_input(self):
        start=self.s.index('public static void PolishTutorial()')
        end=self.s.index('private static bool IsPolished(Found x)',start)
        body=self.s[start:end]
        self.assertLess(body.index('File.Copy(original, backup, false);'),
                        body.index('Undo.RecordObjects('))
        self.assertLess(body.index('File.Copy(original, backup, false);'),
                        body.index('EditorSceneManager.SaveScene(scene)'))
        for forbidden in (
            'PlayerData.', 'SetActive(', '.raycastTarget = true;',
            'runButton.', 'trackManager.', 'DestroyImmediate(',
            'AssetDatabase.DeleteAsset(', 'EditorBuildSettings.scenes ='
        ):
            self.assertNotIn(forbidden, body)
        self.assertIn('EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()',body)

    def test_documented_as_editor_only(self):
        docs=(ROOT/"docs/TUTORIAL_UI_R04.md").read_text(encoding="utf-8")
        for term in ('PowerShell','backup','9:16','9:20','APK',
                     'Unity Editor','R0.4','no validado'):
            self.assertIn(term,docs)

if __name__=="__main__":
    unittest.main()

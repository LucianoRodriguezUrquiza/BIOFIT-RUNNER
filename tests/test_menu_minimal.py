import pathlib
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
EDITOR = ROOT/"Assets/BIOFIT-RUNNER/Editor"
BUILD = (EDITOR/"BiofitRunnerAndroidBuild.cs").read_text(encoding="utf-8")
PATCH = (EDITOR/"BiofitRunnerTutorialUiPatch.cs").read_text(encoding="utf-8")

class MinimalMenu(unittest.TestCase):
    """Contratos estaticos; requieren prueba real en Unity Editor."""
    def test_only_two_commands(self):
        attrs=[line.strip() for text in (BUILD,PATCH)
               for line in text.splitlines() if '[MenuItem(' in line]
        self.assertEqual(attrs,[
            '[MenuItem("BIOFIT RUNNER/1. Abrir Main (luego Play)")]',
            '[MenuItem("BIOFIT RUNNER/2. Compilar APK Android (fecha y hora)")]'
        ])

    def test_safe_main_open(self):
        start=BUILD.index('public static void OpenMain()')
        end=BUILD.index('[MenuItem("BIOFIT RUNNER/2.',start)
        body=BUILD[start:end]
        for token in (
            'AssetDatabase.LoadAssetAtPath<SceneAsset>(main)',
            'EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()',
            'EditorSceneManager.OpenScene(main, OpenSceneMode.Single)',
            'EditorApplication.isPlayingOrWillChangePlaymode'
        ):
            self.assertIn(token,body)
        for forbidden in ('EditorApplication.isPlaying = true','SaveScene(',
                          'EditorBuildSettings.scenes =','AssetDatabase.DeleteAsset('):
            self.assertNotIn(forbidden,body)

    def test_old_patch_code_retained_without_menu(self):
        self.assertNotIn('[MenuItem(',PATCH)
        for name in ('Diagnose','Apply','PolishTutorial','HideInitialTutorialArrow'):
            self.assertIn('public static void '+name+'()',PATCH)

if __name__=='__main__':
    unittest.main()

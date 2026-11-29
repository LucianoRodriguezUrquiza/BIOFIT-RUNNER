import pathlib
import unittest

ROOT=pathlib.Path(__file__).resolve().parents[1]
SOURCE=ROOT/"Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs"

class AndroidBuildMenuContracts(unittest.TestCase):
    """Contratos estáticos; no aseguran compilación semántica Unity."""
    def test_custom_menu_and_dynamic_apk_file(self):
        src=SOURCE.read_text(encoding="utf-8")
        for part in [
            '[MenuItem("BIOFIT RUNNER/1. Abrir Main (luego Play)")]',
            '[MenuItem("BIOFIT RUNNER/2. Compilar APK Android (fecha y hora)")]',
            'DateTime.Now.ToString("yyyyMMdd_HHmmss")',
            'BuildPipeline.BuildPlayer(options)',
            'AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult contentResult)',
            'AddressableAssetSettingsDefaultObject.Settings',
            '!string.IsNullOrEmpty(contentResult.Error)',
            'BuildTarget.Android',
            'EditorUserBuildSettings.buildAppBundle = false;',
            'EditorUserBuildSettings.exportAsGoogleAndroidProject = false;',
            'com.biofitgame.runner',
            'report.summary.result != BuildResult.Succeeded',
            'EditorUtility.RevealInFinder(output)',
        ]:
            self.assertIn(part,src)

    def test_addressables_default_settings_namespace(self):
        src=SOURCE.read_text(encoding="utf-8")
        # AddressableAssetSettingsDefaultObject is in UnityEditor.AddressableAssets,
        # not UnityEditor.AddressableAssets.Settings or .Build.
        self.assertIn('using UnityEditor.AddressableAssets;',src)
        self.assertIn('using UnityEditor.AddressableAssets.Build;',src)
        self.assertIn('using UnityEditor.AddressableAssets.Settings;',src)
        self.assertIn('AddressableAssetSettingsDefaultObject.Settings',src)

    def test_open_main_is_safe_and_menu_minimal(self):
        src=SOURCE.read_text(encoding="utf-8")
        self.assertEqual(src.count('[MenuItem('),2)
        for token in (
            'public static void OpenMain()',
            'EditorApplication.isPlayingOrWillChangePlaymode',
            'AssetDatabase.LoadAssetAtPath<SceneAsset>(main)',
            'SceneManager.GetActiveScene().path == main',
            'SaveCurrentModifiedScenesIfUserWantsTo()',
            'EditorSceneManager.OpenScene(main, OpenSceneMode.Single)',
        ):
            self.assertIn(token,src)
        self.assertNotIn('EditorApplication.isPlaying = true',src)
        self.assertNotIn('1. Verificar base Android',src)

    def test_explicit_main_and_shop_not_promotional_start(self):
        src=SOURCE.read_text(encoding="utf-8")
        self.assertIn('SceneFolder + "Main.unity"',src)
        self.assertIn('SceneFolder + "Shop.unity"',src)
        self.assertNotIn('SceneFolder + "Start.unity"',src)
        self.assertIn('AssetDatabase.LoadAssetAtPath<SceneAsset>(path)',src)

    def test_restoration_and_no_original_asset_mutations(self):
        src=SOURCE.read_text(encoding="utf-8")
        self.assertIn('finally',src)
        for part in ['buildAppBundle = oldBundle','exportAsGoogleAndroidProject = oldExport',
            'PlayerSettings.productName = oldProduct','oldIdentifier']:
            self.assertIn(part,src)
        self.assertNotIn('EditorBuildSettings.scenes =',src)
        self.assertNotIn('EditorUserBuildSettings.SwitchActiveBuildTarget',src)
        self.assertNotIn('AssetDatabase.DeleteAsset',src)

    def test_documented_git_workflow_and_build(self):
        guide=(ROOT/"docs/BOTON_COMPILAR_ANDROID.md").read_text(encoding="utf-8")
        self.assertIn("C:\\Users\\Capo\\Documents\\BIOFIT-RUNNER-UNITY",guide)
        self.assertIn("git pull --ff-only",guide)
        self.assertNotIn("Invoke-WebRequest",guide)
        self.assertIn("No sobreescribir la instalación local",guide)
        self.assertIn("1. Abrir Main (luego Play)",guide)
        self.assertIn("2. Compilar APK Android (fecha y hora)",guide)

if __name__=="__main__":
    unittest.main()

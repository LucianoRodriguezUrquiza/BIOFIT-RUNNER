#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Build;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Biofit.Runner.Editor
{
    /// <summary>
    /// Acceso a Main y compilación Android de Trash Dash 2.0.0 local.
    /// No copia assets de terceros ni modifica el firmware o las escenas originales.
    /// Se instala una única vez en Assets/BIOFIT-RUNNER/Editor/.
    /// </summary>
    public static class BiofitRunnerAndroidBuild
    {
        // Probadas como escenas presentes por el usuario en Unity 6.3.
        // Start es promocional; SampleScene pertenece al proyecto vacío.
        private const string SceneFolder = "Assets/UnityTechnologies/Endless Runner/Scenes/";
        private static readonly string[] GameScenes = {
            SceneFolder + "Main.unity",
            SceneFolder + "Shop.unity"
        };

        // Abrir Main en Edit Mode; el usuario presiona Play manualmente.
        [MenuItem("BIOFIT RUNNER/1. Abrir Main (luego Play)")]
        public static void OpenMain()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER — Main",
                    "Detené Play antes de cambiar de escena.", "Aceptar");
                return;
            }

            string main = GameScenes[0];
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(main) == null)
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER — Main",
                    "No se encontró la escena Main en:\n" + main +
                    "\nRevisá la importación local de Trash Dash.", "Aceptar");
                return;
            }

            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path == main)
            {
                Debug.Log("[BIOFIT RUNNER] Main ya está abierta; presioná Play.");
                return;
            }

            // Pedir autorización para guardar cambios antes de cerrar otra escena.
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.Log("[BIOFIT RUNNER] Apertura cancelada; no se cambió escena.");
                return;
            }

            EditorSceneManager.OpenScene(main, OpenSceneMode.Single);
            Debug.Log("[BIOFIT RUNNER] Escena Main abierta. Presioná Play.");
        }

        [MenuItem("BIOFIT RUNNER/2. Compilar APK Android (fecha y hora)")]
        public static void BuildAndroidApk()
        {
            string error = CheckRequirements();
            if (error != null)
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER — no se puede compilar",
                    error, "Aceptar");
                Debug.LogError("[BIOFIT RUNNER] " + error);
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            if (string.IsNullOrEmpty(projectRoot))
                throw new InvalidOperationException("No se pudo identificar la carpeta raíz del proyecto.");

            string outputFolder = Path.Combine(projectRoot, "Builds");
            Directory.CreateDirectory(outputFolder);
            string output = Path.Combine(outputFolder,
                "BIOFIT_RUNNER_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".apk");

            bool oldBundle = EditorUserBuildSettings.buildAppBundle;
            bool oldExport = EditorUserBuildSettings.exportAsGoogleAndroidProject;
            string oldProduct = PlayerSettings.productName;
            string oldIdentifier = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android);

            try
            {
                // Identificador independiente para no sobrescribir BIOFIT DASH.
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,
                    "com.biofitgame.runner");
                PlayerSettings.productName = "BIOFIT RUNNER";
                EditorUserBuildSettings.buildAppBundle = false;
                EditorUserBuildSettings.exportAsGoogleAndroidProject = false;

                // Scene List local puede seguir teniendo Start: la build usa
                // explícitamente Main primero y Shop segundo, sin editarla.
                var options = new BuildPlayerOptions
                {
                    scenes = GameScenes,
                    locationPathName = output,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };
                Debug.Log("[BIOFIT RUNNER] Iniciando APK con Main, Shop -> " + output);
                // Importante: en Editor los Addressables pueden cargarse desde el
                // Asset Database. En Android se necesitan los bundles y catalogos
                // construidos para el target Android ANTES de BuildPlayer.
                var addressableSettings = AddressableAssetSettingsDefaultObject.Settings;
                if (addressableSettings == null)
                    throw new InvalidOperationException(
                        "No se encontraron ajustes Addressables. " +
                        "Abrí Window > Asset Management > Addressables > Groups y verificá el paquete Trash Dash.");

                Debug.Log("[BIOFIT RUNNER] Construyendo Addressables para Android antes de la APK...");
                AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult contentResult);
                if (contentResult == null || !string.IsNullOrEmpty(contentResult.Error))
                    throw new InvalidOperationException(
                        "Falló la compilación de Addressables: " +
                        (contentResult == null ? "sin reporte" : contentResult.Error) +
                        ". Revisá la Console y las rutas LocalBuildPath/LocalLoadPath. No se generó una APK nueva.");
                Debug.Log("[BIOFIT RUNNER] Addressables construidos para Android.");

                BuildReport report = BuildPipeline.BuildPlayer(options);
                if (report == null || report.summary.result != BuildResult.Succeeded ||
                    !File.Exists(output))
                {
                    string state = report == null ? "Sin reporte" : report.summary.result.ToString();
                    throw new InvalidOperationException(
                        "Falló la generación de la APK (" + state +
                        "). Revisá Console y Editor.log. No se garantiza una APK válida.");
                }

                Debug.Log("[BIOFIT RUNNER] APK creada: " + output +
                    " (" + report.summary.totalSize + " bytes). " +
                    "Todavía requiere prueba real en Android.");
                EditorUtility.RevealInFinder(output);
                EditorUtility.DisplayDialog("BIOFIT RUNNER — compilación completada",
                    "Se generó la APK en:\n" + output +
                    "\n\nInstalala y comprobá el juego en Android. No implica BLE validado.",
                    "Aceptar");
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                EditorUtility.DisplayDialog("BIOFIT RUNNER — compilación fallida",
                    "No se confirmó una APK válida. " +
                    "Abrí Console para revisar el error.\n\n" + ex.Message,
                    "Aceptar");
            }
            finally
            {
                EditorUserBuildSettings.buildAppBundle = oldBundle;
                EditorUserBuildSettings.exportAsGoogleAndroidProject = oldExport;
                PlayerSettings.productName = oldProduct;
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, oldIdentifier);
            }
        }

        private static string CheckRequirements()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return "Detené Play antes de compilar.";
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                return "Primero activá Android en File > Build Profiles. " +
                       "No hace falta volver ahí para las compilaciones siguientes.";
            // R0.4 must not silently ship the unpatched automatic runner.
            string runtime = Path.Combine(Application.dataPath,
                "UnityTechnologies/Endless Runner/Runtime");
            string track = Path.Combine(runtime,"Tracks/TrackManager.cs");
            string character = Path.Combine(runtime,"Characters/CharacterInputController.cs");
            string native = Path.Combine(runtime,"Tracks/BiofitRunnerNativeMotion.cs");
            if (!File.Exists(track) || !File.Exists(character) || !File.Exists(native) ||
                !File.ReadAllText(track).Contains("BIOFIT_R04 WORLD_GATE") ||
                !File.ReadAllText(character).Contains("BIOFIT_R04 GESTURE_API"))
                return "Falta la integracion local R0.4. Cerra Unity y ejecuta tools/Aplicar-ControlCorporalR04.ps1.";
            string practice = Path.Combine(runtime,"Tracks/BiofitRunnerPracticeNative.cs");
            if (!File.Exists(practice) || !File.ReadAllText(track).Contains("BIOFIT_R07 NO_OBSTACLES") ||
                !File.ReadAllText(character).Contains("BIOFIT_R07 SNAPSHOT"))
                return "Falta R0.7 local: cerra Unity y ejecuta tools/Aplicar-PracticeR07.ps1.";
            if(!File.ReadAllText(native).Contains("BodySpeed") || !File.ReadAllText(practice).Contains("StartSelected") || !File.ReadAllText(track).Contains("BIOFIT_R08 SPEED"))
                return "Falta R0.8 local: cerra Unity y ejecuta tools/Aplicar-ControlR08.ps1.";
            if(!File.ReadAllText(practice).Contains("MENU_LAYER"))
                return "Falta R0.8.1 local: cerra Unity y ejecuta tools/Aplicar-MenuR081.ps1.";
            for (int i = 0; i < GameScenes.Length; i++)
            {
                string path = GameScenes[i];
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
                    return "No existe esta escena de Trash Dash:\n" + path +
                           "\nComprobá el nombre real y la ruta en Project. " +
                           "No reinstales el paquete.";
            }
            return null;
        }
    }
}
#endif

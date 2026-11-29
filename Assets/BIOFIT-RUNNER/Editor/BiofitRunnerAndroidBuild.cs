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
    /// Compilación de la edición Trash Dash 2.0.0 IMPORTADA LOCALMENTE.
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

        [MenuItem("BIOFIT RUNNER/1. Verificar base Android")]
        public static void VerifyAndroid()
        {
            string error = CheckRequirements();
            if (error != null)
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER — verificar", error, "Aceptar");
                Debug.LogError("[BIOFIT RUNNER] " + error);
                return;
            }

            Debug.Log("[BIOFIT RUNNER] Android activo, escenas Main/Shop presentes. " +
                      "Sin cambios en la Scene List. No es una prueba de APK, Addressables ni BLE.");
            EditorUtility.DisplayDialog("BIOFIT RUNNER — base verificada",
                "Android activo y escenas Main/Shop encontradas. " +
                "La comprobación no certifica que la APK funcione. " +
                "Podés usar '2. Compilar APK Android'.", "Aceptar");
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

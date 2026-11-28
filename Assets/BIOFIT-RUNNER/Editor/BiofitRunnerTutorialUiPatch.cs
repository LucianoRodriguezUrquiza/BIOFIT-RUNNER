#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Biofit.Runner.Editor
{
    /// <summary>
    /// Parche VISUAL del primer tutorial. No altera Run, PlayerData,
    /// deteccion de movimiento, BLE, fisica ni mecanicas.
    /// </summary>
    public static class BiofitRunnerTutorialUiPatch
    {
        private const string MainPath =
            "Assets/UnityTechnologies/Endless Runner/Scenes/Main.unity";
        private const float MaxTopAlpha = 0.50f;
        private const float MaxBottomAlpha = 0.65f;

        private sealed class Found
        {
            public RectTransform rect;
            public Text text;
            public Image top;
            public Image bottom;
        }

        [MenuItem("BIOFIT RUNNER/3. Diagnosticar tutorial (sin cambios)")]
        public static void Diagnose()
        {
            string why;
            Found x = FindTargets(out why);
            if (x == null)
            {
                Debug.LogWarning("[BIOFIT RUNNER] " + why);
                EditorUtility.DisplayDialog("BIOFIT RUNNER - diagnostico", why, "Aceptar");
                return;
            }
            string report =
                "Texto: " + x.text.text + "\nFuente: " + x.text.fontSize +
                "\nAnclaje: " + x.rect.anchorMin +
                "\nPosicion: " + x.rect.anchoredPosition +
                "\nTamano: " + x.rect.sizeDelta +
                "\nOpacidad superior: " + x.top.color.a.ToString("F2") +
                "\nOpacidad inferior: " + x.bottom.color.a.ToString("F2") +
                "\n\nNo se modifico ningun archivo.";
            Debug.Log("[BIOFIT RUNNER] " + report);
            EditorUtility.DisplayDialog("BIOFIT RUNNER - diagnostico", report, "Aceptar");
        }

        [MenuItem("BIOFIT RUNNER/4. Corregir tutorial (backup previo)")]
        public static void Apply()
        {
            string why;
            Found x = FindTargets(out why);
            if (x == null)
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER - cancelado", why, "Aceptar");
                return;
            }
            if (IsPatched(x))
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER",
                    "El tutorial ya tiene estos ajustes. No se modifico nada.", "Aceptar");
                return;
            }
            if (!EditorUtility.DisplayDialog("BIOFIT RUNNER - R0.3",
                "Se movera y reducira SOLO el texto del tutorial y se suavizaran " +
                "dos capas oscuras. Se creara una copia de Main.unity ANTES del cambio. " +
                "El boton RUN y la logica del juego no se modificaran.",
                "Aplicar", "Cancelar"))
                return;

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            Scene scene = SceneManager.GetActiveScene();
            if (scene.isDirty)
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER",
                    "La escena sigue teniendo cambios sin guardar. Guardala primero.",
                    "Aceptar");
                return;
            }

            string project = Directory.GetParent(Application.dataPath).FullName;
            string original = Path.Combine(project, MainPath.Replace('/',
                Path.DirectorySeparatorChar));
            if (!File.Exists(original))
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER",
                    "No existe el archivo: " + original, "Aceptar");
                return;
            }

            string backupDir = Path.Combine(project, "Backups", "BIOFIT-RUNNER", "Tutorial");
            Directory.CreateDirectory(backupDir);
            string backup = Path.Combine(backupDir,
                "Main_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".unity");
            if (File.Exists(backup))
                throw new IOException("El backup ya existe: " + backup);
            File.Copy(original, backup, false);

            Undo.RecordObjects(new UnityEngine.Object[] { x.rect, x.text, x.top, x.bottom },
                "BIOFIT RUNNER - correccion UI tutorial");
            // Conservar el texto como hijo de TutorialText para mantener su activacion.
            x.rect.anchorMin = new Vector2(0.5f, 0.5f);
            x.rect.anchorMax = new Vector2(0.5f, 0.5f);
            x.rect.pivot = new Vector2(0.5f, 0.5f);
            x.rect.anchoredPosition = new Vector2(0f, -100f);
            x.rect.sizeDelta = new Vector2(540f, 100f);
            x.text.fontSize = 32;
            x.text.alignment = TextAnchor.MiddleCenter;
            x.text.horizontalOverflow = HorizontalWrapMode.Wrap;
            x.text.verticalOverflow = VerticalWrapMode.Truncate;
            x.text.resizeTextForBestFit = false;
            x.text.raycastTarget = false;
            // Mantener ambas capas y sus raycasts: solo bajar opacidad.
            ReduceAlpha(x.top, MaxTopAlpha);
            ReduceAlpha(x.bottom, MaxBottomAlpha);

            EditorUtility.SetDirty(x.rect);
            EditorUtility.SetDirty(x.text);
            EditorUtility.SetDirty(x.top);
            EditorUtility.SetDirty(x.bottom);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER - no guardado",
                    "La escena no se pudo guardar. Backup disponible:\n" + backup,
                    "Aceptar");
                return;
            }
            string done = "Modificacion visual guardada.\n\nBackup previo:\n" +
                backup + "\n\nProbar 9:16 y 9:20 en Unity. La APK no fue validada.";
            Debug.Log("[BIOFIT RUNNER] " + done);
            EditorUtility.DisplayDialog("BIOFIT RUNNER - completado", done, "Aceptar");
        }

        private static Found FindTargets(out string why)
        {
            why = null;
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                why = "Detene Play antes de usar esta herramienta.";
                return null;
            }
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || scene.path != MainPath)
            {
                why = "Abrir Main como escena activa:\n" + MainPath +
                      "\nEscena actual: " + scene.path;
                return null;
            }

            Transform ui = null;
            foreach (GameObject root in scene.GetRootGameObjects())
                if (root.name == "UICamera") { ui = root.transform; break; }
            Transform loadout = ui == null ? null : ui.Find("Loadout");
            Transform overlay = loadout == null ? null : loadout.Find("TutorialOverlay");
            Transform label = overlay == null ? null : overlay.Find("TutorialText/Text");
            Transform top = overlay == null ? null : overlay.Find("BlockerTop");
            Transform bottom = overlay == null ? null : overlay.Find("BlockerBottom");
            Text prompt = label == null ? null : label.GetComponent<Text>();
            RectTransform rect = label as RectTransform;
            Image topImage = top == null ? null : top.GetComponent<Image>();
            Image bottomImage = bottom == null ? null : bottom.GetComponent<Image>();

            if (prompt == null || rect == null || topImage == null || bottomImage == null)
            {
                why = "No coincide la estructura local esperada: " +
                      "UICamera/Loadout/TutorialOverlay/{TutorialText/Text, " +
                      "BlockerTop, BlockerBottom}. No se cambiaron archivos. " +
                      "Manda captura de Hierarchy.";
                return null;
            }
            if (string.IsNullOrEmpty(prompt.text) ||
                prompt.text.IndexOf("tutorial", StringComparison.OrdinalIgnoreCase) < 0)
            {
                why = "Texto inesperado: " + prompt.text + ". No se modifico nada.";
                return null;
            }
            CanvasScaler scaler = loadout.GetComponent<CanvasScaler>();
            if (scaler == null ||
                scaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize ||
                !Mathf.Approximately(scaler.matchWidthOrHeight, 0f))
            {
                why = "Loadout debe conservar Scale With Screen Size y Match=0 (Width). " +
                      "No se modifico nada.";
                return null;
            }

            return new Found { rect = rect, text = prompt,
                               top = topImage, bottom = bottomImage };
        }

        private static bool IsPatched(Found x)
        {
            return x.rect.anchorMin == new Vector2(0.5f, 0.5f) &&
                   x.rect.anchorMax == new Vector2(0.5f, 0.5f) &&
                   (x.rect.anchoredPosition - new Vector2(0, -100f)).sqrMagnitude < 0.01f &&
                   (x.rect.sizeDelta - new Vector2(540f, 100f)).sqrMagnitude < 0.01f &&
                   x.text.fontSize == 32 &&
                   !x.text.raycastTarget &&
                   x.top.color.a <= MaxTopAlpha + 0.001f &&
                   x.bottom.color.a <= MaxBottomAlpha + 0.001f;
        }

        private static void ReduceAlpha(Image image, float maxAlpha)
        {
            Color c = image.color;
            c.a = Mathf.Min(c.a, maxAlpha);
            image.color = c;
        }
    }
}
#endif

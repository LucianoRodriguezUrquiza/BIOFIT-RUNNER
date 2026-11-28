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

        // Segunda etapa visual: elimina las franjas rectangulares sin desactivar
        // los bloqueadores. Permanecen sus raycasts y el flujo tutorial original.
        [MenuItem("BIOFIT RUNNER/5. Mejorar pantalla pre-tutorial (backup previo)")]
        public static void PolishTutorial()
        {
            string why;
            Found x = FindTargets(out why);
            if (x == null)
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER - sin cambios", why, "Aceptar");
                return;
            }
            if (IsPolished(x))
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER",
                    "El pre-tutorial ya tiene el nuevo diseño. No se modifico nada.",
                    "Aceptar");
                return;
            }
            if (!IsPatched(x))
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER - estado inesperado",
                    "Este ajuste requiere el parche visual anterior (opcion 4) " +
                    "y los valores que ya se probaron. No se modifico nada. " +
                    "Ejecuta primero Diagnosticar tutorial e informa los valores.",
                    "Aceptar");
                return;
            }
            if (!EditorUtility.DisplayDialog("BIOFIT RUNNER - pre-tutorial",
                "Se eliminaran VISUALMENTE las dos franjas oscuras, se ampliara " +
                "la instruccion y se agregara un borde de texto legible. " +
                "Los bloqueadores y sus raycasts seguiran activos. Se guardara " +
                "una copia de Main.unity antes de modificarla.",
                "Aplicar", "Cancelar"))
                return;

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            Scene scene = SceneManager.GetActiveScene();
            if (scene.isDirty)
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER - sin cambios",
                    "La escena tiene modificaciones sin guardar. Guardala primero.",
                    "Aceptar");
                return;
            }
            string project = Directory.GetParent(Application.dataPath).FullName;
            string original = Path.Combine(project, MainPath.Replace('/',
                Path.DirectorySeparatorChar));
            if (!File.Exists(original))
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER - sin cambios",
                    "No se encontro Main.unity en la ubicacion esperada.", "Aceptar");
                return;
            }

            string backupDir = Path.Combine(project,
                "Backups", "BIOFIT-RUNNER", "Tutorial");
            Directory.CreateDirectory(backupDir);
            string backup = Path.Combine(backupDir, "Main_PreTutorial_"
                + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".unity");
            if (File.Exists(backup))
                throw new IOException("El backup ya existe: " + backup);
            File.Copy(original, backup, false);

            Undo.RecordObjects(
                new UnityEngine.Object[] { x.rect, x.text, x.top, x.bottom },
                "BIOFIT RUNNER - pulir pre-tutorial");

            // Mantener la guia sobre RUN sin invadir el boton ni la vista Day.
            x.rect.anchorMin = new Vector2(0.5f, 0.5f);
            x.rect.anchorMax = new Vector2(0.5f, 0.5f);
            x.rect.pivot = new Vector2(0.5f, 0.5f);
            x.rect.anchoredPosition = new Vector2(0f, -145f);
            x.rect.sizeDelta = new Vector2(560f, 104f);
            x.text.text = "TAP RUN! TO START\nTUTORIAL";
            x.text.fontSize = 38;
            x.text.alignment = TextAnchor.MiddleCenter;
            x.text.horizontalOverflow = HorizontalWrapMode.Wrap;
            x.text.verticalOverflow = VerticalWrapMode.Truncate;
            x.text.resizeTextForBestFit = false;
            x.text.raycastTarget = false;

            // Outline aporta contraste sobre el cielo y el suelo del menu.
            // No se añade ninguna textura, sprite ni recurso de terceros.
            Outline outline = x.text.GetComponent<Outline>();
            if (outline == null)
                outline = Undo.AddComponent<Outline>(x.text.gameObject);
            else
                Undo.RecordObject(outline, "BIOFIT RUNNER - borde de instruccion");
            outline.effectColor = new Color(0.02f, 0.09f, 0.18f, 0.92f);
            outline.effectDistance = new Vector2(2f, -2f);
            outline.useGraphicAlpha = true;

            // Invisibles VISUALMENTE, activos para impedir clicks ajenos al RUN.
            // No se toca raycastTarget ni se cambian GameObjects.SetActive.
            SetAlpha(x.top, 0f);
            SetAlpha(x.bottom, 0f);

            EditorUtility.SetDirty(x.rect);
            EditorUtility.SetDirty(x.text);
            EditorUtility.SetDirty(x.top);
            EditorUtility.SetDirty(x.bottom);
            EditorUtility.SetDirty(outline);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER - no guardado",
                    "No se pudo guardar la escena. Conserva el backup:\n" +
                    backup, "Aceptar");
                return;
            }

            string done = "Pre-tutorial actualizado con fondo normal y texto legible."
                + "\n\nBackup:\n" + backup + "\n\n"
                + "Probar en Play (9:16 y 9:20), iniciar tutorial y verificar "
                + "que el resto del menu no se pueda pulsar. APK aun no validada.";
            Debug.Log("[BIOFIT RUNNER] " + done);
            EditorUtility.DisplayDialog("BIOFIT RUNNER - cambio guardado",
                done, "Aceptar");
        }

        private static bool IsPolished(Found x)
        {
            return x.text.text == "TAP RUN! TO START\nTUTORIAL" &&
                   x.text.fontSize == 38 &&
                   (x.rect.anchoredPosition - new Vector2(0f, -145f)).sqrMagnitude < 0.01f &&
                   (x.rect.sizeDelta - new Vector2(560f, 104f)).sqrMagnitude < 0.01f &&
                   x.top.color.a < 0.001f && x.bottom.color.a < 0.001f &&
                   x.text.GetComponent<Outline>() != null;
        }

        private static void SetAlpha(Image image, float alpha)
        {
            Color c = image.color;
            c.a = alpha;
            image.color = c;
        }

        // UI-R0.5. Oculta solamente la flecha animada del pre-tutorial.
        // No se desactiva TutorialText ni se toca el boton RUN!.
        [MenuItem("BIOFIT RUNNER/6. Ocultar flecha pre-tutorial (backup previo)")]
        public static void HideInitialTutorialArrow()
        {
            string why;
            Found x = FindTargets(out why);
            if (x == null)
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER - sin cambios", why, "Aceptar");
                return;
            }
            // Evitar cambios sobre el tutorial original o un estado inesperado.
            if (!IsPolished(x))
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER - sin cambios",
                    "Se requiere la pantalla pre-tutorial R0.4 (opcion 5) ya aplicada. " +
                    "No se modifico nada; ejecuta el diagnostico si fuera necesario.",
                    "Aceptar");
                return;
            }

            // Fuente historica oficial: TutorialOverlay/TutorialText/Image es la
            // flecha animada; su hermano Text contiene la instruccion.
            Transform textGroup = x.rect.parent;
            Transform arrow = textGroup == null ? null : textGroup.Find("Image");
            Image arrowImage = arrow == null ? null : arrow.GetComponent<Image>();
            Animator arrowAnimator = arrow == null ? null : arrow.GetComponent<Animator>();
            if (arrowImage == null || arrow.GetComponent<Button>() != null)
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER - sin cambios",
                    "No se identifico con seguridad la flecha decorativa " +
                    "TutorialOverlay/TutorialText/Image. No se modifico nada. " +
                    "Envia captura de la jerarquia TutorialText.",
                    "Aceptar");
                return;
            }
            if (!arrowImage.enabled && (arrowAnimator == null || !arrowAnimator.enabled))
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER",
                    "La flecha ya esta oculta y su animacion detenida. Sin cambios.",
                    "Aceptar");
                return;
            }

            if (!EditorUtility.DisplayDialog("BIOFIT RUNNER - UI-R0.5",
                "Se ocultara SOLO la flecha decorativa animada del pre-tutorial. " +
                "Texto, boton RUN!, bloqueadores y progreso se conservan. " +
                "Se creara una copia de Main.unity antes del cambio.",
                "Aplicar", "Cancelar"))
                return;

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            Scene scene = SceneManager.GetActiveScene();
            if (scene.isDirty)
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER - sin cambios",
                    "La escena sigue con cambios sin guardar. Guardala primero.",
                    "Aceptar");
                return;
            }

            string project = Directory.GetParent(Application.dataPath).FullName;
            string original = Path.Combine(project, MainPath.Replace('/',
                Path.DirectorySeparatorChar));
            if (!File.Exists(original))
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER - sin cambios",
                    "No se encontro el archivo Main.unity del proyecto local.",
                    "Aceptar");
                return;
            }

            string backupDir = Path.Combine(project,
                "Backups", "BIOFIT-RUNNER", "Tutorial");
            Directory.CreateDirectory(backupDir);
            string backup = Path.Combine(backupDir, "Main_SinFlecha_"
                + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".unity");
            if (File.Exists(backup))
                throw new IOException("El backup ya existe: " + backup);
            File.Copy(original, backup, false);

            Undo.RecordObject(arrowImage,
                "BIOFIT RUNNER - ocultar imagen de flecha pre-tutorial");
            if (arrowAnimator != null)
                Undo.RecordObject(arrowAnimator,
                    "BIOFIT RUNNER - detener animacion de flecha");
            // Se mantienen GameObject, padre TutorialText y referencias serializadas.
            arrowImage.enabled = false;
            if (arrowAnimator != null)
                arrowAnimator.enabled = false;

            EditorUtility.SetDirty(arrowImage);
            if (arrowAnimator != null)
                EditorUtility.SetDirty(arrowAnimator);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER - no guardado",
                    "No se pudo guardar Main.unity. Respaldo:\n" + backup,
                    "Aceptar");
                return;
            }

            string done = "Flecha del pre-tutorial oculta. Sin cambios " +
                "en el boton RUN! ni en el entrenamiento.\n\nBackup:\n" +
                backup + "\n\nProbar Play en 9:16 y 9:20. APK no validada.";
            Debug.Log("[BIOFIT RUNNER] " + done);
            EditorUtility.DisplayDialog("BIOFIT RUNNER - correccion aplicada",
                done, "Aceptar");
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
            if (IsPolished(x))
            {
                EditorUtility.DisplayDialog("BIOFIT RUNNER",
                    "El pre-tutorial ya fue mejorado con la opcion 5. " +
                    "No se aplicara el parche anterior sobre esa version.",
                    "Aceptar");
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

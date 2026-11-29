> **HISTÓRICO UI-R0.5:** este parche ya fue aplicado en la escena Main del proyecto local. Los comandos 3–6 del menú BIOFIT RUNNER fueron retirados; se conserva solo el código de referencia, sin reejecución. No reinstalar este parche. El flujo vigente es [INICIO_NUEVA_CONVERSACION.md](INICIO_NUEVA_CONVERSACION.md).

# BIOFIT RUNNER — UI-R0.5: ocultar flecha animada del pre-tutorial

**Fecha 2026-11-28. Implementación publicada en rama `feat/trash-dash-bootstrap`, pendiente de instalación y prueba real en Unity/Android.** La etiqueta UI-R0.5 es visual, no el hito de exergaming R0.5.

## Solicitud y evidencia

El usuario ejecutó el parche UI-R0.4 (opción 5) y aportó una captura de Unity Editor en vertical: fondo normal sin las dos franjas oscuras, texto `TAP RUN! TO START / TUTORIAL` centrado, menú inferior visible y botón `RUN!` funcionando visualmente. Queda una flecha naranja animada situada entre la vista previa `DAY` y el botón, considerada redundante. Se solicitó ocultar la flecha, **no quitar el botón RUN!**.

## Análisis de fuente

En la escena **histórica** de Unity Technologies (`Unity-Technologies/EndlessRunnerSampleGame/Assets/Scenes/Main.unity`), la flecha decorativa es el objeto `UICamera/Loadout/TutorialOverlay/TutorialText/Image`, hermano del objeto `Text`. Tiene un componente UI `Image` y un `Animator`, anclado alrededor de `(-2,-449)` en el espacio local del contenedor. Este análisis no sustituye comprobar la edición Asset Store 2.0.0 del usuario. El script buscará el objeto en tiempo de ejecución y **abortará sin cambios** si no coincide.

## Código propio publicado

Archivo: `Assets/BIOFIT-RUNNER/Editor/BiofitRunnerTutorialUiPatch.cs` (único script C# que requiere actualizarse). No cambia el `.meta` del script ni archivos del paquete Asset Store en el repositorio público.

Nueva opción: **BIOFIT RUNNER > 6. Ocultar flecha pre-tutorial (backup previo)**.

- Exige que `Main.unity` esté activa, Play detenido, la estructura original del tutorial intacta y la mejora visual UI-R0.4 aplicada. Usa el detector existente `FindTargets` y `IsPolished`.
- Identifica `TutorialText/Image` y exige un componente `UnityEngine.UI.Image` sin `Button` sobre el mismo objeto. Si falta o difiere, se detiene mostrando un mensaje.
- Guarda antes cualquier edición pendiente con confirmación, y crea copia física de `Main.unity` en `Backups/BIOFIT-RUNNER/Tutorial/Main_SinFlecha_yyyyMMdd_HHmmss_fff.unity` **antes** de modificar la escena.
- Cambia únicamente `arrowImage.enabled = false` y, si existe, `arrowAnimator.enabled = false`. Mantiene el GameObject, su jerarquía y referencias. **No ejecuta `SetActive(false)` ni destruye la flecha**.
- Es idempotente: si la imagen y la animación están desactivadas, no modifica nada.
- Preserva texto, flecha de otros contextos, fondo, bloqueadores transparentes/raycast, botón RUN, `tutorialDone`, firmware, BLE, controles de movimiento, posiciones de carriles y físicas.

## Actualización incremental con PowerShell

Guardar `Main` con Ctrl+S y **cerrar Unity**. Descargar únicamente la nueva versión `.cs` desde un commit completo e inmutable de GitHub. Comparar SHA-256 del archivo local con el mismo archivo de **UI-R0.4** (commit `5efbff7a36debac816ca460b5d712998d78d7e26`), abortar si no coincide; antes de reemplazar, crear backup del `.cs` local en `Backups/BIOFIT-RUNNER/Scripts`. Si ya coincide con el archivo nuevo, no copiar. El bloque exacto se entrega en el chat con el SHA final publicado y verificado. No instalar paquetes, no `git pull` ciego ni `git reset`.

Reabrir Unity, comprobar Console sin errores rojos, abrir Main con Play detenido y usar la opción **6**. Unity informará la ubicación de un segundo backup de la escena. Abrir Game View y ejecutar Play para revisar el resultado.

## Criterios de aceptación (pendientes)

1. En 9:16 y 9:20, no se dibuja la flecha triangular animada sobre `DAY`/`RUN!`.
2. El texto `TAP RUN! TO START / TUTORIAL`, el botón RUN!, el gato y la barra inferior conservan el aspecto aceptado en UI-R0.4.
3. El botón RUN! inicia el tutorial y los controles secundarios permanecen bloqueados mientras corresponde.
4. Al completar tutorial, regresa al menú normal y no aparecen artefactos ni errores de UI.
5. Una APK nueva confirma lo mismo en Android antes de dar por validada esta versión para teléfono.

**Pruebas disponibles:** comprobaciones estructurales Python/GitHub Actions, no compilan Unity, no realizan análisis visual automatizado ni equivalen a una APK Android. El usuario debe validar en Editor y posteriormente en dispositivo.

## Reversión

Con Unity cerrado, conservar la escena actual y restaurar **solo si se autoriza** desde el archivo `Main_SinFlecha_...unity` generado por opción 6. Esa copia corresponde al estado inmediatamente anterior al cambio de flecha (UI-R0.4), no a una reinstalación. No usar `reset --hard`, `clean` ni borrar assets.

## Fuentes

- [Escena histórica Main.unity](https://github.com/Unity-Technologies/EndlessRunnerSampleGame/blob/master/Assets/Scenes/Main.unity)
- [Flujo automatizado y protección de archivos locales](FLUJO_AUTOMATIZADO.md)
- [UI-R0.4 validado visualmente en Editor](TUTORIAL_UI_R04.md)

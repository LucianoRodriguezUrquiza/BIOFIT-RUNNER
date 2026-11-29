> **HISTÓRICO UI-R0.4:** este parche ya fue aplicado en la escena Main del proyecto local. Los comandos 3–6 del menú BIOFIT RUNNER fueron retirados; se conserva solo el código de referencia, sin reejecución. No reinstalar este parche. El flujo vigente es [INICIO_NUEVA_CONVERSACION.md](INICIO_NUEVA_CONVERSACION.md).

# BIOFIT RUNNER — UI-R0.4: pre-tutorial sin franjas rectangulares

**28/11/2026. Publicado, instalado y aplicado por el usuario: aspecto visual confirmado en Unity Editor; Android aún pendiente.** `UI-R0.4` es una etiqueta de interfaz: no equivale al futuro hito R0.4 de clasificación de movimiento/BLE.

## Problema y evidencia real

Después de aplicar UI-R0.3, el usuario confirmó en Unity Editor (Game View vertical) que el texto ya no se solapaba con RUN!, pero continuaban dos superficies oscuras rectangulares: una oscurecía al gato y el fondo superior; la otra apagaba los cuatro iconos inferiores. Aunque el sombreado es intencional en el tutorial original de Trash Dash, el usuario quiere una pantalla inicial visualmente limpia.

**Fuente comprobada:** Trash Dash histórico en [Unity-Technologies/EndlessRunnerSampleGame, Main.unity](https://github.com/Unity-Technologies/EndlessRunnerSampleGame/blob/master/Assets/Scenes/Main.unity) contiene `Loadout/TutorialOverlay/BlockerTop`, `BlockerBottom` y `TutorialText/Text`. En la edición 2.0.0 local el diagnóstico de UI-R0.3 reconoció exactamente esos objetos, fuente 64 y alfa 0.63 / 0.87 antes de la primera corrección.

## Corrección implementada

Se amplía el archivo propio `Assets/BIOFIT-RUNNER/Editor/BiofitRunnerTutorialUiPatch.cs` con la nueva opción `BIOFIT RUNNER > 5. Mejorar pantalla pre-tutorial (backup previo)`.

Al usarla (requiere tener aplicada previamente la opción 4):

- El `Text` cambia a **TAP RUN! TO START / TUTORIAL**, dos líneas con fuente 38, tamaño 560 × 104 y posición relativa (0, -145), bajo el gato y antes de la selección Day.
- Se añade `UnityEngine.UI.Outline` al propio texto para contraste sin añadir sprites/materiales externos.
- `BlockerTop` y `BlockerBottom` se hacen completamente transparentes (`Image.color.a=0`), por lo que desaparecen **las franjas visuales**. Se mantienen habilitados, con sus `raycastTarget` originales, para que el usuario solo pueda empezar por RUN! y no pulse accidentalmente otras opciones del menú.
- No se desactiva el tutorial, no se toca el botón RUN!, la flecha, `tutorialDone`, escena Shop, personaje, físicas, BLE, cámara ni Addressables.
- La opción 4 previa no revierte esta variante si alguien la pulsa por error. La opción 5 es idempotente: una segunda ejecución no realiza cambios.
- Al igual que el primer parche, la opción 5 comprueba escena Main y estructura local, pide confirmación, guarda cambios pendientes antes de actuar y crea respaldo físico de `Main.unity` **antes** de modificar la escena. Los respaldos se alojan en `Backups/BIOFIT-RUNNER/Tutorial`.

La documentación oficial de Unity explica que un `Image` con color transparente puede seguir recibiendo raycasts si `Raycast Target` permanece activo. La validez del bloqueo en la versión instalada **debe comprobarse en el Editor**. Referencias: [Image.alphaHitTestMinimumThreshold](https://docs.unity.cn/Packages/com.unity.ugui%402.0/api/UnityEngine.UI.Image.html) y [Outline](https://docs.unity3d.com/es/current/Manual/script-Outline.html).

## Instalación incremental por PowerShell (un solo bloque)

No descargar ni reinstalar Trash Dash. El usuario guarda y cierra Unity. Con PowerShell se descarga SOLO la nueva versión del archivo `.cs` (su `.meta` no cambia), se comprueba que el archivo instalado sigue siendo idéntico a nuestra versión anterior, se crea backup y se reemplaza. **El asistente entrega el bloque fijado al commit final** tras la publicación y CI.

En Unity, Main abierto y Play detenido: clic en `BIOFIT RUNNER > 5. Mejorar pantalla pre-tutorial (backup previo)`; después probar Game View 9:16 y 9:20. `Trash Dash Debug > Clear Save` solo es necesario para repetir el tutorial y elimina progreso de prueba del Editor.

## Criterios de aceptación

1. Fondo normal, sin franja oscura superior ni barra oscura inferior.
2. Mensaje completo y legible, sin invadir el gato, selección Day ni el botón RUN!.
3. Flecha y RUN! visibles; el usuario puede iniciar el tutorial.
4. Pulsar los iconos inferiores durante el tutorial no debe abrir otra pantalla (bloqueo original preservado).
5. Tras completar el tutorial, el menú normal reaparece sin las instrucciones.
6. Comprobar el aspecto en 9:16 y 9:20, luego opcionalmente una nueva APK Android.

**Estado real:** usuario ejecutó PowerShell, aplicó opción 5 en Unity y envió captura de la pantalla normal sin franjas oscuras, texto legible y botón RUN!. La flecha naranja seguía animándose; se aborda por separado en [UI-R0.5](TUTORIAL_UI_R05.md). No se informó una prueba completa del tutorial tras estos cambios. El parche en APK Android sigue **no validado**. Los tests CI son estructurales, no visuales.

## Reversión

Con Unity cerrado, conservar la escena corregida antes de restaurar `Main.unity` desde el backup con nombre `Main_PreTutorial_yyyyMMdd_HHmmss_fff.unity`. Esto deshace solo la fase 2 del tutorial y restaura la versión guardada después de UI-R0.3. No hacer `git reset --hard`, `clean`, ni reinstalar assets.

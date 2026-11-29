> **HISTÓRICO UI-R0.3:** este parche ya fue aplicado en la escena Main del proyecto local. Los comandos 3–6 del menú BIOFIT RUNNER fueron retirados; se conserva solo el código de referencia, sin reejecución. No reinstalar este parche. El flujo vigente es [INICIO_NUEVA_CONVERSACION.md](INICIO_NUEVA_CONVERSACION.md).

# BIOFIT RUNNER R0.3 — Parche visual del primer tutorial

**Fecha:** 2026-11-28. **Estado:** script **instalado y aplicado por el usuario** en Unity Editor, resultado visual preliminar satisfactorio (texto ya no solapa RUN!). No se ha probado una APK nueva ni se confirmó el ciclo completo de tutorial tras el parche.

## Validación posterior de usuario (28/11/2026)

- PowerShell: `BIOFIT RUNNER: parche instalado correctamente.`
- Menú `3. Diagnosticar tutorial`: texto original, Font Size 64, Anclaje (0,0), Posición (0,-519.50), Tamaño (698.80,141.00), opacidad superior 0.63 e inferior 0.87; diagnóstico no cambió archivos.
- Menú `4. Corregir tutorial (backup previo)`: el usuario confirmó aplicación. Captura en Play muestra el texto centrado y separado de RUN!, con oscurecimiento más suave.
- Validado **solo aspecto visual en Unity Editor**; falta completar el entrenamiento tras corrección y compilar/probar APK nueva.
- El script crea backup en disco; aún no recibimos verificación independiente de que la copia efectivamente existe.
- El método de instalación/actualización futuro está centralizado en [FLUJO_AUTOMATIZADO.md](FLUJO_AUTOMATIZADO.md).

## Diagnóstico comprobado

- El juego y sus controles funcionan en Android después de reconstruir Addressables.
- Al reiniciar los datos de prueba con Trash Dash Debug > Clear Save, el tutorial muestra bandas de oscurecimiento y el texto CLICK TO START TUTORIAL se superpone al botón RUN! y se recorta lateralmente.
- El oscurecimiento no es un fallo de carga: el código original lo controla con tutorialDone y deja de mostrarlo al completar el entrenamiento.
- Fuente histórica inspeccionada: [Main.unity](https://github.com/Unity-Technologies/EndlessRunnerSampleGame/blob/master/Assets/Scenes/Main.unity) y [LoadoutState.cs](https://github.com/Unity-Technologies/EndlessRunnerSampleGame/blob/master/Assets/Scripts/GameManager/LoadoutState.cs). Esos archivos son de una edición antigua, no el paquete local 2.0.0.
- En la edición histórica, TutorialOverlay tiene BlockerTop, BlockerBottom, TutorialText/Text; el mensaje estaba en fuente 64 y ancho ~699. Los bloqueadores usaban opacidades ~0.63 y ~0.87.

## Cambio entregado

Script propio: Assets/BIOFIT-RUNNER/Editor/BiofitRunnerTutorialUiPatch.cs

Al instalarlo aparecen en Unity:

- BIOFIT RUNNER > 3. Diagnosticar tutorial (sin cambios).
- BIOFIT RUNNER > 4. Corregir tutorial (backup previo).

El primero comprueba los nombres reales de los objetos, escena Main, el texto y Canvas Scaler con Match=0. **No modifica nada**.

El segundo pide aprobación, guarda antes la escena si tiene cambios pendientes y crea una copia física de Main.unity en:

    C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY\Backups\BIOFIT-RUNNER\Tutorial\Main_yyyyMMdd_HHmmss_fff.unity

Después ajusta solo el texto del tutorial (posición relativa al centro, ancho 540, alto 100, tamaño de fuente 32) para sacarlo de encima del botón RUN! y suaviza las opacidades de los dos bloqueadores (máximos 0.50 y 0.65). Mantiene intactos sus raycasts, las flechas, los eventos de Run, PlayerData, tutorialDone, física y BLE. No reconfigura el Canvas ni los otros textos previamente corregidos.

Si la estructura local 2.0.0 no coincide, el script aborta con un aviso y no cambia la escena. Si ya está corregido, es idempotente.

Este parche **no redistribuye** escenas, personajes ni assets originales en GitHub: modifica únicamente los objetos locales que el usuario tiene licenciados.

## Instalación incremental — PowerShell

1. Guardar Main (Ctrl+S) y **cerrar Unity**. No reinstalar Trash Dash ni clonar sobre la carpeta local.
2. Comprobar que existe la carpeta del proyecto C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY.
3. Descargar únicamente BiofitRunnerTutorialUiPatch.cs y su .meta desde GitHub al directorio local Assets\BIOFIT-RUNNER\Editor. El comando exacto, fijado a un commit, se entrega en el chat.
4. Reabrir Unity y comprobar que la Console no tenga errores rojos. En Main, detener Play.
5. Ejecutar primero el menú 3 (Diagnosticar); solo si encuentra la estructura correcta, ejecutar el menú 4 (Corregir).
6. Verificar que muestra el nombre del archivo de backup. Probar el tutorial con Game View 9:16 y 9:20.
7. Si el tutorial ya estaba completado, usar Trash Dash Debug > Clear Save para repetirlo, **solo si se acepta perder el progreso local de prueba en el Editor**.
8. Después de probar el botón RUN!, la transición y la finalización del tutorial, compilar una APK de prueba. No confundir el resultado del Editor con una APK validada.

## Segunda etapa disponible

El primer parche R0.3 permanece como etapa base. La nueva etapa [UI-R0.4](TUTORIAL_UI_R04.md) elimina VISUALMENTE las franjas oscuras, preserva raycasts y mejora la instrucción; requiere una actualización selectiva del script y una validación en Editor. No confundir el estado probado de R0.3 con el nuevo parche todavía no ejecutado localmente.

## Reversión y precauciones

Con Unity cerrado, respaldar también la escena ya corregida y restaurar Main.unity a partir de la copia guardada bajo Backups, únicamente tras revisar rutas y con aprobación del usuario. No usar git reset, clean o checkout destructivo.

Los chequeos GitHub Actions son controles estáticos Python: **no compilan Unity** y no pueden garantizar la apariencia exacta en la versión 2.0.0 ni en Android. Si el diagnóstico no reconoce el paquete real, registrar el error y adaptar el código sobre evidencia nueva.

## Metodología ICC / DIPL / RFD / BRO / FLM / RCA

ICC: cambios estrictamente estéticos, sin alterar movimiento, eventos ni física. DIPL: una actualización puntual del proyecto local. RFD: fuentes históricas oficiales inspeccionadas. BRO: no se publican recursos de Asset Store. FLM: no aplica a esta corrección de interfaz; la geometría del juego se conserva. RCA: commit, pruebas y validaciones documentadas.

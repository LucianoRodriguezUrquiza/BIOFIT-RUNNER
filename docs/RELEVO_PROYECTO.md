# BIOFIT RUNNER — Relevo operativo vigente

**Actualización: 28/11/2026.** Este documento es el punto de entrada en nuevas conversaciones sobre RUNNER. Leer primero [README](../README.md), [Método de trabajo](METODO_DE_TRABAJO.md) y después los archivos específicos del cambio. Las notas históricas no reemplazan el estado actual. Verificar en GitHub los HEAD y ramas reales antes de actuar.

## Estado VIGENTE al 28/11/2026 — consultar antes de notas históricas

**Bloqueo Unity Safe Mode detectado y corregido en GitHub (pendiente de prueba local):** error de compilación CS0103 en `BiofitRunnerAndroidBuild.cs` por omitir `using UnityEditor.AddressableAssets;`, namespace donde se declara `AddressableAssetSettingsDefaultObject`. Se añade solo ese import, sin tocar Main, GUIDs ni firmware; el usuario debe cerrar Unity, ejecutar `git pull --ff-only`, abrir y comprobar que no hay errores rojos y puede usar Play. Warning CS0414 es inocuo. Ver RCA del 28/11/2026.


**CONFIRMADO por salida PowerShell del usuario, 28/11/2026:** `VINCULACION COMPLETADA`, `origin=https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER.git`, rama `feat/trash-dash-bootstrap`, HEAD `53281c6c29ef10411bc18935c3bf6cf99e20cee1`; 36 archivos propios faltantes copiados y `git status --short` sin entradas en la salida. `Main.unity`, recursos Trash Dash y GUID locales conservados. `BiofitRunnerAndroidBuild.cs` actualizado con construcción de Addressables; backup local en `Backups/BIOFIT-RUNNER/Scripts/BiofitRunnerAndroidBuild_before_git_20261128_213340_422.cs`. No se subió nada al repo y no se creó otro. **Próximo paso:** realizar un `git pull --ff-only` de documentación con Unity cerrado, revisar `git status`, abrir Unity y comprobar ausencia de errores y funcionalidad de Main/Shop; NO atribuir aún nueva APK Android ni compilación verificada. El editor de migraciones automáticas de escenas originales sigue pendiente.


**Estado después del diagnóstico (aún pendiente primer enlace Git local):** los dos `.meta` locales con GUID distintos están preservados y excluidos del tracking remoto en la rama de trabajo. El C# Android local es igual al remoto excepto compilación Addressables; el script de vinculación actualizado admite estrictamente esa versión local, la respalda y la sustituye por la publicada con Addressables. Los recursos originales y `Main.unity` no se modifican. Ejecutar únicamente el nuevo comando de bootstrap SHA fijado cuando se entregue. No declarar primer pull aprobado hasta recibir Git status/HEAD.


**IMPORTANTE — primera conexión Git pendiente.** El usuario ejecutó `Vincular-Runner-Existente.ps1`, descarga temporal exitosa y preflight abortado al detectar 3 discrepancias locales: `Assets/BIOFIT-RUNNER.meta`, `Assets/BIOFIT-RUNNER/Editor.meta` y `Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs`. No se sobrescribió ni conectó Git al proyecto. Los `.meta` incluyen GUIDs Unity: **no reemplazarlos sin comprobarlos**. El script Android local puede contener cambios validados y tampoco debe sobrescribirse. Se publicó `tools/Diagnosticar-DiferenciasRunner.ps1`: comparación local/GitHub de solo lectura para identificar GUIDs y diff del `.cs`. Tras recibir salida, resolver específicamente y luego repetir bootstrap seguro. No ejecutar `git pull` todavía.


**DECISIÓN DEFINITIVA: repositorio único y PÚBLICO** — El usuario prohíbe crear otro repositorio o convertirlo a privado. El flujo elegido es idéntico al de BIOFIT DASH: asistente publica código propio y documentación en BIOFIT-RUNNER, usuario usa `git pull --ff-only` con Unity cerrado, abre Unity y valida. **No** subir escenas ni recursos originales de Trash Dash al repositorio; se mantienen solo localmente. El diagnóstico real confirma que no existe `.git` en la carpeta Unity. Preparado `tools/Vincular-Runner-Existente.ps1`, que clona temporalmente la rama `feat/trash-dash-bootstrap`, verifica colisiones por hash, copia solo archivos faltantes y traslada metadata Git sin reemplazar recursos locales; ver [FLUJO_UNICO_PUBLICO.md](FLUJO_UNICO_PUBLICO.md). Pendiente: ejecutar bootstrap y verificar `git status` real. El viejo flujo privado y `Preparar-GitUnity.ps1` quedan OBSOLETOS. Migraciones automáticas de escenas sin botones temporales siguen pendientes de implementar/validar.

**NUEVO UI-R0.5 (código publicado, aún no instalado):** el usuario ya aplicó UI-R0.4 (menú 5) y aportó captura en Unity Editor mostrando pantalla de tutorial sin franjas oscuras y texto nuevo legible. La flecha triangular animada que queda sobre RUN! resulta redundante. Nueva opción `BIOFIT RUNNER > 6. Ocultar flecha pre-tutorial (backup previo)` que desactiva solamente la imagen y su animador bajo `TutorialOverlay/TutorialText/Image`, con backup de Main. Actualizar solo `.cs` por PowerShell verificando hash previo y probar en Unity. Ver [TUTORIAL_UI_R05.md](TUTORIAL_UI_R05.md). UI-R0.4 validado visualmente en Editor; UI-R0.5/Android posteriores no validados.

- Proyecto Unity local único: `C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY`, Unity 6000.3.28f1, Trash Dash 2.0.0. La carpeta no se ha verificado como clon del repo público; **no usar git pull en esa carpeta sin inspección**.
- APK original jugable en Android después de reconstruir Addressables (personaje, pista y obstáculos aparecen).
- UI previamente ajustada en Editor por el usuario: Loadout Match=0; LEADERBOARD Width=200, font26; GAME OVER Width=600, font80.
- Tutorial original: banda oscura intencional y mensaje superpuesto. Con parche `BiofitRunnerTutorialUiPatch.cs`, el usuario ejecutó PowerShell (salida 'parche instalado correctamente'), el diagnóstico de Unity confirmó fuente64, posición (0,-519.50), tamaño (698.80,141), alpha 0.63/0.87; tras aplicar menú 4, captura muestra mensaje completo, centrado y separado de RUN! y banda suavizada. **Validado visualmente en Editor; no se confirmó corrida completa posterior ni APK con nuevo parche**.
- Script de sincronización selectiva `tools/Actualizar-BiofitRunner.ps1` publicado para minimizar tareas futuras, pero no instalado ni ejecutado todavía en Windows; falta validación real.
- **Prioridad operativa autorizada:** ChatGPT investiga, implementa en GitHub, corre pruebas y documenta; ofrece un único comando PowerShell con hashes/backup, y el usuario únicamente ejecuta/localmente y comprueba Unity/Android. El asistente no tiene acceso directo a ejecutar PowerShell en la computadora.
- Método y comando de rutina: [FLUJO_AUTOMATIZADO.md](FLUJO_AUTOMATIZADO.md); parche de tutorial: [TUTORIAL_UI_R03.md](TUTORIAL_UI_R03.md).
- Rama de trabajo activa `feat/trash-dash-bootstrap`; main permanece estable sin merge por defecto. No publicar assets originales de Unity Asset Store ni tocar DASH/firmware.

Las secciones que siguen incluyen planificación y fotografías de estado históricas de etapas anteriores. **Cuando contradigan este bloque, prevalece este estado vigente.**

## 1. Decisión del usuario y propósito
- Juego elegido: **Trash Dash**, como base para un Endless Runner 3D Android con tres carriles, obstáculos, monedas, saltos y deslizamientos.
- Repositorio propio: https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER.
- Independiente de https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH; no se crea una rama perpetua de DASH ni se copia su proyecto.
- Firmware común en https://github.com/LucianoRodriguezUrquiza/BIOFIT-GAME-Firmware; no reflashear por iniciar RUNNER.
- Meta futura: dos tobillos Waveshare QMI8658, BLE, reconocer caminar/correr en el lugar y luego combinar marcha con saltos/cambios de carril. Joystick/muñecas/VR no forman parte del primer hito.

## 2. Estado verificado
- En `main`, al iniciar este trabajo, solo existían `README.md` y `.gitignore`. No hay carpeta `Assets/`, `Packages/` ni `ProjectSettings/`; no afirmar que el juego fue importado.
- No existe, según estos archivos, una APK Runner construida ni validación de BLE/IMU.
- Se propone la edición actual de Trash Dash desde Unity Asset Store; el repositorio histórico de Unity en GitHub corresponde a otra generación del proyecto. **No mezclar** ambas distribuciones sin comprobar compatibilidad.
- Unity inicial previsto: 6.3 LTS, versión exacta y soporte real pendientes de instalación y prueba.
- Este hito solo fija el método de trabajo, sin modificar DASH, firmware, escenas o activos del juego.

## 3. Arquitectura prevista, no implementada
```text
Tracker izq. + Tracker der. (QMI8658/ESP32-S3)
                 | BLE
                 v
    Receptor Android / capa BIOFIT
                 |
       Eventos y clasificación
    STEP / WALK / RUN / JUMP / ...
                 |
         Adaptador de control
                 |
        Trash Dash en Unity
```
- Priorizar recepción correcta, trazabilidad por tracker y sincronización temporal.
- Mantener separado el significado físico del movimiento y las acciones del juego.
- No asumir que `BiofitInputEngine` de DASH ya detecta STEP/WALK/RUN con calidad validada; revisar código y evidencia antes de trasladar.
- Tratar el salto bilateral como función previamente desarrollada en DASH, sin alterar sus parámetros por defecto.

## 4. Próximo lote recomendado
**R0.1 — Base del juego en Editor:** obtener Trash Dash desde la cuenta del usuario, importar en **un proyecto local nuevo e independiente**, documentar versión del paquete y Unity, ejecutar partida original, registrar errores y dependencias. Sin sensores, sin modificaciones estéticas ni nuevas APK si el Editor falla.

**R0.2 — Android original:** después de aprobar R0.1, generar e instalar una APK, verificar controles táctiles, escenario infinito, obstáculos, UI, audio y rendimiento.

**R0.3 — Receptor BLE:** sólo después de una base jugable; reutilización selectiva y sin regresión de firmware.

## 5. Regla de sincronización
- Una vez fijada la ruta real de RUNNER, preservar esa instalación; Unity cerrado antes de Git.
- `git status`, `git branch --show-current`, `git log -1 --oneline`, `git fetch origin`; `git pull --ff-only` únicamente si no hay conflictos y la rama es la esperada.
- No subir a GitHub público assets de Asset Store, audio, animaciones ni modelos sin comprobar la licencia. `.gitignore` general de Unity **no** protege automáticamente esos archivos.
- No hacer merges, resets ni limpieza destructiva sin autorización. Versiones aceptadas van a `main`.

## 6. Evidencias / límites
- Documentación revisada: `BIOFIT-DASH/docs/RELEVO_PROYECTO.md`, `CRITERIOS_DE_TRABAJO_BIOFIT_GAME.md`, `CONTEXTO_VIVO.md`, `CONSOLIDACION_V66.md` y `.github/workflows/latency-regression.yml`.
- V6.6 de DASH fue aceptada por el usuario en Unity/Android; esto **no** acredita que Runner funcione.
- No hay todavía compilación ni prueba de RUNNER. El repositorio no contiene los archivos del proyecto Trash Dash.

## 7. Cómo documentar cada avance
Registrar en [REGISTRO_AVANCES.md](REGISTRO_AVANCES.md): fecha, rama y SHA, archivos cambiados, comportamiento antes/después, pruebas efectivas, pruebas pendientes, recursos externos y decisión de aceptación. Mantener el método ICC/DIPL/RFD/BRO/FLM/RCA de [METODO_DE_TRABAJO.md](METODO_DE_TRABAJO.md).

## Incorporación inicial de Trash Dash — 28/11/2026
- Rama de trabajo: `feat/trash-dash-bootstrap` (propuesta sin merge a main).
- Referencia Git upstream oficial **fijada** a `8a11421d45637c1565508c55548b959a1a58ace8` en `ThirdParty/TrashDash-Upstream`. Es un submódulo (no copia). Unity 2019.3; requiere Git LFS si se descarga el contenido.
- Versión preferida del usuario: Asset Store **2.0.0**, Unity 6.3 URP; **no disponible en el repositorio GitHub histórico**. Importación desde la cuenta del usuario pendiente y no ejecutada.
- Código nuevo propio `Assets/BIOFIT-RUNNER/Scripts/BiofitRunnerInputBridge.cs` preparado; necesita cableado al controlador real y prueba en Unity. No incorpora BLE todavía.
- El repo es público: el paquete completo de Asset Store no se puede republicar aquí por defecto. Política de exclusión `Assets/` aplicada salvo código propio.
- Próxima acción: **usar el proyecto local Trash Dash que ya esté funcionando** si existe; no reinstalar. Registrar la estructura real y comprobar la consola de Unity.
- No hay APK, editor ni hardware validados de Runner. No hay cambios en DASH/Firmware.

## Verificación R0.1 — Editor — 28/11/2026

**R0.1, validación funcional básica del Editor confirmada por el usuario con capturas**:
- Unity Hub: Editor **6000.3.28f1**, plantilla **Universal 3D (URP)**.
- Proyecto independiente **`C:\\Users\\Capo\\Documents\\BIOFIT-RUNNER-UNITY`**.
- `Endless Runner | Mobile Sample Project` **2.0.0** instalado desde **My Assets**; dependencias instaladas mediante **Install/Upgrade**.
- Escena **`Main`** abierta. Se observó menú **TRASH CAT / RUN!**; al pulsar RUN!, el juego **inició y mostró escenario 3D, personaje, puntuación y HUD**.
- La escena `Start` es promocional con enlace Unity Learn; **no debe considerarse el inicio jugable**.
- Se observó un rectángulo translúcido inicial en el menú, que según el usuario se normalizó al iniciar la partida. No hay diagnóstico de causa.
- Primera importación registró una advertencia amarilla sobre `Sprite rect`, sin evidencia de error bloqueante durante la partida.
- **Pendiente**: ver Console tras jugar; comprobar carriles, salto, slide, pérdida/reinicio, ajustes y rendimiento; compilar/ejecutar APK Android. No se ha sincronizado todavía el proyecto Unity instalado con este repositorio público.
- **Siguiente paso**: preparar **Build Profiles → Android** y revisar la **Scene List**; `Main` debe estar como inicio jugable y `Shop` puede ser necesaria para carga aditiva; no incluir `SampleScene` ni usar `Start` promocional como escena principal. Verificar lista antes de compilar.


**No alterar el proyecto local ya importado:** no crear nuevo proyecto, no reimportar el paquete 2.0.0 ni hacer git clone encima de la carpeta existente. La configuración de Git se hará con inspección conservadora de archivos y estado antes de vincular.

## Menú de compilación Android — 28/11/2026
- `Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs` agrega `BIOFIT RUNNER > 1. Verificar base Android` y `2. Compilar APK Android (fecha y hora)`.
- Para instalarlo en el proyecto local ya existente y funcional, ver `docs/BOTON_COMPILAR_ANDROID.md`; es una copia puntual del código propio, **no una reinstalación**.
- Compila Main/Shop explícitamente y guarda `Builds/BIOFIT_RUNNER_yyyyMMdd_HHmmss.apk`. No asume que el APK ya esté validado ni contiene BLE.

## Incidente Android 28/11/2026 — assets ausentes
- La APK compiló y abre en Android con menú y HUD, pero **sin personaje ni pista**; además la interfaz muestra elementos sobredimensionados. La compilación es exitosa, no así la validación funcional.
- Diagnóstico más probable, **todavía pendiente de confirmar mediante nueva APK**: Addressables del juego no construidos para Android. Unity documentación y caso oficial: reconstruir `Build > New Build > Default Build Script` desde Addressables Groups con Android activo, luego compilar APK.
- El botón `BiofitRunnerAndroidBuild.cs` ahora construye Addressables antes de `BuildPipeline.BuildPlayer`; bloquea la APK ante fallo de contenido. Cambios en rama, no instalados en PC todavía.
- No reactivar `Start` (promocional). No modificar firmware ni ajustes de movimiento. Si persiste, obtener registro Android y revisar rutas de contenido, luego aspecto de Canvas.

## Confirmación Android R0.2 y escalado UI — 28/11/2026
- El usuario reconstruyó Addressables para Android, compiló nueva APK y confirmó gato, pista, edificios, obstáculos, botones y jugabilidad.
- Las cuatro capturas 691x1536 (aprox. 9:20) muestran que el título GAME OVER, las etiquetas inferiores del menú y el texto del tutorial se recortan lateralmente. Settings funciona, pero el panel ocupa casi toda la anchura.
- El fondo oscuro del tutorial desaparece tras completar el entrenamiento, comportamiento coherente con el código histórico de LoadoutState.cs que utiliza tutorialBlocker condicionado a tutorialDone. No tratarlo como error.
- Hallazgo HISTÓRICO: el Main.unity de Unity-Technologies/EndlessRunnerSampleGame tiene cuatro CanvasScaler; tres usan resolución 720x1280 y Match=1 (Height), otro 600x800 y Match=1. Esa configuración provoca recorte lateral en 9:20. No se ha inspeccionado el paquete local 2.0.0; validar primero.
- Siguiente paso: previsualizar Game View 9:20 y comprobar los Canvas Scaler reales, probar Match Width=0 solamente donde corresponda, ajustar anclajes/textos, y luego una única APK de validación.
- No se modificaron assets de Unity 2.0.0, firmware, DASH, mecánicas ni la rama main.

## Relevo R0.3 — parche de tutorial para Unity
- **Solicitud:** solucionar superposición de CLICK TO START TUTORIAL con RUN! y suavizar bandas oscuras, mediante GitHub + PowerShell, respetando metodología ICC/DIPL/RFD/BRO/FLM/RCA.
- **Fuente histórica inspeccionada:** Unity-Technologies/EndlessRunnerSampleGame, escena Main y LoadoutState; tutorial visual controlado por tutorialDone. La versión 2.0.0 instalada localmente no está accesible desde GitHub.
- **Cambio realizado en GitHub:** Assets/BIOFIT-RUNNER/Editor/BiofitRunnerTutorialUiPatch.cs, .meta, tests/test_tutorial_ui_patch.py, docs/TUTORIAL_UI_R03.md; README y relevo.
- **Solución:** menú de diagnóstico sin cambios y menú de aplicación que guarda copia local de Main.unity antes de mover/reducir texto y bajar opacidad de los bloqueadores. Aborta si estructura distinta, no modifica datos del tutorial.
- **Invariantes ICC:** sin cambios en BLE, ESP32/QMI8658, física, posicionamiento de carriles, botones de gameplay, PlayerData ni otros ajustes manuales de UI.
- **Pruebas:** solo tests estáticos y revisión de fuente; Unity Editor, APK y Android pendientes de pruebas del usuario. No declarar validación física todavía.
- **DIPL:** actualizar solo un script nuevo sin importar ni sobrescribir el proyecto completo. **BRO:** assets de terceros se mantienen locales; **FLM:** no aplica al texto de tutorial.
- **Siguiente:** instalar script con Unity cerrado, diagnóstico, parche con copia, validar en 9:16 y 9:20 y después APK.
- **Guía de instalación y rollback:** docs/TUTORIAL_UI_R03.md.

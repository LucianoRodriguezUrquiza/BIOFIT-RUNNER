**11/12/2026 — R0.15 instalado localmente y validado en host:** [R015_VALIDACION_HOST.md](R015_VALIDACION_HOST.md). 128 pruebas Python aprobadas, una omitida; C# y replay 10 trazas superados. FUSION 652/731, FILTRO2 646/731, MULTIRATE 642/731. Próximo: una compilación APK, prueba corta de seguridad con ambos trackers y recuperación antes de práctica prospectiva EQ20Hz. No reinstalar ni reflashear. Código runtime exacto aún no publicado; los apartados previos son históricos.

**08/12/2026 — Punto de continuidad vigente R0.13:** [Contexto maestro](CONTEXTO_MAESTRO_R013.md) · [Auditoría física](experimental/R013_20261208/README.md) · [Prompt](PROMPT_CONTINUIDAD_R013.md). R12_ARBITRO activo, 56/75 exactas; R13 sombras no superiores en esta captura. Fuente R013 local aún pendiente de checkpoint remoto verificado. No confundir consolidación documental y prueba física con publicación del runtime. Los apartados siguientes son históricos.

# BIOFIT RUNNER — Registro continuo de avances (RCA)

No se reemplaza esta bitácora por mensajes de chat. Las entregas deberán identificar claramente qué fue **verificado** y qué sigue **pendiente**.

## 2026-11-27 — Inicialización del método de desarrollo

- **Petición:** tomar el modelo de trabajo de `BIOFIT-DASH` como referencia permanente para `BIOFIT-RUNNER`.
- **Base observada:** repositorio RUNNER con `README.md` y `.gitignore` únicamente en `main`, sin proyecto Unity.
- **Rama de propuesta documental:** `docs/modelo-trabajo-dash`; no cambiar `main` antes de aprobación.
- **Alcance:** documentación de objetivo, estados, procedimiento incremental, seis principios, licencias y relevo.
- **Archivos:** `README.md`, `docs/METODO_DE_TRABAJO.md`, `docs/RELEVO_PROYECTO.md`, `docs/REGISTRO_AVANCES.md`, `docs/RECURSOS_Y_LICENCIAS.md`, `.github/PULL_REQUEST_TEMPLATE.md`.
- **Fuente:** metodología y registros de validación consultados directamente en BIOFIT-DASH (README, RELEVO, CRITERIOS, CONSOLIDACION, CONTEXTO_VIVO, CI).
- **Pruebas:** lectura del repositorio; verificaciones de existencia de archivos y ramas. No se ejecutó Unity, Android ni BLE.
- **No alterado:** juego DASH, firmware ESP32, parámetros de saltos, escenas, modelos, APK, recursos de terceros.
- **Pendiente:** aprobación de la propuesta documental; importación real de Trash Dash en proyecto local independiente, confirmación de licencias y primeras pruebas en Editor.

## 2026-11-28 — Preparación técnica de Trash Dash (R0.0)

- **Objetivo:** iniciar montaje de Trash Dash en Runner conservando licencias y metodología DASH.
- **Rama:** `feat/trash-dash-bootstrap`, base `docs/modelo-trabajo-dash`.
- **Fuente original:** Unity-Technologies/EndlessRunnerSampleGame, commit fijado `8a11421d45637c1565508c55548b959a1a58ace8`, Git LFS, Unity 2019.3.
- **Contenido:** git submodule como referencia, documentación de instalación de Asset Store 2.0.0, puente de entradas semánticas propio, metadatos Unity y comprobaciones estáticas.
- **Resguardo legal:** upstream indica Asset Store EULA y fuente Luckiest Guy Apache 2.0. No se copió ni republicó el contenido original en Git público. `.gitignore` protege `Assets/` salvo código BIOFIT.
- **Pruebas:** enlaces, SHA y archivos originales inspeccionados; código propio y CI publicados para comprobación estructural. No se ejecutó Unity ni se instaló paquete 2.0.0, no existe APK.
- **Sin cambios:** Dash, firmware, BLE, algoritmos de salto, recursos locales del usuario y `main`.
- **Pendiente:** inspección del paquete real desde la PC del usuario; vincular proyecto local preservándolo; asignar eventos al controlador real; generar primera APK después de Editor.

## 2026-11-28 — Trash Dash 2.0.0 ejecutado en Unity Editor

- **Evidencia:** capturas aportadas por el usuario de Unity 6.3: menú TRASH CAT / RUN!, carrera 3D iniciada, personaje y HUD visibles.
- **Proyecto local:** `C:\\Users\\Capo\\Documents\\BIOFIT-RUNNER-UNITY`; plantilla Universal 3D URP, Unity 6000.3.28f1.
- **Paquete instalado:** `Endless Runner | Mobile Sample Project` 2.0.0, My Assets, dependencias instaladas con Install/Upgrade, archivos importados con ajustes del paquete.
- **Ejecución:** `Assets` contiene escenas Main, Start, Shop y SampleScene. `Start` mostró promoción a Unity Learn (no jugable); `Main` mostró menú del juego; RUN inició carrera.
- **Observación:** rectángulo translúcido inicial desaparece al ejecutar RUN; no diagnosticar causa sin datos. Advertencia amarilla `Input Outline goes beyond the boundary of the Sprite rect` durante importación, sin error rojo aportado.
- **Validación:** confirmada **ejecución básica del Editor**, no pruebas exhaustivas de comandos, guardado, tienda, cambios de carril o rendimiento.
- **APK Android:** no compilada ni ejecutada; configuración de escenas y dependencias de Android pendiente.
- **Repositorio GitHub:** archivos del paquete Asset Store no subidos (repositorio público); main no modificada; rama de trabajo `feat/trash-dash-bootstrap`.
- **Próximo lote:** verificar Console, configurar Build Profiles para Android, generar APK original antes de conectar BLE.
- **Firmware / DASH:** sin cambios.

## 2026-11-28 — Botón de compilación Android reutilizable

- **Solicitud:** replicar la compilación automática de BIOFIT DASH, con menú superior y archivo APK con fecha/hora.
- **Referencia inspeccionada:** `BIOFIT-DASH/Assets/BIOFIT/GeomeTry/Editor/BiofitThreeModesBuild.cs`, que usa `MenuItem`, `BuildPipeline.BuildPlayer`, directorio `Builds` y marca temporal.
- **Implementación en RUNNER:** `Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs`, menú `BIOFIT RUNNER`, verificación de Android/escenas y build de Main + Shop en APK `BIOFIT_RUNNER_yyyyMMdd_HHmmss.apk`.
- **Protecciones:** no modifica lista de escenas ni assets externos, no toca firmware/BLE; configura de forma temporal `com.biofitgame.runner` para evitar reemplazar DASH y restaura ajustes tras build.
- **Instalación local:** script y su archivo .meta se descargan una sola vez al proyecto local, ver `docs/BOTON_COMPILAR_ANDROID.md`. No reinstalar Trash Dash.
- **Render:** el popup de Unity 6.3 propone `Use Render Graph` o `Keep Compatibility Mode`. Para la primera APK, se aconsejó conservar `Keep Compatibility Mode` sin migrar visuales, documentando la obsolescencia del modo.
- **Pruebas:** contratos de estructura de código/documentación en `tests/test_android_build_menu.py`. **No hubo compilación del script en Unity, APK ni Android desde GitHub**; pendiente validación con el equipo del usuario.
- **Trabajo separado:** rama `feat/trash-dash-bootstrap`; no cambio en `main`, DASH o firmware.

## 2026-11-28 — Incidente APK Android: faltan personaje y entorno

- **Evidencia:** dos capturas Android con menú `RUN!`, HUD y fondo, sin gato, pista ni obstáculos. En Editor el juego era visible y jugable.
- **Causa candidata prioritaria:** Addressables no reconstruidos para Android antes de compilar el Player; basado en las instrucciones oficiales Trash Dash, documentación Unity Addressables 2.7 y caso de Unity Discussions resuelto con `Default Build Script`.
- **Estado:** hipótesis sólida, NO confirmada por logs ni nueva APK.
- **Solución manual prevista:** Android activo → Addressables Groups → Build > New Build > Default Build Script → revisar Console → Build APK → instalar/probar.
- **Cambio de código preparado:** `BiofitRunnerAndroidBuild.cs` hace `AddressableAssetSettings.BuildPlayerContent` antes de `BuildPipeline.BuildPlayer`, aborta si hay error. Contratos CI actualizados.
- **Pendientes:** verificar rutas locales/catalogo Addressables, comportamiento Android, interfaz portrait/Canvas y logs si persiste.
- **No modificado:** firmware, DASH, render, gameplay, assets Trash Dash y `main`.

## Confirmación Android R0.2 y escalado UI — 28/11/2026
- El usuario reconstruyó Addressables para Android, compiló nueva APK y confirmó gato, pista, edificios, obstáculos, botones y jugabilidad.
- Las cuatro capturas 691x1536 (aprox. 9:20) muestran que el título GAME OVER, las etiquetas inferiores del menú y el texto del tutorial se recortan lateralmente. Settings funciona, pero el panel ocupa casi toda la anchura.
- El fondo oscuro del tutorial desaparece tras completar el entrenamiento, comportamiento coherente con el código histórico de LoadoutState.cs que utiliza tutorialBlocker condicionado a tutorialDone. No tratarlo como error.
- Hallazgo HISTÓRICO: el Main.unity de Unity-Technologies/EndlessRunnerSampleGame tiene cuatro CanvasScaler; tres usan resolución 720x1280 y Match=1 (Height), otro 600x800 y Match=1. Esa configuración provoca recorte lateral en 9:20. No se ha inspeccionado el paquete local 2.0.0; validar primero.
- Siguiente paso: previsualizar Game View 9:20 y comprobar los Canvas Scaler reales, probar Match Width=0 solamente donde corresponda, ajustar anclajes/textos, y luego una única APK de validación.
- No se modificaron assets de Unity 2.0.0, firmware, DASH, mecánicas ni la rama main.

## 2026-11-28 — R0.3: corrección visual automatizada de tutorial
- **Commits de la entrega:** script inicial `e42b53c3e399a1d5ffec894c8d5eb18c3ccac8b5`; pruebas, guia y relevo `dc0a235aa226b1268b7f13623b246977250d3954`.
- **Solicitud:** solucionar superposición de CLICK TO START TUTORIAL con RUN! y suavizar bandas oscuras, mediante GitHub + PowerShell, respetando metodología ICC/DIPL/RFD/BRO/FLM/RCA.
- **Fuente histórica inspeccionada:** Unity-Technologies/EndlessRunnerSampleGame, escena Main y LoadoutState; tutorial visual controlado por tutorialDone. La versión 2.0.0 instalada localmente no está accesible desde GitHub.
- **Cambio realizado en GitHub:** Assets/BIOFIT-RUNNER/Editor/BiofitRunnerTutorialUiPatch.cs, .meta, tests/test_tutorial_ui_patch.py, docs/TUTORIAL_UI_R03.md; README y relevo.
- **Solución:** menú de diagnóstico sin cambios y menú de aplicación que guarda copia local de Main.unity antes de mover/reducir texto y bajar opacidad de los bloqueadores. Aborta si estructura distinta, no modifica datos del tutorial.
- **Invariantes ICC:** sin cambios en BLE, ESP32/QMI8658, física, posicionamiento de carriles, botones de gameplay, PlayerData ni otros ajustes manuales de UI.
- **Pruebas:** solo tests estáticos y revisión de fuente; Unity Editor, APK y Android pendientes de pruebas del usuario. No declarar validación física todavía.
- **DIPL:** actualizar solo un script nuevo sin importar ni sobrescribir el proyecto completo. **BRO:** assets de terceros se mantienen locales; **FLM:** no aplica al texto de tutorial.
- **Siguiente:** instalar script con Unity cerrado, diagnóstico, parche con copia, validar en 9:16 y 9:20 y después APK.

## 2026-11-28 — Validación visual real del tutorial y protocolo de automatización máxima

- **Solicitud:** documentar todos los ajustes y adoptar el flujo de BIOFIT DASH: implementación/publicación/pruebas/documentación por asistente, intervención humana mínima y específica mediante PowerShell + Unity.
- **Evidencia de instalación:** el usuario ejecutó el bloque PowerShell y mostró `BIOFIT RUNNER: parche instalado correctamente.`; esto confirma copia de archivos, no compilación Android.
- **Diagnóstico real Unity Editor:** menú `BIOFIT RUNNER > 3. Diagnosticar tutorial` informó texto `Click to Start tutorial`, fuente 64, anclaje `(0,0)`, posición `(0,-519.50)`, tamaño `(698.80,141.00)`, opacidades superior `0.63` e inferior `0.87` y `No se modifico ningun archivo`.
- **Aplicación del parche:** el usuario confirmó ejecutar `BIOFIT RUNNER > 4. Corregir tutorial (backup previo)` y presentó captura tras Play. Texto `CLICK TO START TUTORIAL` se ve completo, centrado en zona libre superior al botón RUN!, sin solapamiento; oscurecimiento guía más suave. Persisten franjas visuales por diseño intencional.
- **Valores configurados por el script** (esperados, no medidos nuevamente en diálogo): fuente 32, rectángulo 540×100, posición relativa `(0,-100)`, opacidades máximas 0.50/0.65. La ruta de backup se genera automáticamente, pero aún no se inspeccionó físicamente el archivo.
- **Ajustes manuales previos ya aceptados en Editor:** Loadout Canvas Scaler `Match=0` (Width); LEADERBOARD Text `Width=200`, `Font Size=26`; GAME OVER Text `Width=600`, `Font Size=80`. El usuario informó que ambos textos quedaron corregidos.
- **Validación:** UI del menú/título/tutorial visualizada por el usuario en Editor. **Pendientes:** comprobar flujo tutorial completo hasta menú normal y funcionamiento Android de una APK compilada con las correcciones.
- **Implementación DIPL futura:** publicado `tools/Actualizar-BiofitRunner.ps1` como sincronizador selectivo de `.cs`/`.meta`, commit inmutable, SHA-256, preflight de conflictos y backups; nueva guía `docs/FLUJO_AUTOMATIZADO.md`. **No probado aún en PowerShell Windows del usuario.**
- **ICC/BRO/FLM:** no modificar ni distribuir recursos de Trash Dash, firmware, BLE, algoritmos de movimientos o geometría/colisiones con cambios de UI.
- **Política operativa:** el asistente prepara y entrega los cambios y comandos; **no puede ejecutar directamente PowerShell en la PC**. El usuario solo cierra/abre Unity, ejecuta un comando de actualización y verifica una prueba dirigida.
- **Git:** cambios en rama `feat/trash-dash-bootstrap`, no fusionados a main; CI estructural, no una prueba Unity/APK.

## 2026-11-28 — UI-R0.4 propuesta: pantalla de primer tutorial sin oscurecimiento rectangular

- **Commits publicados:** código `7149d2f10081806fdc7c201633135516709a2eb6`; pruebas `211764966d293b4b25ebe0136a1edb0d3c4c9ed7`; guía `b68a357c392ec2c24b1e21e23153776cc31e2da9`; relevo y README `fdfbec0f80002023a8ffa86534d76d928dc85eaa`.

- **Solicitud:** automatizar mejora estética residual observada en captura de usuario: banda superior oscura sobre gato y banda inferior oscura sobre botones, mensaje pequeño. Usuario pregunta si debe descargar algo.
- **Diagnóstico:** UI-R0.3 solucionó solapamiento pero dejó activos `BlockerTop` y `BlockerBottom` con alfa 0.50/0.65. Su función original es bloquear la navegación lateral durante primer tutorial; la geometría del render permanece en 9:20.
- **Cambio propio:** se amplió `Assets/BIOFIT-RUNNER/Editor/BiofitRunnerTutorialUiPatch.cs` con `BIOFIT RUNNER > 5. Mejorar pantalla pre-tutorial (backup previo)`; usa validación de escena/estados, exige primer parche aplicado, idempotencia y backup Main.unity.
- **Parámetros previstos:** `Text = TAP RUN! TO START\nTUTORIAL`, Font Size 38, rect 560×104, pos (0,-145), Outline para contraste. `BlockerTop/BlockerBottom` alfa 0, sin desactivar GameObjects ni modificar raycastTarget. RUN, flecha, progreso, juego y firmware intactos.
- **Razón de preservar raycasts:** en Unity uGUI `Image` alfa=0 visual no implica que deje de recibir eventos; la interacción protegida se comprobará realmente en Editor (documentación Unity Image alphaHitTestMinimumThreshold).
- **Distribución:** para instalar solo se actualizará el mismo archivo `.cs` propio en el proyecto Unity existente, comprobando previamente coincidencia con la versión instalada y haciendo backup de código. No cambia `.meta`, Trash Dash, Addressables ni `main`.
- **Pruebas estructurales:** `tests/test_tutorial_ui_polish.py` junto al resto de tests CI; registrar resultado final del commit. **Unity Editor no probado; APK Android no probada.**
- **Siguiente paso:** con Unity cerrado, ejecutar un único comando PowerShell de actualización selectiva; Unity > Main > BIOFIT RUNNER > 5; validar visual, RUN, bloqueo de otros botones, transiciones y 9:16/9:20. Compilar APK luego de validar Editor.
- **Licencias:** no se copian assets ni escenas originales a GitHub, solo script propio del Editor.

## 2026-11-28 — UI-R0.5: ocultación de flecha animada del pre-tutorial

- **Solicitado:** eliminar flecha redundante de la pantalla inicial de tutorial, automatizando la modificación desde GitHub y PowerShell, sin desactivar RUN! ni modificar el juego.
- **Evidencia:** captura del usuario tras aplicar UI-R0.4 muestra gato, botón RUN!, texto de dos líneas y botones inferiores con colores normales, sin bandas oscuras. Persistía la flecha naranja animada sobre la selección DAY/RUN!.
- **Fuente RFD:** `Unity-Technologies/EndlessRunnerSampleGame/Assets/Scenes/Main.unity` histórico: TutorialOverlay/TutorialText/Image es un elemento `Image` con `Animator`; su hermano `Text` es la instrucción. Confirmación definitiva del objeto de edición 2.0.0 se hace al ejecutar el parche, que se niega a modificar si no coincide.
- **Código modificado:** `Assets/BIOFIT-RUNNER/Editor/BiofitRunnerTutorialUiPatch.cs`, menú `6. Ocultar flecha pre-tutorial (backup previo)`. Se limita a `Image.enabled=false` y `Animator.enabled=false`, preservando el GameObject y las referencias; no toca texto, RUN, bloqueadores ni detectores. Sólo actúa tras reconocer UI-R0.4.
- **Protección DIPL:** requiere Main activa y Play detenido, idempotente, crea backup físico `Backups/BIOFIT-RUNNER/Tutorial/Main_SinFlecha_*.unity` antes del cambio y guarda la escena. PowerShell actualiza solo un `.cs` con comprobación SHA-256 y copia previa; no se modifican recursos del Asset Store en GitHub.
- **Documentación:** `docs/TUTORIAL_UI_R05.md`, `README.md`, `docs/RELEVO_PROYECTO.md`, pruebas estáticas `tests/test_tutorial_arrow.py`.
- **ICC/BRO:** no se altera firmware, BLE, movimiento/IMU, físicas, colisiones ni los scripts de gameplay. No se redistribuyen recursos externos.
- **Validación real:** UI-R0.4 confirmada visualmente en Editor por el usuario. UI-R0.5 aún no instalada ni ejecutada en su Unity, nueva APK no compilada. Pruebas CI estáticas no equivalen a pruebas Unity/Android.
- **Siguiente paso:** PowerShell (Unity cerrado, verificar versión R0.4 y backup), abrir Unity, opción 6 y probar ausencia de flecha, RUN y secuencia completa de tutorial.

## 2026-11-28 — Migración propuesta al flujo Git directo de BIOFIT DASH

- **Petición del usuario:** dejar de crear menús temporales por cada parche y editar escenas/scripts directamente en GitHub; actualizar la misma carpeta Unity con `git pull --ff-only`.
- **Situación:** `BIOFIT-RUNNER` es público y su `.gitignore` excluye las escenas Asset Store; no está verificado si el proyecto Unity local tiene una carpeta `.git` y qué remoto usa. No se modifica ni hace push a un repositorio público de los recursos fuente licenciados.
- **Implementación GitHub:** `tools/Diagnosticar-GitUnity.ps1`, herramienta de solo lectura que valida estructura Unity, Git, LFS, tamaño y ficheros muy grandes, y `docs/GIT_UNITY_PRIVADO.md` con plan para repositorio privado `BIOFIT-RUNNER-UNITY`, vacío e independiente del repo público.
- **Secuencia obligatoria:** obtener salida de diagnóstico antes de ejecutar `git init`, modificar `.gitignore`, `git add` o push. Si ya hay Git, conservar remoto/historia local. Si no hay Git, inicializar con seguridad tras conocer volumen, exclusiones y derechos de activos.
- **Pruebas:** inspección estructural del script; no ejecutado en la PC del usuario, no se creó repo privado, no se realizó push, Unity y APK sin cambios.
- **ICC/DIPL/BRO/RCA:** conservar el proyecto Unity local y sus recursos, no cambiar firmware/BLE, no subir Assets a GitHub público, no ejecutar operaciones destructivas.

## 2026-11-28 — Decisión definitiva: un solo repositorio PÚBLICO, flujo DASH

- **Orden expresa del usuario:** no crear otro repositorio y no poner BIOFIT-RUNNER privado. Reproducir la misma experiencia `git pull --ff-only` de BIOFIT DASH y abandonar menús de Unity por parche.
- **Revisión de fuente directa:** `BIOFIT-DASH/docs/CRITERIOS_DE_TRABAJO_BIOFIT_GAME.md`, `docs/RELEVO_PROYECTO.md` y `.gitignore`: Git de código propio, recursos originales mantenidos solo en instalación local, descargas incrementales con Unity cerrado.
- **Dato ya validado de RUNNER:** `BIOFIT-RUNNER` público; rama de código `feat/trash-dash-bootstrap`, main estable; proyecto Unity en `C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY` sin `.git` (diagnóstico del usuario), 1465 archivos de assets, 97.8 MB, Git/LFS instalados.
- **Código:** `tools/Vincular-Runner-Existente.ps1`. Verifica commit exacto y colisiones por SHA-256 antes de copiar, no sobreescribe nada, solo copia archivos Git faltantes y mueve metadata `.git` de un clon temporal del MISMO repositorio (no baja el Asset Store). No crea commits ni push. Si hay diferencias, aborta.
- **Protección BRO/ICC:** `.gitignore` excluye Assets de terceros y ahora Packages/ProjectSettings; preservar Main.unity local, no subir recursos del Asset Store. Scripts propios sí se versionan, no tocar firmware/BLE/físicas.
- **Estado:** GitHub publicado con tests estructurales; primer bootstrap Windows pendiente. NO hubo `git pull` exitoso desde la carpeta local ni se probó la nueva automatización Unity. El script `Preparar-GitUnity.ps1` anterior está obsoleto para esta estrategia porque iniciaba un historial separado.
- **Siguiente:** usuario descarga y ejecuta UNA VEZ el nuevo script por PowerShell con Unity cerrado, informa `git status --short`. Tras conectar sin conflictos, Git pull cotidiano. Para editar escenas locales sin menús extra, implementar ejecutor de migraciones propio y probarlo como próximo lote.

## 2026-11-28 — Primer bootstrap Git: preflight detecta tres diferencias y aborta de forma segura

- **Salida aportada por el usuario:** el script descargó un clon temporal público con éxito y encontró colisiones en `Assets/BIOFIT-RUNNER.meta`, `Assets/BIOFIT-RUNNER/Editor.meta`, `Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs`. Emitió `Comparacion detenida`; no copió archivos ni enlazó Git (etapa de preflight).
- **Diagnóstico:** un conflicto no demuestra corrupción: refleja diferencias de contenido. Los `.meta` de Unity contienen GUIDs y nunca deben ser reemplazados a ciegas; el `.cs` local se usó en el entorno donde la APK ha funcionado, así que hay que examinar diferencias antes de reconciliar.
- **Código publicado:** `tools/Diagnosticar-DiferenciasRunner.ps1` compara esos tres archivos locales con el commit remoto fijado, informa GUIDs de metadatos, igualdad del resto normalizado y `git diff --no-index` del C# (máximo 150 líneas). No escribe ni sube contenido local, salvo descarga y borrado de temporales.
- **Pruebas:** `tests/test_local_conflict_diagnosis.py` prueba estática de rutas y ausencia de operaciones destructivas. La ejecución real en PowerShell y la resolución de conflictos siguen pendientes.
- **Próxima acción:** usuario ejecuta diagnóstico read-only y comparte el reporte. Asistente prepara conciliación conservadora en el mismo repo público, sin cambiar políticas de visibilidad ni crear un segundo repo. No pedir `git init`, `git pull`, `git add`, ni sobrescribir `.meta`/compilador Android.

## 2026-11-28 — Diagnóstico de colisiones: aviso Git LF/CRLF interrumpe PowerShell

- **Salida real:** ambos `.meta` muestran GUID locales diferentes de los presentes en GitHub; la comprobación de igualdad de YAML restante informó `NO`, pero aún no es diagnóstico definitivo porque la normalización de saltos podía fallar.
- **Error:** la comparación `git diff --no-index` produjo la advertencia `LF will be replaced by CRLF` en stderr. En Windows PowerShell 5.1 con `$ErrorActionPreference=Stop`, esa advertencia se convirtió en `NativeCommandError` e interrumpió el script antes de mostrar las diferencias del compilador Android.
- **Corrección publicada:** `tools/Diagnosticar-DiferenciasRunner.ps1` usa `System.Diagnostics.ProcessStartInfo` con salida y errores capturados, `git -c core.autocrlf=false`, y normalización más estricta de YAML excluyendo exclusivamente GUID/CRLF/saltos finales. Muestra además líneas YAML adicionales con signo de origen.
- **Garantía:** solo lectura sobre carpeta Unity. No hace `git init`, `git pull`, `git reset`, `git add`, ni reemplaza `.meta` o `BiofitRunnerAndroidBuild.cs`.
- **Estado:** scripts y pruebas estructurales publicados; falta ejecución local de la versión corregida para obtener diff exacto y diseñar conciliación segura. Repo único sigue público.

## 2026-11-28 — Reconcilación del primer enlace Git sin alterar recursos

- **Evidencia:** diff local del usuario confirmó que el script Android previo carecía únicamente de los imports y llamada BuildPlayerContent para Addressables. Los dos GUID de `.meta` de carpetas locales difieren de los originales generados para el repo, sin alterar el proyecto.
- **GitHub:** se retiran del tracking solo `Assets/BIOFIT-RUNNER.meta` y `Assets/BIOFIT-RUNNER/Editor.meta` y se ignoran. Se preservan los GUID locales y no se publica ningún asset original de Trash Dash.
- **PowerShell:** bootstrap revisado reconoce estrictamente el C# Android original quitando los imports y bloque Addressables del C# remoto, comprueba el texto normalizado, crea backup y copia la versión remota con compilación previa de Addressables; después incorpora los archivos propios faltantes y vincula la metadata Git. Aborta por discrepancias desconocidas.
- **Pruebas:** nuevos contratos estructurales; GitHub Actions y Windows Unity/Android se registran por separado. El enlace desde la PC no ha sido validado aún.
- **Rama main:** sin modificaciones. Un único repositorio público BIOFIT-RUNNER.

## 2026-11-28 — Git público único conectado exitosamente en el proyecto local Unity

- **Salida real recibida:** script `Vincular-Runner-Existente.ps1` ejecutado en `C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY`; mensaje `VINCULACION COMPLETADA`, remoto `https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER.git`, rama `feat/trash-dash-bootstrap`, HEAD local `53281c6c29ef10411bc18935c3bf6cf99e20cee1`.
- **Operaciones verificadas:** clon temporal ligero de repositorio público, 36 archivos propios faltantes copiados, GUID locales y contenidos originales de Trash Dash conservados, script Android local actualizado para reconstruir Addressables antes de APK. Copia local anterior confirmada en `Backups/BIOFIT-RUNNER/Scripts/BiofitRunnerAndroidBuild_before_git_20261128_213340_422.cs`.
- **Estado Git:** `git status --short` fue ejecutado por el bootstrap y no imprimió modificaciones; ningún archivo local se subió a GitHub. No existe segundo repositorio.
- **Validación:** éxito de PowerShell en Windows confirmado por el usuario. Nuevas compilaciones Unity Editor/Android y `git pull --ff-only` cotidiano aún requieren prueba separada. Tests GitHub CI estructurales no prueban editor ni APK.
- **Flujo desde ahora:** con Unity cerrado `cd 'C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY'; git pull --ff-only; git status; git log -1 --oneline`. No volver a ejecutar bootstrap ni diagnósticos. Mantener `main` estable hasta aprobación de consolidación.
- **Pendiente de implementación:** ejecutor automático e idempotente para editar `Main.unity` local mediante migraciones de código versionado sin menús temporales. No afirmar que `git pull` modifica directamente escenas originales excluidas del repositorio.

## 2026-11-28 — Unity Safe Mode: CS0103 AddressableAssetSettingsDefaultObject

- **Evidencia del usuario:** tras primer `git pull --ff-only` al commit `3364a4f`, Unity 6000.3.28f1 abrió en Safe Mode; `Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs(99,43) error CS0103`: `AddressableAssetSettingsDefaultObject` no se reconoce. Warning `CS0414` en `BiofitRunnerInputBridge.cs` no bloquea Play.
- **Causa verificada:** el compilador Android importa `UnityEditor.AddressableAssets.Build` y `.Settings`, pero no el espacio de nombres base `UnityEditor.AddressableAssets`, donde Unity documenta la clase `AddressableAssetSettingsDefaultObject`. La documentación oficial de Unity confirma el namespace en Addressables 2.x.
- **Corrección:** añadir únicamente `using UnityEditor.AddressableAssets;` al script Editor; no modificar la reconstrucción de Addressables, BuildPipeline ni Scene List. Test estructural nuevo verifica los tres namespaces necesarios.
- **Validación:** tests Python y CI de GitHub; corrección en Unity Editor y APK deben ser comprobadas por el usuario. No confundir con compilación real de Android. No se modifica `Main.unity`, GUIDs, BLE, firmware ni assets originales.
- **Instalación:** cerrar Unity, `git pull --ff-only` en carpeta existente, abrir Unity y salir de Safe Mode si la consola deja de mostrar errores rojos. No repetir bootstrap. No compilar APK todavía.

## 2026-11-28 — Menú mínimo Main/Play + contexto maestro de continuidad

- **Petición y captura:** la barra de Unity `BIOFIT RUNNER` mostraba seis opciones: 1 Verificar base Android, 2 Compilar APK, 3 Diagnosticar tutorial, 4 Corregir tutorial, 5 Mejorar pantalla pre-tutorial, 6 Ocultar flecha. El usuario pidió un acceso directo a `Main` para luego pulsar Play, retirar opciones innecesarias y documentar exhaustivamente el repositorio para continuar en otra conversación.
- **Decisión:** conservar exactamente dos elementos: `1. Abrir Main (luego Play)` y `2. Compilar APK Android (fecha y hora)`. La nueva opción 1 verifica que Play esté detenido, existencia local de la escena, detecta si ya está activa y protege trabajo no guardado con `EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()` antes de `OpenScene(..., OpenSceneMode.Single)`. **No ejecuta Play automáticamente.**
- **Código:** `Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs` reemplaza menú redundante Verificar por Abrir Main; conserva build Android con Addressables. `BiofitRunnerTutorialUiPatch.cs` conserva métodos históricos R0.3–R0.5, pero **retira cuatro atributos `[MenuItem]`**, sin reejecutar parches ni modificar `Main.unity` local. No se tocó firmware, BLE, física, escenas o Asset Store original.
- **Documentación principal:** nuevo `docs/INICIO_NUEVA_CONVERSACION.md` con decisiones del usuario, repositorio único público, ruta local, Git validado, Safe Mode CS0103 resuelto, ajustes UI, recursos locales, estado Android/BLE, código y roadmap. `README.md` reescrito como índice vigente, `RELEVO_PROYECTO.md` con bloque actual antes del historial, `FLUJO_UNICO_PUBLICO.md` y `BOTON_COMPILAR_ANDROID.md` actualizados al Git directo. `METODO_DE_TRABAJO.md` actualizado; documentos antiguos de parches/instalación marcados como históricos.
- **Git probado previamente por el usuario:** repo `LucianoRodriguezUrquiza/BIOFIT-RUNNER`, rama `feat/trash-dash-bootstrap`, primer `git pull --ff-only` sin conflicto, `working tree clean`, Main y los GUID locales conservados. En esta entrega se actualiza únicamente código propio y documentación, no escena original.
- **Pruebas CI:** añadido `tests/test_menu_minimal.py`, actualizados tests Android/tutorial/contratos de Git. GitHub Actions `repository-contracts` pasó **42 tests Python** en commit `ec321c496727ad5e0ae5ec9ebd2dd2e21f24ca2c` (run `46209833761`); no equivale a Unity compilado ni Android real.
- **Estado de aceptación:** el nuevo menú **aún no fue observado en Unity Editor del usuario**; falta `git pull --ff-only`, comprobar exactamente dos opciones, abrir Main y Play con juego visible y sin errores rojos. El nuevo botón APK (Addressables) tampoco fue probado en Android. El usuario ya confirmó Unity normal sin Safe Mode tras corrección del namespace Addressables en lote anterior.
- **Siguiente acción:** usuario guarda/cierra Unity → `cd 'C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY'` → `git pull --ff-only` → `git status` y `git log -1 --oneline` → reabre Unity → `BIOFIT RUNNER > 1. Abrir Main (luego Play)` → Play. Si funciona, registrar su aceptación; evitar APK nueva solo por el menú.
- **Siguientes lotes, no implementados:** migraciones de escenas locales con backups e idempotencia sin menús temporales; integración de locomoción caminando/corriendo en sitio como comando de avance único independientemente de cadencia, laterales, salto y slide; validar primero QMI8658/BLE con datos reales.

## 2026-11-28 — Aceptación general positiva del juego en Unity y norma obligatoria de reporte

- **Comunicación del usuario:** «revisé todo y anda todo perfectamente. Al menos en su mayoría», después de actualizar Unity/GitHub y revisar el menú simplificado y el videojuego.
- **Estado aceptado:** **validación funcional general positiva en Unity Editor** de esta versión de desarrollo. No es una aceptación exhaustiva de cada función ni una prueba física de todos los escenarios. No se reportó un error concreto pendiente en esta confirmación.
- **Implementado previamente:** menú BIOFIT RUNNER con únicamente **1. Abrir Main (luego Play)** y **2. Compilar APK Android (fecha y hora)**; antiguas opciones 3–6 y Verificar Android retiradas del menú, código de tutorial conservado. Los ajustes verticales y UI-R0.5 siguen en Main.unity local.
- **Git y procedimiento validado previamente:** único repositorio público BIOFIT-RUNNER, carpeta Unity vinculada, PowerShell `git pull --ff-only` funcionando; Safe Mode CS0103 resuelto.
- **No validado / pendiente:** compilación e instalación de APK nueva con el botón actual, exhaustividad del tutorial y de todas las mecánicas, receptor BLE/QMI8658, detección caminar/correr, gestos físicos y automatizador general de migraciones de escenas.
- **Nueva decisión obligatoria:** cada paso posterior debe quedar informado explícitamente: archivos y objetivo, commit, pruebas, estado de validación y próximos pasos. Se creó `docs/ESTADO_ACTUAL.md` (matriz y punto de partida) y `docs/PROTOCOLO_DE_AVANCES.md` (informe fijo por lote); README/contexto maestro/relevo/flujo se actualizan.
- **Automatización de control:** `tools/check_progress_report.py` en GitHub Actions exige que cambios de código/tests/herramientas incluyan tanto RCA como ESTADO_ACTUAL en el mismo push/PR. Control formal de presencia, no validación semántica ni test de Unity.
- **Pruebas de este lote:** **GitHub Actions aprobada, 48 pruebas Python**, para el commit de código/documentación `d9b32cf0e368e763ceebf0ef22c0974a9ed59cf8`; ejecuciones [46211133247](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46211133247) y [46211136694](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46211136694). Esto comprueba también que el nuevo control de registro obligatorio se ejecutó correctamente. No son pruebas Unity/Android ni se ejecutaron en la PC del usuario. `main` y recursos Asset Store originales siguen intactos.
- **Próximo paso:** NO repetir la prueba general recién completada; usar nuevo lote funcional cuando el usuario lo solicite, registrar cada nueva implementación con el protocolo y probar únicamente lo que corresponda.

## 2026-11-29 — APK de la etapa anterior VALIDADA en Android por el usuario

- **Evidencia:** tras usar la opción `BIOFIT RUNNER > 2. Compilar APK Android (fecha y hora)`, el usuario afirma «estuve probando la aplicación y anda bien». Se acepta como validación funcional general de la **APK anterior al modo de movimiento corporal**, no como prueba formal de todas las pantallas.
- **Resultado:** el compilador Addressables/APK deja de estar completamente «sin probar»; ya hay prueba real del usuario en Android. No se reportó hash del APK, logcat, dispositivo, ni pruebas exhaustivas. El menú mínimo y Unity Editor estaban aceptados previamente.
- **Sin validación:** sensores QMI8658/BLE en RUNNER, detección de gestos, alternancia física, control de avance por pasos, desplazamientos, saltos, lunge/slide.
- **Siguiente fase solicitada:** nueva rama de movimiento en el mismo repositorio público, clonando de esta base; tres ajustes BMD (piso UP 0.12g, rearme supervisado, gravedad adaptativa), sin Lift FX; locomoción, laterales y lunge. Desarrollar detector/contratos/replay primero, sin afirmar enlace BLE/físicas validado y sin alterar firmware ni Main.unity local.
- **Flujo inalterado:** GitHub código propio + RCA/estado por lote → usuario cierra Unity → `git pull --ff-only` (rama nueva necesita cambiar explícitamente rama una única vez) → Unity/Android y reportes.

## 2026-11-29 — Rama biofit-runner-movimiento: detector R0.1 y replay

- **Solicitud:** conservar APK anterior ya aprobada en Android, crear rama nueva para movimientos corporales: salto bilateral BMD 0.12g/rearme supervisado/gravedad adaptativa sin Lift FX; lateral temprano por pie líder y rearme con seguidor; locomoción alternante para avance a velocidad fija (quieto = parar); estocada hacia atrás para SLIDE.
- **Ramas:** nueva `biofit-runner-movimiento` basada en el commit de aceptación APK `31fea5c` de `feat/trash-dash-bootstrap`. No fusionar a `main`; no crear nuevo repositorio. Rama nombrada con guiones porque Git no admite espacios.
- **Hallazgo de fuente:** firmware V231 `TRACKER_ID=1` izquierda, `2` derecha, ejes anatómicos **X adelante, Y izquierda, Z arriba**, no los ejes X/Y que suponía el pedido inicial. AXES opcional de 20 bytes a 20 Hz, evento UP tipo3 en 16 bytes; perfil solicitado BMD = **1+2+4 = 7**, sin aislación LIFT bit8.
- **Código:** `BiofitRunnerMovementCore.cs` detiene/arranca avance semántico según alternancia (sin depender de cadencia para velocidad), salto bilateral, lateral anticipado con bloqueo/rearme por seguidor y quietud, estocada trasera, arbitraje básico; `BiofitRunnerPacketDecoder.cs` interpreta el protocolo existente; `BiofitRunnerMotionRelay.cs` prepara entrada en hilo principal y `BiofitRunnerInputBridge.cs` añade `ADVANCE_ON/OFF`.
- **Pruebas confirmadas:** GitHub Actions [run 46288943466](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46288943466), commit `3307dc24fde86a2081785c4abfa6483f75d52f39`: **52 tests Python aprobados + replay C# .NET 8 con 25 aserciones de movimientos aprobadas + comprobación del reporte RCA aprobada**. No prueba Unity Editor, firmware cargado, BLE real ni gestos físicos. Ejecuciones intermedias del flujo fallaron inicialmente por falta de documentación del lote; al publicarla, CI pasó.
- **Límite crítico:** **NO HAY conexión BLE ni alimentación de datos al relay, ni instalación del relay en Main.unity, ni vínculo validado al TrackManager**. No se ha implementado todavía la parada automática del gato en el juego real. No hay datos físicos para validar umbrales laterales, estocada, pasos o neutral anatómico; la quietud bilateral no mide distancia entre pies. Esta implementación es R0.1 experimental/aislada y no altera la APK validada anterior.
- **No tocado:** firmware real, NVS, Main.unity, Assets Unity Technologies, físicas, compilador Android, menú mínimo, `main`.
- **Siguiente:** leer `docs/MOVIMIENTOS_R01.md`, instalar rama una sola vez con Unity cerrado tras comprobar working tree clean, comprobar C# en Editor, confirmar firmware cargado y luego implementar receptor BLE/TrackManager con pruebas físicas. CI se verificará antes de la entrega.
- **Fuente:** [DASH detector bilateral](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH/blob/main/Assets/BIOFIT/Scripts/BiofitBilateralJumpDetector.cs) y [FW candidato V231](https://github.com/LucianoRodriguezUrquiza/BIOFIT-GAME-Firmware/tree/feat/diagnostics-v231).

## 2026-11-29 — Reutilización exacta de detector bilateral de DASH en Runner

- **Corrección de alcance:** la primera implementación del salto R0.1 era homóloga pero simplificada. Por pedido de reutilizar lógica BMD de DASH, se incorpora `Assets/BIOFIT-RUNNER/Scripts/Motion/BiofitRunnerBilateralJumpDetector.cs`, port del archivo original `BiofitBilateralJumpDetector.cs` de DASH/main, conservando colas de candidatos, emparejamiento por reloj alineado, manejo de desorden BLE, ventana 180ms, piso 0.12g, refractario 320ms, cooldown 900ms y rollback de pares descartados. Solo cambian clase/namespace/getter de última marca temporal.
- **Integración:** `BiofitRunnerMovementCore.FeedUp` utiliza el detector portado en lugar de un par manual simplificado. `tests/MovementReplay/MovementReplay.csproj` incluye el archivo y debe volver a ejecutar pruebas C# reales.
- **Invariantes:** `PhaseFastPairs` OFF, firmware y versión Android anterior intactos; no cambiar NVS ni perfil BMD automáticamente; no confundir lógica equivalente con prueba de sensores físicos.
- **Pruebas reales de CI tras el port:** [GitHub Actions 46289139019](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46289139019), commit `d95d8f69fa0a3ab5a3d3faa3747eeedfa4d20a97`, **APROBADA**: 52 tests Python y replay C# .NET 8 con 25 aserciones, incluyendo regresiones del salto/pares. No son pruebas Unity Editor ni físicas; aún falta comprobación Android/BLE en esta rama.
- **Pendiente:** BLE real, identificación de perfil mask7 y controlador TrackManager todavía no vinculados.

## 2026-11-29 — Movimiento R0.1: cambio de rama y validación general en Unity Editor

- **Base probada:** `de1c3d31e2752e867d383edeaaca40b0d160c6a9`, rama `biofit-runner-movimiento`.
- **Incidencia Git local:** `git fetch origin` no trajo la nueva referencia (`fatal: invalid reference: origin/biofit-runner-movimiento`). Se corrigió con `git remote set-branches --add origin biofit-runner-movimiento`, `git fetch origin` y `git switch --track -c biofit-runner-movimiento origin/biofit-runner-movimiento`. La salida aportada confirmó HEAD `de1c3d3`, upstream correcto y `working tree clean`. La rama local anterior queda intacta (behind 3 no impide trabajar en la nueva rama). Desde ahora, usar `git pull --ff-only` habitual.
- **Evidencia del usuario:** abrió Unity, ejecutó el juego y reportó que se ve bien y el personaje se mueve bien, al menos en Unity. Se registra aceptación funcional general positiva de R0.1 en Editor, sin regresiones visibles reportadas; no constituye auditoría exhaustiva ni confirmación independiente de toda la consola.
- **CI previa:** [46289232020](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46289232020) exitosa; 52 tests Python y 25 aserciones C# de replay sintético según registro anterior. Este lote únicamente registra evidencia; no cambia código ni ejecuta pruebas locales.
- **Android:** APK de etapa anterior validada; nueva APK R0.1 no probada. Se recomienda diferir una nueva compilación hasta un lote de integración que permita comprobar BLE/acciones reales, salvo necesidad de smoke test Android.
- **Pendientes:** confirmar firmware/perfil BMD7 de ambos trackers, recepción BLE y sincronización, enlace con controlador Trash Dash y validación física. No se modifican firmware, escenas, mecánicas ni ramas anteriores.
- **Próximo paso:** integración BLE y comprobación de sesión, luego enlace de comandos al personaje. No repetir cambio de rama ni exigir nueva APK por esta actualización documental.

## 2026-11-29 — BLE R0.2: receptor Android y diagnóstico bilateral

- **Solicitud:** continuar integración Bluetooth Low Energy y preparar siguiente APK experimental, con actualización PowerShell única.
- **Base:** `332dda28881eca3bd61c41cfad93a4345da6b138`, rama `biofit-runner-movimiento`.
- **Implementado:** `BiofitRunnerBleSession.cs`, `BiofitRunnerClockAligner.cs` (port de DASH), `BiofitRunnerBleDiagnostic.cs` (runtime Android, UniBLE, conexión manual y panel diagnóstico); `tools/Preparar-RunnerBle.ps1` prepara manifest local con backup e inventario API; `tests/MovementReplay` amplía replay. Ver `docs/BLE_R02.md`.
- **Invariantes:** perfil BMD solo consultado; AXSTREAM temporal; no modificar NVS, firmware, umbrales, escenas ni controlador del juego; no merge. Se mantiene repositorio público único.
- **Pruebas:** replay añade identidad, perfil, FW, sincronía estimada, duplicados y pérdida de frescura. CI del commit de implementación `21fa74913d66c9ca7dd7a79b5994e2d683ad3c67`: [run 46293851252](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46293851252) aprobada con **52 tests Python, 40 aserciones C#** y comprobación RCA, verificados en log del job 141443263061. Ajuste posterior de interfaz y preparación local: pendiente de CI al publicar. Unity/Android/BLE real siguen sin probar. R0.1 anterior aceptado en Editor, APK anterior aceptada Android.
- **Siguiente:** actualizar, instalar dependencia local, validar Unity/Android y observar sesión y comandos. Inventario local para adaptar TrackManager/CharacterInputController en el lote siguiente. No declarar control corporal integral.

## 2026-11-29 — R0.2: ajustes preventivos de panel Android y preparación local

- Se mejora tamaño de texto/controles para pantalla vertical y se evita cancelar la solicitud de permiso Android por una pausa sin GATT activo. Si la app continúa pausada al resolver permisos, no abre GATT. La pausa con enlace cancela/invalida.
- Preparador PowerShell usa reemplazo con backup explícito e incluye declaraciones C# sin modificador de acceso en inventario local; no altera fuentes ni escenas originales.
- CI del commit de implementación aprobada (52 Python/40 C#). **CI final del código:** [GitHub Actions 46294075988](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46294075988), commit `4f241c767d890708b00d6d19460335b1372b4148`, exitosa; tests Python, compilación/replay .NET 8 y control RCA aprobados. Sin ejecución real de Unity, PowerShell Windows, APK ni BLE físico. Estos ajustes de UI/PowerShell no están cubiertos por replay ni probados en Windows/Android. No se modifica el motor, firmware, perfil o control original.

## 2026-11-29 — BLE R0.2: primer intento de APK bloqueado por minSdk

- **Instalación local:** usuario aportó salida de PowerShell con fast-forward a `11c0605`, UniBLE agregado, backup de manifest generado e inventario API local de Trash Dash. Working tree clean. API observada: CharacterInputController expone Jump(), Slide(), ChangeLane(int), StartMoving()/StopMoving(); TrackManager expone StartMove(bool isRestart=true), StopMove(), speed (getter). No se infiere semántica de reanudación sin revisar implementación.
- **Incidencia:** captura del usuario muestra Manifest merger failed: uses-sdk:minSdkVersion 25 cannot be smaller than version 29 declared in library [:UniBlePlugin]. Se confirmó en el código del compilador propio que no establece minSdk. Solución indicada: Edit > Project Settings > Player > Android > Other Settings > Identification > Minimum API Level = Android 10/API 29 (o superior). Mantener Target API y no forzar tools:overrideLibrary. ProjectSettings local permanece ignorado. Compatibilidad mínima nueva: Android 10.
- **Estado:** primer build R0.2 falló; no se ha confirmado APK válida ni BLE físico. CI de host anterior no cubre Gradle, Unity o Android. No cambiar firmware, código, escenas ni ramas anteriores. Recompilar con botón habitual después de cambiar el ajuste local; verificar resultado antes de dar por solucionado. Este registro solo modifica documentación, sin nuevas pruebas de código.

## 2026-11-29 — BLE R0.2: compilación Android exitosa tras incidencia minSdk

- **Evidencia:** el usuario informa que la APK se acaba de compilar correctamente tras la indicación de cambiar Minimum API Level de 25 a 29. Se registra compilación exitosa por reporte del usuario; no se dispone de log de build final, hash de APK ni comprobación independiente del ajuste local.
- **Alcance:** no constituye validación de instalación, ejecución en Android, GATT, FW231/BMD7, señales físicas ni control del gato. R0.2 es diagnóstico; el relay aislado emite comandos sin conectar al controlador de Trash Dash.
- **Siguiente:** instalar APK, abrir BIOFIT BLE en el menú, conectar ambos tobillos y comprobar FW, perfil, calibración, reloj, STATUS/AXES/UP y comandos; aportar capturas. No cambiar firmware automáticamente. La APK anterior y ramas previas quedan intactas. Registro documental, sin cambios de código ni nuevas pruebas CI.

## 2026-11-29 — BLE R0.2: primer enlace bilateral Android observado

- **Evidencia:** captura del panel Android R0.2 aportada por el usuario. GATT OK y FW231 en ambos pies. Izquierdo: BMD0, CAL/EJES NO, STATUS239, AXES0, UP3, descartes0; derecho: BMD0, CAL/EJES OK, STATUS217, AXES416, UP3, descartes0. Ambos relojes muestran 160/8 anclas. Sesión bloqueada y total de comandos 0. El usuario informa que saltos y laterales no mueven al personaje; esperado porque R0.2 no conecta el bridge al controlador original.
- **Conclusión acotada:** primera evidencia real de conexión bilateral y recepción STATUS/UP en ambos, AXES solo derecho. No valida latencia, detección física ni integridad completa. El bloqueo es consistente con BMD0 en ambos y CAL/EJES NO/AXES0 izquierdo. La captura no separa los flags CAL, IMU y AXIS ni prueba por qué falló el izquierdo. 160 anclas no significa sincronización exacta.
- **Próximo paso:** desconectar Runner; verificar por USB Monitor Serie izquierdo PLOT,0 y AXIS,SHOW; con montaje final estable, CAL si necesario y procedimiento AXIS,TILT/AXIS,APPLY si xyz=0; comprobar cal=1/xyz=1. En DASH Configuración > BMD, CONSULTAR y seleccionar 0,12 g + rearme supervisado + gravedad adaptativa, sin aislar LIFT TX; APLICAR AMBOS y confirmar perfil 7. No reflashear. Cerrar DASH, reconectar Runner sin reiniciar placas si es posible (confirmar perfil efectivo), probar comandos aislados. Sin cambios de código, firmware ni escena; conexión del personaje es otro lote pendiente.

## 2026-11-29 — BLE R0.2: recuperación bilateral CAL/EJES tras reinicio

- **Evidencia:** usuario reinició sensores y app. Segunda captura Android muestra GATT OK/FW231 y CAL/EJES OK en ambos. Izquierdo: BMD0, STATUS118, AXES218, UP0, descartes0, reloj118/8. Derecho: BMD0, STATUS97, AXES177, UP0, descartes0, reloj97/8. Aceleraciones mostradas cerca de cero (derecho Y=0.01g); sesión bloqueada, total comandos 0.
- **Resultado:** se recuperó el estado CAL/EJES y recepción AXES izquierda sin reflasheo ni recalibración manual. No atribuir causa raíz al montaje/NVS sin más evidencia. Contadores de distintas sesiones no permiten inferir tasa, pérdida o latencia comparativa. Ambos perfiles siguen en 0, bloqueo explícito del gate R0.2 que exige 7. Anclas suficientes observadas, no prueba de sincronía exacta o frescura continua.
- **Siguiente:** usar DASH existente para consultar y aplicar BMD7 a ambos (bits 1+2+4; bit8 OFF), desconectar/cerrar DASH y reconectar Runner sin apagar placas; confirmar perfil efectivo y sesión habilitada, luego probar comandos aislados. No usar Arduino IDE ni cambiar firmware si CAL/EJES permanece OK. Control real del gato sigue pendiente. No se modifican código ni firmware; actualización documental.

## 2026-11-29 — BLE R0.3: BMD7 automático y Settings > BLE

- **Petición:** automatizar BMD, sustituir ABOUT por BLE en Settings (mismo tamaño/arte/borde), quitar esquina flotante, buscar/conectar tras activar Bluetooth, diagnóstico/configuración propios.
- **Base:** `cd757375869a8fcfac464f2e6551e942d3e98d2c`, rama `biofit-runner-movimiento`. Evidencia previa: APK R0.2 conecta ambos FW231, AXES recuperado tras reinicio, BMD0 bilateral. FW231 `BiofitDiagnostic.h` confirma perfil RAM-only, quietud250ms/timeout10s, `D,P,mask,token`, `D,Q,token`, `D,GET` -> P,active,target,token,state.
- **Código:** `BiofitRunnerBmdNegotiation.cs` (consulta/ACK/lectura efectiva, sin SAVE), `BiofitRunnerBleDiagnostic.cs` (conexión al iniciar Android, manual/reintento, preflight, bloqueo de gestos durante operación), `BiofitRunnerBleSettingsUi.cs` (uGUI nativa, ABOUT reemplazado solo si coincidencia única en Main, subpágina y restauración de Settings), `BiofitRunnerBleSession.cs` (parser compartido), replay C# y tests Python.
- **Decisiones:** búsqueda directa por MAC conocidas/editables, sin escaneo indiscriminado; sin cambiar NVS ni recalibrar. Si un perfil falla, conservar enlaces para diagnóstico y bloquear gate, reintento explícito; no asumir éxito parcial. UI adaptada en ejecución, no guarda escena ni redistribuye arte; requiere confirmar jerarquía local real y estilo. No se conecta aún el gato porque faltan cuerpos de métodos StartMove/StopMove y semántica de físicas. R0.4 separado.
- **Revisión preventiva:** gate adicional de confirmación bilateral, detección de reinicio durante negociación, validación de MAC, restauración de listener ABOUT al cambiar de escena y mensaje de pérdida de enlace.
- **Pruebas:** CI del código `ef991cc5599bbe219154fbeecd7fab185df16f69`: [run 46300965312](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46300965312) aprobada; 57 pruebas Python, 47 aserciones C# .NET 8, control RCA aprobado (job 141465538621). No incluye ejecución Unity/Android ni pruebas físicas de R0.3. Replay prueba negociación/ACK/token, timeout, pendiente, idempotencia; contratos UI estructurales no son captura ni compilación Unity. Validación de nueva APK/BLE pendiente. La APK anterior queda intacta.
- **Siguiente:** git pull --ff-only, Unity Android target > Play > Settings > BLE; comprobar regreso y ausencia de botón flotante, luego compilar y comprobar arranque con Bluetooth apagado/encendido y BMD7 automático. No instalar de nuevo UniBLE.

## 2026-11-29 — BLE R0.3: primera comprobación visual en Unity Editor

- **Base local confirmada:** salida PowerShell del usuario con fast-forward de `11c0605` a `b9f4efe`, rama `biofit-runner-movimiento`, upstream sincronizado y working tree clean. CI del código `ef991cc` aprobada anteriormente (57 Python / 47 C#).
- **Evidencia:** dos capturas de Unity aportadas por el usuario muestran la página BLE y la página BLE - DIAGNOSTICO abiertas, sin botón flotante superior, con fondo gris, borde blanco y botones de estilo original. Se observan BUSCAR Y CONECTAR, APLICAR BMD7, DESCONECTAR, DIAGNOSTICO AVANZADO, VOLVER, X, ambos campos MAC y contadores. Sin conectar es esperado en Editor. Se confirma integración visual de ambas páginas, no auditoría exhaustiva de navegación, pantalla Settings original, consola, regresiones ni todas las resoluciones. No se midió legibilidad en teléfono.
- **Pendientes:** nueva APK R0.3, conexión automática, recuperación al activar Bluetooth tras abrir app, negociación BMD7 física y detección de movimientos. El gato sigue sin recibir comandos corporales por diseño; R0.4 pendiente.
- **Siguiente:** detener Play y compilar con menú habitual; probar Android con ambos FW231, pies apoyados y quietos; verificar BMD7 bilateral, CAL/EJES, sesión y reintento con Bluetooth inicialmente apagado. No cambiar firmware. Registro exclusivamente documental; no se modifica código ni se ejecutan nuevas pruebas.

## 2026-11-29 — Control corporal R0.4: integración con el personaje

- **Petición:** implementar ya los seis movimientos y eliminar avance automático en modo BIOFIT; velocidad fija independiente de cadencia, estocada con cualquiera de los pies y lateral anticipado con rearme por acompañante. El usuario aclara que R0.3 no satisface el objetivo final.
- **Base:** `5ffb0047254fbda3c754ea05b3dc51da86cd4eb3`, rama `biofit-runner-movimiento`. Se revisaron firmas locales aportadas y cuerpos upstream histórico 8a11421; las fuentes 2.0.0 reales son locales y requieren validar anclas. No se altera firmware ni ramas anteriores.
- **Código propio:** NativeAdapter, plantilla local NativeMotion, puente BLE, relay, core, Settings selector, build guard. Migración PowerShell con comprobación previa de anclas, backups, hashes e idempotencia; hooks locales a Begin/StartMove/StopMove/End/Update y controlador de gestos. Se conserva bandera nativa de ronda/pausa; gate antes de integrar distancia y velocidad minSpeed fija. Input clásico preservado solo en modo clásico. Gesto por tiempo en modo BIOFIT para no quedar congelado en salto/slide sin distancia. No se copian fuentes originales al repo.
- **Detector:** conserva umbrales R0.1; estocada admite cualquiera de los pies con el otro fresco, sin exigir quietud absoluta; lateral tardío puede rearmar únicamente con acompañante + quietud; gestos no reinician temporizador de marcha ni cuentan como pasos. Se conserva evidencia previa hasta 1.55s, parada por datos obsoletos. Tutorial y límites de carril originales se mantienen.
- **Pruebas:** replay .NET 8 de gate/acciones/pausa/reconexión/clásico y gestos, contratos Python, PowerShell Windows con fixtures. CI del código `322c0eab61cf6e6302ce7757d1bdcc2ac36fcf89`: [run 46308383951](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46308383951) aprobada (2/2 jobs): 63 pruebas Python, 72 aserciones C# .NET 8 y migración PowerShell Windows con fixtures sintéticos (instalación, idempotencia, rechazo de incompatibilidad y de edición posterior); control RCA aprobado. Logs jobs 141488894761 y 141488894949. No compila el proyecto real Unity ni valida APK, animaciones, colisiones o BLE físico. No se ha ejecutado Unity, APK, BLE o controlador real 2.0.0 de esta versión. Editor permite W y teclas 1–4 como simulación explícita, no en Android.
- **Siguiente:** pull + una ejecución de migración local con Unity cerrado; si ancla incompatible, detenerse y reportar error. Validar en Editor distancia parada/avance, gestos, pausa y clásico, luego APK con ambos trackers. Ver CONTROL_CORPORAL_R04.md. No declarar validación física hasta pruebas del usuario.

## 2026-11-30 — R0.4: sesión bilateral Android habilitada (BMD7)

- **Evidencia:** dos capturas Android del usuario muestran Settings > BLE y diagnóstico, CONTROL: BIOFIT, 2/2 TRACKERS LISTOS | DETENIDO. Ambos GATT OK, FW231, BMD7, CAL/EJES OK, AXES OK. Izquierdo: reloj124/8, STATUS124, AXES227, UP0, descartes0. Derecho: reloj100/8, STATUS100, AXES181, UP0, descartes0. X/Y/Z 0.00g y G0.2dps en ambos. COMANDO —, total0. Usuario declara explícitamente que aún no ha probado caminar, saltar ni demás movimientos en el juego.
- **Conclusión:** se confirma ejecución Android del menú R0.4 y sesión BLE bilateral habilitada en reposo, recuperado bloqueo previo por BMD0. No se acredita si BMD7 se aplicó automáticamente al iniciar, mediante Buscar y conectar o Aplicar BMD7; no se han probado reconexión, pérdida de paquetes, latencia ni exactitud de sincronía. Contadores sin descartes registrados no equivalen a cero pérdidas. DETENIDO en menú no prueba parada real de pista durante partida. No se dispone de hash APK ni salida de migración local.
- **Siguiente:** con CONTROL BIOFIT, entrar a partida, esperar countdown sin pasos y verificar distancia constante; alternar pasos, caminar/correr, detenerse, saltar, lateral líder/acompáñante, estocada con cada pie. Validar tutorial por etapas, velocidad fija y desconexión. No modificar código/firmware ni recompilar para esta prueba. Registro exclusivamente documental.

## 2026-11-30 — R0.5: laboratorio de movimientos y adquisición experimental

- **Evidencia anterior:** usuario reporta salto una vez, lateral izquierdo una vez y no pudo retornar por derecha, estocada derecha una vez y no repitió; respuesta general deficiente. No se informó resultado concluyente de caminar/trotar. Conexión previa R0.4 BMD7 bilateral habilitada. No se atribuye raíz a hardware o un único detector sin datos.
- **RCA preliminar:** MovementCore exige acompañante lateral + quietud bilateral (200 ms); Locked puede persistir y bloquear UP/estocada/pasos; slide exige retorno +X >=0.08g y quietud; posible bloqueo cruzado. Se preservan reglas para reproducirlas y se añade snapshot/decisión UP. No se cambian umbrales, firmware, native R0.4 o físicas.
- **Solicitud y diseño aprobado:** Settings > PRUEBAS al lado de BLE con clon del botón original; sin partida, tres acciones de grabación y pantalla estado/etiqueta/tiempo. Ocho selectores exclusivos: CAMINAR, TROTAR (incluye correr), LATERAL I/D, ESTOCADA I/D, SALTO, REPOSO. Segundo toque quita etiqueta (SIN_ETIQUETA, no se afirma reposo real), otra etiqueta cierra anterior; explícito REPOSO. Sesión continua, sin SYNC. Laterales ida/retorno y estocadas atrás/retorno permanecen bajo etiqueta del bloque.
- **Implementación:** BiofitRunnerLabCapture/LabFile, instrumentación BleDiagnostic/MotionRelay/MovementCore, SettingsUi, Java BiofitRunnerExportBridge y metadata. RAW antes de cola BLE, evaluación de elegibilidad y estado, feed/decisiones, marcadores, pérdida de sesión/colas y comando no despachado al juego. Tiempos monotónicos, etiqueta de recepción, payload hex, XYZ anatómicos y giroscopio XYZ. AXES son flujo firmware procesado, no RAW interno de alta frecuencia. Inicio exige sesión lista y menú, un reset inicial, no por etiqueta. Cierre automático ante pausa, pérdida de enlace, inicio de juego o error/overflow; la evidencia se conserva y se indica causa.
- **Archivo:** basado en DASH main 97afe78, BiofitSessionFile/CaptureArchive y AndroidPlugins/BiofitExportBridge.java. Cola acotada y escritura progresiva privada, flush durable ~1s, nombres únicos, .partial y cierre SHA256/recuento, historial y recuperación explícita a otro CSV sin modificar original, exportación MediaStore Descargas y SAF alternativo con verificación de destino. No borrar privado. No se promete cero pérdida por apagado abrupto ni confirmación de todos los proveedores SAF. No exportar silenciosamente una sesión anterior.
- **Pruebas:** host replay de etiquetas, integridad, recuperación, no sobrescritura y bloqueo reproducible; Python contratos; CI del código `02c16f31e2ad309910598f981ba51a147e2a9cdc`: [run 46357984208](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46357984208) aprobada (3/3 jobs); 69 pruebas Python, 94 aserciones C# .NET 8 (22 nuevas), migración Windows R0.4 sintética y compilación Java contra Android SDK con UnitySendMessage simulado. Logs verificados: jobs 141646449092, 141646449400 y 141646449564. No equivale a Unity/Gradle/IL2CPP real, prueba de MediaStore/SAF en Android ni adquisición BLE física. Unity/Android real, plugin Java integrado y nueva APK requieren comprobación local; no se ha ejecutado grabación física R0.5. Próximo: pull habitual, probar interfaz en Editor, compilar APK, mini prueba de guardar/exportar antes de experimento completo, luego CSV real. No modificar firmware, escenas originales ni otras ramas.

## 2026-11-30 — R0.5: exportación Android y análisis del experimento completo

- **Evidencia:** usuario aportó CSV de prueba corta y CSV completo (200.469965 s, 35985 filas, 22 columnas, SHA256 del contenido previo al footer `1e2e1fe4debc2dd80df12940fe91d0eae832b5075b29afb8401ea4124972707b` verificado). El completo cubre todos los bloques y reposo inicial/final. Usuario aclaró estocadas pie homónimo hacia atrás y retorno, laterales ida/vuelta, manipulación teléfono/transiciones hasta ~1.5 s. No publicar CSV personal. Se guardan únicamente resultados derivados.
- **Resultado:** 7961 RAW_AXES (3982 I/3979 D), 7937 CORE_AXES aceptadas; 22 BLE_AXES no elegibles y 2 RAW sin evaluación al cierre; secuencia RAW AXES consecutiva por pie, ~19.9Hz; 3986 BLE_STATUS perfil7. Sin desconexión registrada. Único comando SLIDE NOT_DISPATCHED en CAMINAR a 9.021777 s, a partir de AXES I X=-.374/Y=.137/Z=-.029g, gyro12.931dps. ReturnForward true a 9.289974s; slideLocked persiste hasta 196.594642s (187.57s); 336/336 CORE_EVENT rechazados UP_BLOCKED_BY_GESTURE; pasos=0, side=Armed durante toda sesión. No prueba por sí sola del fallo del controlador durante partida.
- **Decisiones:** conservar archivos originales, recortar 1.5s en ambos extremos para caracterización pero no RCA; quietud absoluta incompatible con residuales observados, estocada unilateral diferenciable, UP bilateral requiere contexto amplitud/cadencia y fase. No adoptar umbrales definitivos de una sesión. Se recomienda desacoplar latches, timeout acotado y rearme por estabilidad relativa, prioridad contextual y replay continuo sin usar etiquetas como entradas del clasificador. Ver análisis detallado. Sin cambios de código, firmware, APK o escenas; pruebas físicas de R0.6 pendientes.

## 2026-11-30 — R0.6: rediseño experimental del clasificador corporal y perfiles

- **Objetivo autorizado:** resolver bloqueo cruzado observado en CSV R0.5, separar marcha/salto/lateral/estocada, incluir filtros seleccionables sin recompilar y anticipar regresiones. Base `5bd29a7a1130efd26f6f80dc3b8d77c5eec833f8`. No modificar firmware, escenas originales, migración nativa o ramas previas.
- **Implementación:** nuevo `BiofitRunnerMovementCoreR06.cs` activo en MotionRelay, conserva viejo core para tests históricos. Baseline por pie condicionado por gyro/variación, ventana causal .18s con medias firmadas/absolutas, actividad y rearme acotado, estocada unilateral confirmada, salto bilateral UP débil + fase Z, marcha por UP fuerte alternado con tolerancia de candidato perdido. No hay bloqueo cruzado indefinido. Timeout solo libera estados, nunca inventa movimiento. Avance fijo nativo, parada 1.15s sin evidencia o AXES obsoleto. No se promete latencia instantánea ni detección de posición absoluta.
- **UI y diagnóstico:** Settings > BLE > FILTROS, EQUILIBRADO default, SENSIBLE y ESTABLE, preferencias y reset fuera de ronda/captura, preserva BMD7. CONFIG_SNAPSHOT registra versión/perfil; contadores de aceptación/rechazo nativo y snapshot del clasificador. Lab continuo y exportación conservados. UI requiere comprobación local.
- **Evidencia real:** CSV reabierto y SHA verificado, prototipo Python equivalente con 7937 AXES/336 UP decodificados de payload, orden filas, etiquetas solo evaluación; EQ 40 laterales (10+10 por bloque), 10 salto, 10+9 SLIDE, 2 ON/2 OFF, cero otras órdenes; sensible 10+10 SLIDE (última D cerca borde potencial ajuste); estable 9+9 SLIDE. No sensibilidad por repetición ni validación independiente; C# exacto sobre CSV pendiente por falta de SDK local, se añade replay opcional privado. No publicar datos personales.
- **Pruebas:** C# clase activa, eventos faltantes, residual, acompañante/retorno, reinicio, desfase, fases salto, repetición, parada/frescura y perfiles; Python contratos. CI del código `64ac2e2a54f294025884f608c09dea825db0b154`: [run 46465499603](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46465499603) aprobada (3/3 jobs), 74 pruebas Python, 130 aserciones C# .NET 8 (36 nuevas sobre la clase activa), migración Windows R0.4 con fixtures y compilación Java contra SDK Android. Logs y RCA verificados (job 142012941854). Segundo archivo privado de prueba corta (19.67s, SHA verificado): prototipo Python no emitió comandos con ninguno de los tres perfiles. CI no ejecuta Unity, APK ni replay C# de los CSV privados. Unity/Android/IL2CPP real y validación física pendientes. Ver CLASIFICADOR_R06.md.
- **Siguiente:** pull habitual con Unity cerrado, sin repetir migración R0.4. Probar UI, APK, BMD7, marcha/parada, gestos repetidos, mezcla y pérdida BLE. Ajustar perfil desde menú, no firmware. Si falla, registrar comando/aceptación o CSV independiente. No cambiar main.

## 2026-11-30 — R0.7: práctica guiada y reconexión automática

- **Evidencia física R0.6:** el usuario informó mal rendimiento con EQUILIBRADO/SENSIBLE/ESTABLE: estocadas I/D relativamente mejores; avance intermitente y cesa, lateral casi nunca, salto una vez en ~5 min. No se atribuye causa sin telemetría nativa. Aprobó entrenamiento, 50 instrucciones/300 s, laterales ida/retorno, caminar y trotar 10s por separado, demás 5s, sin selector de avance automático. Pidió recuperación BLE ante pérdida accidental de alimentación.
- **Implementación:** protocolo causal independiente de detección (5 reposos, 5 caminar, 5 trotar, 7 de cada uno de 5 gestos); PLAY/PRACTICE nativos con migración local R0.7 que verifica registro R0.4, anclas y hashes, guarda backups, no publica vendor. Práctica usa misma partida/TrackManager/CharacterInputController y carril central, inicio detenido; suprime obstáculos/powerups, tutorial, rank/misiones, consumo e invulnerabilidad de práctica. No toca firmware ni umbrales R0.6. HUD consigna, detalle, tiempo, grabación, status, SALIR; auto cierre y retorno al menú. Editor permite vista previa sin BLE; Android requiere grabación y sesión lista.
- **Captura:** X sale de PRUEBAS sin cerrar CSV; registro antes/durante juego, marcadores PROMPT_START/END/ABORT con tiempo real y planificado, eventos de juego, estados nativos a 10Hz y antes/después de despacho; perfiles simultáneos, solo seleccionado mueve personaje, shadow decisions/estado, señales relativas y evaluación de candidatos. Igual esquema 22 columnas, correlación tiempos/pie/secuencia, etiquetas no entran a clasificadores. Se preserva .partial, SHA256, recuperación y exportación. Chequeo espacio (StatFs si disponible), 128MB mínimo conocido inicial, 16MB cierre anticipado, cola y bytes. CSV puede incluir tiempo previo al protocolo; cierre normal exacto del plan ~300s, tolerancia frame. No promete cero pérdida por apagado abrupto.
- **BLE:** después primera sesión lista, reintentos automáticos con 1/2/4/8s de espera entre intentos; reconstrucción bilateral GATT, generación nueva, reset reloj/estado, BMD7 revalidado, CAL/EJES vigente y AXSTREAM confirmado antes de desbloquear. No hay comando de calibración nuevo ni cambio de firmware, espera quietud/calibración del dispositivo. Gate obsoleto sostenido 3.5s activa watchdog, pérdida de enlace inmediata detiene avance; misma sesión CSV registra hueco y continúa reloj de consignas con aviso pies quietos. Desconectar manualmente cancela reintentos. No puede reconectar un dispositivo sin alimentación. Pausa de app finaliza para preservar datos.
- **Pruebas:** protocolo/reconexión/captura 300s sintética, native fixture y relay paralelos, migración local fixtures, regresiones anteriores y Java SDK. CI del código `c0196c23ca791f8f382e543dedc607cfedc95b4e`: [run 46497187900](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46497187900): 80 pruebas Python y 165 aserciones C# .NET 8 aprobadas (35 nuevas), migración Windows R0.4 y R0.7 sintética aprobada; compilación Java contra SDK Android todavía en ejecución al cerrar este registro; fuente exportador sin cambios respecto R0.6. Logs verificados de jobs 142125105035 y 142125105190. Captura sintética de 300s con más de 60.000 filas, 50 marcadores de inicio/fin, hueco simulado BLE y dos perfiles paralelos; archivo SHA y recuento válidos. No son pruebas Unity/APK ni reconexión GATT real. Unity local, APK, visual y BLE reales pendientes; no garantizar reconexión inmediata ni rendimiento físico. Siguiente: actualizar, instalar migración R0.7, probar menú Editor y breve Android, luego ensayo completo EQ y exportar CSV. Ver PRACTICE_R07.md.

## 2026-11-30 — R0.7.1: recuperación de conexión inicial BLE

- **Incidente físico:** usuario reporta ninguno de los dos trackers conecta en RUNNER R0.7, los mismos conectan en DASH. No se recibió captura visible ni logcat en este turno. Solicita conexión inicial solo manual y reconexión solo tras primera sesión previa. No se confirma causa exacta sin Android.
- **Auditoría:** R0.7 conservaba Connect() en Start (heredado de versiones previas), cerraba GATT al fallar BMD/calibración y watchdog 3.5s podía cerrar primera sesión aún no lista. Permiso Android podía retornar antes de resume. Política anterior conservaba EverReady tras Cancel. Se corrigen estos puntos sin tocar handshake FW231/BMD7 ni gate de seguridad.
- **Cambios:** sin conexión/permiso al arrancar; único inicio manual BUSCAR Y CONECTAR, AUTO OFF hasta READY bilateral (FW231, CAL/EJES, BMD7, AXES, reloj); nuevo intento manual o desconexión o cambio MAC revoca autorización; Confirm sin solicitud no arma. Watchdog únicamente Armed; inicial mantiene GATT si falla configuración para APLICAR BMD7. Auto sin nuevo diálogo permiso, espera resume de manual acotada por 45s, etapa diagnóstica y error visible, reintentos 1/2/4/8s solo tras autorización. No iniciar desde APLICAR BMD7 si no conectado. Conserva grabación y freno seguro.
- **Pruebas:** contratos Python y C# de política, arranque, cancelación/confirmación tardía, fallos iniciales y autorización. CI de `782696b73565f6c51e690609398fc6a7f77d570c`: [run 46531493700](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46531493700), 85 pruebas Python, 170 aserciones C# (5 nuevas R0.7.1), migración Windows R0.4/R0.7 aprobadas; Java Android SDK pendiente al cierre; fuente sin cambios. Logs job 142246293424 verificados. No prueba GATT real ni Unity APK. Unity/APK y GATT reales pendientes. No ejecutar otra migración local: git pull --ff-only y recompilar APK. Cerrar DASH antes de probar para liberar GATT. Ver BLE_R071.md.

## 2026-12-01 — R0.8: control corporal de dos velocidades y rediseño experimental de gestos

- **Solicitud:** R0.7 PRACTICE no funcionó en Android. Usuario aportó segunda captura manual de 468.46s y 123387 filas, con aproximadamente el doble de repeticiones, 2s de ajustes en bordes y tramo no etiquetado de 46.48s; posibles saltos/estocadas mezclados. Pide R0.8, modo PLAY caminar/correr activado o automático, dos velocidades sin sprint, hold >=2s, mantener gestos; protocolo PRACTICE y otro CSV manual, distinguibles. Primera conexión manual, auto solo previa sesión válida, BMD7 permanente. No cambiar ramas previas ni firmware.
- **Implementación:** `BiofitRunnerMovementCoreR08.cs` activo y dos sombras; clase R06 preservada para regresiones. Baseline local, episodios y picos firmados, confirmación lateral por líder+actividad/UP opuesto o lóbulo del acompañante, estocada unilateral con -X y UP solo de un pie, salto fuerte bilateral con candidato temprano débil/ventana de |Z|, cooldown. Marcha alternada piso 0.20g EQ, mediana de intervalos e histéresis .40/.44s, emisión WALK/RUN además de ADVANCE_ON/OFF, velocidad nativa minSpeed y min(maxSpeed,1.35*minSpeed). Hold 2.5s sin evidencia; corte inmediato gate BLE. Sin sprint. PLAY automático conserva gestos BIOFIT y gate BLE, ignora marcha para velocidad. Selección antes de cada partida, PRACTICE siempre corporal; se omite tutorial restrictivo en cuerpo sin marcarlo completado. Menú nativo con solicitud explícita y modal, PRACTICE muestra requisitos/errores y puede iniciar captura si falta. Protocolo 50/300s intacto. CAPTURE_MODE LABORATORY y, al comenzar partida, PRACTICE o PLAY. Registro, exportación, archivos parciales, shadows y metadatos conservados.
- **Evidencia:** SHA de ambos CSV verificada, ~20Hz por tobillo; segundo SHA c5297064eb288cd96b02e342bdc983b11db6778612981218992a0aa7343bae66, primer 1e2e1fe4debc2dd80df12940fe91d0eae832b5075b29afb8401ea4124972707b. Pares UP >=.45g y <=75ms: 9 primer salto, 20 segundo salto, ninguno otros bloques etiquetados (20 en SIN_ETIQUETA segundo). Replay aproximado Python de nueva lógica EQ, dos sesiones continuas sin etiquetas como entrada: saltos 10/20, estocadas I 10/22 D 10/20, laterales I 11LEFT/9RIGHT y 20/17, D 9LEFT/10RIGHT y 23/15; persisten falsos comandos y asimetría; conteos no sensibilidad y modelo no C# exacto. Segundo marcha 1 ON WALK/OFF, trote 1 ON RUN/OFF, falso LEFT cerca inicio trote. Ver detalle CONTROL_R08.md. No publicar CSV. Se añade replay exacto C# opcional privado.
- **Instalación:** nueva migración local `tools/Aplicar-ControlR08.ps1` valida seis hashes R0.7, anclas y backup/rollback; solo modifica archivos vendor ignorados, no publica vendor. Requiere R0.7 previamente instalada; no repetir R0.4/R0.7. Build verifica R08 markers. No fusionar a main. BMD7 aplicación auto, botón manual como reintento, 30s preflight CAL, resto R0.7.1 intacto.
- **Pruebas:** se agregan contratos y C# sintéticas de cadencia, hold, stale, pares/rearme salto, lateral ida/retorno, estocada, selector, velocidades y gate automático; migración R0.7→R0.8 fixtures e idempotencia. CI de `db690fea883925a6a0f94ceaf3d12fe77fad2714`: [run 46652381373](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46652381373) aprobada (3/3 jobs), 89 pruebas Python, 192 aserciones C# .NET8 (22 más que R0.7.1), migración Windows R0.4/R0.7/R0.8 con fixtures y compilación Java contra SDK Android aprobadas. Logs verificados jobs 142659709263, 142659696466, 142659696078. No es compilación Unity/Android/IL2CPP ni ejecución BLE real. Unity/Android/latencia/funcionamiento físico aún no comprobados. Siguiente: pull, migrar, Editor, APK, prueba corta exportada, PRACTICE 300s, LABORATORY 2a sesión y juego normal en ambos modos. Evaluar con datos reales antes de afirmar resuelto.

## 2026-12-01 — R0.8.1: corrección de superposición del botón PRACTICE

- **Evidencia:** usuario confirma acceso a PRACTICE en Editor R0.8; capturas muestran botón naranja por delante de SETTINGS/PRUEBAS, texto cortado a derecha. No se infiere validación física ni APK nueva. Causa de código: Instantiate clon al final de hermanos, no sincroniza visibilidad y no comprueba popups.
- **Cambio:** companion `tools/native/BiofitRunnerPracticeNativeR081.cs.txt`, inserta clon antes de PLAY en orden de hermanos, sincroniza activo/interactable, oculta ante Settings/Missions/Leaderboard/Shop, partida o PLAY inactivo; bloquea solicitudes cubiertas y ajusta rectángulo/size del texto. Misma ruta StartSelected. No tocar firmware, detectores, escena, BLE ni grabación. Nueva migración local `tools/Aplicar-MenuR081.ps1` verifica 6 hashes R08, copia de seguridad companion/manifest, rollback y actualización de hash Native; idempotente. Build exige marker MENU_LAYER. Tests fixtures de modal, reapertura, clic bloqueado e instalación; CI pendiente. Validar UI real y compilación local; no declarar corregida visualmente sin prueba.

### R0.8.1 — Corrección del fixture de CI

- Primera ejecución 46654465463: Python y migraciones/Java correctas; compilación C# de fixture falló por comparar `T` en vez de `typeof(T)`. Se corrige exclusivamente el mock; no cambia el código de la app. CI de R0.8.1: ejecución 46654645812 sobre `8490408`: 89 pruebas Python y 201 aserciones C# aprobadas (9 nuevas de visibilidad/clics), migraciones Windows y Java aprobadas. El control documental de esa ejecución rechazó el commit de corrección del fixture porque faltó ESTADO_ACTUAL.md; se completa en este registro, sin cambios al runtime. Unity/Android y comprobación visual siguen pendientes.

### Validación local de menú R0.8.1

**01/12/2026 — Validación local R0.8.1:** usuario confirmó que se corrigió la superposición de PRACTICE después de aplicar la actualización y abrir Unity. Compilación APK y ensayo Android todavía pendientes; no se infiere validación física de gestos ni BLE. Próximo ensayo: PLAY automático y corporal, PRACTICE corta/exportación, PRACTICE 300 s y LABORATORY manual independiente con EQ y sombras, reconexión en reposo separada de los CSV principales.

## 2026-12-01 — R0.8.2: negociación BLE basada en DASH y restauración XYZ

**R0.8.2 BLE (01/12/2026):** Android R0.8.1 muestra GATT/FW231 bilateral, BMD0, izquierdo CAL/EJES/AXES OK, derecho CAL/EJES/AXES NO; DASH juega con mismos trackers incluso tras reinicios. Comparación de fuente DASH y FW231: DASH no exige XYZ; firmware solo notifica AXES con bit 0x20 y restaura mapa NVS si dot>=0.94. RUNNER tenía preflight bilateral XYZ antes de BMD. R0.8.2 desactiva RAW/AXSTREAM al establecer GATT, configura BMD7 por pie sin exigir XYZ, intenta CAL solo si básico OK y XYZ NO; conserva mapa NVS y gate estricto. Diagnóstico separa CAL, XYZ y flags; no bucle de reconexión por XYZ ausente con enlaces vigentes. Primera conexión manual, sin cambios nativos/firmware/clasificador. CI pendiente, Android real pendiente. Ver [BLE_R082.md](BLE_R082.md).

### Validación física parcial de R0.8.2

**01/12/2026 — Evidencia física BLE R0.8.2:** a las 13:38, ambos GATT OK/FW231/BMD7/CAL OK/reloj 160/8; izquierdo flags CC, XYZ NO, AXES0, STATUS214; derecho flags EC, XYZ OK, AXES250, STATUS193. A las 14:23, tras reiniciar aplicación y ambas placas, sin recalibración anatómica manual según usuario, captura muestra 2/2 TRACKERS LISTOS | AUTO ACTIVO | DETENIDO y ambos BMD7/CAL OK/XYZ OK/AXES OK. Primera validación física completa R0.8.2 observada; recuperación de XYZ intermitente, causa exacta no demostrada (postura inicial/recuperación del mapa NVS hipótesis). No confundir con reconexión automática probada: usuario reinició manualmente. No cambiar firmware, NVS ni umbrales sin evidencia adicional. Proceder a prueba corta de PRACTICE/exportación y luego sesiones PRACTICE y LABORATORY con EQ; comprobar estabilidad BLE. Jugabilidad y reconexión automática reales todavía pendientes.

## 2026-12-01 — Auditoría de dos CSV R0.8.2 y propuesta R0.9

**01/12/2026 — Auditoría experimental R0.8.2 y propuesta R0.9 (no implementada):** dos CSV íntegros (LAB 109850 filas/412.14s y PRACTICE 85449 filas/313.82s). 87/91 comandos aceptados por Unity en PRACTICE. LAB EQ central: salto 18 JUMP + 15 laterales; marcha 5 laterales; lateral derecho 20 RIGHT/13 LEFT; estocadas I22/D19 SLIDE; trote sin otros gestos. Nuevo barrido bilateral .40/.25g en 75ms: candidato en 7/7 saltos PRACTICE, pero falsos candidatos históricos, exige contexto. Propuesta árbitro causal, fases salto/estocada, lateral bilateral y retorno, marcha independiente, referencia local y replay por sesión. Tablas derivadas en `docs/experimental/R082_20261201/`, propuesta `docs/PROPUESTA_R09.md`. Sin cambios runtime, BLE, firmware ni APK. Pendiente aprobación del usuario y replay causal C# antes de implementar/publicar.

## 2026-12-02 — R0.9 motores experimentales

**02/12/2026 — R0.9 experimental (cuatro motores):** integración Unity C# de R08 original intacto, K08 (C86 selectivo con protección física del retorno), KJ (K08 con par .40/.25g ≤75ms), H (J+árbitro 120ms+C). FW231/BMD7, AXES20Hz, BLE R082 y nativos R081 intactos. Selector SETTINGS > BLE > FILTROS > ALGORITMOS, R08 al arranque; cambio sólo fuera de partida/captura. Durante grabación cuatro motores independientes, un C86 común, un único despachador; filas CORE_MOTOR_COMMAND/DIAGNOSTIC y CORE_C86, 22 columnas preservadas. Perfil EQ recomendado, perfiles históricos separados. Validación local de Python de Astra: cuatro CSV con SHA y resultados nominales reproducidos, PRACTICE exactas 35/39/39/38, incompatibles 14/7/7/3; no equivalen a ejecución C# ni Android. Riesgos: falsos saltos históricos KJ/H, H omite retornos, todos de una persona. CI de C# y paridad sintética aprobada (ver evidencia), replay C# completo de datos privados y Android pendientes. No migración nativa nueva, pull habitual. Ver `docs/CONTROL_R09.md`.

### Evidencia CI R0.9

**CI R0.9 aprobada** sobre `c967bbb1f74e2189b39b140ab86fe116a71a5070`: [run 46951144820](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46951144820), 3/3 jobs. Logs verificados: 95 pruebas Python, 273 aserciones C# .NET8 (incluidos cuatro motores, despacho único, parada por gate), paridad numérica C86 de 20 patrones sintéticos y 48 ticks regenerados desde el contrato de Astra con tolerancia absoluta 1e-5, migraciones Windows y compilación Java del exportador aprobadas. Control documental aprobado. Pendientes: replay C# de las cuatro capturas privadas completas, compilación Unity/IL2CPP, rendimiento Android, calibración/conexión física y cuatro sesiones PRACTICE con cada motor activo. No confundir CI con APK real o precisión biomecánica demostrada.

## 2026-12-02 — Auditoría física R0.9 y aportes Astra

**02/12/2026 — Validación física y auditoría R0.9:** usuario ejecutó tres PRACTICE y tres LAB R0.9 con K08/KJ/H activos, EQ; dos R08 históricos de referencia. 8 CSV íntegros, 574018 filas, 100708 RAW_AXES. Comparación pareada 150 consignas: exactas R08/K08/KJ/H 103/112/116/106, orden 136/134/138/119, discretos incompatibles 55/10/8/3. KJ mejor compromiso, H mejor salto/especificidad pero sólo 14/42 laterales completos frente a 33/42 KJ y 36/42 R08. H 114 rechazos laterales (112 vertical=True, 92 C=SIDE); estocada izquierda LAB K08 con UP escasos ya en RAW_EVENT. H PRACTICE recuperó sesión tras 11.75s, KJ LAB bloque 8 posible etiqueta errónea. Los cuatro motores y registro comprobados físicamente, no precisión por repetición ni latencia real. Auditoría íntegra y trazabilidad Astra en `docs/experimental/R09_20261202/` (ZIP con cinco tablas, README, resúmenes). Candidato KH/R0.9.1 propuesto, no implementado. Sin cambio de código/firmware ni nueva APK.

## 2026-12-02 — R0.9.1 KH experimental

**02/12/2026 — R0.9.1 KH experimental:** quinto motor, R08/K08/KJ/H conservados, perfiles EQ/Sensible/Estable conservados. KH conserva KJ y añade diferimiento selectivo 120ms, regla vertical contextual y ruta estocada AXES sin UP con C86 SLIDE. Replay causal Python exploratorio sobre ocho CSV: nuevas PRACTICE KJ→KH 137→140 orden, 114→124 exactas, 9→2 incompatibles discretos, 32→35 laterales completos, 20 saltos ambos. LAB 1.1 estocadas I2→16; no resolver todos los errores; deterioro WALK en LAB histórico. No equivale a replay C# ni prueba Android. CI pendiente al publicar. Ver `docs/CONTROL_R091.md` y `docs/experimental/R091_replay_python.csv`. No cambios BLE/FW/BMD/nativos. Pull habitual, KH + EQ para próximo ensayo; no repetir todos los perfiles.

## R0.9.1 — Parche visual de selección

**R0.9.1 — Parche visual ALGORITMOS (02/12/2026):** captura del usuario en Unity muestra cinco botones sin títulos, descripciones visibles y estado ACTIVO KH/EQUILIBRADO. Causa probable: altura reducida con BestFit heredado de ABOUT y mínimo de fuente. Se amplía panel de motores a 140% de altura original (PRUEBAS usa 160%), se separan cinco títulos de los textos clonados y se aplica contraste explícito; títulos independientes no interceptan clics. Se usa el mismo helper en FILTROS. Prueba estática de geometría, títulos y selección. Sin cambios de motores, firmware, BLE, exportación ni nativos. CI previa R0.9.1 aprobada (47000161186); CI del parche pendiente al publicar. Verificar visualmente Unity/Android; no se comprobó render real en este entorno. Pull habitual, sin migración.

## 2026-12-02 — Consolidación de relevo R0.9.1

**Relevo consolidado 02/12/2026:** leer primero [Contexto maestro R0.9.1](CONTEXTO_MAESTRO_R091.md) y [prompt de continuidad](PROMPT_CONTINUIDAD_R091.md). Contienen el estado vigente, historial, arquitectura, métricas R09/R091, trazabilidad Astra, limitaciones, rutas de código y protocolo exacto de dos CSV. Los estados anteriores de este documento son históricos y no implican reinstalación. CI KH 47000161186 success; CI parche visual 47001786325 finalizada con resultado success al consultar. Pendiente confirmación visual, APK y pruebas KH físicas. Cambio exclusivamente documental; no requiere nueva APK.

## 2026-12-02 — Auditoría física KH R0.9.1

**02/12/2026 — KH físico R0.9.1 validado experimentalmente:** usuario reporta laterales rápidos, salto/estocada lentos. Dos CSV 4.1 LAB/4.2 PRACTICE íntegros, 122004 filas, 22819 RAW_AXES, KH EQ. Cinco motores pareados 50 consignas: orden R08/K08/KJ/H/KH 45/43/44/41/46, exactas42/40/39/38/41, incompatibles discretos8/4/6/4/6, laterales completos12/10/10/7/12, salto5/5/6/6/6, estocada13 todos. KH activo39/50 exactas aceptadas. Latencia estimada lateral360ms, estocada848ms por ventana .22+.52s; despacho interno <3ms. Salto posiblemente tardío al impacto; pares débiles previos en15/26, mediana656ms, sin ground truth. Dos laterales falsos preceden JUMP ~200ms. Fallback KH AXES sólo un uso, falso lateral; LAB lateral derecho mantiene marcha falsa. Ver [auditoría R091](experimental/R091_20261202/README.md). Próximo investigar salto/estocada tempranos, no cambiar código sin autorización. APK R091 uso físico demostrado por CSV, hash APK y aspecto visual parche no confirmados. No nueva compilación necesaria por documentación.

### Plantilla para nuevas entradas

```markdown
## AAAA-MM-DD — Hito / cambio
- Solicitud y objetivo:
- Rama / commit base / commit final:
- Archivos modificados:
- Comportamiento anterior / nuevo:
- Invariantes preservados (firmware, BLE, control, assets):
- Pruebas host/CI:
- Prueba Unity Editor:
- Prueba APK Android:
- Prueba BLE/IMU física:
- Riesgos y recursos/licencias:
- Aceptación del usuario:
- Pendientes y próxima acción:
```


## 2026-12-04 — R0.9.2 KH MultiRate / FW300 AXREV1

- **Petición:** usuario confirma firmware 3.0 instalado en ambos tobillos, autoriza actualizar Runner y solicita APK local.
- **Base:** 2f275ebe4bdd29d0ccb4b2dd707de9fbd8e52692. Astra entregables R092 y FW300 audit; contrato FW300 rev1 en firmware b269f5b.
- **Cambios:** nuevos núcleos R092 y políticas; relay KH original/4 observadores; negociación de tasa, readback bilateral y AXREF; decoder LIFT independiente; captura y UI 2 columnas; tests host y contratos. Históricos intactos; no vendor, escenas, físicas, firmware ni DASH.
- **RCA:** salto/slide tardíos y falsas marchas/laterales motivan variantes independientes. Alta frecuencia aporta información pero no valida umbrales nuevos; evitar mezclar grillas C86. GATT se reabre al cambiar configuración, sin reutilizar callbacks anteriores.
- **Verificación:** pruebas históricas de replay C# y contratos aprobadas en revisión intermedia; nuevos escenarios FW300, revisión/tasa/AXREF/LIFT/100Hz añadidos, comprobar CI final. No se ejecutó Unity ni APK local; no se afirma rendimiento físico.
- **Pendiente:** protocolo de pruebas en [CONTROL_R092.md](CONTROL_R092.md), instalación Android y resultados CSV, evaluación de tasa, filtros, latencia, estabilidad BLE; DASH pendiente aparte.


## 2026-12-04 — R0.9.2.1 BLE

# R0.9.2.1 — BLE: separar enlace, datos y control corporal

04/12/2026. Usuario reporta FW300 AXREV1 instalado, CAL/XYZ OK, 20 Hz confirmado y READY intermitente (capturas: 20.1/19.5;17.9/21.3 READY;19.8/13.8 y19.4/14.5 AXES DER NO; reconexiones completas). No hay log de GATT ni CSV de la falla: no afirmar causa RF ni pérdida porcentual a partir de RX de una ventana.

RCA: el watchdog previo reabre los dos GATT tras 3.5s de cualquier gate bloqueado, aunque se reciban notificaciones. Puede amplificar errores de frescura/clock/calibración. Además Update tomaba now antes de drenar cola; callback concurrente podía superar now. La lógica anterior también reiniciaba backoff con cualquier instante READY. No se demostró cuál fue el disparador físico del primer bloqueo.

Corrección: misma base Stopwatch para recepción y validación; leer reloj después de desencolar cada paquete y nuevamente al final. No mover timestamps, ni aumentar MaxAge .25, AxesTimeout .75, STATUS 1s ni umbrales KH. Estado RX independiente de estado utilizable. Registro de descartes por tiempo/reloj/orden, edad RX/valid, contador válido y causa. Gate evaluado al final del drenaje, invalidación explícita de CAL/config inmediata, rearmado tras .5s de validez continua. No reutilizar muestras anteriores al rearmado. Sin GATT reopen por gate cerrado solamente; recuperar enlace por caída nativa, overflow existente o silencio de STATUS/AXES/AXREF esperado >8s + confirmación 2s, o pérdida de configuración verificada 2s. CAL/XYZ inválido no es fallo radio. Backoff de 1/2/4/8s conserva intentos hasta 10s de READY continuo; primera conexión manual y cancelación manual intactas. Mantener FW300 AXREV1 y KH/C86 sin cambios. Etiqueta LIFT TX ON; eliminar superposición ANTIALIAS y 100 Hz. FW rev desconocida se muestra ?.

Criterios host: callback durante frame aceptado con reloj de desencolado; edad real >250ms no aceptada; RX activo con datos inválidos no genera reconnect; silencio sostenido sí; recuperación cancela watchdog; invalidación inmediata/rearmado .5s; backoff no reiniciado por READY breve; regresión previa. No es medición física.

Criterios físicos (primero 20 Hz, EQ, KH original): 60s en reposo con ambos trackers montados y pantalla BLE, sin SIN ENLACE ni reconexión no solicitada; registrar edades, AX valid/total, tasa promedio, descartes, diagnóstico, y repetir 60s con marcha/saltos. Objetivo RX promedio >=19 por pie y sin huecos que cierren gate; si se bloquea, capturar DIAGNOSTICO antes de reintentar, incluir último motivo y tiempos. Después 50 y 100 Hz, >=95% tasa nominal. Prueba desconectar físicamente un tracker: movimiento debe detenerse y reconectar sólo con autorización existente; recuperar sin orden espuria. No relajar gate si la latencia real es excesiva.

Instalación: Unity cerrado, rama biofit-runner-movimiento limpia, git pull --ff-only. Abrir Main y compilar APK desde menú BIOFIT RUNNER. No volver a flashear, borrar NVS, cambiar firmware ni DASH. CI host no compila Unity/Android. Si se requiere rollback usar un nuevo commit revert en rama (no reset/force), o APK anterior conservada. Fuente primaria Android distingue callback estado GATT de notificaciones; Unity realtimeSinceStartupAsDouble no es constante dentro de un frame. 

- CI inicial de R0.9.2.1: 99 tests estáticos, 3 fallos por aserciones textuales del watchdog/gate antiguos. Se adaptan esas aserciones a la nueva arquitectura y se ajusta el panel DIAGNOSTICO para evitar superposición. No se relajan invariantes de perfil, calibración ni sesión bilateral.


## 2026-12-04 — R0.9.2.2 100 Hz

# R0.9.2.2 — Prioridad BLE experimental a 100 Hz (04/12/2026)

Base 5247cbf9ed815986f8aa69336ccf4e11ce76bde1. Usuario reporta R0.9.2.1 operativo a 20/50 y bloqueado a 100: GATT, CAL, XYZ, BMD y FW300 AXREV1 correctos, RX I/D 78.8/80.3 Hz, SENSOR_AGE. 20: 19.9/18.9; 50: 50.7/49.1. Capturas puntuales, no promedio ni prueba de intervalo BLE real. Hipótesis de congestión y/o estimador de reloj; no se ha medido el intervalo negociado.

Intervención aislada: solicitud Android BluetoothGatt.requestConnectionPriority(HIGH) exclusivamente en 100 Hz, una por enlace después de conectar los dos y antes de configurar streams. UniBLE v0.1.1 fijado por Preparar-RunnerBle.ps1; su Java no expone prioridad. Adaptador propio usa reflexión de clase/field de la biblioteca de aplicación (no API oculta Android) y comprueba ID de GATT. No cambia mapa ni crea enlace nuevo. Si versión/permiso/field incompatible, captura error y conserva enlace, reporta NO_DISPONIBLE. HIGH_SOLICITADO significa solicitud aceptada por API, no intervalo confirmado. No se reemplaza AAR ni se altera Package/manifest. Mantener firmware AXREV1, formato, AXREF, antialias, KH y C86; 20/50 sin petición. Cambio de frecuencia reabre enlaces como antes. No aumentar MaxAge 250 ms ni cambiar reloj para forzar READY. Prioridad alta puede incrementar consumo y coexistencia radio; reversible al regresar a 50/20 (nuevos enlaces).

Diagnóstico: resultado solicitud por pie, edad estimada AXES y AXREF actual/máxima, demora callback->procesamiento, rechazo SENSOR_AGE separado, tiempo máximo notify/gap y errores FW desde TRANSPORT v1. No equivale a latencia física. Se permite iniciar CSV a 100 Hz con configuración bilateral confirmada aunque gate esté bloqueado: CAPTURE_MODE TRANSPORT_START_BLOCKED, datos RAW y BLE; no se habilita control ni PRACTICE sin READY. Evitar abrir otras apps durante captura. CSV conserva esquema. Las muestras aceptadas sólo llegan al relay con gate válido.

Criterios: a 100 Hz 60s reposo + 60s movimientos, ambos RX promedio >=95 Hz, sin reconexión involuntaria, P95 edad estimada preferentemente <100ms, gate estable, sin eventos espurios. Registrar CSV a 20/50/100 por separado con EQ y antialias ON (20 legacy). Si falla a 100, registrar 30-60s incluso bloqueado; analizar edad, huecos, FW skipped/attempts, callback y clocks. No cambiar filtros ni frecuencia silenciosamente. Si prioridad insuficiente, evaluar lote 2 muestras con MTU >=43 y tiempos individuales, nueva revisión firmware/APK, o perfil de intervalo solicitado desde ESP32; no prometer mejora sin medir. APK anterior conservada; rollback git revert en nuevo commit, no force/reset.

Fuentes: Android BluetoothGatt API https://developer.android.com/reference/android/bluetooth/BluetoothGatt ; UniBLE v0.1.1 https://github.com/yoshidan/UniBLE/tree/v0.1.1 ; Espressif https://docs.espressif.com/projects/esp-techpedia/en/latest/esp-friends/advanced-development/ble-application-note/performance.html . CI compila Java contra SDK y replay host; no compila la APK local ni mide radio.

- CI inicial: 102 contratos, un fallo por el requisito textual histórico de iniciar LAB exclusivamente con READY. Actualizado para autorizar captura diagnóstica a 100 Hz con configuración bilateral confirmada, manteniendo gate de movimiento y PRACTICE. Se añade ejecución del puente Java real con GATT/UniBLE simulados (prioridad sólo a 100, ambos IDs, ausencia, permiso, rechazo y fallo de API); no es prueba de radio.


## 2026-12-04 — R0.9.2.3 AXPAIR

# R0.9.2.3 — Transporte AXPAIR a 100 Hz (04/12/2026)

R0.9.2.2 HIGH solicitado no resolvió: RX I/D 72.6/73.0 Hz; AXES aceptadas 205/775,36/603; AGE 2321/2322 ms, REF 2336/2324; FW edad máxima 4/3ms, descartes 0, notificaciones sin error GATT; cola callback->procesamiento 1/31 y 6/7 ms. Evidencia compatible con backlog anterior a callback Unity, no prueba del punto exacto ni de intervalo BLE. IMU 224/223 y CAL/XYZ válidos. No aumentar gate 250ms.

FW requerido a 100: FW300 AXREV2 commit 077954c9712a4a03f537778e56e5ad75af0e7f6e. A 20/50 admite FW300 rev1 y rev2; FW231 sólo20. A 100 ambos rev2, solicitud Android HIGH previa conservada, requestMtu(64) sobre GATT existente; no asumir éxito: AXMTU confirma >=45. AXPAIR,1 y readback con stream parado. Ambos perfiles/calibraciones/config negociados antes de iniciar streams a 100; fallo en cualquiera bloquea ambos. AXPAIR=0 a 20/50. Rev2 bit3 de telemetría confirma pair. Se exige lote válido de cada pie, AXES y AXREF frescos, reloj, CAL/XYZ, BMD7. No fallback silencioso.

Paquete 42 bytes A2 02 + 2 registros v2 de 20 bytes, ambos íntegros. Valida longitud, header, tracker, secuencia modular y diferencia de timestamp 1..30ms. Desempaqueta en dos muestras con mismo tiempo de callback y timestamps independientes de IMU. No duplicar, interpolar ni modificar filtros. CSV RAW_AXES por muestra, preserve columnas y SHA; diagnóstico MTU, PAIR, lotes/sueltos y edades. Timeout single 20 bytes admisible en modo pair, sin confundir paquete truncado. C86 usa AXREF y los motores permanecen intactos.

Carga ideal ambos: 268 -> 168 notif/s, misma cantidad de muestras, payload un poco mayor por header; no garantía de throughput real. Primer registro espera ~10 ms; fallback tras 15ms desde adquisición, caducidad 30ms en FW. 100 Hz objetivo >=95 muestras/s por pie, 60s reposo + 60s movimiento sin pérdidas READY, edad estimada P95 <100ms. Si no, registrar LAB incluso bloqueado; estudiar MTU, pares y singles, edad, contadores de firmware y latencia. No hacer comparativas biomecánicas hasta validar flujo. Firmware y APK anterior se conservan; revertir por commit nuevo o reflashear AXREV1 sin borrar NVS. DASH no cambia: versión BLE 300 y AXPAIR OFF por defecto. CI host no sustituye compilación Unity ni radio.

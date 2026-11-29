> **DOCUMENTO HISTÓRICO (flujo anterior).** El proyecto Unity ya está vinculado al repositorio público. La actualización habitual es `git pull --ff-only`; seguir [FLUJO_UNICO_PUBLICO.md](FLUJO_UNICO_PUBLICO.md) y [INICIO_NUEVA_CONVERSACION.md](INICIO_NUEVA_CONVERSACION.md). No ejecutar nuevamente los sincronizadores individuales.

# BIOFIT RUNNER — Flujo operativo automatizado y mínimo trabajo manual

**Decisión del usuario (28/11/2026):** desarrollar siguiendo BIOFIT DASH, con seis principios ICC, DIPL, RFD, BRO, FLM y RCA. El asistente investiga, implementa, publica, verifica y documenta. El usuario interviene solo cuando hace falta acceso a Windows/Unity/Android, autorización o una prueba física.

## 1. Reparto obligatorio de tareas

| Trabajo | Responsable preferente | Evidencia exigida |
|---|---|---|
| Diagnóstico, fuentes y licencias | Asistente | Referencias y diferencias entre upstream histórico y Trash Dash 2.0.0 local |
| Cambios de código propio y herramientas | Asistente en rama GitHub | Commit SHA y listado de archivos exactos |
| Tests disponibles (estructura, regresión, lint) | Asistente/GitHub Actions | Enlace a ejecución y resultado |
| Documentación RCA, README, relevo | Asistente | Commit publicado y confirmado |
| Instrucción PowerShell y actualización incremental | Asistente prepara comando/script; **usuario ejecuta en Windows** | Salida de PowerShell; nunca declarar ejecución remota |
| Uso de Unity Editor y APK | Usuario solo cuando no pueda automatizarse con scripts de Editor | Captura, consola, resultado real |
| Sensor BLE/IMU o experiencia corporal | Usuario con hardware; asistente diseña instrumentación | Datos medidos, firmware y fechas exactas |
| Merge a main o operaciones destructivas | Solo con autorización expresa del usuario | Confirmación y SHAs |

**Límite real:** desde esta conversación el asistente **no ejecuta PowerShell en la PC del usuario**, no ve directamente su proyecto local y no puede instalar allí parches por sí mismo. Puede publicar código en GitHub, entregar una actualización reproducible y minimizar los clics. Nunca confundir 'subido a GitHub' con 'instalado en Unity'.

## 2. Estado de instalación que debemos proteger

- Proyecto Unity único: `C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY` con Unity 6000.3.28f1 LTS.
- Trash Dash 2.0.0 adquirido e importado localmente desde Asset Store; recursos originales NO están en nuestro repo público.
- `Main` y `Shop` son escenas jugables; `Start` es promocional. Android necesita Addressables reconstruidos para que se vean escena y personaje.
- El usuario modificó directamente `Main.unity`: `Loadout` Canvas Scaler Match=0; texto LEADERBOARD Width=200, Font Size=26; GAME OVER Width=600, Font Size=80.
- Herramienta visual propia `BiofitRunnerTutorialUiPatch.cs` instalada y ejecutada en Editor; diagnóstico previo confirmó fuente 64 y texto sobre RUN!, y después se vio fuente más pequeña y texto separado.
- El último estado validado **es visual en Unity Editor**: el usuario aún no confirmó aquí una nueva APK después del parche ni la finalización completa del tutorial con el nuevo diseño.

## 3. Modo de actualización preferente (no hacer git pull a ciegas)

El proyecto Unity local NO fue verificado como un clon limpio del repo BIOFIT-RUNNER. El repo público ignora el paquete de terceros. Por tanto, `git pull --ff-only` sobre `BIOFIT-RUNNER-UNITY` **no es el mecanismo predeterminado** hasta comprobar `git remote -v`, rama y `git status` y validar que realmente es un clon seguro.

Se utiliza un **sincronizador selectivo** en `tools/Actualizar-BiofitRunner.ps1`. El asistente entrega un **SHA completo** de commit; el usuario cierra Unity y ejecuta un único comando, sin buscar archivos ni mover carpetas manualmente.

Comportamiento del sincronizador:
- Solo acepta rutas dentro de `Assets/BIOFIT-RUNNER/Editor/` o `Assets/BIOFIT-RUNNER/Scripts/` y extensiones `.cs`/`.cs.meta`.
- Exige la escena Main del proyecto y que no haya un proceso Unity abierto.
- Descarga archivos desde `raw.githubusercontent.com` fijados al **SHA inmutable** de GitHub que proporciona el asistente; jamás desde una rama mutable por defecto.
- Primero descarga y revisa todos los destinos y sus SHA-256: **si hay una modificación local desconocida, aborta sin copiar nada**.
- Para sobrescribir un archivo que ya había sincronizado, verifica que el hash coincida con el registro anterior y crea una copia de seguridad ANTES.
- Si ya existe un archivo exactamente igual al del commit, lo reconoce sin modificarlo. Los archivos nuevos se añaden.
- Registra el estado en `Backups/BIOFIT-RUNNER/Updater/sync-state.json` y conserva copias anteriores por fecha. No ejecuta `reset`, `clean`, `checkout` destructivo, ni fuerza un push.
- Si un fallo de disco detiene una copia en mitad del proceso, se conserva el backup de los archivos reemplazados; documentar y resolver antes de reintentar.
- La herramienta no instala el paquete Asset Store, no configura sensores, no compila una APK y no sustituye el trabajo de verificación visual.

## 4. Instalación única del sincronizador

**La instalación del sincronizador no es necesaria para validar la corrección actual del tutorial; este procedimiento queda preparado para la próxima actualización.**

Con Unity cerrado, el asistente proporcionará un bloque con un SHA específico y dos pasos automáticos: (1) descargar únicamente `tools/Actualizar-BiofitRunner.ps1` al subdirectorio `Tools` de la carpeta del proyecto, (2) ejecutarlo con ese SHA. Se comprobará que no haya un archivo preexistente antes de copiar; no se reemplazarán scripts locales sin revisión.

En la próxima versión, con el sincronizador ya instalado, el comando de actualización de rutina será simplemente:

```powershell
$root = 'C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY'
& "$root\Tools\Actualizar-BiofitRunner.ps1" -ProjectRoot $root -Commit '<SHA_DEL_COMMIT_QUE_PROPORCIONA_CHATGPT>'
```

La opción `-Preview` permite diagnosticar sin escribir si se sospecha un conflicto. El asistente puede especificar `-Files` con los nuevos archivos propios requeridos en una entrega concreta. Nunca se debe usar un SHA de ejemplo literalmente.

## 5. Flujo por lote obligatorio

1. Usuario describe cambio y criterio de éxito (por ejemplo, 'texto del tutorial sin superposición en 9:16 y 9:20').
2. Asistente lee el relevo, archivos actuales y repo; verifica rama, HEAD remoto y fuente real.
3. Asistente investiga dependencia y licencia; define **qué NO debe cambiar** conforme a ICC/BRO/FLM.
4. Asistente implementa el cambio mínimo en una rama, agrega pruebas y protección de reversión.
5. Asistente publica el commit; comprueba el SHA remoto y el estado real de GitHub Actions; actualiza RCA, README y relevo.
6. Asistente proporciona **un comando PowerShell** automatizado cuando sea posible, indicando si es instalación inicial, actualización o diagnóstico.
7. Usuario guarda/cierra Unity y ejecuta comando; solo informa resultado o error.
8. Usuario abre Unity y realiza una prueba específica diseñada por el asistente. Evitar reimportar paquetes y compilar varias APK para cada pequeño cambio.
9. Asistente examina evidencia; itera en la rama si hace falta. **Solo tras validación del usuario** se propone merge a main.
10. Cuando el problema afecta solo estética UI, NO tocar firmware, BLE, detección, físicos/carriles, eventos ni gameplay.

## 6. Automatización de compilación

El código propio `Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs` ofrece el menú superior `BIOFIT RUNNER > 2. Compilar APK Android (fecha y hora)`: construye Addressables para Android y luego genera `Builds/BIOFIT_RUNNER_yyyyMMdd_HHmmss.apk`. **Esta herramienta de compilación no está verificada mediante una build real en la PC del usuario** en este punto del registro; antes de usarla como ruta habitual hay que comprobar que el script instalado esté actualizado y hacer una prueba real.

## 7. Qué se deja documentado en cada entrega

- SHA de commit, rama, archivos exactos, fuente/versión, cambios y parámetros, criterio de aceptación, backups y ruta de reversión.
- Separar: pruebas estáticas CI, compilación en Editor, visualización en Editor, APK probada en teléfono, BLE/IMU medido.
- No inventar pruebas, no suponer que PowerShell ya corrió y no anunciar una nueva APK si no se recibió confirmación.
- Un solo proyecto Unity y respaldo antes de modificar escenas locales de Asset Store.

## Flujo inmediato UI-R0.4: segunda mejora del tutorial

- El asistente prepara cambios y CI en GitHub; el usuario **solo actualiza un `.cs` mediante un comando PowerShell** preparado por el asistente, sin reinstalar proyecto ni copiar carpetas.
- Instalación mediante copia conservadora: comparar hash del script instalado con el commit anterior; hacer copia en `Backups`; luego copiar archivo nuevo fijado al SHA del commit publicado. Abortar ante modificaciones locales divergentes.
- Abrir Main en Unity y pulsar `BIOFIT RUNNER > 5. Mejorar pantalla pre-tutorial (backup previo)`. La herramienta crea otro backup Main antes de modificar escena local.
- Validar primero en Editor. **No reclamar que Android ya está corregido antes de nueva APK real**.
- Referencia de implementación: [TUTORIAL_UI_R04.md](TUTORIAL_UI_R04.md).

## Flujo inmediato UI-R0.5: eliminar flecha redundante

- UI-R0.4 fue aplicada y se recibió captura del usuario desde Unity Editor. La flecha naranja animada aún visible es decorativa. El usuario autorizó ocultarla sin tocar RUN!.
- Nueva herramienta propia: `BIOFIT RUNNER > 6. Ocultar flecha pre-tutorial (backup previo)`. Solo deshabilita la imagen y su animator; preserva objeto/raycasts ajenos y flujo tutorial.
- Mismo patrón DIPL: Unity cerrado; PowerShell descarga y verifica un único `.cs`, crea backup y lo reemplaza; luego Unity ejecuta menú 6 y guarda respaldo de la escena antes de editar.
- No afirmar que R0.5 ya está instalado ni Android validado. Ver [TUTORIAL_UI_R05.md](TUTORIAL_UI_R05.md).

## 8. Progreso actual del tutorial

- Diagnóstico en Editor: texto 'Click to Start tutorial', fuente 64, anclaje (0,0), posición (0,-519.50), tamaño (698.80,141.00); opacidad superior 0.63 e inferior 0.87.
- Después de aplicar `BIOFIT RUNNER > 4. Corregir tutorial`: captura en Editor mostrando texto centrado, sin solapar el botón RUN! y sombras visualmente más suaves. Los ajustes esperados del parche son fuente 32, tamaño (540,100), posición (0,-100), opacidades máximas 0.50/0.65.
- La corrección conserva el oscurecimiento guiado del tutorial: NO fue solicitado eliminar totalmente ese efecto.
- Aún pendiente: completar el tutorial de inicio a fin con el parche, probar distintas proporciones y validar una APK actualizada.

## Referencias internas

- [Método ICC/DIPL/RFD/BRO/FLM/RCA](METODO_DE_TRABAJO.md)
- [Parche del tutorial y reversión](TUTORIAL_UI_R03.md)
- [Compilación Android automática](BOTON_COMPILAR_ANDROID.md)
- [Registro continuo de avances](REGISTRO_AVANCES.md)

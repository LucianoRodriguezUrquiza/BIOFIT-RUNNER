# BIOFIT RUNNER — Botón de compilación Android en Unity

**Fecha:** 28/11/2026. Script propio, basado en el mecanismo de compilación que utiliza BIOFIT DASH, adaptado al proyecto local **Trash Dash 2.0.0 / Unity 6000.3.28f1**.

## Resultado esperado
Aparece un menú superior nuevo:

- `BIOFIT RUNNER > 1. Verificar base Android`
- `BIOFIT RUNNER > 2. Compilar APK Android (fecha y hora)`

La segunda opción construye **primero los Addressables para Android y luego la APK**, desde el Editor sin volver a Build Profiles, siempre que Android permanezca como plataforma activa. El resultado se guarda automáticamente en:

```text
C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY\Builds\BIOFIT_RUNNER_yyyyMMdd_HHmmss.apk
```

Usa la fecha y hora del reloj local de Windows en el instante del clic.

## Protección del proyecto
- **No reinstalar** Trash Dash ni clonar Git encima del proyecto existente.
- **No modificar** `Assets/UnityTechnologies/`, `ProjectSettings/`, firmware, BLE ni BIOFIT DASH.
- No modifica `EditorBuildSettings.scenes`: compila explícitamente las escenas locales:
  1. `Assets/UnityTechnologies/Endless Runner/Scenes/Main.unity`
  2. `Assets/UnityTechnologies/Endless Runner/Scenes/Shop.unity`
- Excluye la escena promocional `Start` y `SampleScene`.
- Genera **APK**, no AAB/Gradle; cambia temporalmente identificador Android a `com.biofitgame.runner` y nombre a `BIOFIT RUNNER`, restaurándolos luego.
- No cambia los ajustes de URP; si la primera compilación pregunta, para una base antigua que ya funciona elegir `Keep Compatibility Mode`, registrando que está obsoleto y se migrará después.
- El menú **construye los Addressables** de la configuración activa usando `AddressableAssetSettings.BuildPlayerContent` y aborta ante errores de contenido. Sigue siendo obligatorio validar que el paquete incluya y cargue los personajes/escenarios correctos en una APK real.
- Se deben conservar las rutas locales estándar (`LocalBuildPath`, `LocalLoadPath`). Si un grupo usa una ruta remota sin contenido publicado, la APK no tendrá sus assets aunque el paso de compilación finalice. Verificar en Addressables Groups.
- No sobrescribe las APK de compilaciones anteriores.

## Instalación manual simplificada — PowerShell (una sola vez)

1. Si Unity está compilando la primera APK, **dejar terminar o registrar el error y después detener Play**. No ejecutar instaladores durante un build.
2. Confirmar que la ruta del proyecto sea `C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY`.
3. Cerrar Unity Editor antes de copiar archivos nuevos (o al menos no ejecutar mientras compila).
4. En PowerShell, ejecutar el bloque siguiente, que descarga **solo el script propio y su .meta** desde la rama de trabajo; aborta si alguno existe para no sobrescribir trabajo local.

```powershell
$root = "C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY"
$dir = Join-Path $root "Assets\BIOFIT-RUNNER\Editor"
if (-not (Test-Path (Join-Path $root "Assets")) -or
    -not (Test-Path (Join-Path $root "ProjectSettings"))) { throw "No se encontro el proyecto Unity." }
New-Item -ItemType Directory -Force -Path $dir | Out-Null
$base = "https://raw.githubusercontent.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/feat/trash-dash-bootstrap/Assets/BIOFIT-RUNNER/Editor"
foreach ($file in @("BiofitRunnerAndroidBuild.cs", "BiofitRunnerAndroidBuild.cs.meta")) {
    $destination = Join-Path $dir $file
    if (Test-Path $destination) { throw "Ya existe: $destination. No sobreescribir." }
    Invoke-WebRequest -Uri "$base/$file" -OutFile $destination
}
Write-Host "Listo. Abrir Unity y verificar menu BIOFIT RUNNER."
```

**Alternativa:** descargar `BiofitRunnerAndroidBuild.cs` y `.meta` desde GitHub y copiarlos manualmente a `Assets/BIOFIT-RUNNER/Editor/`. Si Unity crea un `.meta` solo, no sobrescribir sin revisar.

## Diagnóstico de la primera APK sin personajes ni escenario

Las capturas del 28/11/2026 muestran que el Editor ejecuta la pista y el personaje, pero Android inicia menú y HUD con escenario vacío. El candidato principal es **contenido Addressables no construido para Android**. Ver [instrucciones oficiales](https://github.com/Unity-Technologies/EndlessRunnerSampleGame/blob/master/Assets/INSTRUCTIONS.txt) y [caso idéntico resuelto](https://discussions.unity.com/t/trash-dash-endless-runner-not-working-the-game-is-stuck-while-loading-how-can-i-check-why/360989).

**Comprobación manual antes de instalar el script:** Unity en Android Active, Play desactivado → `Window > Asset Management > Addressables > Groups` → revisar grupos/profiles y seleccionar `Build > New Build > Default Build Script` → confirmar Console sin error → generar una nueva APK → instalar/probar. No copiar a mano bundles del proyecto histórico Unity 2019.

Si continúa vacío: revisar Addressables Profiles y que los grupos requeridos sean locales, inspeccionar logcat en dispositivo (errores como `InvalidKeyException`, `RemoteProviderException`, `Unable to load AssetBundle` o fallos de catálogo), luego compatibilidad URP/shaders y composición del Canvas.

## Uso después de instalar
1. Abrir Unity y comprobar que Console no tenga errores rojos.
2. Seleccionar `BIOFIT RUNNER > 1. Verificar base Android`.
3. Seleccionar `BIOFIT RUNNER > 2. Compilar APK Android (fecha y hora)`.
4. Esperar el resultado; solo si aparece mensaje **Compilación completada**, verificar archivo en `Builds/`.
5. Probar en teléfono. Si falla, enviar error rojo de Console y último registro (no volver a instalar el paquete).

## Límites de verificación
El script se ha publicado y puede ser revisado por CI estructural; **no se ha ejecutado en una copia de Unity de esta sesión**. Su instalación, compilación Unity y ejecución Android quedan pendientes de comprobación por el usuario.

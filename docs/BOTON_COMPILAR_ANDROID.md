# BIOFIT RUNNER — Botón de compilación Android en Unity

**Fecha:** 28/11/2026. Script propio, basado en el mecanismo de compilación que utiliza BIOFIT DASH, adaptado al proyecto local **Trash Dash 2.0.0 / Unity 6000.3.28f1**.

## Resultado esperado
Aparece un menú superior nuevo:

- `BIOFIT RUNNER > 1. Verificar base Android`
- `BIOFIT RUNNER > 2. Compilar APK Android (fecha y hora)`

La segunda opción construye la APK desde el Editor sin volver a Build Profiles, siempre que Android permanezca como plataforma activa. El resultado se guarda automáticamente en:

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
- **No** confirma que los bundles de personajes, Addressables u otros recursos se empaqueten bien; los errores se verifican con una APK real.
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

## Uso después de instalar
1. Abrir Unity y comprobar que Console no tenga errores rojos.
2. Seleccionar `BIOFIT RUNNER > 1. Verificar base Android`.
3. Seleccionar `BIOFIT RUNNER > 2. Compilar APK Android (fecha y hora)`.
4. Esperar el resultado; solo si aparece mensaje **Compilación completada**, verificar archivo en `Builds/`.
5. Probar en teléfono. Si falla, enviar error rojo de Console y último registro (no volver a instalar el paquete).

## Límites de verificación
El script se ha publicado y puede ser revisado por CI estructural; **no se ha ejecutado en una copia de Unity de esta sesión**. Su instalación, compilación Unity y ejecución Android quedan pendientes de comprobación por el usuario.

# BIOFIT RUNNER — Un solo repositorio público, flujo Git igual a BIOFIT DASH

**Decisión expresa del usuario (28/11/2026):** mantener `BIOFIT-RUNNER` **público**, conservar **uno** solo, NO crear repositorio privado ni duplicar la carpeta Unity. Objetivo operativo: ChatGPT implementa en GitHub; usuario, con Unity cerrado, ejecuta `git pull --ff-only` y prueba. No se crearán opciones nuevas de Unity por cada parche.

## 1. Cómo funciona realmente BIOFIT DASH

Revisadas las fuentes directas de [BIOFIT DASH](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH): sus `docs/CRITERIOS_DE_TRABAJO_BIOFIT_GAME.md`, `docs/RELEVO_PROYECTO.md` y `.gitignore` describen un proyecto local único con `git pull --ff-only` y **recursos originales de terceros o propios excluidos del Git público**, mantenidos localmente. Este es el modelo adoptado: **flujo Git directo para código propio y generación/aplicación local de cambios cuando dependen de materiales no publicados**.

## 2. Estado comprobado del proyecto RUNNER

- Repo único: `https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER.git`, visibilidad PUBLIC, `main` estable y rama actual de desarrollo `feat/trash-dash-bootstrap` (contiene scripts y herramientas actuales).
- Carpeta única de Unity 6.3: `C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY`.
- El diagnóstico local del usuario confirmó: existe `Main.unity`, existen `Packages/manifest.json` y `ProjectSettings/ProjectVersion.txt`, Git 2.45.1, Git LFS 3.5.1, 1465 archivos en Assets (~97,8MB), no hay `.git` propio/ancestro, no hay `.gitignore`/`.gitattributes` locales, Unity cerrado.
- Los recursos originales de Trash Dash 2.0.0 (escenas, materiales, texturas, audio, personajes) **NO se suben** al repositorio público; el `.gitignore` los excluye. El usuario ya tiene su copia funcional y no hay que reinstalarla.
- Script antiguo `tools/Preparar-GitUnity.ps1` inicializaba Git SIN el historial remoto. **No utilizarlo** para el flujo de repo único porque crea historia local separada y dificulta el primer `git pull`. La guía anterior `GIT_UNITY_PRIVADO.md` quedó desplazada por la decisión del usuario.

## 3. Paso único de conexión inicial (después, Git pull)

**Script nuevo:** `tools/Vincular-Runner-Existente.ps1` — publicado en GitHub y descargable desde un commit completo verificado. Se ejecuta con **PowerShell** en la computadora del usuario y no necesita instalar un proyecto nuevo.

Con Unity cerrado, el usuario ejecuta **una sola vez** el bloque de descarga/ejecución proporcionado por ChatGPT. El script:

1. Verifica que está en la carpeta Unity y que no hay Git previo ni `.gitignore` local que sobrescribir.
2. Hace un clon **temporal, pequeño, del mismo repositorio público** y de la rama `feat/trash-dash-bootstrap`, sin bajar submódulos ni assets externos.
3. Comprueba que el commit remoto coincide exactamente con el SHA proporcionado, y calcula SHA-256 de cada archivo Git que ya exista en la carpeta Unity.
4. Si detecta **cualquier diferencia local**, aborta ANTES de copiar nada: hay que resolver por archivo y preservar el trabajo del usuario.
5. Si coincide, copia exclusivamente los archivos propios o documentales que FALTAN; no sobrescribe ningún archivo.
6. Traslada solamente la metadata Git (`.git`) del clon temporal a la carpeta Unity existente. Así los archivos propios quedan ligados al historial remoto correcto, con rama y `origin` configurados.
7. Muestra `git status --short` y HEAD. La carpeta de clon temporal se elimina; **no es otro proyecto Unity ni otro repositorio permanente**.

**Precaución:** El bootstrap no sube archivos ni realiza commits, reset, clean, checkout destructivos o force push; tampoco modifica `Main.unity`. Si aparecen diferencias `M`, `D` o `??`, enviarlas a ChatGPT antes del primer pull. No ejecutar de nuevo un bootstrap si ya existe `.git`.

## Primer intento de conexión: reconciliación pendiente

El preflight funcionó: el clon temporal se descargó y **se detuvo antes de modificar** la carpeta local porque `.meta` de dos directorios y `BiofitRunnerAndroidBuild.cs` no eran idénticos. Los `.meta` contienen GUIDs, que deben preservarse; el compilador Android local también podría diferir funcionalmente. **No forzar la actualización ni reemplazar archivos sin evaluar.**

Para resolverlo se publicó `tools/Diagnosticar-DiferenciasRunner.ps1`, que descarga temporalmente las tres versiones remotas en una carpeta fuera de Unity, compara GUIDs y muestra un diff limitado del código; no modifica ni vincula el proyecto. Tras recibir su salida se preparará una reconciliación selectiva que proteja los archivos locales.

## Conciliación del primer intento (diagnóstico real del usuario)

El usuario verificó tres diferencias locales. Los GUID de carpetas que Unity utiliza son:

- BIOFIT-RUNNER.meta: local 918b4e5b58a22964aaacb57765021197, remoto distinto.
- Editor.meta: local a377390181173be4cadbb182e148780c, remoto distinto.
- BiofitRunnerAndroidBuild.cs: la versión local es igual a la remota, salvo dos imports y el bloque que construye Addressables antes de compilar la APK.

**Solución aplicada en GitHub:** se dejan de versionar exclusivamente esos dos .meta de carpetas y se añaden a .gitignore. Los archivos originales locales quedan intactos; no se modifican sus GUID. Los .meta de scripts siguen versionados.

El instalador Vincular-Runner-Existente.ps1 ahora acepta únicamente el script Android antiguo exacto detectado por el diff, tras normalizar BOM y finales de línea. Reconstruye en memoria ese script quitando dos imports y el bloque Addressables del remoto y exige igualdad completa con el C# local. Si hay otras diferencias, aborta sin tocar el proyecto. Si coincide, crea respaldo del compilador anterior bajo Backups/BIOFIT-RUNNER/Scripts, instala la versión con compilación previa de Addressables, verifica SHA-256, copia solo archivos propios faltantes y configura Git con el mismo repositorio público.

La modificación del compilador aún requiere probar Unity y una nueva APK antes de considerarla validada. La vinculación local está pendiente de ejecución de esta versión. El paquete de Trash Dash y Main.unity no se suben ni se cambian.

## 4. Uso diario, igual que en DASH

Cuando se publique un cambio en la rama conectada y con Unity cerrado:

```powershell
cd 'C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY'
git pull --ff-only
git status
git log -1 --oneline
```

**Quién hace qué:** ChatGPT lee los archivos versionados y prepara/implementa cambios propios en GitHub, corre tests, registra avance y verifica SHA remoto. El usuario solo ejecuta el pull, abre Unity y valida aspectos que requieren Editor o móvil. No crear un menú nuevo por cada arreglo. Si el usuario tiene ediciones locales que entren en conflicto con la actualización, detenerse y resolver conservadoramente.

**Escenas originales como Main.unity:** La escena original de Trash Dash está **excluida** del Git público, por lo que ChatGPT no puede editarla directamente por `git pull`. Para modificaciones posteriores, versionaremos un **script propio de migración o configuración** que, cuando Unity abra el proyecto, aplicará el cambio de escena automáticamente tras comprobar el estado y crear un backup local. Así el procedimiento visible sigue siendo el mismo que DASH sin redistribuir la escena original ni agregar botones temporales. Esta automatización futura **aún no está implementada/validada**: no prometer que hoy `git pull` ya modifica Main.

## 5. Ramas

La primera vinculación apunta a `feat/trash-dash-bootstrap` porque allí están las herramientas y correcciones realizadas. La rama `main` permanece estable; no fusionar ramas ni publicar assets propietarios sin autorización. Para pasar a `main` más adelante, comprobar primero los cambios y realizar integración autorizada sin descartar nada. El usuario seguirá utilizando `git pull --ff-only` en la rama activa.

## 6. Derechos y protección

- Público es una condición decidida por el usuario. Mantener esa visibilidad sin más discusiones.
- Los assets y escenas originales obtenidos de Unity Asset Store permanecen exclusivamente en la PC; **no se suben** al repo público. Esto no impide que el usuario construya el juego y lo use en su proyecto universitario.
- Proteger archivos de firma Android, credenciales, claves, datos personales, temporales, Addressables construidos, APK y cachés.
- Registrar en RCA qué código propio cambió y distinguir tests estáticos de las pruebas de Unity/Android.

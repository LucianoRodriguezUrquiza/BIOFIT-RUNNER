> **ARCHIVO HISTÓRICO — NO APLICAR.** El usuario decidió conservar un único repositorio PÚBLICO. Seguir [FLUJO_UNICO_PUBLICO.md](FLUJO_UNICO_PUBLICO.md) y usar `tools/Vincular-Runner-Existente.ps1`; NO crear otro repositorio ni ejecutar el procedimiento privado anterior.

# BIOFIT RUNNER — Migrar el proyecto Unity al flujo Git de BIOFIT DASH

## Decisión

El usuario quiere que ChatGPT edite directamente archivos de escenas/scripts en GitHub y que la actualización en su única carpeta Unity sea `git pull --ff-only` con Unity cerrado, sin añadir un menú Unity por parche.

## Situación al 28/11/2026

- Repo actual `BIOFIT-RUNNER` es **público**; su `.gitignore` excluye `/Assets/*` salvo scripts propios. El proyecto completo Unity Asset Store 2.0.0 está local en `C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY`.
- **No se ha verificado si esa carpeta ya tiene `.git`**, quién es su remoto ni qué contenido tiene. No ejecutar `git init`, `git pull` o `push` sin inspección.
- El paquete Asset Store incluye recursos originales: subirlos a un repositorio **público** constituye redistribución, independientemente de que el usuario comparta o no el enlace. Para una copia de trabajo con acceso restringido, usar repositorio **privado**, revisar licencia y no conceder acceso a terceros sin la licencia correspondiente.
- Lo más sencillo es un **nuevo repositorio privado `BIOFIT-RUNNER-UNITY`**, independiente del repo público `BIOFIT-RUNNER`. Mantener el proyecto local sin moverlo ni sobrescribirlo.

## Fase 1: diagnóstico automático de solo lectura

Script: `tools/Diagnosticar-GitUnity.ps1`. Comprueba Unity project, Git existente y su ubicación, nombre de rama, remoto (solo nombres, no tokens), estado de archivos versionados, Git LFS, volumen y archivos >=90MB. No crea nada ni modifica el proyecto. Usuario ejecuta con PowerShell tras descarga desde un SHA revisado y comparte el resultado.

## Fase 2: preparación local (después del diagnóstico real)

El diagnóstico del usuario confirma: **no hay `.git`**, Git 2.45.1 y Git LFS 3.5.1 disponibles, escena Main y manifest presentes, 1465 archivos en Assets (97.8 MB), ninguno >=90 MB, ni `.gitignore` ni `.gitattributes` existentes. Los `git pull/status/log` posteriores fallaron porque todavía no se había inicializado el repositorio; eso es ESPERABLE. La excepción PSReadLine con Ctrl+V es independiente de Git/Unity: el bloque finalmente se ejecutó.

Se añadió el script de instalación conservador `tools/Preparar-GitUnity.ps1`, fijable por SHA en una descarga desde el repo público (solo el script se comparte públicamente). Requiere Unity cerrado. Comprueba rutas, scripts, Git, ausencia de `.git` en padres y de `.gitignore`/ `.gitattributes`. Crea reglas de ignorados para caches, Builds, Backups, secretos y binarios, inicializa Git local en `main`, y hace `git add -- .gitignore .gitattributes Assets Packages ProjectSettings` (no `git add .`). Confirma que la escena Main esté en staging. **No crea commit ni remoto ni hace push.**

**Pasos después de ejecutar el script:** compartir el resumen de staging; ChatGPT debe evaluar rutas, tamaños, posibles secretos y licencias antes de preparar el commit inicial y conexión al remoto privado. No ejecutar `git pull --ff-only` todavía.

## Fase 2: preparación según diagnóstico

Si no existe `.git` propio ni de un padre, se puede inicializar Git en la misma carpeta del proyecto, **sin borrar archivos ni crear otra copia**. Si ya existe, verificar `git remote`, rama e historial y reutilizarlo si corresponde. Nunca usar `git init` a ciegas sobre una estructura compartida.

En GitHub crear `BIOFIT-RUNNER-UNITY` como repositorio **Private** y **vacío** (sin README, .gitignore ni licencia). No convertir el repo público sin analizar su historia: los recursos que alguna vez se hayan subido a Git público pueden permanecer en commits accesibles.

Se preparará `.gitignore` Unity estándar y exclusiones de credenciales/Builds/Library/Temp; revisar también `.gitattributes`/LFS y archivos grandes. Revisar listado de archivos destinados a `git add` antes del primer commit. No subir secretos, keystores, credenciales ni archivos fuera del proyecto.

Después, al validar estructura y tamaño, conectar remoto privado, realizar primer commit limitado a los archivos del proyecto que el usuario tenga derecho a conservar en ese repositorio y push inicial. Con Git ya vinculado y el proyecto compartido con ChatGPT mediante el conector GitHub, las siguientes correcciones podrán editarse directamente sin menús Unity auxiliares.

## Fase 3: uso normal

El asistente lee/edita los archivos en GitHub privado que sean accesibles desde su conector, crea commits en rama de trabajo, ejecuta pruebas disponibles, prepara merge autorizado a `main` y documenta; Unity cerrado, usuario ejecuta:

```powershell
cd 'C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY'
git pull --ff-only
git status
git log -1 --oneline
```

Si el usuario tiene ediciones locales no guardadas en Git, `git pull --ff-only` puede bloquearse: detenerse y revisar el conflicto, no descartar cambios.

**Limitación:** crear un repositorio privado no garantiza que todos los recursos tengan derechos de redistribución a terceros; y el conector GitHub debe disponer de autorización para leer/escribir el repositorio privado.

## Protección ICC / DIPL / RCA

- No modificar firmware/IMU/BLE ni mecánicas validadas al corregir UI.
- Guardar Unity cerrado al actualizar. No usar `git add .`, `git reset --hard`, `git clean`, `force push` ni borrar archivos.
- Mantener un único proyecto Unity local. No volver a importar Trash Dash.
- Registrar commits y diferencias entre pruebas CI, Unity Editor y Android.

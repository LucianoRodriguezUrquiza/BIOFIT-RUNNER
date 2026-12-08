> **08/12/2026 — VIGENTE:** ver [contexto maestro R0.13](CONTEXTO_MAESTRO_R013.md) y [prompt](PROMPT_CONTINUIDAD_R013.md). Las instrucciones de ramas, migraciones y pull de este documento son históricas hasta publicar y verificar el checkpoint local R0.13. No hacer pull/checkout/reset/clean sobre trabajo local sin preservar. Main ya contiene la genealogía documental; la meta es una sola rama remota RUNNER después de verificar el código local y ausencia de commits exclusivos. No modificar DASH/Firmware.

# BIOFIT RUNNER — Flujo Git/Unity definitivo, un solo repositorio público

**Vigente desde 28/11/2026.** Aplicar la metodología probada de BIOFIT DASH. Para contexto completo leer [INICIO_NUEVA_CONVERSACION.md](INICIO_NUEVA_CONVERSACION.md).

## Estado ya confirmado

- Repositorio: https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER (**PUBLICO**, único).
- Proyecto: `C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY` (una sola carpeta).
- Rama local y upstream confirmados: `feat/trash-dash-bootstrap` y `origin/feat/trash-dash-bootstrap`. `main` permanece estable.
- Bootstrap local y primer `git pull --ff-only` **terminaron correctamente**; Git informó `nothing to commit, working tree clean`, HEAD histórico `3364a4f`. El Editor volvió a iniciar sin Safe Mode después de corregir CS0103.
- **NO usar más scripts de bootstrap o sincronización por archivo**. La instalación local ya tiene `.git` y remoto correcto.

## Regla permanente de reporte

**Obligatorio en cada lote:** [PROTOCOLO_DE_AVANCES.md](PROTOCOLO_DE_AVANCES.md). El asistente actualiza [REGISTRO_AVANCES.md](REGISTRO_AVANCES.md), [ESTADO_ACTUAL.md](ESTADO_ACTUAL.md), relevo/README cuando corresponda, y envía **INFORME DE AVANCE** con cambios, SHA, pruebas de CI, validación Editor/Android/BLE, pendientes y próximo comando. GitHub Actions controla que los cambios de código incluyan RCA y estado; no valida automáticamente su calidad.

## Procedimiento repetible con PowerShell

**Asistente:** lee último código de GitHub, implementa solo cambios solicitados en la rama de trabajo, verifica CI, crea un commit con pruebas y actualiza README/contexto/RCA. No afirma compilación Unity ni APK sin evidencia.

**Usuario:** guarda cambios locales, cierra Unity, ejecuta:

```powershell
cd "C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY"
git pull --ff-only
git status
git log -1 --oneline
```

Después abre Unity Hub y el proyecto, selecciona `BIOFIT RUNNER > 1. Abrir Main (luego Play)` y pulsa **Play**. Si hay errores rojos, aporta captura de Console. Evitar APK para cambios cosméticos o de Editor, salvo que la prueba Android esté justificada.

Si hay conflicto de Git, parar y revisar status/diff. Nunca `reset --hard`, `git clean`, `force push`, `git add .` indiscriminado, borrar archivos originales ni reinstalar el Asset Store.

## Menú Unity final (dos acciones)

1. `1. Abrir Main (luego Play)`: abre la escena local Main con `EditorSceneManager.OpenScene`, tras preguntar por cambios sin guardar en otra escena. No ejecuta Play automáticamente, ni edita Main.
2. `2. Compilar APK Android (fecha y hora)`: construye Addressables para Android y luego compila Main y Shop en `Builds/BIOFIT_RUNNER_yyyyMMdd_HHmmss.apk`. La versión del nuevo botón aún necesita prueba real de build/APK.

Retirados del menú `Verificar base Android` y parches tutorial 3–6. El código histórico en `BiofitRunnerTutorialUiPatch.cs` permanece sin `[MenuItem]`; las modificaciones aplicadas en Main.unity local se conservan.

## Por qué Main.unity no se descarga desde GitHub

Trash Dash es un paquete de Unity Asset Store que se importa **localmente**. El Git público excluye los originales en `Assets/UnityTechnologies/`, `Packages/` y `ProjectSettings/`, además de caches, APK y backups. Por ello `git pull` actualiza nuestros scripts, no las escenas originales. Los ajustes visuales y GUID locales de Main permanecen en la misma PC; los cambios futuros que requieran tocar Main deberán usar una **migración propia, respaldada, idempotente y ejecutada en Unity local**. El ejecutor general de migraciones **no existe aún** y no debe afirmarse que funciona automáticamente.

## Historia resumida (no repetir)

- El primer diagnóstico confirmó que Unity local no tenía Git. La vinculación detectó tres colisiones: dos GUID de carpeta y `BiofitRunnerAndroidBuild.cs` antiguo.
- Se conservaron ambos GUID locales, se retiraron sus dos .meta del tracking y se respaldó el compilador antiguo; se añadió compilación previa de Addressables.
- El script de enlace confirmó `VINCULACION COMPLETADA`. El usuario hizo el primer `git pull --ff-only` y obtuvo `working tree clean`.
- Inicialmente el script de Addressables causó Safe Mode (CS0103); se corrigió con `using UnityEditor.AddressableAssets;` y se confirmó Unity sin errores rojos.
- El usuario pidió simplificar el menú a Abrir Main + Compilar APK; este cambio está publicado y pendiente de prueba de Editor.

**Ramas:** trabajar en `feat/trash-dash-bootstrap`, no modificar `main` ni fusionar sin aprobación. Registrar cada avance en [REGISTRO_AVANCES.md](REGISTRO_AVANCES.md).

**Diferencia entre validaciones:** CI/Python = estructura. Editor Unity = compilación y funcionamiento en PC. APK Android = prueba telefónica específica. BLE/IMU = prueba con hardware, todavía no realizada en RUNNER.
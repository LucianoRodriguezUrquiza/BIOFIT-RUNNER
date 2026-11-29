# BIOFIT RUNNER — Endless Runner para Android (BIOFIT GAME)

**Estado 28/11/2026: proyecto Unity local vinculado exitosamente a BIOFIT-RUNNER público (`feat/trash-dash-bootstrap`), según salida PowerShell del usuario.** R0.2 APK Android previamente jugable; UI-R0.5 visualmente aprobada en Editor. La nueva compilación Android con Addressables aún requiere prueba. Se mantiene independiente de BIOFIT DASH y del firmware ESP32. El videojuego elegido es **Trash Dash**, de Unity Technologies.

## ¿Dónde está el juego?

**Hay dos fuentes distintas que NO deben confundirse:**

1. **Juego recomendado para el desarrollo actual:** [Trash Dash / Endless Runner | Mobile Sample Project en Unity Asset Store](https://assetstore.unity.com/packages/templates/packs/endless-runner-mobile-sample-project-87901), edición 2.0.0 (septiembre 2026), declarada compatible con Unity 6.3 URP. Debe obtenerse desde la cuenta del usuario e importarse **localmente** en Unity. Sus archivos originales no se republican en este repositorio público.
2. **Fuente histórica oficial enlazada:** [Unity-Technologies/EndlessRunnerSampleGame](https://github.com/Unity-Technologies/EndlessRunnerSampleGame), fijada en el submódulo `ThirdParty/TrashDash-Upstream`. Es **Unity 2019.3**, no la edición 2.0.0. El submódulo es una referencia Git al origen oficial y **no una copia** del contenido.

**Este repositorio contiene hoy:** documentación, scripts propios de Unity Editor (tutorial y compilación), puente propio de acciones, sincronizador PowerShell, referencia histórica oficial y pruebas estáticas. **La APK original de Trash Dash 2.0.0 fue probada y es jugable en Android**, pero no se redistribuye en GitHub ni se ha probado aún una APK con el parche más reciente.

## Guías de entrada
- [Instalar Trash Dash y preparar un único proyecto local](docs/BASE_TRASH_DASH.md).
- [Compilar APK con botón BIOFIT RUNNER en Unity](docs/BOTON_COMPILAR_ANDROID.md): instalación del menú y build automático con fecha/hora.
- [Relevo operativo vigente](docs/RELEVO_PROYECTO.md).
- [Método de trabajo ICC/DIPL/RFD/BRO/FLM/RCA](docs/METODO_DE_TRABAJO.md).
- [Fuentes, licencias y límites del repositorio público](docs/RECURSOS_Y_LICENCIAS.md).
- [Registro RCA](docs/REGISTRO_AVANCES.md).
- **[Flujo de trabajo automatizado y mínimo esfuerzo manual](docs/FLUJO_AUTOMATIZADO.md).**

## Estructura

```text
Assets/BIOFIT-RUNNER/Scripts/BiofitRunnerInputBridge.cs   <-- puente de acciones propio
Assets/BIOFIT-RUNNER/Editor/                           <-- herramientas de Editor
 tools/Actualizar-BiofitRunner.ps1                      <-- sincronizador seguro
ThirdParty/TrashDash-Upstream/                           <-- gitlink a GitHub oficial, versión histórica
docs/                                                     <-- documentación y licencias
tests/                                                    <-- controles de repositorio (no compilan Unity)
.github/workflows/                                        <-- CI estática
```

- [Análisis UI Android 9:20](docs/UI_ANDROID_R02.md).

- [Parche visual del tutorial UI-R0.3 (instalación incremental)](docs/TUTORIAL_UI_R03.md).

**Aclaración de versión:** `UI-R0.3` identifica una corrección visual. No equivale al hito `R0.3` de BLE del plan general.

## Hoja de ruta

| Versión | Resultado exigido | Estado |
|---|---|---|
| R0.0 | Repositorio, reglas, referencia upstream, puente neutro de acciones | Propuesta en rama |
| R0.1 | Importación local de Trash Dash 2.0.0; juego original funciona en Unity 6.3 | **Juego y menú se ejecutan; pruebas funcionales detalladas pendientes** |
| R0.2 | APK Android de Trash Dash sin sensores | Jugable en Android; UI vertical pendiente |
| R0.3 | Conexión BLE y eventos semánticos integrados en el puente | Pendiente |
| R0.4 | STEP/WALK/RUN basados en dos tobillos, validación con señales físicas | Pendiente |
| R0.5 | Exergaming con velocidad controlada por movimiento y obstáculos calibrados | Pendiente |

## Estado operativo actual — 28/11/2026

- Unity 6000.3.28f1 LTS con Trash Dash 2.0.0 importado y jugable en el proyecto local `C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY`.
- APK Android jugable tras reconstruir Addressables; **todavía no se generó una nueva APK con las correcciones visuales del tutorial**.
- Confirmados en Editor por el usuario: Canvas Scaler de Loadout en Match=0 (Width), texto LEADERBOARD Width=200 y Font Size=26, título GAME OVER Width=600 y Font Size=80.
- Parche UI-R0.3 aplicado y validado visualmente en Editor. **UI-R0.4 instalado, aplicado y confirmado visualmente en Unity Editor**: sin bandas oscuras, texto legible, botón RUN y barra inferior visibles; sigue visible la flecha animada. **UI-R0.5 preparado en GitHub para ocultar solamente esa flecha**; todavía no instalado ni probado en Unity. No está validada una APK nueva con estas correcciones.
- Los originales Asset Store y la escena Main modificada viven **solo en la PC del usuario**; el repositorio público contiene código propio y documentación, no el paquete original.
- **Modo de trabajo obligatorio:** asistente publica cambios/testea/documenta; usuario solo cierra Unity, ejecuta la actualización automatizada de PowerShell y hace la validación funcional que no puede automatizarse. Ver [Flujo automatizado](docs/FLUJO_AUTOMATIZADO.md).
- El sincronizador `tools/Actualizar-BiofitRunner.ps1` está publicado, pero **todavía no está instalado ni ejecutado** en la PC; su prueba real en PowerShell permanece pendiente.

- **[UI-R0.4: pre-tutorial sin bandas oscuras](docs/TUTORIAL_UI_R04.md):** aplicado, captura de Unity Editor recibida; Android pendiente.
- **[UI-R0.5: ocultar flecha animada del pre-tutorial](docs/TUTORIAL_UI_R05.md):** script propio publicado, pendiente de actualización local y prueba.

- **[FLUJO DEFINITIVO: un solo repositorio público y `git pull --ff-only`](docs/FLUJO_UNICO_PUBLICO.md).** Script `tools/Vincular-Runner-Existente.ps1` para vincular una sola vez la carpeta Unity existente, sin publicar recursos originales.

**Nota sobre escenas originales:** `Main.unity` de Trash Dash permanece local e ignorada. En el futuro, los cambios a esa escena se aplicarán mediante código propio versionado y un ejecutor automático de migraciones, todavía pendiente de desarrollar. No afirmar que Git modifica directamente esa escena pública.

**Primer intento de vinculación (28/11/2026):** el bootstrap detectó diferencias SOLO en `Assets/BIOFIT-RUNNER.meta`, `Assets/BIOFIT-RUNNER/Editor.meta` y `Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs` y abortó correctamente antes de copiar. **No ejecutar `git pull`, `git init` ni reemplazar esos `.meta`.** Herramienta de comparación no destructiva: [Diagnosticar-DiferenciasRunner.ps1](tools/Diagnosticar-DiferenciasRunner.ps1).

**Conciliación del primer enlace Git:** los dos `.meta` de carpetas con GUID locales quedaron excluidos del seguimiento; el instalador respaldará `BiofitRunnerAndroidBuild.cs` y actualizará únicamente la versión antigua verificada para incluir Addressables. Ver [flujo Git público](docs/FLUJO_UNICO_PUBLICO.md).

## Reglas esenciales
- `main` se modifica solamente tras validación y autorización; no hacer merge automático.
- Un único proyecto local Runner. No reinstalar, borrar archivos locales, hacer `reset --hard`, `git clean` ni `push --force`.
- No modificar sin autorización el firmware ni BLE/saltos estables de DASH.
- **Protección Git:** `.gitignore` excluye por defecto los assets del paquete de terceros en `Assets/`; solamente se versiona el código propio en `Assets/BIOFIT-RUNNER/`. Verificar `git status` antes de agregar archivos.
- Las pruebas CI estáticas **no equivalen** a compilación Unity, APK ni validación IMU.

Referencias: [BIOFIT DASH](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH) · [Firmware](https://github.com/LucianoRodriguezUrquiza/BIOFIT-GAME-Firmware).

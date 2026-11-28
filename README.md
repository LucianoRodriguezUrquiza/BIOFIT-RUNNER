# BIOFIT RUNNER — Endless Runner para Android (BIOFIT GAME)

**Estado 28/11/2026: R0.2 APK Android jugable confirmada por el usuario; ajustes UI vertical pendientes.** Se mantiene independiente de BIOFIT DASH y del firmware ESP32. El videojuego elegido es **Trash Dash**, de Unity Technologies.

## ¿Dónde está el juego?

**Hay dos fuentes distintas que NO deben confundirse:**

1. **Juego recomendado para el desarrollo actual:** [Trash Dash / Endless Runner | Mobile Sample Project en Unity Asset Store](https://assetstore.unity.com/packages/templates/packs/endless-runner-mobile-sample-project-87901), edición 2.0.0 (septiembre 2026), declarada compatible con Unity 6.3 URP. Debe obtenerse desde la cuenta del usuario e importarse **localmente** en Unity. Sus archivos originales no se republican en este repositorio público.
2. **Fuente histórica oficial enlazada:** [Unity-Technologies/EndlessRunnerSampleGame](https://github.com/Unity-Technologies/EndlessRunnerSampleGame), fijada en el submódulo `ThirdParty/TrashDash-Upstream`. Es **Unity 2019.3**, no la edición 2.0.0. El submódulo es una referencia Git al origen oficial y **no una copia** del contenido.

**Este repositorio contiene hoy:** metodología, guías de instalación, un adaptador propio de acciones de control, un enlace a la versión histórica oficial y pruebas estáticas del repositorio. **El usuario instaló la edición 2.0.0 en su proyecto local y la ejecutó en Unity**; el repositorio Git público aún no contiene los recursos originales licenciados ni una APK probada.

## Guías de entrada
- [Instalar Trash Dash y preparar un único proyecto local](docs/BASE_TRASH_DASH.md).
- [Compilar APK con botón BIOFIT RUNNER en Unity](docs/BOTON_COMPILAR_ANDROID.md): instalación del menú y build automático con fecha/hora.
- [Relevo operativo vigente](docs/RELEVO_PROYECTO.md).
- [Método de trabajo ICC/DIPL/RFD/BRO/FLM/RCA](docs/METODO_DE_TRABAJO.md).
- [Fuentes, licencias y límites del repositorio público](docs/RECURSOS_Y_LICENCIAS.md).
- [Registro RCA](docs/REGISTRO_AVANCES.md).

## Estructura

```text
Assets/BIOFIT-RUNNER/Scripts/BiofitRunnerInputBridge.cs   <-- código propio
ThirdParty/TrashDash-Upstream/                           <-- gitlink a GitHub oficial, versión histórica
docs/                                                     <-- documentación y licencias
tests/                                                    <-- controles de repositorio (no compilan Unity)
.github/workflows/                                        <-- CI estática
```

- [Análisis UI Android 9:20](docs/UI_ANDROID_R02.md).

- [Parche visual del tutorial R0.3 (instalación incremental)](docs/TUTORIAL_UI_R03.md).

## Hoja de ruta

| Versión | Resultado exigido | Estado |
|---|---|---|
| R0.0 | Repositorio, reglas, referencia upstream, puente neutro de acciones | Propuesta en rama |
| R0.1 | Importación local de Trash Dash 2.0.0; juego original funciona en Unity 6.3 | **Juego y menú se ejecutan; pruebas funcionales detalladas pendientes** |
| R0.2 | APK Android de Trash Dash sin sensores | Jugable en Android; UI vertical pendiente |
| R0.3 | Conexión BLE y eventos semánticos integrados en el puente | Pendiente |
| R0.4 | STEP/WALK/RUN basados en dos tobillos, validación con señales físicas | Pendiente |
| R0.5 | Exergaming con velocidad controlada por movimiento y obstáculos calibrados | Pendiente |

## Estado de instalación local — 28/11/2026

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

## Reglas esenciales
- `main` se modifica solamente tras validación y autorización; no hacer merge automático.
- Un único proyecto local Runner. No reinstalar, borrar archivos locales, hacer `reset --hard`, `git clean` ni `push --force`.
- No modificar sin autorización el firmware ni BLE/saltos estables de DASH.
- **Protección Git:** `.gitignore` excluye por defecto los assets del paquete de terceros en `Assets/`; solamente se versiona el código propio en `Assets/BIOFIT-RUNNER/`. Verificar `git status` antes de agregar archivos.
- Las pruebas CI estáticas **no equivalen** a compilación Unity, APK ni validación IMU.

Referencias: [BIOFIT DASH](https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH) · [Firmware](https://github.com/LucianoRodriguezUrquiza/BIOFIT-GAME-Firmware).

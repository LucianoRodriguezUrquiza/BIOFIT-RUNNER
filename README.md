**12/12/2026 — R0.16 candidato de traducción al español (pendiente de aplicación y prueba en Unity).** [Control R016](docs/CONTROL_R016_ES.md). R015 biomecánica en pausa por decisión del usuario hasta montaje portátil; FUSION/FILTRO2 preservados. Prioridad interfaz, niveles y jugabilidad. Paquete privado basado en fuentes locales exportadas, 82 textos, 36 sustituciones C#, 56 ajustes tipográficos; 12/12 tests de instalador y auditoría YAML superados. No se compiló Unity ni APK. Aplicar solo el parche reversible con hashes exactos, verificar visualmente; no reinstalar, reflashear, repetir prácticas ni tocar filtros. La documentación física R015 sigue vigente como evidencia, no como orden de practicar otra vez. El runtime exacto sigue pendiente de checkpoint público verificable.

**12/12/2026 — Corte vigente: R0.15 validada físicamente en dos prácticas completas.** [Auditoría física R015](docs/R015_VALIDACION_FISICA.md). 324 consignas, 301 sin bloqueos: FILTRO2 250/301, FUSION 245/301; FUSION 68/72 tradicionales última sesión, 56/56 saltos presentes y55/56 limpios conjunto, sin JUMP extra. FUSION principal provisional EQ20Hz, FILTRO2 alternativa; MULTIRATE y ASTRA dependencias/referencias. APK R015 ya instalada y usada con ASTRA activo. No recompilar, reinstalar, reflashear ni repetir PRACTICE larga por defecto. Priorizar montaje portátil y juego libre breve con FUSION; avanzar diseño de gameplay. Seguridad de pausa/fin comprobada en estas sesiones, cierre forzado/recuperación pendiente. Latencia y combos/estocada izquierda pendientes; no declarar producto definitivo. Checkpoint fuente exacto local aún pendiente. Los apartados del 11/12 y anteriores se conservan como historial; sus pasos de compilación y práctica ya no son instrucciones vigentes.

> **Continuidad vigente R0.15 (11/12/2026):** comenzar por [CONTINUAR_AQUI.md](CONTINUAR_AQUI.md), [contexto maestro R015](docs/CONTEXTO_MAESTRO_R015.md) y [validación host R015](docs/R015_VALIDACION_HOST.md). R015 instalado localmente; APK y seguridad Android pendientes. Documentación, no release compilable desde main. El resto de README es histórico.

**08/12/2026 — Punto de continuidad vigente R0.13:** [Contexto maestro](docs/CONTEXTO_MAESTRO_R013.md) · [Auditoría física](docs/experimental/R013_20261208/README.md) · [Prompt](docs/PROMPT_CONTINUIDAD_R013.md). R12_ARBITRO activo, 56/75 exactas; R13 sombras no superiores en esta captura. Fuente R013 local aún pendiente de checkpoint remoto verificado. No confundir consolidación documental y prueba física con publicación del runtime. Los apartados siguientes son históricos.

**02/12/2026 — KH físico R0.9.1 validado experimentalmente:** usuario reporta laterales rápidos, salto/estocada lentos. Dos CSV 4.1 LAB/4.2 PRACTICE íntegros, 122004 filas, 22819 RAW_AXES, KH EQ. Cinco motores pareados 50 consignas: orden R08/K08/KJ/H/KH 45/43/44/41/46, exactas42/40/39/38/41, incompatibles discretos8/4/6/4/6, laterales completos12/10/10/7/12, salto5/5/6/6/6, estocada13 todos. KH activo39/50 exactas aceptadas. Latencia estimada lateral360ms, estocada848ms por ventana .22+.52s; despacho interno <3ms. Salto posiblemente tardío al impacto; pares débiles previos en15/26, mediana656ms, sin ground truth. Dos laterales falsos preceden JUMP ~200ms. Fallback KH AXES sólo un uso, falso lateral; LAB lateral derecho mantiene marcha falsa. Ver [auditoría R091](docs/experimental/R091_20261202/README.md). Próximo investigar salto/estocada tempranos, no cambiar código sin autorización. APK R091 uso físico demostrado por CSV, hash APK y aspecto visual parche no confirmados. No nueva compilación necesaria por documentación.

**Relevo consolidado 02/12/2026:** leer primero [Contexto maestro R0.9.1](docs/CONTEXTO_MAESTRO_R091.md) y [prompt de continuidad](docs/PROMPT_CONTINUIDAD_R091.md). Contienen el estado vigente, historial, arquitectura, métricas R09/R091, trazabilidad Astra, limitaciones, rutas de código y protocolo exacto de dos CSV. Los estados anteriores de este documento son históricos y no implican reinstalación. CI KH 47000161186 success; CI parche visual 47001786325 finalizada con resultado success al consultar. Pendiente confirmación visual, APK y pruebas KH físicas. Cambio exclusivamente documental; no requiere nueva APK.

**R0.9.1 — Parche visual ALGORITMOS (02/12/2026):** captura del usuario en Unity muestra cinco botones sin títulos, descripciones visibles y estado ACTIVO KH/EQUILIBRADO. Causa probable: altura reducida con BestFit heredado de ABOUT y mínimo de fuente. Se amplía panel de motores a 140% de altura original (PRUEBAS usa 160%), se separan cinco títulos de los textos clonados y se aplica contraste explícito; títulos independientes no interceptan clics. Se usa el mismo helper en FILTROS. Prueba estática de geometría, títulos y selección. Sin cambios de motores, firmware, BLE, exportación ni nativos. CI previa R0.9.1 aprobada (47000161186); CI del parche pendiente al publicar. Verificar visualmente Unity/Android; no se comprobó render real en este entorno. Pull habitual, sin migración.

**02/12/2026 — R0.9.1 KH experimental:** quinto motor, R08/K08/KJ/H conservados, perfiles EQ/Sensible/Estable conservados. KH conserva KJ y añade diferimiento selectivo 120ms, regla vertical contextual y ruta estocada AXES sin UP con C86 SLIDE. Replay causal Python exploratorio sobre ocho CSV: nuevas PRACTICE KJ→KH 137→140 orden, 114→124 exactas, 9→2 incompatibles discretos, 32→35 laterales completos, 20 saltos ambos. LAB 1.1 estocadas I2→16; no resolver todos los errores; deterioro WALK en LAB histórico. No equivale a replay C# ni prueba Android. CI pendiente al publicar. Ver `docs/CONTROL_R091.md` y `docs/experimental/R091_replay_python.csv`. No cambios BLE/FW/BMD/nativos. Pull habitual, KH + EQ para próximo ensayo; no repetir todos los perfiles.

**02/12/2026 — Validación física y auditoría R0.9:** usuario ejecutó tres PRACTICE y tres LAB R0.9 con K08/KJ/H activos, EQ; dos R08 históricos de referencia. 8 CSV íntegros, 574018 filas, 100708 RAW_AXES. Comparación pareada 150 consignas: exactas R08/K08/KJ/H 103/112/116/106, orden 136/134/138/119, discretos incompatibles 55/10/8/3. KJ mejor compromiso, H mejor salto/especificidad pero sólo 14/42 laterales completos frente a 33/42 KJ y 36/42 R08. H 114 rechazos laterales (112 vertical=True, 92 C=SIDE); estocada izquierda LAB K08 con UP escasos ya en RAW_EVENT. H PRACTICE recuperó sesión tras 11.75s, KJ LAB bloque 8 posible etiqueta errónea. Los cuatro motores y registro comprobados físicamente, no precisión por repetición ni latencia real. Auditoría íntegra y trazabilidad Astra en `docs/experimental/R09_20261202/` (ZIP con cinco tablas, README, resúmenes). Candidato KH/R0.9.1 propuesto, no implementado. Sin cambio de código/firmware ni nueva APK.

**CI R0.9 aprobada** sobre `c967bbb1f74e2189b39b140ab86fe116a71a5070`: [run 46951144820](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46951144820), 3/3 jobs. Logs verificados: 95 pruebas Python, 273 aserciones C# .NET8 (incluidos cuatro motores, despacho único, parada por gate), paridad numérica C86 de 20 patrones sintéticos y 48 ticks regenerados desde el contrato de Astra con tolerancia absoluta 1e-5, migraciones Windows y compilación Java del exportador aprobadas. Control documental aprobado. Pendientes: replay C# de las cuatro capturas privadas completas, compilación Unity/IL2CPP, rendimiento Android, calibración/conexión física y cuatro sesiones PRACTICE con cada motor activo. No confundir CI con APK real o precisión biomecánica demostrada.

**02/12/2026 — R0.9 experimental (cuatro motores):** integración Unity C# de R08 original intacto, K08 (C86 selectivo con protección física del retorno), KJ (K08 con par .40/.25g ≤75ms), H (J+árbitro 120ms+C). FW231/BMD7, AXES20Hz, BLE R082 y nativos R081 intactos. Selector SETTINGS > BLE > FILTROS > ALGORITMOS, R08 al arranque; cambio sólo fuera de partida/captura. Durante grabación cuatro motores independientes, un C86 común, un único despachador; filas CORE_MOTOR_COMMAND/DIAGNOSTIC y CORE_C86, 22 columnas preservadas. Perfil EQ recomendado, perfiles históricos separados. Validación local de Python de Astra: cuatro CSV con SHA y resultados nominales reproducidos, PRACTICE exactas 35/39/39/38, incompatibles 14/7/7/3; no equivalen a ejecución C# ni Android. Riesgos: falsos saltos históricos KJ/H, H omite retornos, todos de una persona. CI de C# y paridad sintética aprobada (ver evidencia), replay C# completo de datos privados y Android pendientes. No migración nativa nueva, pull habitual. Ver `docs/CONTROL_R09.md`.

> **R0.8.2 BLE (01/12/2026):** Android R0.8.1 muestra GATT/FW231 bilateral, BMD0, izquierdo CAL/EJES/AXES OK, derecho CAL/EJES/AXES NO; DASH juega con mismos trackers incluso tras reinicios. Comparación de fuente DASH y FW231: DASH no exige XYZ; firmware solo notifica AXES con bit 0x20 y restaura mapa NVS si dot>=0.94. RUNNER tenía preflight bilateral XYZ antes de BMD. R0.8.2 desactiva RAW/AXSTREAM al establecer GATT, configura BMD7 por pie sin exigir XYZ, intenta CAL solo si básico OK y XYZ NO; conserva mapa NVS y gate estricto. Diagnóstico separa CAL, XYZ y flags; no bucle de reconexión por XYZ ausente con enlaces vigentes. Primera conexión manual, sin cambios nativos/firmware/clasificador. CI pendiente, Android real pendiente. Ver [BLE_R082.md](docs/BLE_R082.md).
>
CI de R0.8.1: ejecución 46654645812 sobre `8490408`: 89 pruebas Python y 201 aserciones C# aprobadas (9 nuevas de visibilidad/clics), migraciones Windows y Java aprobadas. El control documental de esa ejecución rechazó el commit de corrección del fixture porque faltó ESTADO_ACTUAL.md; se completa en este registro, sin cambios al runtime. Unity/Android y comprobación visual siguen pendientes.

> **01/12/2026 — R0.8.1 UI:** usuario confirma que PRACTICE abre en Editor R0.8, pero el clon se superpone a SETTINGS y PRUEBAS y texto recortado. Corrección de orden de hermanos uGUI, visibilidad vinculada a PLAY y bloqueo ante Settings (incluye BLE/PRUEBAS), Missions, Leaderboard, Shop y partida. Ajuste rectángulo del texto. Requiere `tools/Aplicar-MenuR081.ps1` tras pull con Unity cerrado sobre R0.8 instalada; no cambia clasificadores, firmware, BLE, protocolo ni CSV. Pruebas técnicas aprobadas; verificar visualmente en Unity/Android. Ver CONTROL_R08.md.
>
> **01/12/2026 — R0.8 experimental:** usuario autorizó marcha corporal con dos velocidades (WALK/RUN), retención 2.5s, PLAY con selector, PRACTICE reparada con mensajes, captura identificada y rediseño de gestos. Nueva clase activa R08, firmware FW231/BMD7 y política manual/auto R0.7.1 preservados. Dos CSV reales reanalizados y replay Python equivalente: mejoras en salto/estocadas y lateral derecho, aún errores cruzados, no validación independiente. Requiere `tools/Aplicar-ControlR08.ps1` con Unity cerrado sobre R0.7 local verificada. CI aprobada (89 Python, 192 C#, 3/3 jobs); Unity/APK y física pendientes. Ver [CONTROL_R08.md](docs/CONTROL_R08.md).
>
> **30/11/2026 — R0.7.1 BLE:** ensayo Android R0.7: usuario no logra conectar ninguno de los dos trackers; DASH sí conecta con los mismos dispositivos. Primera conexión exclusivamente manual desde BUSCAR Y CONECTAR, AUTO OFF hasta primera sesión bilateral validada. Se restaura recuperación manual BMD sin destruir GATT, watchdog solo tras autorización, cancelación revoca historial, permisos esperan resume, auto no solicita permisos repetidos. Causa concreta en Android no confirmada; CI Python/C#/migración aprobada, prueba física pendiente. Sin cambios firmware, filtros, CSV ni migración local R0.7. Ver [BLE_R071.md](docs/BLE_R071.md).
>
> **30/11/2026 — R0.7 PRACTICE:** ensayo físico R0.6 deficiente en los tres perfiles (estocadas mejor, marcha intermitente, lateral y salto casi nunca); no se ajustan umbrales sin evidencia de partida. Nueva práctica nativa de 50 consignas/300 s, CSV durante el juego con tres perfiles, estados y decisiones, cierre automático, reconexión bilateral y gate supervisado. Requiere migración local `tools/Aplicar-PracticeR07.ps1` sobre R0.4 verificada. CI: Python 80, C# 165, migración local aprobadas; Java pendiente al cierre; Unity/APK/ensayo físico pendientes. Ver [PRACTICE_R07.md](docs/PRACTICE_R07.md).
>
> **30/11/2026 — R0.6:** motor activo `BiofitRunnerMovementCoreR06`, baseline relativo, ventana causal de inicio, rearme acotado, fase bilateral salto, marcha UP alternada y tres perfiles en Settings > BLE > FILTROS. Modelo Python sobre CSV completo reproduce 40 órdenes laterales, 10 saltos, 19 estocadas y 4 órdenes marcha/parada en equilibrado; no equivale a validación independiente ni ejecución C# del CSV. CI aprobada (74 Python, 130 C#, 3/3 jobs); Unity/APK física pendientes. Firmware/BMD7 y migración nativa R0.4 sin cambios. Ver [CLASIFICADOR_R06.md](docs/CLASIFICADOR_R06.md).
>
> **30/11/2026 — R0.5 Laboratorio de movimientos:** el usuario reportó que salto, lateral izquierdo y estocada derecha funcionaron una vez y dejaron de responder; lateral derecho no observado. Sesión BMD7 bilateral antes del ensayo confirmada. R0.5 añade Settings > PRUEBAS, ocho etiquetas (caminar, trotar/correr, laterales I/D, estocadas I/D, salto, reposo), captura continua antes del gate, decisiones y bloqueos, archivo privado verificable, recuperación y exportación Android. No modifica umbrales ni lógica de control R0.4: diagnóstico de raíz pendiente de CSV. No repetir migración local R0.4. CI aprobada (69 Python, 94 C#, 3/3 jobs, Java Android SDK); Unity/APK nuevos pendientes de verificar. Ver [LABORATORIO_R05.md](docs/LABORATORIO_R05.md).
>
> **29/11/2026 — Control corporal R0.4:** integración de seis acciones con controlador nativo, modo BIOFIT predeterminado, avance por alternancia a minSpeed fija, parada por ausencia de pasos o pérdida de sesión, salto/slide por tiempo en modo corporal. Requiere una sola instalación local respaldada `tools/Aplicar-ControlCorporalR04.ps1` tras pull; no publica fuentes de Trash Dash. CI aprobada (63 Python, 72 C#, migración Windows sintética); validación Unity/Android pendientes. R0.3 BLE física aún no reportada. Ver [CONTROL_CORPORAL_R04.md](docs/CONTROL_CORPORAL_R04.md).
>
> **29/11/2026 — BLE R0.3:** arranque Android con conexión automática, reconexión manual por MAC conocidas, preflight bilateral FW231/CAL/EJES, negociación BMD7 RAM-only y confirmación por token/estado. Acceso exclusivamente Settings > BLE (reemplaza ABOUT en runtime y reutiliza estilo nativo); diagnóstico avanzado y edición MAC desconectado. R0.3 implementado; CI aprobada (57 Python, 47 C#); Unity/APK/BLE física pendientes. No se modifica Main.unity, firmware ni controlador del personaje; R0.4 pendiente. Ver [BLE_R03.md](docs/BLE_R03.md).
>
> **29/11/2026 — BLE R0.2 diagnóstico Android:** receptor UniBLE, comprobación FW231/BMD7/calibración y alineación temporal por STATUS, AXES/UP al relay aislado, panel runtime opt-in. El control real del gato no se ha conectado. Preparar dependencia local con `tools/Preparar-RunnerBle.ps1` tras pull; compilar y probar ambos sensores. CI nueva y prueba Android/Unity/BLE aún pendientes. Ver [BLE_R02.md](docs/BLE_R02.md). Se conserva APK previa y aceptación Editor R0.1.
>
> **ACTUALIZACIÓN 29/11/2026 — RAMA NUEVA DE MOVIMIENTO:** La APK de la etapa anterior ha sido **validada funcionalmente en Android** por el usuario. El nuevo trabajo en `biofit-runner-movimiento` incorpora un detector R0.1 y replay de señales sintéticas, pero **NO está conectado al BLE ni al controlador real de Trash Dash**; por eso el juego original todavía no se detiene por falta de pasos. [Ver especificación completa y límites](MOVIMIENTOS_R01.md). La base funcional anterior no se modifica.
>
# BIOFIT RUNNER — Unity 6.3 · Trash Dash 2.0.0 · Android

**Estado al 28/11/2026: VALIDACIÓN GENERAL POSITIVA EN UNITY EDITOR POR EL USUARIO.** Un único repositorio público y proyecto local vinculados, rama `feat/trash-dash-bootstrap`, `main` estable. Proyecto independiente de BIOFIT DASH.

> **Nueva conversación o relevo:** leer [INICIO_NUEVA_CONVERSACION.md](docs/INICIO_NUEVA_CONVERSACION.md) primero. Ahí está el contexto maestro verificado, los límites, incidencias, menú actual, comandos Git y próximos pasos. No seguir instrucciones históricas que pidan instalar scripts individuales o crear más repositorios.

**NUEVA VALIDACIÓN ANDROID (29/11/2026):** El usuario ejecutó la compilación con `BIOFIT RUNNER > 2. Compilar APK Android (fecha y hora)` y reportó «estuve probando la aplicación y anda bien». Por tanto, se considera **validada funcionalmente en Android la APK de la etapa anterior**, dentro del alcance de la prueba informada; no se dispone de hash del APK, registro de logcat, matriz exhaustiva, ni verificación de BLE/sensores/movimientos. No se atribuye esta validación a la próxima rama de movimiento.

**Para continuar el movimiento:** rama [biofit-runner-movimiento](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/tree/biofit-runner-movimiento) y [MOVIMIENTOS_R01.md](docs/MOVIMIENTOS_R01.md). La rama de base `feat/trash-dash-bootstrap` continúa conservada y aprobada en Editor/Android.

## Estado operativo verificado

- Unity **6000.3.28f1**, **Trash Dash / Endless Runner Mobile Sample Project 2.0.0**, carpeta única `C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY`.
- El juego ha funcionado en Editor y una APK Android previa fue **jugable después de construir Addressables**. **La compilación automática ya fue probada en el teléfono según el usuario** (alcance general, sin hash del binario).
- Interfaz vertical 9:20 ajustada localmente; parches de tutorial **UI-R0.3, UI-R0.4, UI-R0.5** aplicados en `Main.unity` con backups, sin subir el paquete original a GitHub.
- Git local **vinculado** y primer `git pull --ff-only` **confirmado sin conflictos**. Safe Mode **CS0103** de Unity corregido con import de Addressables: usuario confirmó Editor sin errores rojos.
- **Menú mínimo publicado y aceptado en la revisión general del usuario en Editor (no prueba exhaustiva):** `BIOFIT RUNNER > 1. Abrir Main (luego Play)` y `2. Compilar APK Android (fecha y hora)`. Las antiguas opciones 3–6 y `Verificar base Android` ya no se muestran.
- BLE, sensores y detección caminar/correr en el lugar NO están implementados en RUNNER. Objetivo: caminar y correr en el lugar emitirán el mismo comando de avance, independientemente de cadencia.

**Estado resumido actual:** [ESTADO_ACTUAL.md](docs/ESTADO_ACTUAL.md). **Regla permanente de documentar e informar CADA avance:** [PROTOCOLO_DE_AVANCES.md](docs/PROTOCOLO_DE_AVANCES.md). La APK previa del flujo actualizado quedó validada en términos generales en Android; **BLE y movimientos físicos siguen pendientes**.

## Actualizar igual que en BIOFIT DASH

Con Unity **cerrado**:

```powershell
cd "C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY"
git pull --ff-only
git status
git log -1 --oneline
```

Después abrir Unity → menú `BIOFIT RUNNER > 1. Abrir Main (luego Play)` → presionar **Play**. No ejecutar nuevamente bootstrap, diagnósticos, sincronizadores selectivos ni reinstalar Trash Dash. Ante conflicto de Git, detenerse, preservar el proyecto y revisar diferencias; no reset/clean destructivos.

## Estructura relevante

```text
Assets/BIOFIT-RUNNER/
├── Editor/
│   ├── BiofitRunnerAndroidBuild.cs       # abre Main y compila APK
│   └── BiofitRunnerTutorialUiPatch.cs    # código histórico, menús ocultos
└── Scripts/
    └── BiofitRunnerInputBridge.cs        # puente semántico experimental
docs/                                      # contexto, relevo y avances
tests/                                     # pruebas estructurales Python
.github/workflows/runner-preflight.yml     # CI (no compila Unity)
tools/                                     # diagnósticos/bootstrap históricos
ThirdParty/TrashDash-Upstream/              # submódulo histórico Unity 2019.3
```

**Los recursos de Trash Dash están solo en la PC**, bajo `Assets/UnityTechnologies/`: escenas `Main` y `Shop`, prefabs, modelos, texturas y sonido **no están versionados** por restricciones del Asset Store. Por ello Git pull no puede modificar directamente `Main.unity`; migraciones locales automáticas son una **tarea pendiente**, no una capacidad ya probada.

## Documentación de continuidad

- **[ESTADO_ACTUAL.md](docs/ESTADO_ACTUAL.md)** — validación general del juego en Unity y matriz de pendientes.
- **[PROTOCOLO_DE_AVANCES.md](docs/PROTOCOLO_DE_AVANCES.md)** — informe explícito por lote, RCA obligatorio y control CI.

- **[INICIO_NUEVA_CONVERSACION.md](docs/INICIO_NUEVA_CONVERSACION.md)** — fuente principal para reanudar proyecto.
- [RELEVO_PROYECTO.md](docs/RELEVO_PROYECTO.md) — estado vivo y antecedentes.
- [REGISTRO_AVANCES.md](docs/REGISTRO_AVANCES.md) — bitácora RCA.
- [FLUJO_UNICO_PUBLICO.md](docs/FLUJO_UNICO_PUBLICO.md) — Git/Unity/PowerShell definitivo.
- [METODO_DE_TRABAJO.md](docs/METODO_DE_TRABAJO.md) — ICC, DIPL, RFD, BRO, FLM y RCA.
- [BOTON_COMPILAR_ANDROID.md](docs/BOTON_COMPILAR_ANDROID.md) — menú y proceso Addressables/APK.
- [UI_ANDROID_R02.md](docs/UI_ANDROID_R02.md) — historial de UI vertical.
- [TUTORIAL_UI_R03.md](docs/TUTORIAL_UI_R03.md), [TUTORIAL_UI_R04.md](docs/TUTORIAL_UI_R04.md), [TUTORIAL_UI_R05.md](docs/TUTORIAL_UI_R05.md) — historial de parches visuales.
- [BASE_TRASH_DASH.md](docs/BASE_TRASH_DASH.md) — origen local de Trash Dash.
- [RECURSOS_Y_LICENCIAS.md](docs/RECURSOS_Y_LICENCIAS.md) — política de repo público.

**Validación:** CI/Python analiza estructuras, no ejecuta Unity en el ordenador del usuario, no genera APK ni valida BLE/QMI8658. No confundir código publicado con prueba funcional.
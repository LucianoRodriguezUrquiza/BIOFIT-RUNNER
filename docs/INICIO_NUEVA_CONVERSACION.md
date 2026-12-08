> **08/12/2026 — VIGENTE:** ver [contexto maestro R0.13](CONTEXTO_MAESTRO_R013.md) y [prompt](PROMPT_CONTINUIDAD_R013.md). Las instrucciones de ramas, migraciones y pull de este documento son históricas hasta publicar y verificar el checkpoint local R0.13. No hacer pull/checkout/reset/clean sobre trabajo local sin preservar. Main ya contiene la genealogía documental; la meta es una sola rama remota RUNNER después de verificar el código local y ausencia de commits exclusivos. No modificar DASH/Firmware.

# Actualización de continuidad — 2026-12-08

**Leer [CONTINUAR_AQUI.md](../CONTINUAR_AQUI.md) antes de usar el historial anterior.** Esta rama es un relevo documental R0.11.1; verificar fuente local y no asumir que el código de esta rama está actualizado.

---

**04/12/2026 — R0.9.2 KH MultiRate:** ver [CONTROL_R092.md](CONTROL_R092.md), estado vigente y relevo. Usuario confirma carga de FW300; APK nueva aún no generada localmente. Se implementan KH original + cuatro variantes Astra y menú 20/50/100 con antialias, AXREF automático en alta tasa, negociación bilateral AXREV1/BMD7 y métricas. Conserva C86, núcleos históricos, mecánicas y recursos. Pruebas físicas pendientes; distinguir CI host de Unity y Android. No reflashear ni reinstalar vendor para este avance. Los estados R0.9.1 siguientes son históricos.

**02/12/2026 — KH físico R0.9.1 validado experimentalmente:** usuario reporta laterales rápidos, salto/estocada lentos. Dos CSV 4.1 LAB/4.2 PRACTICE íntegros, 122004 filas, 22819 RAW_AXES, KH EQ. Cinco motores pareados 50 consignas: orden R08/K08/KJ/H/KH 45/43/44/41/46, exactas42/40/39/38/41, incompatibles discretos8/4/6/4/6, laterales completos12/10/10/7/12, salto5/5/6/6/6, estocada13 todos. KH activo39/50 exactas aceptadas. Latencia estimada lateral360ms, estocada848ms por ventana .22+.52s; despacho interno <3ms. Salto posiblemente tardío al impacto; pares débiles previos en15/26, mediana656ms, sin ground truth. Dos laterales falsos preceden JUMP ~200ms. Fallback KH AXES sólo un uso, falso lateral; LAB lateral derecho mantiene marcha falsa. Ver [auditoría R091](experimental/R091_20261202/README.md). Próximo investigar salto/estocada tempranos, no cambiar código sin autorización. APK R091 uso físico demostrado por CSV, hash APK y aspecto visual parche no confirmados. No nueva compilación necesaria por documentación.

**Relevo consolidado 02/12/2026:** leer primero [Contexto maestro R0.9.1](CONTEXTO_MAESTRO_R091.md) y [prompt de continuidad](PROMPT_CONTINUIDAD_R091.md). Contienen el estado vigente, historial, arquitectura, métricas R09/R091, trazabilidad Astra, limitaciones, rutas de código y protocolo exacto de dos CSV. Los estados anteriores de este documento son históricos y no implican reinstalación. CI KH 47000161186 success; CI parche visual 47001786325 finalizada con resultado success al consultar. Pendiente confirmación visual, APK y pruebas KH físicas. Cambio exclusivamente documental; no requiere nueva APK.

**R0.9.1 — Parche visual ALGORITMOS (02/12/2026):** captura del usuario en Unity muestra cinco botones sin títulos, descripciones visibles y estado ACTIVO KH/EQUILIBRADO. Causa probable: altura reducida con BestFit heredado de ABOUT y mínimo de fuente. Se amplía panel de motores a 140% de altura original (PRUEBAS usa 160%), se separan cinco títulos de los textos clonados y se aplica contraste explícito; títulos independientes no interceptan clics. Se usa el mismo helper en FILTROS. Prueba estática de geometría, títulos y selección. Sin cambios de motores, firmware, BLE, exportación ni nativos. CI previa R0.9.1 aprobada (47000161186); CI del parche pendiente al publicar. Verificar visualmente Unity/Android; no se comprobó render real en este entorno. Pull habitual, sin migración.

**02/12/2026 — R0.9.1 KH experimental:** quinto motor, R08/K08/KJ/H conservados, perfiles EQ/Sensible/Estable conservados. KH conserva KJ y añade diferimiento selectivo 120ms, regla vertical contextual y ruta estocada AXES sin UP con C86 SLIDE. Replay causal Python exploratorio sobre ocho CSV: nuevas PRACTICE KJ→KH 137→140 orden, 114→124 exactas, 9→2 incompatibles discretos, 32→35 laterales completos, 20 saltos ambos. LAB 1.1 estocadas I2→16; no resolver todos los errores; deterioro WALK en LAB histórico. No equivale a replay C# ni prueba Android. CI pendiente al publicar. Ver `docs/CONTROL_R091.md` y `docs/experimental/R091_replay_python.csv`. No cambios BLE/FW/BMD/nativos. Pull habitual, KH + EQ para próximo ensayo; no repetir todos los perfiles.

**02/12/2026 — Validación física y auditoría R0.9:** usuario ejecutó tres PRACTICE y tres LAB R0.9 con K08/KJ/H activos, EQ; dos R08 históricos de referencia. 8 CSV íntegros, 574018 filas, 100708 RAW_AXES. Comparación pareada 150 consignas: exactas R08/K08/KJ/H 103/112/116/106, orden 136/134/138/119, discretos incompatibles 55/10/8/3. KJ mejor compromiso, H mejor salto/especificidad pero sólo 14/42 laterales completos frente a 33/42 KJ y 36/42 R08. H 114 rechazos laterales (112 vertical=True, 92 C=SIDE); estocada izquierda LAB K08 con UP escasos ya en RAW_EVENT. H PRACTICE recuperó sesión tras 11.75s, KJ LAB bloque 8 posible etiqueta errónea. Los cuatro motores y registro comprobados físicamente, no precisión por repetición ni latencia real. Auditoría íntegra y trazabilidad Astra en `docs/experimental/R09_20261202/` (ZIP con cinco tablas, README, resúmenes). Candidato KH/R0.9.1 propuesto, no implementado. Sin cambio de código/firmware ni nueva APK.

**CI R0.9 aprobada** sobre `c967bbb1f74e2189b39b140ab86fe116a71a5070`: [run 46951144820](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46951144820), 3/3 jobs. Logs verificados: 95 pruebas Python, 273 aserciones C# .NET8 (incluidos cuatro motores, despacho único, parada por gate), paridad numérica C86 de 20 patrones sintéticos y 48 ticks regenerados desde el contrato de Astra con tolerancia absoluta 1e-5, migraciones Windows y compilación Java del exportador aprobadas. Control documental aprobado. Pendientes: replay C# de las cuatro capturas privadas completas, compilación Unity/IL2CPP, rendimiento Android, calibración/conexión física y cuatro sesiones PRACTICE con cada motor activo. No confundir CI con APK real o precisión biomecánica demostrada.

**02/12/2026 — R0.9 experimental (cuatro motores):** integración Unity C# de R08 original intacto, K08 (C86 selectivo con protección física del retorno), KJ (K08 con par .40/.25g ≤75ms), H (J+árbitro 120ms+C). FW231/BMD7, AXES20Hz, BLE R082 y nativos R081 intactos. Selector SETTINGS > BLE > FILTROS > ALGORITMOS, R08 al arranque; cambio sólo fuera de partida/captura. Durante grabación cuatro motores independientes, un C86 común, un único despachador; filas CORE_MOTOR_COMMAND/DIAGNOSTIC y CORE_C86, 22 columnas preservadas. Perfil EQ recomendado, perfiles históricos separados. Validación local de Python de Astra: cuatro CSV con SHA y resultados nominales reproducidos, PRACTICE exactas 35/39/39/38, incompatibles 14/7/7/3; no equivalen a ejecución C# ni Android. Riesgos: falsos saltos históricos KJ/H, H omite retornos, todos de una persona. CI de C# y paridad sintética aprobada (ver evidencia), replay C# completo de datos privados y Android pendientes. No migración nativa nueva, pull habitual. Ver `docs/CONTROL_R09.md`.

**01/12/2026 — Auditoría experimental R0.8.2 y propuesta R0.9 (no implementada):** dos CSV íntegros (LAB 109850 filas/412.14s y PRACTICE 85449 filas/313.82s). 87/91 comandos aceptados por Unity en PRACTICE. LAB EQ central: salto 18 JUMP + 15 laterales; marcha 5 laterales; lateral derecho 20 RIGHT/13 LEFT; estocadas I22/D19 SLIDE; trote sin otros gestos. Nuevo barrido bilateral .40/.25g en 75ms: candidato en 7/7 saltos PRACTICE, pero falsos candidatos históricos, exige contexto. Propuesta árbitro causal, fases salto/estocada, lateral bilateral y retorno, marcha independiente, referencia local y replay por sesión. Tablas derivadas en `docs/experimental/R082_20261201/`, propuesta `docs/PROPUESTA_R09.md`. Sin cambios runtime, BLE, firmware ni APK. Pendiente aprobación del usuario y replay causal C# antes de implementar/publicar.

**01/12/2026 — Evidencia física BLE R0.8.2:** a las 13:38, ambos GATT OK/FW231/BMD7/CAL OK/reloj 160/8; izquierdo flags CC, XYZ NO, AXES0, STATUS214; derecho flags EC, XYZ OK, AXES250, STATUS193. A las 14:23, tras reiniciar aplicación y ambas placas, sin recalibración anatómica manual según usuario, captura muestra 2/2 TRACKERS LISTOS | AUTO ACTIVO | DETENIDO y ambos BMD7/CAL OK/XYZ OK/AXES OK. Primera validación física completa R0.8.2 observada; recuperación de XYZ intermitente, causa exacta no demostrada (postura inicial/recuperación del mapa NVS hipótesis). No confundir con reconexión automática probada: usuario reinició manualmente. No cambiar firmware, NVS ni umbrales sin evidencia adicional. Proceder a prueba corta de PRACTICE/exportación y luego sesiones PRACTICE y LABORATORY con EQ; comprobar estabilidad BLE. Jugabilidad y reconexión automática reales todavía pendientes.

> **R0.8.2 BLE (01/12/2026):** Android R0.8.1 muestra GATT/FW231 bilateral, BMD0, izquierdo CAL/EJES/AXES OK, derecho CAL/EJES/AXES NO; DASH juega con mismos trackers incluso tras reinicios. Comparación de fuente DASH y FW231: DASH no exige XYZ; firmware solo notifica AXES con bit 0x20 y restaura mapa NVS si dot>=0.94. RUNNER tenía preflight bilateral XYZ antes de BMD. R0.8.2 desactiva RAW/AXSTREAM al establecer GATT, configura BMD7 por pie sin exigir XYZ, intenta CAL solo si básico OK y XYZ NO; conserva mapa NVS y gate estricto. Diagnóstico separa CAL, XYZ y flags; no bucle de reconexión por XYZ ausente con enlaces vigentes. Primera conexión manual, sin cambios nativos/firmware/clasificador. CI pendiente, Android real pendiente. Ver [BLE_R082.md](BLE_R082.md).
>
**01/12/2026 — Validación local R0.8.1:** usuario confirmó que se corrigió la superposición de PRACTICE después de aplicar la actualización y abrir Unity. Compilación APK y ensayo Android todavía pendientes; no se infiere validación física de gestos ni BLE. Próximo ensayo: PLAY automático y corporal, PRACTICE corta/exportación, PRACTICE 300 s y LABORATORY manual independiente con EQ y sombras, reconexión en reposo separada de los CSV principales.

CI de R0.8.1: ejecución 46654645812 sobre `8490408`: 89 pruebas Python y 201 aserciones C# aprobadas (9 nuevas de visibilidad/clics), migraciones Windows y Java aprobadas. El control documental de esa ejecución rechazó el commit de corrección del fixture porque faltó ESTADO_ACTUAL.md; se completa en este registro, sin cambios al runtime. Unity/Android y comprobación visual siguen pendientes.

> **01/12/2026 — R0.8.1 UI:** usuario confirma que PRACTICE abre en Editor R0.8, pero el clon se superpone a SETTINGS y PRUEBAS y texto recortado. Corrección de orden de hermanos uGUI, visibilidad vinculada a PLAY y bloqueo ante Settings (incluye BLE/PRUEBAS), Missions, Leaderboard, Shop y partida. Ajuste rectángulo del texto. Requiere `tools/Aplicar-MenuR081.ps1` tras pull con Unity cerrado sobre R0.8 instalada; no cambia clasificadores, firmware, BLE, protocolo ni CSV. Pruebas técnicas aprobadas; verificar visualmente en Unity/Android. Ver CONTROL_R08.md.
>
> **01/12/2026 — R0.8 experimental:** usuario autorizó marcha corporal con dos velocidades (WALK/RUN), retención 2.5s, PLAY con selector, PRACTICE reparada con mensajes, captura identificada y rediseño de gestos. Nueva clase activa R08, firmware FW231/BMD7 y política manual/auto R0.7.1 preservados. Dos CSV reales reanalizados y replay Python equivalente: mejoras en salto/estocadas y lateral derecho, aún errores cruzados, no validación independiente. Requiere `tools/Aplicar-ControlR08.ps1` con Unity cerrado sobre R0.7 local verificada. CI aprobada (89 Python, 192 C#, 3/3 jobs); Unity/APK y física pendientes. Ver [CONTROL_R08.md](CONTROL_R08.md).
>
> **30/11/2026 — R0.7.1 BLE:** ensayo Android R0.7: usuario no logra conectar ninguno de los dos trackers; DASH sí conecta con los mismos dispositivos. Primera conexión exclusivamente manual desde BUSCAR Y CONECTAR, AUTO OFF hasta primera sesión bilateral validada. Se restaura recuperación manual BMD sin destruir GATT, watchdog solo tras autorización, cancelación revoca historial, permisos esperan resume, auto no solicita permisos repetidos. Causa concreta en Android no confirmada; CI Python/C#/migración aprobada, prueba física pendiente. Sin cambios firmware, filtros, CSV ni migración local R0.7. Ver [BLE_R071.md](BLE_R071.md).
>
> **30/11/2026 — R0.7 PRACTICE:** ensayo físico R0.6 deficiente en los tres perfiles (estocadas mejor, marcha intermitente, lateral y salto casi nunca); no se ajustan umbrales sin evidencia de partida. Nueva práctica nativa de 50 consignas/300 s, CSV durante el juego con tres perfiles, estados y decisiones, cierre automático, reconexión bilateral y gate supervisado. Requiere migración local `tools/Aplicar-PracticeR07.ps1` sobre R0.4 verificada. CI: Python 80, C# 165, migración local aprobadas; Java pendiente al cierre; Unity/APK/ensayo físico pendientes. Ver [PRACTICE_R07.md](PRACTICE_R07.md).
>
> **30/11/2026 — R0.6:** motor activo `BiofitRunnerMovementCoreR06`, baseline relativo, ventana causal de inicio, rearme acotado, fase bilateral salto, marcha UP alternada y tres perfiles en Settings > BLE > FILTROS. Modelo Python sobre CSV completo reproduce 40 órdenes laterales, 10 saltos, 19 estocadas y 4 órdenes marcha/parada en equilibrado; no equivale a validación independiente ni ejecución C# del CSV. CI aprobada (74 Python, 130 C#, 3/3 jobs); Unity/APK física pendientes. Firmware/BMD7 y migración nativa R0.4 sin cambios. Ver [CLASIFICADOR_R06.md](CLASIFICADOR_R06.md).
>
> **30/11/2026 — R0.5 ensayo completo analizado:** CSV íntegro, 200.470 s, 35.985 filas, 7.961 RAW_AXES, 7.937 CORE_AXES. Se reproduce bloqueo real: falso SLIDE al comienzo de CAMINAR (9.022 s), rearme recién en reposo final (196.595 s), 336 UP rechazados por UP_BLOCKED_BY_GESTURE, ningún otro comando. Causa principal demostrada para esta sesión: bloqueo cruzado y quietud excesivamente estricta. Ver [ANALISIS_EXPERIMENTAL_R05.md](ANALISIS_EXPERIMENTAL_R05.md). Corrección R0.6 pendiente de autorización; no cambiar código ni firmware.
>
> **30/11/2026 — R0.5 Laboratorio de movimientos:** el usuario reportó que salto, lateral izquierdo y estocada derecha funcionaron una vez y dejaron de responder; lateral derecho no observado. Sesión BMD7 bilateral antes del ensayo confirmada. R0.5 añade Settings > PRUEBAS, ocho etiquetas (caminar, trotar/correr, laterales I/D, estocadas I/D, salto, reposo), captura continua antes del gate, decisiones y bloqueos, archivo privado verificable, recuperación y exportación Android. No modifica umbrales ni lógica de control R0.4: diagnóstico de raíz pendiente de CSV. No repetir migración local R0.4. CI aprobada (69 Python, 94 C#, 3/3 jobs, Java Android SDK); Unity/APK nuevos pendientes de verificar. Ver [LABORATORIO_R05.md](LABORATORIO_R05.md).
>
> **29/11/2026 — Control corporal R0.4:** integración de seis acciones con controlador nativo, modo BIOFIT predeterminado, avance por alternancia a minSpeed fija, parada por ausencia de pasos o pérdida de sesión, salto/slide por tiempo en modo corporal. Requiere una sola instalación local respaldada `tools/Aplicar-ControlCorporalR04.ps1` tras pull; no publica fuentes de Trash Dash. CI aprobada (63 Python, 72 C#, migración Windows sintética); validación Unity/Android pendientes. R0.3 BLE física aún no reportada. Ver [CONTROL_CORPORAL_R04.md](CONTROL_CORPORAL_R04.md).
>
> **29/11/2026 — BLE R0.3:** arranque Android con conexión automática, reconexión manual por MAC conocidas, preflight bilateral FW231/CAL/EJES, negociación BMD7 RAM-only y confirmación por token/estado. Acceso exclusivamente Settings > BLE (reemplaza ABOUT en runtime y reutiliza estilo nativo); diagnóstico avanzado y edición MAC desconectado. R0.3 implementado; CI aprobada (57 Python, 47 C#); Unity/APK/BLE física pendientes. No se modifica Main.unity, firmware ni controlador del personaje; R0.4 pendiente. Ver [BLE_R03.md](BLE_R03.md).
>
> **29/11/2026 — BLE R0.2 diagnóstico Android:** receptor UniBLE, comprobación FW231/BMD7/calibración y alineación temporal por STATUS, AXES/UP al relay aislado, panel runtime opt-in. El control real del gato no se ha conectado. Preparar dependencia local con `tools/Preparar-RunnerBle.ps1` tras pull; compilar y probar ambos sensores. CI nueva y prueba Android/Unity/BLE aún pendientes. Ver [BLE_R02.md](BLE_R02.md). Se conserva APK previa y aceptación Editor R0.1.
>
> **ACTUALIZACIÓN 29/11/2026 — RAMA NUEVA DE MOVIMIENTO:** La APK de la etapa anterior ha sido **validada funcionalmente en Android** por el usuario. El nuevo trabajo en `biofit-runner-movimiento` incorpora un detector R0.1 y replay de señales sintéticas, pero **NO está conectado al BLE ni al controlador real de Trash Dash**; por eso el juego original todavía no se detiene por falta de pasos. [Ver especificación completa y límites](MOVIMIENTOS_R01.md). La base funcional anterior no se modifica.
>
# BIOFIT RUNNER — Contexto maestro para continuar en otro chat

**Estado técnico al 28/11/2026. LEER PRIMERO. Validación funcional general positiva del juego en Unity Editor por el usuario, sin cobertura exhaustiva.** Esta es la referencia vigente, por encima de instrucciones históricas de instalación y parches. En un chat nuevo, comprobar el HEAD actual de GitHub antes de implementar; los SHAs aquí citados son hitos, no un HEAD eterno.

**NUEVA VALIDACIÓN ANDROID (29/11/2026):** El usuario ejecutó la compilación con `BIOFIT RUNNER > 2. Compilar APK Android (fecha y hora)` y reportó «estuve probando la aplicación y anda bien». Por tanto, se considera **validada funcionalmente en Android la APK de la etapa anterior**, dentro del alcance de la prueba informada; no se dispone de hash del APK, registro de logcat, matriz exhaustiva, ni verificación de BLE/sensores/movimientos. No se atribuye esta validación a la próxima rama de movimiento.

## ESTADO CONFIRMADO Y REGLA PERMANENTE DE INFORME

**El usuario acaba de confirmar:** «revisé todo y anda todo perfectamente. Al menos en su mayoría». Registrar esto como **validación funcional general positiva en Unity Editor**, NO como validación exhaustiva, APK nueva ni BLE. Ver [ESTADO_ACTUAL.md](ESTADO_ACTUAL.md).

**Cada avance futuro DEBE comunicarse y quedar escrito en GitHub**: [PROTOCOLO_DE_AVANCES.md](PROTOCOLO_DE_AVANCES.md), actualizar [REGISTRO_AVANCES.md](REGISTRO_AVANCES.md) y [ESTADO_ACTUAL.md](ESTADO_ACTUAL.md), informar objetivo, archivos, SHA, CI, pruebas reales y pendientes. El siguiente chat debe aplicar esto sin pedirlo otra vez.

## Propósito

BIOFIT RUNNER es un endless runner tridimensional y vertical para Android, basado en **Trash Dash / Endless Runner Mobile Sample Project 2.0.0**, como parte de BIOFIT GAME. Se usa **Unity 6000.3.28f1 (Unity 6.3 LTS)**, con el gato de Trash Dash y tres carriles. El objetivo futuro es integrar dos trackers corporales Waveshare ESP32-S3-LCD-1.47B con IMU QMI8658 por BLE; es un proyecto **distinto de BIOFIT DASH**, aunque compartirá conceptos de sensores.

## Decisiones que NO hay que volver a discutir

- **Un solo repositorio, PUBLICO**: https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER. NO proponer crear otro, convertirlo a privado ni duplicar el proyecto local.
- **Una sola carpeta Unity, ya vinculada a Git**: `C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY`.
- **Rama de desarrollo activa**: `feat/trash-dash-bootstrap`. `main` es rama estable anterior, NO fusionar sin autorización.
- **Método de BIOFIT DASH**: asistente implementa, prueba lo que pueda, documenta y publica commits en GitHub; usuario guarda/cierra Unity, ejecuta `git pull --ff-only`, abre Unity y verifica. No repetir instaladores, ZIP, diagnósticos ni parches manuales por cada cambio.
- El repo público **solo versiona código/recursos propios y documentación**. Los originales de Trash Dash/Asset Store (escenas, modelos, texturas, sonidos) permanecen locales y fuera de Git mediante `.gitignore`. `Main.unity` NO está versionada: Git pull actualiza nuestros scripts, pero no puede editar directamente la escena local. Para futuras ediciones de escena desarrollar migraciones locales automáticas seguras con backup e idempotencia; **no están implementadas aún**.
- No borrar ni reinstalar assets; no ejecutar `git reset --hard`, `git clean`, `git add .`, `git push --force` ni descartar cambios.

## Lo que confirmó efectivamente el usuario

| Ítem | Evidencia / estado |
|---|---|
| Unity 6000.3.28f1 y Trash Dash 2.0.0 | instalados en carpeta Unity local, ejecutados en Editor |
| Main y Shop | escenas locales existentes; Start es escena promocional |
| Android | **una APK previa jugable** tras construir Addressables manualmente; NO significa que se haya probado el nuevo compilador automático |
| UI vertical | Game View Android 9:20 / 1080×2400; ajustes locales de textos y Canvas hechos |
| Tutorial | UI-R0.3, UI-R0.4 y UI-R0.5 ejecutados localmente con backups; cambio visual visto en Unity; la flecha decorativa fue ocultada según el flujo confirmado |
| Git | script inicial devolvió `VINCULACION COMPLETADA`, rama `feat/trash-dash-bootstrap` y repo público correcto |
| Primer Git pull | PowerShell mostró actualización al commit `3364a4f1d8b76435bba891bc6166e96c438b7eff`, `working tree clean` y HEAD/remote sincronizados |
| Incidente Safe Mode | error CS0103 sobre `AddressableAssetSettingsDefaultObject` al compilar script Editor; se añadió `using UnityEditor.AddressableAssets;` en commit `11bd3595231cee1d636e0c272d5011d0d3aceaf9` |
| Recuperación | el usuario mostró Unity abierto **sin Safe Mode, cero errores rojos**, solo warnings amarillos URP Compatibility Mode y Sprite Outline |
| Menú mínimo actual | **Implementado y aceptado por el usuario dentro de su revisión general en Unity Editor**; no hay prueba exhaustiva documentada de cada función |
| BLE / IMU / locomoción en RUNNER | **NO implementados ni validados** |

Nunca confundir pruebas Python/CI con Unity Editor, APK real ni señales IMU.

## Menú BIOFIT RUNNER: exactamente dos acciones

1. `1. Abrir Main (luego Play)`: abre directamente `Assets/UnityTechnologies/Endless Runner/Scenes/Main.unity` con `EditorSceneManager.OpenScene`. Protege cambios de escenas sin guardar mediante `SaveCurrentModifiedScenesIfUserWantsTo`, no requiere seleccionar Android ni altera la escena. **El usuario pulsa Play después**; el menú no inicia el juego solo.
2. `2. Compilar APK Android (fecha y hora)`: reúne Addressables para Android y luego ejecuta `BuildPipeline.BuildPlayer` para Main + Shop, generando `Builds/BIOFIT_RUNNER_yyyyMMdd_HHmmss.apk` con identificador `com.biofitgame.runner`. El usuario confirmó el 29/11/2026 que la aplicación compilada y probada en Android **anda bien**; alcance funcional general y sin hash del APK.

Retirados de la barra superior los menús antiguos `1. Verificar base Android`, `3. Diagnosticar tutorial`, `4. Corregir tutorial`, `5. Mejorar pantalla pre-tutorial` y `6. Ocultar flecha pre-tutorial`. Los métodos del parche histórico permanecen en `BiofitRunnerTutorialUiPatch.cs` sin `[MenuItem]`; **esto no revierte Main.unity** ni reejecuta parches.

## Comandos ordinarios en PowerShell — ÚNICA actualización habitual

Con **Unity cerrado** y trabajo local guardado:

```powershell
cd "C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY"
git pull --ff-only
git status
git log -1 --oneline
```

Si `git status` queda limpio, abrir Unity Hub → proyecto BIOFIT-RUNNER-UNITY → menú `BIOFIT RUNNER > 1. Abrir Main (luego Play)` → botón **Play**. No compilar una APK por un simple cambio en el menú. Si Git falla por conflicto, STOP y revisar `git status` / `git diff` sin operaciones destructivas. El asistente no puede ejecutar PowerShell en la PC del usuario.

Los scripts `Diagnosticar-GitUnity.ps1`, `Diagnosticar-DiferenciasRunner.ps1`, `Vincular-Runner-Existente.ps1` y `Actualizar-BiofitRunner.ps1` son históricos o de bootstrap: **no repetirlos**.

## Scripts y archivos fundamentales

- `Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs`: ahora abre Main y conserva la compilación Android con Addressables.
- `Assets/BIOFIT-RUNNER/Editor/BiofitRunnerTutorialUiPatch.cs`: código propio histórico de UI-R0.3/0.4/0.5 sin opciones visibles; cambios de Main ya guardados localmente.
- `Assets/BIOFIT-RUNNER/Scripts/BiofitRunnerInputBridge.cs`: puente semántico propio `LEFT`/`RIGHT`/`JUMP`/`SLIDE`, con UnityEvents; **no se ha conectado** al controlador real de Trash Dash 2.0.0 ni al firmware.
- `Assets/UnityTechnologies/Endless Runner/Scenes/Main.unity`: escena de juego local (no está en GitHub); contiene ajustes visuales.
- `Assets/UnityTechnologies/Endless Runner/Scenes/Shop.unity`: escena local de tienda.
- `.gitignore`: excluye recursos originales, `Packages/`, `ProjectSettings/`, `Backups/`, `Builds/` y otros generados; los GUID originales de `Assets/BIOFIT-RUNNER.meta` y `Assets/BIOFIT-RUNNER/Editor.meta` son exclusivos de la instalación local.
- `docs/RELEVO_PROYECTO.md`: estado vigente y registro histórico de pasos; siempre leer primero este contexto maestro para evitar instrucciones viejas.
- `docs/REGISTRO_AVANCES.md`: RCA, pruebas, errores y decisiones por commit.
- `tests/`, `.github/workflows/runner-preflight.yml`: pruebas estructurales Python. No prueban compilación Unity ni APK.

## Modificaciones de interfaz realizadas SOLO en Main.unity local

- `UICamera > Loadout`: Canvas Scaler referencia **720×1280** y Match Width Or Height **0** (Width), mejorando el recorte en 9:20.
- `LEADERBOARD`: ancho **200**, fuente **26**. `GAME OVER`: ancho **600**, fuente **80**.
- Pre-tutorial R0.4: texto `TAP RUN! TO START\nTUTORIAL`, fuente **38**, rect **560×104**, posición **(0, −145)** y Outline.
- `TutorialOverlay/BlockerTop` y `BlockerBottom`: alpha 0 (invisibles visualmente), **raycasts permanecen activos** para mantener el tutorial.
- UI-R0.5: `TutorialOverlay/TutorialText/Image` (flecha decorativa) → Image y Animator desactivados, sin borrar el objeto ni afectar botón RUN.
- Respaldos locales en `Backups/BIOFIT-RUNNER/Tutorial/` y `Backups/BIOFIT-RUNNER/Scripts/`. No sobrescribir ni borrar.
- Como Main está excluida de Git público, **una instalación desde cero de este repositorio NO reproduce por sí sola estos cambios de escena**.

## Cómo llegamos a este estado — errores que NO repetir

1. Trash Dash importado en Unity 6.3. Para la APK Android fue necesario construir Addressables antes de generar el instalador.
2. Correcciones de Canvas/texto y tutorial R0.3–R0.5 aplicadas por menús temporales; ahora se retiran esas opciones.
3. Usuario pidió metodología DASH: **un repositorio público único** y `git pull --ff-only`. Se descartó propuesta de repositorio privado/adicional.
4. El primer bootstrap detectó diferencias en dos GUID .meta y en AndroidBuild.cs (local sin bloque de Addressables); los GUID se conservaron, los dos .meta de carpeta se excluyeron de Git, el script antiguo se respaldó y actualizó.
5. Se ejecutó bootstrap y primer pull con Git limpio; PowerShell del usuario lo verificó.
6. Nuevo script Android provocó Safe Mode por omisión de namespace; import corregido y usuario confirmó salida de Safe Mode.
7. Simplificación final del menú: **dos acciones**, parches 3–6 ocultos conservando código e historial. **El usuario hizo el pull y reportó que todo funciona correctamente en su mayoría en Unity Editor.**

## Integración corporal prevista (NO instalada)

Proyecto de exergaming: dos trackers de tobillo Waveshare ESP32-S3-LCD-1.47B/QMI8658 por BLE; eventualmente cuatro trackers, joystick Bluetooth y VR smartphone. Para RUNNER se diseñarán:
- **Caminar o correr en el lugar**: ambos emiten el **mismo comando de avance**, **independiente de la cadencia**. No inventar velocidades dependientes de pasos ni considerarlo ya implementado.
- **Salto bilateral**, desplazamiento izquierdo, desplazamiento derecho, **deslizamiento/agacharse**.
- Primero validar adquisición IMU, sincronización, clasificación y confusiones pasos/saltos; después integración Unity y Android.
- No tocar firmware, BLE, física ni la experiencia aprobada de BIOFIT DASH sin autorización.

## Método permanente y próximos pasos

Principios: **ICC** integridad de control corporal; **DIPL** desarrollo incremental sin destruir local; **RFD** fuentes/licencias; **BRO** recursos originales protegidos; **FLM** coherencia geométrica; **RCA** documentación permanente. Ver [METODO_DE_TRABAJO.md](METODO_DE_TRABAJO.md).

**Estado ya alcanzado:** el usuario actualizó, abrió Unity y confirmó una revisión general satisfactoria del juego y menú. **No exigir repetir esta misma prueba** sin un cambio nuevo o fallo concreto. Para cualquier lote futuro usar `git pull --ff-only` y validar solamente lo modificado.

**Próximo trabajo técnico posterior:** migrador automatizado, seguro e idempotente de escenas originales locales, sin menú por parche; todavía no existe. Después sensores/movimientos STEP/WALK/RUN, izquierda/derecha, salto y slide; validar físicamente por etapas.

## Referencias

- Repo RUNNER: https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER
- Referente de método DASH: https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH
- Firmware: https://github.com/LucianoRodriguezUrquiza/BIOFIT-GAME-Firmware
- Sample histórico: https://github.com/Unity-Technologies/EndlessRunnerSampleGame (Unity 2019.3; NO igual al Asset Store 2.0.0)
- Asset Store: https://assetstore.unity.com/packages/templates/packs/endless-runner-mobile-sample-project-87901
- Unity 6000.3 EditorSceneManager: https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/scenemanagement/editorscenemanager
- [RCA](REGISTRO_AVANCES.md) · [flujo Git](FLUJO_UNICO_PUBLICO.md) · [licencias](RECURSOS_Y_LICENCIAS.md)

**Disciplina de evidencia:** no declarar compilación real en Windows, Android o BLE solo por éxito en CI ni por una captura diferente; no pedir repetir diagnósticos ya cerrados.
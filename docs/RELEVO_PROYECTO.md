**12/12/2026 — R0.16 candidato de traducción al español (pendiente de aplicación y prueba en Unity).** [Control R016](CONTROL_R016_ES.md). R015 biomecánica en pausa por decisión del usuario hasta montaje portátil; FUSION/FILTRO2 preservados. Prioridad interfaz, niveles y jugabilidad. Paquete privado basado en fuentes locales exportadas, 82 textos, 36 sustituciones C#, 56 ajustes tipográficos; 12/12 tests de instalador y auditoría YAML superados. No se compiló Unity ni APK. Aplicar solo el parche reversible con hashes exactos, verificar visualmente; no reinstalar, reflashear, repetir prácticas ni tocar filtros. La documentación física R015 sigue vigente como evidencia, no como orden de practicar otra vez. El runtime exacto sigue pendiente de checkpoint público verificable.

**12/12/2026 — Corte vigente: R0.15 validada físicamente en dos prácticas completas.** [Auditoría física R015](R015_VALIDACION_FISICA.md). 324 consignas, 301 sin bloqueos: FILTRO2 250/301, FUSION 245/301; FUSION 68/72 tradicionales última sesión, 56/56 saltos presentes y55/56 limpios conjunto, sin JUMP extra. FUSION principal provisional EQ20Hz, FILTRO2 alternativa; MULTIRATE y ASTRA dependencias/referencias. APK R015 ya instalada y usada con ASTRA activo. No recompilar, reinstalar, reflashear ni repetir PRACTICE larga por defecto. Priorizar montaje portátil y juego libre breve con FUSION; avanzar diseño de gameplay. Seguridad de pausa/fin comprobada en estas sesiones, cierre forzado/recuperación pendiente. Latencia y combos/estocada izquierda pendientes; no declarar producto definitivo. Checkpoint fuente exacto local aún pendiente. Los apartados del 11/12 y anteriores se conservan como historial; sus pasos de compilación y práctica ya no son instrucciones vigentes.

**11/12/2026 — R0.15 instalado localmente y validado en host:** [R015_VALIDACION_HOST.md](R015_VALIDACION_HOST.md). 128 pruebas Python aprobadas, una omitida; C# y replay 10 trazas superados. FUSION 652/731, FILTRO2 646/731, MULTIRATE 642/731. Próximo: una compilación APK, prueba corta de seguridad con ambos trackers y recuperación antes de práctica prospectiva EQ20Hz. No reinstalar ni reflashear. Código runtime exacto aún no publicado; los apartados previos son históricos.

**08/12/2026 — Punto de continuidad vigente R0.13:** [Contexto maestro](CONTEXTO_MAESTRO_R013.md) · [Auditoría física](experimental/R013_20261208/README.md) · [Prompt](PROMPT_CONTINUIDAD_R013.md). R12_ARBITRO activo, 56/75 exactas; R13 sombras no superiores en esta captura. Fuente R013 local aún pendiente de checkpoint remoto verificado. No confundir consolidación documental y prueba física con publicación del runtime. Los apartados siguientes son históricos.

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
> **Vigente desde BLE R0.2:** el receptor Android de diagnóstico ya existe y conecta el protocolo con un relay aislado; aún no hay conexión física validada ni control del personaje. Ver [BLE_R02.md](BLE_R02.md). Las descripciones de ausencia de BLE de esta especificación R0.1 son históricas.
>
> **ACTUALIZACIÓN 29/11/2026 — RAMA NUEVA DE MOVIMIENTO:** La APK de la etapa anterior ha sido **validada funcionalmente en Android** por el usuario. El nuevo trabajo en `biofit-runner-movimiento` incorpora un detector R0.1 y replay de señales sintéticas, pero **NO está conectado al BLE ni al controlador real de Trash Dash**; por eso el juego original todavía no se detiene por falta de pasos. [Ver especificación completa y límites](MOVIMIENTOS_R01.md). La base funcional anterior no se modifica.
>
# BIOFIT RUNNER — Relevo operativo vigente

**ESTADO ACTUAL 28/11/2026: VALIDACIÓN GENERAL POSITIVA EN UNITY EDITOR, INFORMADA POR EL USUARIO.** Primero leer [INICIO_NUEVA_CONVERSACION.md](INICIO_NUEVA_CONVERSACION.md): es el contexto maestro con todo el historial de decisiones y evidencias. Las secciones siguientes, desde **HISTORIAL**, describen etapas anteriores y no reemplazan esta actualización.

**NUEVA VALIDACIÓN ANDROID (29/11/2026):** El usuario ejecutó la compilación con `BIOFIT RUNNER > 2. Compilar APK Android (fecha y hora)` y reportó «estuve probando la aplicación y anda bien». Por tanto, se considera **validada funcionalmente en Android la APK de la etapa anterior**, dentro del alcance de la prueba informada; no se dispone de hash del APK, registro de logcat, matriz exhaustiva, ni verificación de BLE/sensores/movimientos. No se atribuye esta validación a la próxima rama de movimiento.

## Lo último confirmado

- El usuario exige **un solo repositorio público** `BIOFIT-RUNNER` y **un único proyecto Unity local** `C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY`.
- Bootstrap Git y primer `git pull --ff-only` **completados y demostrados** en PowerShell: rama `feat/trash-dash-bootstrap`, `working tree clean`, sin duplicar proyecto ni publicar recursos originales.
- Unity 6000.3.28f1 dejó de abrir en Safe Mode tras corregir `CS0103` de Addressables con `using UnityEditor.AddressableAssets;`. Usuario mostró Unity sin errores rojos, solo warnings amarillos URP y sprite.
- Trash Dash 2.0.0 está importado localmente, escena Main en `Assets/UnityTechnologies/Endless Runner/Scenes/Main.unity` y Shop a su lado; APK previa jugable después de construir Addressables manualmente.
- Mejoras de interfaz vertical y tutorial UI-R0.3/0.4/0.5 aplicadas en Main local. Main no está versionada en repo público. No ejecutar ni revertir sus parches históricos.
- **Cambio de esta entrega**: menú `BIOFIT RUNNER` reducido a **`1. Abrir Main (luego Play)`** y **`2. Compilar APK Android (fecha y hora)`**. El código del tutorial sigue presente sin atributos MenuItem. Tests estructurales publicados; **el usuario actualizó y reportó funcionamiento general satisfactorio en Unity** (no prueba exhaustiva individual de los dos botones ni APK nueva).
- No se ha integrado BLE, QMI8658 ni locomoción STEP/WALK/RUN a Runner; no existe todavía motor general de migración automática de escenas.

## Protocolo de continuidad obligatorio

En una nueva conversación consultar [ESTADO_ACTUAL.md](ESTADO_ACTUAL.md) y [PROTOCOLO_DE_AVANCES.md](PROTOCOLO_DE_AVANCES.md). **En cada avance** escribir RCA y estado, distinguir implementado/CI/Unity/Android/BLE, comunicar un informe de entrega con SHA y próximo paso. La versión actual **ya fue aprobada en términos generales en Unity Editor**; no repetir la validación salvo nueva necesidad.

## Próximo paso inmediato

Asistente facilita comando simple. Usuario guarda y cierra Unity y ejecuta:

```powershell
cd "C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY"
git pull --ff-only
git status
git log -1 --oneline
```

El usuario **ya realizó la prueba general después de actualizar** e informó que el juego funciona en su mayoría. Los siguientes pulls son únicamente para nuevas entregas; no recompilar APK por documentar. Si falla una función nueva, preservar la escena y registrar Console.

**Rama main no se toca;** trabajo en `feat/trash-dash-bootstrap`. Todo cambio futuro debe actualizar este relevo, la bitácora RCA y el contexto maestro.

---

# HISTORIAL (NO ES EL ESTADO VIGENTE)

A continuación se conserva el relevo de las fases iniciales. Algunas frases antiguas sobre Git no vinculado, repositorios privados o instalar scripts individuales describen dificultades **ya superadas** y **NO deben ejecutarse** ahora.

## 1. Decisión del usuario y propósito
- Juego elegido: **Trash Dash**, como base para un Endless Runner 3D Android con tres carriles, obstáculos, monedas, saltos y deslizamientos.
- Repositorio propio: https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER.
- Independiente de https://github.com/LucianoRodriguezUrquiza/BIOFIT-DASH; no se crea una rama perpetua de DASH ni se copia su proyecto.
- Firmware común en https://github.com/LucianoRodriguezUrquiza/BIOFIT-GAME-Firmware; no reflashear por iniciar RUNNER.
- Meta futura: dos tobillos Waveshare QMI8658, BLE, reconocer caminar/correr en el lugar y luego combinar marcha con saltos/cambios de carril. Joystick/muñecas/VR no forman parte del primer hito.

## 2. Estado verificado
- En `main`, al iniciar este trabajo, solo existían `README.md` y `.gitignore`. No hay carpeta `Assets/`, `Packages/` ni `ProjectSettings/`; no afirmar que el juego fue importado.
- No existe, según estos archivos, una APK Runner construida ni validación de BLE/IMU.
- Se propone la edición actual de Trash Dash desde Unity Asset Store; el repositorio histórico de Unity en GitHub corresponde a otra generación del proyecto. **No mezclar** ambas distribuciones sin comprobar compatibilidad.
- Unity inicial previsto: 6.3 LTS, versión exacta y soporte real pendientes de instalación y prueba.
- Este hito solo fija el método de trabajo, sin modificar DASH, firmware, escenas o activos del juego.

## 3. Arquitectura prevista, no implementada
```text
Tracker izq. + Tracker der. (QMI8658/ESP32-S3)
                 | BLE
                 v
    Receptor Android / capa BIOFIT
                 |
       Eventos y clasificación
    STEP / WALK / RUN / JUMP / ...
                 |
         Adaptador de control
                 |
        Trash Dash en Unity
```
- Priorizar recepción correcta, trazabilidad por tracker y sincronización temporal.
- Mantener separado el significado físico del movimiento y las acciones del juego.
- No asumir que `BiofitInputEngine` de DASH ya detecta STEP/WALK/RUN con calidad validada; revisar código y evidencia antes de trasladar.
- Tratar el salto bilateral como función previamente desarrollada en DASH, sin alterar sus parámetros por defecto.

## 4. Próximo lote recomendado
**R0.1 — Base del juego en Editor:** obtener Trash Dash desde la cuenta del usuario, importar en **un proyecto local nuevo e independiente**, documentar versión del paquete y Unity, ejecutar partida original, registrar errores y dependencias. Sin sensores, sin modificaciones estéticas ni nuevas APK si el Editor falla.

**R0.2 — Android original:** después de aprobar R0.1, generar e instalar una APK, verificar controles táctiles, escenario infinito, obstáculos, UI, audio y rendimiento.

**R0.3 — Receptor BLE:** sólo después de una base jugable; reutilización selectiva y sin regresión de firmware.

## 5. Regla de sincronización
- Una vez fijada la ruta real de RUNNER, preservar esa instalación; Unity cerrado antes de Git.
- `git status`, `git branch --show-current`, `git log -1 --oneline`, `git fetch origin`; `git pull --ff-only` únicamente si no hay conflictos y la rama es la esperada.
- No subir a GitHub público assets de Asset Store, audio, animaciones ni modelos sin comprobar la licencia. `.gitignore` general de Unity **no** protege automáticamente esos archivos.
- No hacer merges, resets ni limpieza destructiva sin autorización. Versiones aceptadas van a `main`.

## 6. Evidencias / límites
- Documentación revisada: `BIOFIT-DASH/docs/RELEVO_PROYECTO.md`, `CRITERIOS_DE_TRABAJO_BIOFIT_GAME.md`, `CONTEXTO_VIVO.md`, `CONSOLIDACION_V66.md` y `.github/workflows/latency-regression.yml`.
- V6.6 de DASH fue aceptada por el usuario en Unity/Android; esto **no** acredita que Runner funcione.
- No hay todavía compilación ni prueba de RUNNER. El repositorio no contiene los archivos del proyecto Trash Dash.

## 7. Cómo documentar cada avance
Registrar en [REGISTRO_AVANCES.md](REGISTRO_AVANCES.md): fecha, rama y SHA, archivos cambiados, comportamiento antes/después, pruebas efectivas, pruebas pendientes, recursos externos y decisión de aceptación. Mantener el método ICC/DIPL/RFD/BRO/FLM/RCA de [METODO_DE_TRABAJO.md](METODO_DE_TRABAJO.md).

## Incorporación inicial de Trash Dash — 28/11/2026
- Rama de trabajo: `feat/trash-dash-bootstrap` (propuesta sin merge a main).
- Referencia Git upstream oficial **fijada** a `8a11421d45637c1565508c55548b959a1a58ace8` en `ThirdParty/TrashDash-Upstream`. Es un submódulo (no copia). Unity 2019.3; requiere Git LFS si se descarga el contenido.
- Versión preferida del usuario: Asset Store **2.0.0**, Unity 6.3 URP; **no disponible en el repositorio GitHub histórico**. Importación desde la cuenta del usuario pendiente y no ejecutada.
- Código nuevo propio `Assets/BIOFIT-RUNNER/Scripts/BiofitRunnerInputBridge.cs` preparado; necesita cableado al controlador real y prueba en Unity. No incorpora BLE todavía.
- El repo es público: el paquete completo de Asset Store no se puede republicar aquí por defecto. Política de exclusión `Assets/` aplicada salvo código propio.
- Próxima acción: **usar el proyecto local Trash Dash que ya esté funcionando** si existe; no reinstalar. Registrar la estructura real y comprobar la consola de Unity.
- No hay APK, editor ni hardware validados de Runner. No hay cambios en DASH/Firmware.

## Verificación R0.1 — Editor — 28/11/2026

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


**No alterar el proyecto local ya importado:** no crear nuevo proyecto, no reimportar el paquete 2.0.0 ni hacer git clone encima de la carpeta existente. La configuración de Git se hará con inspección conservadora de archivos y estado antes de vincular.

## Menú de compilación Android — 28/11/2026
- `Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs` agrega `BIOFIT RUNNER > 1. Verificar base Android` y `2. Compilar APK Android (fecha y hora)`.
- Para instalarlo en el proyecto local ya existente y funcional, ver `docs/BOTON_COMPILAR_ANDROID.md`; es una copia puntual del código propio, **no una reinstalación**.
- Compila Main/Shop explícitamente y guarda `Builds/BIOFIT_RUNNER_yyyyMMdd_HHmmss.apk`. No asume que el APK ya esté validado ni contiene BLE.

## Incidente Android 28/11/2026 — assets ausentes
- La APK compiló y abre en Android con menú y HUD, pero **sin personaje ni pista**; además la interfaz muestra elementos sobredimensionados. La compilación es exitosa, no así la validación funcional.
- Diagnóstico más probable, **todavía pendiente de confirmar mediante nueva APK**: Addressables del juego no construidos para Android. Unity documentación y caso oficial: reconstruir `Build > New Build > Default Build Script` desde Addressables Groups con Android activo, luego compilar APK.
- El botón `BiofitRunnerAndroidBuild.cs` ahora construye Addressables antes de `BuildPipeline.BuildPlayer`; bloquea la APK ante fallo de contenido. Cambios en rama, no instalados en PC todavía.
- No reactivar `Start` (promocional). No modificar firmware ni ajustes de movimiento. Si persiste, obtener registro Android y revisar rutas de contenido, luego aspecto de Canvas.

## Confirmación Android R0.2 y escalado UI — 28/11/2026
- El usuario reconstruyó Addressables para Android, compiló nueva APK y confirmó gato, pista, edificios, obstáculos, botones y jugabilidad.
- Las cuatro capturas 691x1536 (aprox. 9:20) muestran que el título GAME OVER, las etiquetas inferiores del menú y el texto del tutorial se recortan lateralmente. Settings funciona, pero el panel ocupa casi toda la anchura.
- El fondo oscuro del tutorial desaparece tras completar el entrenamiento, comportamiento coherente con el código histórico de LoadoutState.cs que utiliza tutorialBlocker condicionado a tutorialDone. No tratarlo como error.
- Hallazgo HISTÓRICO: el Main.unity de Unity-Technologies/EndlessRunnerSampleGame tiene cuatro CanvasScaler; tres usan resolución 720x1280 y Match=1 (Height), otro 600x800 y Match=1. Esa configuración provoca recorte lateral en 9:20. No se ha inspeccionado el paquete local 2.0.0; validar primero.
- Siguiente paso: previsualizar Game View 9:20 y comprobar los Canvas Scaler reales, probar Match Width=0 solamente donde corresponda, ajustar anclajes/textos, y luego una única APK de validación.
- No se modificaron assets de Unity 2.0.0, firmware, DASH, mecánicas ni la rama main.

## Relevo R0.3 — parche de tutorial para Unity
- **Solicitud:** solucionar superposición de CLICK TO START TUTORIAL con RUN! y suavizar bandas oscuras, mediante GitHub + PowerShell, respetando metodología ICC/DIPL/RFD/BRO/FLM/RCA.
- **Fuente histórica inspeccionada:** Unity-Technologies/EndlessRunnerSampleGame, escena Main y LoadoutState; tutorial visual controlado por tutorialDone. La versión 2.0.0 instalada localmente no está accesible desde GitHub.
- **Cambio realizado en GitHub:** Assets/BIOFIT-RUNNER/Editor/BiofitRunnerTutorialUiPatch.cs, .meta, tests/test_tutorial_ui_patch.py, docs/TUTORIAL_UI_R03.md; README y relevo.
- **Solución:** menú de diagnóstico sin cambios y menú de aplicación que guarda copia local de Main.unity antes de mover/reducir texto y bajar opacidad de los bloqueadores. Aborta si estructura distinta, no modifica datos del tutorial.
- **Invariantes ICC:** sin cambios en BLE, ESP32/QMI8658, física, posicionamiento de carriles, botones de gameplay, PlayerData ni otros ajustes manuales de UI.
- **Pruebas:** solo tests estáticos y revisión de fuente; Unity Editor, APK y Android pendientes de pruebas del usuario. No declarar validación física todavía.
- **DIPL:** actualizar solo un script nuevo sin importar ni sobrescribir el proyecto completo. **BRO:** assets de terceros se mantienen locales; **FLM:** no aplica al texto de tutorial.
- **Siguiente:** instalar script con Unity cerrado, diagnóstico, parche con copia, validar en 9:16 y 9:20 y después APK.
- **Guía de instalación y rollback:** docs/TUTORIAL_UI_R03.md.

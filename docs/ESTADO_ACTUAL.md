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
> **30/11/2026 — R0.4 sesión BLE real habilitada:** capturas Android muestran CONTROL BIOFIT, 2/2 TRACKERS LISTOS | DETENIDO, GATT OK/FW231/BMD7/CAL/EJES OK/AXES OK bilateral. STATUS124/100, AXES227/181, reloj124/8 y100/8, UP0 y descartes0 ambos. Bloqueo BMD0 resuelto en esta sesión. No se conoce ruta exacta de aplicación BMD7 ni se han probado movimientos, parada en partida o reconexión. Próximo paso: ensayo de control corporal con APK instalada, sin cambios de firmware.
>
> **29/11/2026 — Control corporal R0.4:** integración de seis acciones con controlador nativo, modo BIOFIT predeterminado, avance por alternancia a minSpeed fija, parada por ausencia de pasos o pérdida de sesión, salto/slide por tiempo en modo corporal. Requiere una sola instalación local respaldada `tools/Aplicar-ControlCorporalR04.ps1` tras pull; no publica fuentes de Trash Dash. CI aprobada (63 Python, 72 C#, migración Windows sintética); validación Unity/Android pendientes. R0.3 BLE física aún no reportada. Ver [CONTROL_CORPORAL_R04.md](CONTROL_CORPORAL_R04.md).
>
> **29/11/2026 — R0.3 comprobación visual en Unity:** usuario sincronizó `b9f4efe` y mostró ambas páginas BLE y diagnóstico abiertas, sin botón flotante y con estilo nativo. Integración visual confirmada dentro del alcance de capturas; no se acredita navegación exhaustiva, consola ni Android. Próximo paso: compilar APK y probar configuración automática BMD7 y reconexión física. No modificar firmware; R0.4 control del gato pendiente.
>
> **29/11/2026 — BLE R0.3:** arranque Android con conexión automática, reconexión manual por MAC conocidas, preflight bilateral FW231/CAL/EJES, negociación BMD7 RAM-only y confirmación por token/estado. Acceso exclusivamente Settings > BLE (reemplaza ABOUT en runtime y reutiliza estilo nativo); diagnóstico avanzado y edición MAC desconectado. R0.3 implementado; CI aprobada (57 Python, 47 C#); Unity/APK/BLE física pendientes. No se modifica Main.unity, firmware ni controlador del personaje; R0.4 pendiente. Ver [BLE_R03.md](BLE_R03.md).
>
> **29/11/2026 — Reinicio recuperó CAL/EJES bilateral:** segunda captura R0.2 con GATT OK, FW231 y CAL/EJES OK ambos; AXES izquierda218/derecha177, STATUS118/97. BMD0 bilateral mantiene gate bloqueado. Próximo paso: aplicar y confirmar perfil7 por DASH y reconectar Runner sin apagar placas; no recalibrar ni reflashear. Control del personaje aún pendiente.
>
> **29/11/2026 — BLE R0.2: primer enlace bilateral real en Android observado.** GATT OK/FW231 ambos; BMD0 ambos; izquierdo CAL/EJES NO, AXES0, derecho CAL/EJES OK, AXES416; STATUS y UP recibidos por ambos. Sesión bloqueada, 0 comandos. Resolver calibración/mapa anatómico izquierdo y confirmar perfil BMD7 bilateral; no reflashear. El personaje aún no conectado al bridge por diseño. Ver RCA y BLE_R02.md.
>
> **29/11/2026 — R0.2 APK compilada correctamente según usuario:** tras la corrección indicada de minSdk, reporta compilación exitosa. Instalación, ejecución Android, conexión BLE física y detección de gestos pendientes. El gato aún usa control original; el panel BIOFIT BLE permite validar comandos aislados. No se ha verificado log final ni hash del APK.
>
> **29/11/2026 — R0.2 primer build Android fallido:** instalación local y preparación UniBLE confirmadas por PowerShell (`11c0605`, working tree clean); inventario de API Trash Dash recibido. Gradle detectó minSdk 25 frente a 29 requerido por UniBlePlugin. Corregir Minimum API Level a Android 10/API 29 en Player Settings Android y repetir botón de APK. Solución aún sin validar; Android/BLE siguen pendientes. No se modifica firmware ni código.
>
> **29/11/2026 — BLE R0.2 diagnóstico Android:** receptor UniBLE, comprobación FW231/BMD7/calibración y alineación temporal por STATUS, AXES/UP al relay aislado, panel runtime opt-in. El control real del gato no se ha conectado. Preparar dependencia local con `tools/Preparar-RunnerBle.ps1` tras pull; compilar y probar ambos sensores. CI del commit de implementación `21fa74913d66c9ca7dd7a79b5994e2d683ad3c67`: [run 46293851252](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46293851252) aprobada con **52 tests Python, 40 aserciones C#** y comprobación RCA, verificados en log del job 141443263061. **CI final del código:** [GitHub Actions 46294075988](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46294075988), commit `4f241c767d890708b00d6d19460335b1372b4148`, exitosa; tests Python, compilación/replay .NET 8 y control RCA aprobados. Sin ejecución real de Unity, PowerShell Windows, APK ni BLE físico. Unity/Android/BLE real siguen sin probar. Ver [BLE_R02.md](BLE_R02.md). Se conserva APK previa y aceptación Editor R0.1.
>
> **ACTUALIZACIÓN — 29/11/2026, aceptación de Movimiento R0.1 en Unity:** el usuario confirmó cambio de rama local correcto al commit `de1c3d3` (upstream configurado y working tree clean) y ejecución general satisfactoria del juego en Unity Editor: aspecto y movimiento original del personaje correctos según su reporte. No es prueba exhaustiva de consola, gestos, BLE ni APK R0.1. La incidencia de referencia remota se resolvió agregando la rama con `git remote set-branches --add origin biofit-runner-movimiento`. Las futuras actualizaciones vuelven a `git pull --ff-only`. Se recomienda diferir la APK nueva hasta que haya una integración funcional que probar; siguiente lote: BLE y sesión validada, seguido de conexión al personaje. No se ha modificado firmware ni escena. La APK anterior al control corporal sí fue validada en Android.
>
> **ACTUALIZACIÓN 29/11/2026 — RAMA NUEVA DE MOVIMIENTO, SALTO DASH PORTADO:** La APK de la etapa anterior ha sido **validada funcionalmente en Android** por el usuario. El nuevo trabajo en `biofit-runner-movimiento` incorpora un detector R0.1 y replay de señales sintéticas, pero **NO está conectado al BLE ni al controlador real de Trash Dash**; por eso el juego original todavía no se detiene por falta de pasos. [Ver especificación completa y límites](MOVIMIENTOS_R01.md). La base funcional anterior no se modifica.
>
# BIOFIT RUNNER — Estado actual de desarrollo

**Actualizado: 29/11/2026. Rama de trabajo adicional `biofit-runner-movimiento`. Versión de desarrollo actual: VALIDADA FUNCIONALMENTE EN UNITY EDITOR (evaluación general, no exhaustiva).**

Este documento es el resumen operativo para cualquier conversación nueva. Complementa [INICIO_NUEVA_CONVERSACION.md](INICIO_NUEVA_CONVERSACION.md) y [REGISTRO_AVANCES.md](REGISTRO_AVANCES.md).

**NUEVA VALIDACIÓN ANDROID (29/11/2026):** El usuario ejecutó la compilación con `BIOFIT RUNNER > 2. Compilar APK Android (fecha y hora)` y reportó «estuve probando la aplicación y anda bien». Por tanto, se considera **validada funcionalmente en Android la APK de la etapa anterior**, dentro del alcance de la prueba informada; no se dispone de hash del APK, registro de logcat, matriz exhaustiva, ni verificación de BLE/sensores/movimientos. No se atribuye esta validación a la próxima rama de movimiento.

## Confirmación del usuario

Después de actualizar el proyecto desde GitHub y revisar el nuevo menú y el juego en Unity, el usuario informó: **«revisé todo y anda todo perfectamente. Al menos en su mayoría»**. Por lo tanto, se registra una **aceptación general positiva en Unity Editor** de la versión de desarrollo actual. No equivale a un ensayo exhaustivo de todas las mecánicas, botones o escenas, ni a probar el compilador APK actual o los sensores BLE. El usuario no señaló un fallo concreto en esta confirmación.

**Identidad de la versión:** Unity 6000.3.28f1, Trash Dash / Endless Runner 2.0.0 local, interfaz vertical Android 9:20, tutorial visual UI-R0.5 y menú mínimo. Rama `feat/trash-dash-bootstrap`; `main` permanece sin fusionar. No se creó una etiqueta release nueva.

## Matriz de implementación y validación

| Funcionalidad | Implementación | Evidencia / verificación |
|---|---|---|
| Base 3D Trash Dash y jugabilidad | Presente localmente | **Validación general positiva del juego en Unity Editor por el usuario** |
| Repositorio único PÚBLICO GitHub + carpeta Unity local | Vinculados | **Validado:** `git pull --ff-only`, `working tree clean`, rama/remoto correcto |
| Menú `BIOFIT RUNNER`: dos opciones | Implementado, actualizado localmente | **Validación general positiva en Editor**; no se documentó prueba exhaustiva individual de ambos botones |
| `1. Abrir Main (luego Play)` | Implementado | Incluido en la aceptación general; permite abrir `Main.unity` sin navegar carpetas |
| `2. Compilar APK Android (fecha y hora)` | Implementado con Addressables | **VALIDADA en Android por reporte del usuario del 29/11/2026**, sin hash de binario ni matriz exhaustiva |
| Corrección Safe Mode CS0103 de Addressables | Implementada | **Validada:** Editor inició normalmente, sin errores rojos en captura anterior |
| Ajustes verticales y tutorial UI-R0.3/R0.4/R0.5 | Aplicados localmente en `Main.unity` con backups | Observados en Editor; faltan pruebas exhaustivas del tutorial y una APK actual |
| APK original Android tras Build Addressables manual | Previamente generada | **Jugable según usuario**, distinta de la versión nueva del botón |
| Puente semántico `LEFT/RIGHT/JUMP/SLIDE/ADVANCE_ON/ADVANCE_OFF` | Integrado al receptor diagnóstico R0.2 | No conectado/validado contra controlador de Trash Dash 2.0.0 |
| BLE y QMI8658 en tobillos; STEP/WALK/RUN | Receptor R0.2 + relay aislado | CI de protocolo aprobada; conexión y señales físicas aún sin probar en Android; sin vínculo al personaje |
| Migrador automático de escenas originales | Pendiente | No se implementó; `Main.unity` permanece local/ignorada |

## Menú actual y flujo obligado

El menú superior **BIOFIT RUNNER** tiene dos comandos propios:
- `1. Abrir Main (luego Play)`: abre la escena local `Assets/UnityTechnologies/Endless Runner/Scenes/Main.unity`; el usuario pulsa Play.
- `2. Compilar APK Android (fecha y hora)`: construye Addressables y genera una APK; el botón fue validado en Android en la etapa anterior, no en R0.1.

Se ocultaron los botones temporales 3–6 del tutorial y `Verificar base Android`; se conserva su código histórico sin reejecutarlo.

**Repositorio único público**: https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER. Proyecto local único: `C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY`.

Con Unity cerrado, la actualización diaria es solamente:

```powershell
cd "C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY"
git pull --ff-only
git status
git log -1 --oneline
```

Después Unity → `BIOFIT RUNNER > 1. Abrir Main (luego Play)` → Play. No ejecutar instaladores de bootstrap, crear otro repositorio ni publicar recursos originales Trash Dash en Git público.

## Próximos pasos reales

1. **Conservar esta versión Editor como base funcional aprobada en términos generales**; no rehacer el menú mínimo ni reinstalar el paquete.
2. Antes de tocar `Main.unity` para nuevos diseños, diseñar migración local respaldada e idempotente; no crear más menús por parche.
3. Fase exergaming: dos IMU QMI8658 en tobillos, validar detección real y BLE; caminar y correr en el lugar deben generar **el mismo comando de avance independientemente de cadencia**; después lateral, salto y slide.
4. Probar nueva APK y Addressables mediante el botón solo cuando el próximo lote funcional requiera validación Android.

**Protocolo de entrega obligatorio:** [PROTOCOLO_DE_AVANCES.md](PROTOCOLO_DE_AVANCES.md): por cada avance registrar cambios, pruebas, evidencia/estado y próximo paso en RCA y este archivo, además de informe al usuario. No afirmar «validado al 100 %» a partir de esta confirmación.
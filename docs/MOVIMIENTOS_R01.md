> **Vigente desde R0.4:** ver [CONTROL_CORPORAL_R04.md](CONTROL_CORPORAL_R04.md) para integración al controlador y ajustes de rearme/estocada/gestos.
>
> **Vigente desde BLE R0.2:** el receptor Android de diagnóstico ya existe y conecta el protocolo con un relay aislado; aún no hay conexión física validada ni control del personaje. Ver [BLE_R02.md](BLE_R02.md). Las descripciones de ausencia de BLE de esta especificación R0.1 son históricas.
>
# BIOFIT RUNNER — Movimiento corporal R0.1 (experimental, NO conectado a BLE)

**Fecha: 29/11/2026 · Rama: `biofit-runner-movimiento`.**

Esta fase contiene un **motor de clasificación semántica y pruebas reproducibles**, NO una integración física completa. La APK anterior ha sido reportada **funcionalmente válida en Android** por el usuario antes de desarrollar esta rama. Los módulos nuevos son independientes y no se conectan a la escena Trash Dash original, para proteger esa APK.

## Fuente concreta estudiada

- BIOFIT DASH `Assets/BIOFIT/Scripts/BiofitBilateralJumpDetector.cs`: impulso vertical mínimo 0.12 g, emparejamiento bilateral 180 ms, refractario mismo tobillo 320 ms, cooldown bilateral 900 ms (configurable en DASH). **Runner R0.1 reutiliza ahora una copia adaptada del detector completo** como `BiofitRunnerBilateralJumpDetector.cs` (solo namespace, nombre y getter de tiempo); mantiene colas de eventos por pie, desorden BLE, rollback temporal de pares rechazados y decisiones de diagnóstico. `PhaseFastPairs` se mantiene **desactivado**; no equivale a prueba física.
- Firmware candidato **`BIOFIT-GAME-Firmware@feat/diagnostics-v231`**; no confundir con firmware main V2.2.9. Los tres bits BMD son `AlignThreshold=1`, `SupervisedRearm=2`, `AdaptiveGravity=4`. La máscara conjunta solicitada es **7**, dejando fuera `IsolateLiftTx=8`. **Estos ajustes son procesamiento DEL FIRMWARE**, no nuevos filtros idénticos de Unity. R0.1 aún no los negocia por BLE, ni comprueba la versión instalada en cada ESP32.
- Identidad de tobillos en sketch: ID 1 **izquierdo**, ID 2 **derecho**.
- Ejes anatómicos **X adelante, Y izquierda, Z arriba** tras calibración `CAL`, `AXIS,TILT`, `AXIS,APPLY`. **No** usar los ejes del chip directamente. El usuario inicialmente describió X lateral/Y posterior; el firmware comprobado define lo contrario.
- Canal BLE `AXES` de 20 bytes, UUID `f9710000-6d68-4b7d-a742-6fae7b5f0006`, frecuencia nominal **20 Hz** después de `AXSTREAM,1`, solo si `AXIS_OK`. Formato: [versión2, ID, seq u16@2, sensorMs u32@4, X/Y/Z i16 mg @8/10/12, gyro X/Y/Z i16 décimas dps @14/16/18]. Canal EVENT de 16 bytes, UUID `...0002`, evento UP tipo3, ID@1, seq@4, sensorMs@6, vertical i16 mg@12.
- Los eventos UP y la señal AXES **no prueban por sí solos contacto plantar ni distancia recorrida**. Los relojes deben alinearse antes del detector bilateral, no simplemente usar orden de llegada de notificaciones.

## Arquitectura implementada (contratos, todavía experimental)

`Assets/BIOFIT-RUNNER/Scripts/Motion/BiofitRunnerMovementCore.cs`

Máquina de estados independiente de Unity:
- **LEFT**: primer impulso Y positivo del **pie izquierdo (ID 1)**; emisión de LEFT INMEDIATA. No espera al pie derecho. Después espera Y positivo del derecho y reposo bilateral sostenido para rearme. Un nuevo LEFT requiere un ciclo nuevo, incluso si se desean mover dos carriles. Si no aparece acompañante, bloquea por seguridad, no inventa pies juntos.
- **RIGHT**: simétrico, Y negativo del **pie derecho (ID 2)**, luego acompañamiento izquierdo, reposo y nuevo ciclo.
- **JUMP**: utiliza **el detector completo adaptado de DASH**, dos UP (uno por tobillo >=0.12g) dentro de 180 ms con refractario, cooldown y orden de entrega BLE. Un solo UP no salta; en lateral/slide se bloquean pares. Mantiene la lógica del detector, pero la **validación biomecánica** de RUNNER exige pruebas físicas nuevas.
- **ADVANCE_ON/OFF**: inicio con secuencia alternante preliminar de 4 pasos verticales (parámetros exploratorios); no usa la cadencia para escalar velocidad. El comando se desactiva por falta de evidencia, muestras obsoletas, salto o maniobra. La futura conexión al motor Trash Dash deberá detener también distancia, animación/velocidad y reanudar con velocidad **fija**; eso **NO** ocurre todavía en la escena local.
- **SLIDE**: pulso hacia atrás de cualquiera de los pies, eje X negativo, cuando el otro pie está quieto. Rearma solo tras evidencia de retorno en X y quietud bilateral; no repite deslizamiento durante una estocada.
- **Interbloqueo:** acciones no compiten libremente entre sí: al activar lateral, salto o slide se reinicia la evidencia de pasos para evitar falsos AVANCE. Calibración inválida/incompleta => ningún gesto aceptado.

**Importante — limitación biomecánica:** el reposo simultáneo de dos IMU en tobillos **no certifica que los pies estén juntos**. El rearme usa *acompañamiento del segundo pie + quietud bilateral* como aproximación observable. Detectar posición relativa exacta exigiría otro método de estimación/medición y ensayos etiquetados. Por seguridad, la detección de ausencia de pasos requiere un timeout; "independientemente de cadencia" se refiere a **velocidad constante del juego cuando esté activo**, no a detección arbitrariamente lenta o infinitamente rápida.

`Assets/BIOFIT-RUNNER/Scripts/Motion/BiofitRunnerBilateralJumpDetector.cs`

Port del detector completo original de DASH: pendientes por pie, reloj común, 0.12g, 180ms, 320ms, cooldown por par, pares rechazados sin bloquear la siguiente oportunidad y diagnóstico de causa.

`Assets/BIOFIT-RUNNER/Scripts/Motion/BiofitRunnerPacketDecoder.cs`

Decodificación estricta, validación de versión, longitud, ID y signo little-endian; no crea ni negocia una conexión BLE.

`Assets/BIOFIT-RUNNER/Scripts/Motion/BiofitRunnerMotionRelay.cs`

Componente Unity para recibir notificaciones encoladas, procesarlas en `Update` y emitir acciones mediante el puente propio. El modo **permanece deshabilitado** hasta que un receptor de los dos trackers confirme sesión válida, máscara BMD y relojes alineados, y llame `SetValidatedMotionSession(true)`. **Este componente todavía no está agregado a Main.unity y no hay proveedor BLE en Runner.**

`Assets/BIOFIT-RUNNER/Scripts/BiofitRunnerInputBridge.cs`

Se añade la acción semántica `ADVANCE_ON/ADVANCE_OFF` y evento Unity de cambio booleano. Las acciones preexistentes LEFT/RIGHT/JUMP/SLIDE permanecen intactas. El evento ON/OFF no está aún conectado al `TrackManager` original: **el gato sigue avanzando como Trash Dash de fábrica** hasta crear y validar esa integración. No afirmar lo contrario.

## Pruebas automáticas

El proyecto `tests/MovementReplay/MovementReplay.csproj` ejecuta **replays sintéticos reales en C# compilado con .NET 8** para los comandos y el decodificador. No son ensayos biométricos. Python `tests/test_movement_contracts.py` verifica reglas estructurales. La rama se incluye explícitamente en CI (antes el pipeline solo escuchaba `main` y `feat/**`). Registrar el resultado concreto de CI tras cerrar el lote.

## Parámetros actuales — hipótesis NO validadas

| Parámetro | Valor de prototipo | Origen |
|---|---:|---|
| Piso bilateral de UP | 0.12 g | DASH/BMD |
| Ventana bilateral | 180 ms | DASH |
| Refractario mismo tobillo | 320 ms | DASH |
| Cooldown bilateral | 900 ms | DASH default |
| Umbral líder lateral | 0.18 g | **Propuesta experimental** |
| Umbral pie seguidor | 0.10 g | **Propuesta experimental** |
| Umbral estocada X atrás | 0.20 g | **Propuesta experimental** |
| Umbral candidato paso Z | 0.11 g | **Propuesta experimental** |
| Pasos alternantes para habilitar | 4 | **Propuesta experimental** |
| Máximo intervalo/ausencia de paso | 1.55 s | **Propuesta experimental** |
| Quietud bilateral para rearme | 0.20 s | **Propuesta experimental** |
| Espera máxima del seguidor | 2.00 s | **Propuesta experimental** |

**No ajustar estos valores a ciegas**. Capturar pruebas de quietud, paso in situ, arranque/parada, saltos, un paso lateral completo, doble lateral y estocada real para obtener falsos positivos, falsos negativos y latencia.

## Por qué no se activó directamente el control del juego

Faltan tres dependencias físicas/técnicas:
1. Confirmar **firmware real instalado** (main FW229 vs candidato FW231) y perfil BMD7 aplicado/confirmado por AMBOS trackers. Nunca escribir NVS ni reflashear automáticamente sin pruebas ni autorización.
2. Integrar cliente BLE Android en Runner para suscribir EVENT/AXES, negociar CONFIG y alinear relojes. El repo Runner anterior **no contiene** la dependencia BLE UniBLE del proyecto DASH.
3. Verificar la API de TrackManager / CharacterInputController de **Trash Dash 2.0.0 local**, no asumir que es idéntica al repositorio histórico Unity 2019.3. Crear vínculo opt-in que detenga movimiento sin pasos y restablezca velocidad fija; guardar backup de Main antes de cualquier modificación. No reintroducir menús temporales del tutorial.

Hasta cumplir lo anterior, el **juego aprobado anterior permanece funcional**; esta rama suma clases que no alteran la escena por sí solas.

## Orden recomendado de pruebas humanas

1. **Unity:** cambiar una única vez a rama `biofit-runner-movimiento` (PowerShell, Unity cerrado) y comprobar compilación sin errores rojos; el menú debe seguir con dos opciones.
2. **BMD/firmware:** identificar versiones instaladas y mapear AXIS_OK, identidad izquierda/derecha, perfiles; no modificar firmware vigente sin autorización.
3. **Registro físico:** video + canales AXES/UP (ambos), movimientos aislados en intervalos separados y cambios de ritmo. Validar dirección de X/Y con montaje real antes de habilitar comandos.
4. **Integrar BLE + API Trash Dash:** una vez confirmada la sesión, habilitar el relay y control de avance; pruebas de eventos/rearme/dos cambios de carril y paradas, sin falsos positivos por saltos ni caídas.
5. **Android:** construir Addressables + APK de esta rama y probar con dos tobillos montados, registrar resultado; no afirmar éxito anticipado.

Repositorio **único y público**: BIOFIT-RUNNER. No modificar `main`, la rama base estable, el firmware o escenas de Trash Dash en esta etapa de detector. Seguir el [protocolo de avances](PROTOCOLO_DE_AVANCES.md).
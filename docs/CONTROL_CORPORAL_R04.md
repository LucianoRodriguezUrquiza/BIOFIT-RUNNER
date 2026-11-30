> **R0.5:** ensayo físico inicial revela fallos repetidos; ver [LABORATORIO_R05.md](LABORATORIO_R05.md). R0.4 queda sin cambios de mecánica hasta obtener señales reales.
>
# BIOFIT RUNNER — Control corporal R0.4

29/11/2026. Rama biofit-runner-movimiento. Conecta los seis comandos semánticos al controlador de Trash Dash. Base R0.3: menú BLE integrado visualmente en Editor; nueva APK/BMD7 real aún pendiente del reporte del usuario.

## Comportamiento

Modo BIOFIT por defecto (Settings > BLE > CONTROL: BIOFIT/CLASICO, guardado localmente, no se cambia durante partida). Al terminar cuenta regresiva permanece detenido. Cuatro impulsos Z alternados válidos habilitan ADVANCE_ON; marcha/carrera no modifica velocidad, fijada a minSpeed nativa (valor observado por defecto 5 unidades/s, no se cambian min/max ni aceleración clásica). Ausencia de evidencia de alternancia 1.55s o pérdida de datos frescos/bilateral bloquea avance. Salto y laterales/estocada no generan pasos ni prolongan el temporizador; preservan solamente evidencia de marcha ya reciente durante su ejecución. No se avanza desde reposo por un gesto aislado. Al reiniciar ronda, pausar, terminar o perder sesión se invalida avance y se exige nueva evidencia. El temporizador de 1.55s y umbrales son experimentales.

- LEFT/RIGHT: pie líder respectivo hacia afuera dispara inmediatamente ChangeLane(-1/+1); acompañante real en mismo sentido y quietud bilateral rearman. Si tarda más de 2s, sigue bloqueado para nuevos laterales hasta acompañamiento válido y quietud; no se rearma por timeout solo. No se mide distancia entre pies.
- JUMP: par UP bilateral según detector R0.1, llama Jump().
- SLIDE: estocada -X dominante de cualquiera de los dos pies con datos frescos del otro; ya no exige que el otro esté totalmente quieto. Llama Slide(); rearme por componente de retorno y quietud. La aceleración no demuestra posición/centímetros.
- Originales conservan límites de carril, TutorialMoveCheck, animación, sonido, colisiones, altura/longitud configuradas. En modo corporal el progreso de salto/deslizamiento usa tiempo de juego por velocidad fija (distancia virtual, nunca sumada a recorrido), de modo que un gesto finaliza también estando quieto. Modo clásico mantiene distancia original, entrada táctil/teclado, aceleración automática.
- Contador de distancia, puntuación asociada al recorrido y desplazamiento se detienen antes de integrar distancia. La bandera original m_IsMoving sigue representando ronda activa/pausa, no marcha física; no se llama StartMove ni StopMove por cada paso. Temporizadores del juego/consumibles y obstáculos independientes siguen comportamiento original. Tutorial conserva sus restricciones por etapa.

## Instalación local protegida

Las fuentes originales 2.0.0 solo existen en la PC; se inspeccionaron firmas locales aportadas y cuerpos del upstream histórico Unity-Technologies/EndlessRunnerSampleGame commit 8a11421d45637c1565508c55548b959a1a58ace8 como referencia, no se presume equivalencia. Script tools/Aplicar-ControlCorporalR04.ps1 reconoce anclas únicas de los cuerpos locales antes de escribir, guarda copia byte a byte de TrackManager.cs y CharacterInputController.cs bajo Backups/BIOFIT-RUNNER/MotionR04, añade código propio BiofitRunnerNativeMotion.cs en la misma carpeta/ensamblado original y verifica SHA256 del contenido. Si falta una ancla o se detecta modificación de instalación previa, rechaza sin sobrescribir. Si falla escritura intenta restaurar ambos originales. La segunda ejecución comprueba hashes y no modifica. No se versionan archivos originales ni modificados del Asset Store; Assets/UnityTechnologies sigue ignorado. El build propio exige marcadores de integración antes de compilar.

Con Unity cerrado:
```powershell
cd "C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY"
git pull --ff-only
if ($LASTEXITCODE -ne 0) { throw "Error al actualizar." }
powershell.exe -NoProfile -ExecutionPolicy Bypass -File ".\tools\Aplicar-ControlCorporalR04.ps1"
if ($LASTEXITCODE -ne 0) { throw "Integracion local no completada. No abrir Unity ni compilar." }
git status
git log -1 --oneline
```

## Pruebas

Unity Editor con target Android: abrir Main, Play, Settings > BLE > CONTROL: BIOFIT, iniciar ronda. Terminado countdown, distancia no crece. Solo Editor: mantener W simula avance, soltar detiene; teclas 1/2/3/4 simulan LEFT/RIGHT/JUMP/SLIDE respectivamente; no usar como prueba física. Probar gestos estando detenido y en avance; tutorial limita gestos según etapa. Pausa/reanudar y nueva ronda no conservan avance viejo. Elegir CLASICO fuera de ronda y verificar original. Después volver a BIOFIT, compilar APK por menú habitual, probar ambos FW231/BMD7/CAL/EJES y movimientos físicos con distancia observada. En Android no hay simulación de teclado. Diagnóstico distingue comando DETECTADO de [JUEGO] (método aceptado), no certifica biomecánica ni resultado visual. Si una integración local no coincide, compartir error exacto y fragmentos relevantes por chat; no publicar fuentes originales.

Pruebas host de C# con dobles de TrackManager/CharacterInputController y protocolo de señales sintéticas, contratos Python y migración PowerShell en fixtures sintéticos. No compilan el proyecto real Unity/IL2CPP ni prueban física/animación. No modificar firmware, BMD7, geometría o recursos originales. No fusionar ramas previas.


**Resultado CI:** CI del código `322c0eab61cf6e6302ce7757d1bdcc2ac36fcf89`: [run 46308383951](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46308383951) aprobada (2/2 jobs): 63 pruebas Python, 72 aserciones C# .NET 8 y migración PowerShell Windows con fixtures sintéticos (instalación, idempotencia, rechazo de incompatibilidad y de edición posterior); control RCA aprobado. Logs jobs 141488894761 y 141488894949. No compila el proyecto real Unity ni valida APK, animaciones, colisiones o BLE físico.


**Primera sesión física habilitada, 30/11/2026:** dos capturas Android muestran CONTROL BIOFIT y 2/2 TRACKERS LISTOS | DETENIDO, GATT OK/FW231/BMD7/CAL/EJES/AXES OK en ambos, cero descartes registrados y cero comandos en reposo. Resuelto bloqueo BMD0 observado en R0.2. No se distingue ruta automática/manual de aplicación, ni se valida movimiento efectivo, velocidad, parada durante partida, latencia o pérdida BLE. Usuario aún no ensayó gestos; siguiente paso prueba de partida con la APK instalada.

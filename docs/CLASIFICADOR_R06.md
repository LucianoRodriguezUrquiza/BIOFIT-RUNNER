# BIOFIT RUNNER — R0.6 clasificador corporal experimental

30/11/2026 · rama biofit-runner-movimiento · base 5bd29a7a1130efd26f6f80dc3b8d77c5eec833f8.
El usuario autorizó rediseñar el clasificador y agrupar alternativas en una APK para reducir compilaciones. Evidencia R0.5: un falso SLIDE en CAMINAR bloqueó 187.57 s y rechazó 336 UP. Ver ANALISIS_EXPERIMENTAL_R05.md. No se modifica FW231, BMD7, BLE UUID, escenas originales, migración local R0.4, ni mecánicas nativas.

## Arquitectura

BiofitRunnerMovementCoreR06 es el motor activo del MotionRelay. El core anterior se conserva para reproducir históricamente el fallo, no como perfil jugable. Las etiquetas de PRUEBAS no son entradas al detector. Los estados no dependen de un bloqueo cruzado indefinido. Mantener seguridad bilateral y frescura previa de R0.3/R0.4. Candidatos caducan; no generar acciones solo porque expire un temporizador. Reset por pérdida de gate, calibración no válida, nueva ronda, pausa o cambio de perfil. No modificar fuente privada ni publicar CSV.

### Filtrado y decisión causal
- AXES FW231 ~20Hz por pie. Baseline independiente X/Y/Z actualizado cuando gyro <35 dps y cambio de muestra vectorial <.18g, alpha=min(1,dt/.35s), acotado +/-1.5g. No supone gravedad cero en cualquier postura, no es orientación 6DoF nueva, no integra posición. Señal relativa = AXES - baseline. No aplicar low-pass largo que suprima los impulsos ni inventar muestras. Rechazar valores no finitos, IDs erróneos, orden repetido, datos stale. Frescura local .50s como límite extra; gate BLE existente más estricto para paquetes.
- Inicio episodio si gyro >50dps y max abs componente relativa >.30g; nuevo episodio tras .22s sin esa evidencia. Primera ventana .18s (mínimo 3 muestras, máximo .35s), media firmada y media de magnitudes. Se evalúa el primer lóbulo, no el pico de frenado aislado. Sin filtro acausal.
- Lateral: líder I +Y, D -Y; media firmada supera perfil y relación con |X| y |Z|. Despacho tras ventana líder, **sin esperar al acompañante**, normalmente ~.20s de AXES más transporte/Unity. Acompañante mismo sentido con Y media >=.20g rearma tras cooldown; si se pierde, fallback 1.05s solo habilita otro episodio real. No genera acción por timeout; no mide pies juntos. No bloquea salto/marcha por acompañante omitido. Retorno al centro es nueva orden contraria si aparece evidencia.
- Estocada: media -X y dominancia longitudinal, pie opuesto sin actividad fuerte .40s, candidato se revalida .36s después de ventana inicial (latencia nominal ~.54-.60s más transporte, compromiso experimental contra falsos disparos al comenzar marcha). Si pie contrario se activa se descarta; si no llegan muestras frescas no se confirma. Rearme por retorno X positivo y .95s mínimo, fallback 1.55s; sin quietud absoluta obligatoria. Mismos parámetros para ambos pies.
- Salto: UP débil bilateral .12–<.50g con separación <75ms, subida relativa Z>.60g bilateral dentro de 110ms con gyro y dominancia Z, después Z<-.48g bilateral dentro de 130ms, ventanas de evidencia .50/.18s, cooldown .85s. Se confirma en fase posterior al impulso (no en aterrizaje fuerte; no par UP solo). La fase biomecánica exacta requiere referencia externa; no se cambia detector histórico DASH ni firmware. Retardo de confirmación variable, revisar respuesta ante obstáculos.
- Marcha/trote: UP fuertes de perfil, tres candidatos alternados con separaciones .19–.80s. Tolera un posible UP omitido si mismo pie reaparece .58–1.15s con marcha ya establecida; no genera velocidad variable. Ventana breve de exclusión tras gestos evita contar aterrizajes/acompañantes como pasos; no hay latch permanente. Parada por 1.15s sin evidencia válida o falta de AXES frescos (.50s), y gate nativo existente; minSpeed fija. No emitir gestos al vencer timeout. Reinicio de sesión requiere nuevos pasos.
- Diagnóstico: snapshot R06 con baseline, perfil, líder, acompañante, pie de estocada, retorno, pasos, pending, último UP; comando y contadores de aceptación/rechazo nativo durante partida (acumulados en ejecución; no certifican animación). Se conservan restricciones físicas/tutorial y límites originales. El laboratorio sigue sin despachar al personaje.

## Perfiles (Settings > BLE > FILTROS)
| Parámetro | EQUILIBRADO (default) | SENSIBLE | ESTABLE |
|---|---:|---:|---:|
| Media Y líder mínima g | .38 | .33 | .43 |
| Relación Y/Z | .68 | .68 | .75 |
| Cooldown lateral s | .72 | .65 | .80 |
| Media -X estocada g | .25 | .20 | .30 |
| UP fuerte de marcha g | .50 | .40 | .60 |
Todos conservan la misma ventana inicial, baseline, confirmación unilateral, fase salto, límites de frescura y tiempos máximos de rearme. No son toggles BMD; firmware permanece 7. Cambio fuera de partida y grabación, reinicia estado, conserva BLE y guarda preferencia PlayerPrefs. R0.6 filtro en CONFIG_SNAPSHOT/CORE/COMMAND. UI reutiliza botones nativos; nueva vista requiere comprobación visual local.

## Reproducción del CSV privado R0.5 (no publicado)
Se reabrió archivo original, SHA256 verificado. Modelo causal en Python/Numpy reprodujo flujo CORE_AXES (7937), CORE_EVENT (336) en orden de filas, decodificando payload hexadecimal con escala firmware y float32; tick por tiempo de procesamiento como aproximación, etiquetas solo al agrupar resultados. No hay compilador .NET local disponible en este entorno. Esta es evaluación retrospectiva del modelo equivalente, no ejecución C# exacta ni APK. Se incorpora modo de replay C# que usa clase activa y decodificador real, verificación archivo, cronología y métricas; ejecución sobre archivo privado queda pendiente, no publicarlo ni subirlo a CI. Sin marcas por repetición, conteos de bloque no equivalen a sensibilidad.
| Bloque | Equilibrado | Sensible | Estable |
|---|---|---|---|
| Reposos/sin etiqueta | 0 | 0 | 0 |
| Caminar | 1 ON/1 OFF | 1/1 | 1/1 |
| Trotar | 1 ON/1 OFF | 1/1 | 1/1 |
| Lateral izquierdo ida/retorno | 10 LEFT/10 RIGHT | 10/10 | 10/10 |
| Lateral derecho ida/retorno | 10 RIGHT/10 LEFT | 10/10 | 10/10 |
| Estocada I | 10 SLIDE | 10 | 9 |
| Estocada D | 9 SLIDE | 10 | 9 |
| Salto | 10 JUMP | 10 | 10 |
Ninguna otra orden en estos bloques en el prototipo. Equilibrado suma 73 comandos (69 gestos discretos y 4 marcha/parada); sensible 74 (70+4), estable 72 (68+4). En sensible el décimo SLIDE D a ~170.44s cae en últimos 1.5s, puede ser ajuste y no repetición real. El primer gesto D podría perderse. No extrapolar sensibilidad/especificidad. Default equilibrado para reducir falsos positivos; sensible si faltan gestos; estable si aparecen falsos positivos. Tiempos ON ~10.98 y 23.69, OFF aprox 19.55 y 33.65s (según tick aproximado, no latencia medida). Mismo CSV ajusta y evalúa: imprescindible nueva muestra independiente y ensayo mixto.

## Pruebas
CI con pruebas históricas preservadas y nuevas aserciones sobre clase activa R0.6 (rearme lateral, acompañante, retorno, saltos repetidos y falsos, estocadas ambos pies con residual, veto contralateral, marcha/ausencia, paso omitido, pérdida AXES, orden, perfiles, candidato sin nuevos datos). Python contratos de integración. No confundir tests host con compilación Unity Android/IL2CPP. CI del código `64ac2e2a54f294025884f608c09dea825db0b154`: [run 46465499603](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46465499603) aprobada (3/3 jobs), 74 pruebas Python, 130 aserciones C# .NET 8 (36 nuevas sobre la clase activa), migración Windows R0.4 con fixtures y compilación Java contra SDK Android. Logs y RCA verificados (job 142012941854). Segundo archivo privado de prueba corta (19.67s, SHA verificado): prototipo Python no emitió comandos con ninguno de los tres perfiles. CI no ejecuta Unity, APK ni replay C# de los CSV privados.

Reproducción opcional en equipo con SDK .NET 8, sin Unity, sin cambiar juego:
```powershell
dotnet run --project tests/MovementReplay/MovementReplay.csproj -- --csv "C:\ruta\archivo.csv" Equilibrado
```
Este comando no es necesario para instalar R0.6; no sube el CSV. Si se usa otra variante, Sensible/Estable.

## Instalación y prueba
Cerrar Unity, git pull --ff-only desde proyecto existente. No repetir script R0.4, no preparar UniBLE otra vez. Verificar Console y Settings > BLE > FILTROS; modo BIOFIT; compilar APK habitual. En Android comprobar BMD7 ambos y 2/2 LISTOS. Probar primero parada/marcha 10s, luego laterales ida/retorno, saltos, estocadas ambas piernas repetidos. Probar movimientos mixtos, pérdida enlace y reanudación, sin intentar validar todos dentro de una etapa tutorial restrictiva. Si un movimiento no responde, comparar [JUEGO] vs [RECHAZADO] en diagnóstico; pasar captura y, si necesario, nuevo CSV de PRUEBAS con perfil seleccionado. Cambiar perfil desde menú fuera de partida sin recompilar. Priorizar EQ, luego SENSIBLE o ESTABLE según síntomas. No prometer que latencia, precisión, jugabilidad o detección física estén resueltas. No fusionar a main.


**Ensayo físico R0.6:** mal funcionamiento con los tres perfiles. R0.7 conserva criterios para auditar en partida; ver [PRACTICE_R07.md](PRACTICE_R07.md).


**R0.8:** motor R08 activo; R06 queda para replay histórico. Ver [CONTROL_R08.md](CONTROL_R08.md).

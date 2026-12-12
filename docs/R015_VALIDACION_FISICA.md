# R0.15 — validación física prospectiva (12/12/2026)

## Estado y metodología

Dos prácticas Android completas de R015, EQ20Hz, FW300 AXREV2/BMD7, ASTRA_HIBRIDO activo y ocho motores registrados. El código exacto local de R015 sigue sin publicarse; este commit es exclusivamente documental. No reinstalar, reflashear, ni repetir prácticas largas por defecto. La evidencia nueva supera el corte host del 11/12. El usuario reporta alimentación por USB-C, interrupciones y montaje portátil pendiente; causalidad eléctrica no demostrada.

Se puntuó la secuencia ordenada de CORE_MOTOR_COMMAND contra expected de PROMPT_START en cada ventana START/END, incluidos movimientos negativos; no se contabilizó recenter ni se confundieron propuestas con aceptación. Exclusión limpia: cualquier solapamiento con PRACTICE_PAUSE/RESUME o SESSION BLOCKED/READY. 23 de 324 excluidas; se conserva también el total. No hay referencia externa de ejecución ni de latencia, ambas sesiones del mismo participante, sin independencia poblacional. La selección FUSION/FILTRO2 era previa; los sondeos nuevos son retrospectivos.

## Integridad, continuidad y transporte

| Indicador | Sesión 221056 | Sesión 222737 |
|---|---:|---:|
| Bytes | 70348455 | 71137784 |
| Filas | 196070 | 197147 |
| Consignas completas |162/162|162/162|
| Limpias |150|151|
| Pausas |14|10|
| Duración pausas s |21.397714|38.705400|
| Intervalos BLOCKED |33|23|
| Duración BLOCKED s |4.321119|26.468831|
| BLE_AXES I/D |17498/17480|17626/17444|
| CORE_AXES I/D |17439/17461|17328/17341|
| Procesadas/recibidas |99.78%|98.86%|
| COMMAND aceptados/total activo |169/178|183/186|
| Edad CORE P50/P95/P99 ms |50.84/96.30/131.50|50.28/91.18/121.50|
| Cola P50/P95/P99 ms |17.80/33.85/37.60|17.69/33.85/37.40|
| CORE_R14_PERF mean_ms P50/P95/P99 |0.68/1.22/1.49|0.68/1.29/1.73|
| Aceptación→pose interna P50/P95/P99 ms |5.33/38.36/41.93|4.85/38.36/43.99|

Total 393217 filas; hashes internos válidos en ambos; SHA256 de bytes completos sesión 1 c7fcb7c151abca83b6ebfa1d813cf7d02223f8052b96a6d9bcff6bd3a23e36b2 y sesión 2 4f3c715846d918aeb7d9b84c5cf9935c3f0e594074893bc4ab6e0066a41eeace. Ambos finalizaron normalmente pese a pausas. Máxima pausa segunda 19.532s. No sumar duraciones PAUSE y BLOCKED (solapamiento). Cuatro intentos COMMAND del activo en pausas, todos rechazados; cero aceptados durante pausas. 21/16 propuestas de los ocho motores durante pausa y cero dentro de intervalos SESSION BLOCKED; no afirmar silencio total ni validación completa de emergencia Android. No se hizo prueba controlada de cierre forzado, recuperación de parcial ni falta de disco. Procesamiento de muestras recibidas no equivale a pérdida de radio total. Aceptación cruda incluye LANE_LIMIT, no estimador de aceptación de comandos válidos.

## Comparación de ocho motores

| Motor | S1 /150 | S2 /151 | Limpias /301 | Todas /324 | Extras limpias | Faltantes limpios | JUMP extra |
|---|---:|---:|---:|---:|---:|---:|---:|
| R15_FILTRO2 |117|133|250|265|23|36|0|
| R15_FUSION |111|134|245|264|24|42|0|
| R14_MULTIRATE |108|134|242|258|24|45|0|
| R14_INERCIAL |109|132|241|259|36|40|0|
| ASTRA_HIBRIDO |105|129|234|249|36|47|0|
| R14_INTEGRAL |105|129|234|249|36|47|0|
| R12_ARBITRO |105|124|229|244|41|50|1|
| R14_FASES |85|101|186|201|12|122|0|

FILTRO2 83.06%, FUSION 81.40%, MULTIRATE 80.40%. FUSION y MULTIRATE 88.74% en segunda sesión. FILTRO2 gana 20 pares y pierde 15 frente a FUSION (primera 16/10; segunda 4/5). p descriptivo binomial 0.49956; no acredita independencia. No hay ganador universal. En movimientos tradicionales limpios de ambas: FILTRO2 y FUSION 125/141; segunda FUSION68/72 (94.44%), MULTIRATE/INERCIAL67, FILTRO2 66, ASTRA/INTEGRAL65, R12 60, FASES45. No extrapolar 94.44% al protocolo completo.

| Familia exacta | R12 | ASTRA | FASES | INERCIAL | MULTIRATE | INTEGRAL | FILTRO2 | FUSION | n |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Salto limpio |51|54|55|54|54|54|55|55|56|
| Lateral completo |42|42|24|47|46|42|49|47|62|
| Estocada |48|50|19|50|51|50|51|53|62|
| Salida aislada |20|20|20|21|20|20|22|19|27|
| Retorno aislado |22|22|14|23|24|22|26|22|32|
| Combo |6|6|10|6|6|6|5|7|18|
| Negativo sin órdenes |40|40|44|40|41|40|42|42|44|

FILTRO2/FUSION 56/56 saltos presentes, 55/56 limpios cada uno; interferencia LEFT ~35ms antes de JUMP en cada caso (distintas consignas). MULTIRATE 55/56 presentes. Direcciones iniciales FILTRO2 57/62, FUSION y MULTIRATE 55/62. Estocada D/I: FILTRO2 31/31 y20/31; FUSION30/31 y23/31. Combos y retorno lento persisten como limitaciones; no ocultar fallos ni imponer alternancia. Negativos FILTRO2/FUSION 42/44, hay órdenes durante marcha/trote. En combos FASES10/18 no compensa su baja concordancia global. No hay evidencia suficiente para promoverlo.

## Latencia y calidad física

174 consignas activas exactas comunes a los cuatro motores con proxy onset_to_now_ms. Mediana/P95 (ms): FUSION611.175/943.943; ASTRA613.965/935.423; FILTRO2 660.425/972.974; MULTIRATE677.375/981.337. Diferencia pareada FILTRO2 menos FUSION: salto36.45ms (51 pares), estocada28.61 (49), lateral0.275 (36), retorno0.220 (19), salida0.225 (16), combo0.720 (3). No es motion-to-photon, y pose solo se observó con ASTRA activo. Despacho activo mediano ~0.24–0.26ms. Coste paralelo registrado bajo, no prueba de CPU total ni FPS. P95 objetivo 250ms no alcanzado; no declarar baja latencia validada. Retardo de grupo de Butterworth2/4 ya documentado en R015_VALIDACION_HOST; no atribuir toda latencia al filtro.

Residual CORE_AXES con gyro_norm_dps <20, no inmovilidad demostrada: P95 I/D 1.56/1.25g primera y 0.45/1.33g segunda. Fuerza específica reconstruida P95 ~1.01–1.02g. Compatible con errores de marco, no demuestra causa. Mejorar montaje, batería y calibración; no prometer eliminación de residuos ni desconexiones. No aumentar frecuencia por ahora.

## Sondeo de combinaciones de comandos

Diez variantes causales de selección LEFT/RIGHT y JUMP/SLIDE sobre comandos ya registrados, veto 300ms y reinicio ante BLOCKED. Paridad secuencial FUSION 324/324. No replay integrado C#, no simula bucle cerrado ni latencia real. Resultados limpios:
| Laterales | Salto/estocada | S1 | S2 | Total /301 |
|---|---|---:|---:|---:|
| ASTRA | ASTRA |105|129|234|
| ASTRA | FILTRO2 |107|129|236|
| FASES | ASTRA |92|124|216|
| FASES | FILTRO2 |93|123|216|
| INERCIAL | ASTRA |108|133|241|
| INERCIAL | FILTRO2 |109|133|242|
| MULTIRATE | ASTRA (FUSION) |111|134|245|
| MULTIRATE | FILTRO2 |112|134|246|
| FILTRO2 | ASTRA |116|133|249|
| FILTRO2 | FILTRO2 |117|133|250|

FILTRO2 original 250/301. Ninguna mezcla nueva justifica otra APK. Comparación retrospectiva, no promueve nuevo motor.

## Decisión y siguiente etapa

- R15_FUSION motor principal provisional para juego (EQ20Hz): equilibrio precisión/latencia y 68/72 tradicionales en última sesión, mejor replay anterior 652/731. R15_FILTRO2 alternativa (250/301 prospectivas, mejor lateral/retorno). MULTIRATE referencia técnica y dependencia de FUSION; ASTRA también dependencia interna imprescindible. Preservar los ocho motores, pruebas y fuentes; no eliminar dependencias ni cambiar runtime aún. No combinar órdenes de varios motores directamente.
- La APK R015 existente permite seleccionar FUSION sin recompilar. ASTRA fue activo en las dos prácticas; la jugabilidad real con FUSION activo aún no confirmada. Probar juego libre breve con trackers portátiles estables; no exigir otra PRACTICE de 14min por defecto. No repetir 50Hz. Terminar carcasas, batería, sujeción y calibración.
- Iniciar diseño de gameplay en paralelo: tres carriles, obstáculos individuales, distancia/velocidad con ventana de reacción suficiente; evitar combos rápidos obligatorios hasta validar. Mantener avance automático, lógica nativa, gate, recentrado solo PRACTICE, guardado y registros. No usar carril/consigna para clasificación; no forzar retornos. Ajustar dificultad mediante nivel y ritmo, no falsear precisión biomecánica.
- Antes de editar o simplificar el runtime: recuperar checkpoint exacto local R015, comparar hashes/diff, excluir vendor, CSV, APK y privados. Agrupar cambios de gameplay y eventual optimización demostrada en un único lote reversible; no crear R016 por hipótesis aislada. Cerrar seguridad Android pendiente con pruebas breves, especialmente cierre/recuperación. Validación con otros usuarios/montajes antes de promesa comercial.
- Criterios de aceptación anteriores conservados: 95% global, 90% lateral por dirección, 95% estocadas, 98% saltos limpios, P95 proxy250ms, procesamiento >=99.5%, aceptación válida >=99%, sin falsos/duplicaciones injustificados. No se han alcanzado todos. Los resultados son concordancia con consignas, no exactitud biomecánica poblacional.

## Evidencia y reproducibilidad

Paquete privado BIOFIT_R015_ANALISIS_FISICO_20261212.zip (61743 bytes, SHA256 52468d32a6e8ceb45d95872be232c566faae22a8c0e6044a36a1a4dbd1edceea): analizar.py, comparar.py, resultados.txt, comparacion.txt, segmentos.csv, sondeo_fusion.csv, LEEME.md. Python con pandas/numpy/scipy; BIOFIT_INPUT_DIR apunta a originales, ejecutar analizar.py y luego comparar.py. Los TXT son ejecuciones originales; rutas portables preparadas después. Conservar privadamente originales y derivados por consigna; no publicar CSV, identificadores, logs ni vendor. No se modificó código/firmware/Unity ni se ejecutó nueva compilación o replay C# para este análisis. Las pruebas host anteriores siguen documentadas separadamente.

Referencias: Dehghani et al. (2019), https://doi.org/10.3390/s19225026 ; documentación SciPy https://docs.scipy.org/doc/scipy/reference/generated/scipy.signal.group_delay.html . Ver R015_VALIDACION_HOST.md para fundamentos y resultados previos.

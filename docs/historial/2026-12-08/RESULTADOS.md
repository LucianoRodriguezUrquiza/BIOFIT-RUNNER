# Resultados y evidencia de decisiones

## 20 / 50 / 100 Hz y diagnóstico
DIAG2 corto: 20 y 50Hz válidos (20 ~19.9; 50 ~50Hz; AXREF ~20), sin incremento notify errors en esos ensayos; 100Hz bloqueado antes de iniciar stream, MTU23 insuficiente AXPAIR. No tasa real 100 medida. DIAG2 telemetría IMU0 en 20 no prueba IMU detenida. Comparativa LAB20 307.30s 64.884 filas, PRACTICE20 307.07s 66.005; LAB50 270.61s 138.122, PRACTICE50 309.72s 160.505. 429.516 filas, 82.371 RAW_AXES, 22.969 AXREF. KH 45/50 vs44/50 exactos, personaje 43/50 vs41/50; 39 ambos exactos, 6 solo20, 5 solo50. Frecuencias efectivas ~19.85 y ~49.9. LAB50 6 pérdidas READY total3.914s, notify errors incrementos I94 D58, más descartes edad; causa RF no aislada. No ventaja suficiente de 50. LAB lunge confusión cadencia/cables; no comparar como reps exactas sin referencia.

## R010 vivo (05/12)
85.275 filas, 16.220 RAW_AXES, 688 eventos FW, 70 consignas, integridad y cierre normal. KH-E seleccionado. Exactas KH57, E58, P57, F58 /70, personaje54/70. E principal54/60; salto11/12 presente (10 exactos), lateral I10/12 y D7/12 exactos, estocada I9/12 D12/12. Reposo10/10. 81 propuestas E, 68 aceptadas, 13 RIGHT LANE_LIMIT. Consignas 20/23/52/57 RIGHT→RIGHT; consigna54 P falso JUMP, no despachado. E/F iguales. Pares fuertes 75→120ms admiten 10→12/12 saltos, 0/58 otras; cuatro oportunidades anticipación mediana ~418ms y salto38 recuperable. Tres prácticas históricas 23→25/26 con par, 0/144 ajenas; sondeo no replay. Débil .12/.12 20/58 otras. C86 JUMP>=.70 en36/48 laterales/estocadas. Residuo AXES .693g I en reposo58. BLE 19.87/19.84, sin huecos ni errores nuevos, despacho med .203ms. 

## R011 replay histórico (3 prácticas, 170 prompts)
KH 143/170, E143, P140, F143; E2 139, P2 141, F2 139. 20Hz solamente 120 consignas: KH102, E103, E2/P2 104, F2 102. P2 18/19 saltos, 30/38 laterales exactos, 33/38 slides exactos, 0 falsos saltos/duplicados a 20Hz. En R010 70 prompts reprocesados, nuevos 12/12 saltos presentes vs KH10/12, adelanto mediano 183.1ms respecto KH. No latencia física. Global 50Hz+gait empeora exactitud; P2 107/130 gestos objetivo vs KH105. KH reconstruido coincide 167/170 con histórico; tiempos de frame aproximados. R011 pruebas local: 851 contador principal +36 específicas; no sumar como garantía Android.

## R011 primera prueba física fallida 08/12
59.463 filas, 70/70, RAW_AXES16.321; 16.318 AXES +400 eventos elegibles, cero CORE_AXES, cero comandos. KH-E2 activo. 882.768ms desfase mediano en siete marcadores; modelo temporal reproduce descarte total con umbral .25s, no demostración de persistencia continua ni causa de deriva. Bluetooth estable, ambos XYZ OK; 48 recentrados NOT_NEEDED porque nunca se movió. Datos útiles: conservar y reprocesar.

## R0111 replay de esa sesión nueva (independiente del ajuste R011)
117 Python aprobadas/118 (JDK omitido); 851 assertions C# contador principal y tests R0111 específicos positivos/negativos883ms, +30s, stale/future, pausa y referencia bilateral. Relay ENQ/DEQ16718; REF_I8163, REF_D8151, EVENT400, OLD_EPOCH4, STALE/FUTURE/INVALID/CORE_REJECTED/CLEARED/OVERFLOW0, AGE_MAX216.6ms, CORE_READY true. Replay aproximado por paquete, no frame exacto. No comandos vivos de referencia.

|Motor|Exactas /70|Activas exactas /60|Saltos presentes /12|Falsos JUMP|Lateral dirección /24|Lateral exacto /24|Slide exacto /24|
|---|---:|---:|---:|---:|---:|---:|---:|
|KH|66|56|12|0|24|21|23|
|E|62|52|12|4|20|17|23|
|P|66|56|12|0|24|21|23|
|F|63|53|12|3|21|18|23|
|E2|62|52|12|4|20|17|23|
|P2|67|57|12|0|24|21|24|
|F2|67|57|12|0|24|21|24|

Todos reposo10/10 y 0 saltos duplicados; P2/F2 misma secuencia, tres retornos/órdenes extra (7,52,57), acción principal60/60. Mediana adelanto0ms; P2/F2 solo55 adelanta434.5ms, P antiguo adelanta cuatro (12=631.5,43=633.8,55=434.3,63=502.8ms) sin falsos saltos en esta sesión, pero P tuvo falsos en otros datos. No concluir que P2 mejor en latencia en todas las condiciones.

## R0111 física 08/12 — última sesión
85.771 filas, 70/70, 400.015714s, 16.160 CORE_AXES, 410 CORE_EVENT, 339 propuestas, 85 comandos (83 aceptados: RIGHT27 LEFT23 SLIDE21 JUMP12, 2 RIGHT rechazados), KH-P2 EQ 20Hz FW300/BMD7. SHA contenido 75845c9a371b899a786899b303f684e2224eb13fea3ffa52977f0924bd042aa3. Todos motores KH62/E2 61/P2 62/F2 62 exactas; personaje62/70 vs54/70 R010 (sesiones distintas). P2/F2 55/60 principal, 12/12 saltos, lateral I10/12 D12/12 presente, secuencia I10/12 D11/12, slide I10/12 D11/12, reposo10/10; dos saltos con lateral extra (26 RIGHT,38 LEFT); E2 falso salto lateral39 por LIFT+contexto. Laterales: 9 solo RIGHT, 44 solo RIGHT (esperado LEFT RIGHT), 62 RIGHT RIGHT (esperado LEFT RIGHT). Estocadas30 D→RIGHT LEFT,31 I→RIGHT RIGHT,34 I ninguna; cuatro motores iguales. Recentrado48 checks, 42 NOT_NEEDED, 6 CENTERED (3 inicio/3 final), no se cuenta como detección. 
Salto P2: 11 fuertes, 1 ruta temprana (63 adelanta ~462ms vs KH), 8 pares decisivos con >=2g compatibles con impacto. Primer UP alineado→JUMP aceptado med773.5ms, 9/12 >700ms, solo63 ~100.4ms; no verdad de despegue. Recepción paquete decisivo→comando med9.4ms para saltos. Despacho general med.223ms, recepción→resultado16.95ms, alineado→resultado52.53ms. Sondeo fuerte 75/100/120 todos12/12 y0/58;150 2/58;200 5/58;300 7/58. Débil .12/.12 6 oportunidades tempranas adicionales,14/58 ajenas; moderado .20/.35 no aporta. C86 JUMP>=.70 en32/48 otras acciones (I lateral10,D11,I slide9,D2). No ampliar ventana ni bajar umbral indiscriminadamente.
BLE 19.86/19.84, huecos0, nuevos notify errors0; CORE age P95 I87.2 D100.2ms, queue P95 I33.3 D33.6ms. 3 READY losses consigna45 total~569ms; recuperó sin reconexión y slide ya reconocido. Relay STALE/FUTURE/INVALID/CORE_REJECTED/OVERFLOW0 al final, CORE_READY true; hay descartes época/cola por transiciones, no pérdidas masivas. 272 otros eventos FW no UP/LIFT, no pérdidas radio. Reposos I residuos~.21-.25g intermitentes, D bajo. No atribuirlos a causa determinada.
Conclusión: infraestructura y recentrado validados en esta sesión; reconocimiento parcial, salto tardío principal pendiente. No nuevo replay de esta última sesión aún: métricas proceden de registros vivos y sondeos. No certificar 95% poblacional ni latencia física absoluta.

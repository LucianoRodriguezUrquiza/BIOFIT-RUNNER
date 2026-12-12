**12/12/2026 — Corte vigente: R0.15 validada físicamente en dos prácticas completas.** [Auditoría física R015](R015_VALIDACION_FISICA.md). 324 consignas, 301 sin bloqueos: FILTRO2 250/301, FUSION 245/301; FUSION 68/72 tradicionales última sesión, 56/56 saltos presentes y55/56 limpios conjunto, sin JUMP extra. FUSION principal provisional EQ20Hz, FILTRO2 alternativa; MULTIRATE y ASTRA dependencias/referencias. APK R015 ya instalada y usada con ASTRA activo. No recompilar, reinstalar, reflashear ni repetir PRACTICE larga por defecto. Priorizar montaje portátil y juego libre breve con FUSION; avanzar diseño de gameplay. Seguridad de pausa/fin comprobada en estas sesiones, cierre forzado/recuperación pendiente. Latencia y combos/estocada izquierda pendientes; no declarar producto definitivo. Checkpoint fuente exacto local aún pendiente. Los apartados del 11/12 y anteriores se conservan como historial; sus pasos de compilación y práctica ya no son instrucciones vigentes.

# R0.15 — validación host y continuidad (11/12/2026)

**Estado vigente:** R0.15 aplicado en el proyecto Unity local, regresiones host y replay de ocho motores superados. Pendiente compilar APK, instalar sobre R0.14 conservando datos y validar seguridad en Android. La última evidencia física corresponde a R0.14, no R0.15. Este commit publica documentación, no el checkpoint exacto de fuentes runtime local. No ejecutar git pull/reset/clean/switch ni reinstalar paquetes para alcanzar R0.15; preservar las modificaciones locales y respaldos.

## 1. Evidencia privada y procedimiento

- Paquete válido: BIOFIT_RUNNER_R015_candidato_corregido.zip, 57 miembros, CRC correcto, SHA-256 fe180a5f7cf01529f458caa2e28df358c430e54498dc3610f069dbf9f9ffaa70. Incluye instalador Aplicar-R015.py, Ejecutar-R015.ps1, LEEME, estudios, contratos y diez trazas privadas.
- Primer intento RESULTADOS_R015.zip: preflight fallido, sin escritura de fuentes. El ancla de pausa omitía la llamada DIAG2 TraceBleEvent(value?"APP_PAUSE":"APP_RESUME"). Paquete corregido conserva la llamada y los hashes de R014, agrupa errores de transformación y añade regresión. No usar R0141 ni candidato inicial.
- RESULTADOS_R015(1).zip: CRC correcto, 11 miembros (transcripción + diez CSV de comandos), SHA-256 c6bd146c36f193f084bbf95a5dad263ae9cc0a400b1e7bfebdddd84fb0d98e24. Preflight OK, aplicación respaldada, git diff --check, Python 129 pruebas: 128 OK y una omitida por JDK. C# reporta 866 assertions en el contador principal más contratos específicos; no sumarlos como contadores independientes. VERIFICACIONES SUPERADAS.
- Respaldo local: BIOFIT_R015_backup_20261211_224517_284852 en Documentos. No reaplicar. Para repetir host sin modificar fuentes usar Ejecutar-R015.ps1 -ValidateOnly. Rollback: cerrar Unity, desde raíz del proyecto python -X utf8 -B RUTA/Aplicar-R015.py --rollback RUTA_DEL_BACKUP_R015; verifica hashes y evita pisar modificaciones ajenas. No borra datos Android ni revierte APK instalada.
- Conservar los paquetes, resultados, CSV originales, manifiestos y fuentes locales; no publicar trazas crudas, MAC, logs personales, activos vendor ni archivos de grabación. El paquete contiene evidencia privada, no es una release pública.

## 2. Evidencia física R0.14 del 11/12/2026

FW300, EQ, ASTRA HIBRIDO activo en las dos prácticas principales; seis motores en paralelo. Protocolo 162 consignas, 851 s (14:11). CSV 20 Hz: 157248 filas, 148 iniciadas, 147 completas; 137 puntuables sin bloqueos. Terminación CORE_NOT_READY_3S: tobillo derecho sin AXES nuevas durante aproximadamente 3.26 s, GATT todavía OK. No prueba causa eléctrica. CSV 50 Hz: 448176 filas, 162 completas, PRACTICE_COMPLETE, recuperado desde historial privado tras cierre aparente del juego; 137 puntuables. SHA interno correcto en ambos. No repetir las sesiones por la aparente pérdida. Otros CSV piloto: conservar aparte; duplicados por SHA no cuentan como nuevas sesiones.

| Motor | 20 Hz vivo /137 | 50 Hz vivo /137 | Comunes 20 /116 | Comunes 50 /116 |
|---|---:|---:|---:|---:|
| R12 ARBITRO |113|99|98|86|
| ASTRA HIBRIDO |115|100|100|87|
| R14 FASES |118|88|103|74|
| R14 INERCIAL |117|105|102|91|
| R14 MULTIRATE |126|109|109|96|
| R14 INTEGRAL |115|100|100|87|

MULTIRATE vivo 65/68 tradicionales limpios a 20 Hz, 70/75 incluyendo bloqueos; 55/65 tradicionales limpios a 50 Hz. Laterales completos 27/31 y 19/28; dirección inicial 30/31 y 24/28. ASTRA estocadas 29/30 y 27/29. FASES rápido pero asimetría estocadas izquierda 16/30 vs derecha 29/29. Retornos lentos y combos siguen difíciles. R12 4 falsos JUMP en total; los otros cinco 0 en consignas evaluables. Mejor respuesta retrospectiva disponible entre motores 134/137 y 126/137, no un clasificador causal validado.

Transporte: 20 Hz AXES recibidas I/D 14319/14234, procesadas 14252/14224 (99.73% global), huecos de secuencia 0/0. 50 Hz 42734/42856 recibidas según recuento de análisis, 42097/42241 procesadas (98.54%), huecos 127/5; además AXREF 33888. Tiempo bloqueado 3.74 s (14 intervalos) y 16.61 s (55); 10 y 25 consignas completas afectadas. No atribuir todos los intervalos a desconexión GATT. Coste mediano de procesamiento paralelo 0.617 y 1.973 ms, P95 1.136 y 2.686 ms; no mide CPU/memoria total. Sin desbordamientos registrados.

Inicio inercial estimado → primera propuesta, medianas ms 20/50: R12 649/582.3, ASTRA 650.7/594.4, FASES 441.2/416.1, INERCIAL 644.7/593.7, MULTIRATE 710.8/693.9, INTEGRAL 655.4/596.8. ASTRA propuesta→aceptación 0.27/0.28 ms, aceptación→pose interna 4.21/7.10 ms; P95 inicio→pose 1830.52/2668.35 ms. No sumar medianas de conjuntos diferentes ni interpretarlas como motion-to-photon o latencia computacional pura.

Residual bajo gyro <20 dps P95 I/D 1.182/.520 g a 20 Hz y 1.259/.699 a 50 Hz; magnitud reconstruida aproximadamente 1g. No prueba inmovilidad ni causa de firmware. Diferencias de orientación inicial, fatiga, filtrado, AXREF y carga BLE confunden la comparación de frecuencia. Conclusión operacional: preferir configuración actual 20 Hz; no concluir que 20 Hz sea intrínsecamente superior. No solicitar nueva práctica 50 Hz por ahora.

## 3. R0.15 — arquitectura y decisiones

Conserva FW300, montaje, BLE, mecánicas originales, CSV de 22 columnas y las seis referencias R014. Ocho opciones: 0 R12_ARBITRO, 1 ASTRA_HIBRIDO, 2 R14_FASES, 3 R14_INERCIAL, 4 R14_MULTIRATE, 5 R14_INTEGRAL, 6 R15_FILTRO2, 7 R15_FUSION. Durante captura se evalúan en paralelo, solo activo despacha; fuera se calculan dependencias necesarias y referencia. ASTRA valor conservador inicial, selección física próxima FUSION/EQ/20 Hz.

FILTRO2: Butterworth causal orden 2, fc6 Hz sobre referencia 20 Hz (AXES en 20, AXREF en 50/100). MULTIRATE orden 4 preservado. Retardo de grupo a 3 Hz 36.1 frente a 63.8 ms; a 5 Hz 61.4 frente a 130.5 ms; atenuación a 8 Hz -14.15 frente a -27.97 dB. Estudio 28476 muestras, no identifica ruido verdadero ni demuestra por sí solo latencia de clasificación.

FUSION: LEFT/RIGHT desde MULTIRATE, JUMP/SLIDE desde ASTRA. Veto no-JUMP durante 300 ms tras JUMP y laterales durante 300 ms tras SLIDE; no espera previa, no alterna automáticamente, no usa etiquetas ni carriles. Reinicio de estado al invalidar sesión. Puede perder combos rápidos; conservar fuentes separadas. FASES no se integra directamente por falta de generalización. Sondeo de 190 estrategias causales de comandos, selección histórica 414/457 frente a 408/457, simulación nueva 129/137 y 110/137 frente a 126/137 y 109/137. Selección repetida dejando una sesión fuera: 388/457. Todos los datos son de un participante y conocidos en desarrollo; no validación prospectiva ciega.

## 4. Replay C# integrado R015

Diez trazas, 7 históricas + representación pareada de sesión02 (08) + 2 nuevas. Se puntúan 731 consignas: 457 históricas, 137 + 137 nuevas; excluir traza08 del agregado y consignas 73–75 de sesión06 por cable. No son 731 observaciones independientes. Se recalculó exactitud de secuencia dentro de ventanas S/X a partir de los CSV. Los replays nuevos reconstruyen ticks de Unity aproximadamente, por eso pueden diferir de datos vivos; no inferir latencia absoluta.

| Motor | Histórico /457 | 20 Hz /137 | 50 Hz /137 | Total /731 |
|---|---:|---:|---:|---:|
| R12 ARBITRO |396|112|100|608|
| ASTRA HIBRIDO |400|114|102|616|
| R14 FASES |406|118|88|612|
| R14 INERCIAL |401|116|105|622|
| R14 MULTIRATE |408|126|108|642|
| R14 INTEGRAL |399|114|102|615|
| R15 FILTRO2 |411|127|108|646|
| R15 FUSION |414|129|109|652|

FUSION 89.19% acumulado, FILTRO2 88.37%, MULTIRATE 87.82%. Balance pareado vs MULTIRATE: FUSION 18 ganancias/8 pérdidas (+10); FILTRO2 32/28 (+4). Traza08 separada: R12/ASTRA/FASES/INERCIAL/MULTIRATE/INTEGRAL/FILTRO2/FUSION 39/39/37/43/46/39/46/46 de50.

Replay nuevos: ARBITER_PARITY exacta en 08,09,10 (53,152,176 comandos). Paridad aproximada 09 R12/ASTRA/FASES/INERCIAL/MULTIRATE/INTEGRAL 136/136/137/135/137/136 de137; 10 132/133/137/133/136/133. 09 ENQ=DEQ=29305, 10=118858; contadores OLD_EPOCH/STALE/FUTURE/INVALID/CLEARED/OVERFLOW/CORE_REJECTED cero en ambas. No equivale a transporte real.

| Métrica replay20 | MULTIRATE | FILTRO2 | FUSION |
|---|---:|---:|---:|
| Exactas |126/137|127/137|129/137|
| Activas exactas |107/118|108/118|110/118|
| Saltos limpios |26/27|27/27|27/27|
| Laterales completos |27/31|27/31|28/31|
| Dirección inicial |30/31|30/31|30/31|
| Estocadas |29/30|29/30|29/30|
| Falsos JUMP / duplicados JUMP |0/0|0/0|0/0|

Adelantos medianos vs MULTIRATE en movimientos correctos comunes, histórico/20/50: FILTRO2 salto 32.9/50.8/34.8 ms; FUSION salto 100.5/119.7/94.9 ms, estocada 35.1/32.9/89.4 ms. Lateral mediana sin mejora a 20. Diferencias relativas de comando, no inicio corporal. 50 Hz FUSION 109/137, 25/27 saltos presentes, 18/28 laterales exactos, 27/29 estocadas, 0 falsos/duplicados JUMP.

## 5. Seguridad de adquisición y contratos

Se elimina cancelación de PRACTICE por 3 s sin core y timeout inicial de 120 s. Pausa por falta de frescura bilateral o segundo plano, conserva tiempo restante y misma consigna, bloquea despacho, continúa adquisición y reconexión existente. Reanuda tras 1 s continuo de comunicación válida y partida activa. Registra intervalos y excluye consignas atravesadas por pausa en métricas limpias. Si gesto ya ejecutado no repetir automáticamente; si no, completar al recuperar. No reanuda proceso Android eliminado.

Escritura incremental durable ~1 s preexistente conservada. Al terminar o SALIR, bloquear órdenes, drenar cola, cerrar y verificar CSV privado antes de salir al menú (espera intento de cierre); iniciar exportación asíncrona a Descargas si cierre válido y Android activo. Original privado conservado; exportación pública puede fallar. LAB selecciona emergencia más reciente si no hay archivo seleccionado; RECUPERAR EMERGENCIA conserva parcial, recupera filas completas LF, marca REC_RECOVERED y recalcula footer; copia exacta si parcial ya válido. No garantizar filas aún en memoria; cierre seguro si disco insuficiente o error de escritura. No desinstalar ni borrar datos.

Contratos de escritorio reportan congelación, reanudación y pausas repetidas, recuperación de filas completas/truncadas, escritura de 3000 filas con SHA, copia exacta de parcial finalizado, causalidad del filtro, rechazo de timestamps inválidos y despacho único con gate para candidatos 6/7. 13 tests de paquete previos; validación C#/Python local superada después del preflight corregido. No confundir con Unity/Android. Instrucciones de protocolo aclaran salida salto lateral habitual, mantener quieto, retorno cómodo salto habitual y lento paso sin salto, suaves menor amplitud; no cambian 162 consignas/851 s.

## 6. Próximo paso, en este orden

1. **No más PowerShell de instalación ni nuevo firmware.** Abrir Unity, BIOFIT RUNNER > 1. Abrir Main > 2. Compilar APK Android. APK en Builds de raíz del proyecto; instalar encima de R014 (mismo identificador com.biofitgame.runner), no desinstalar.
2. Configuración R15 FUSION, EQUILIBRADO, 20 Hz, CORE OK. Smoke test breve, en reposo y sin ejercicio largo: iniciar LAB/PRACTICE; interrumpir derecho >10–20 s, confirmar contador inmóvil/mismo segmento, reconectar, confirmar 1s estable y continuidad; repetir izquierdo. SALIR; comprobar archivo privado completo y exportado. Verificar que no haya comandos durante pausa. Usar captura prescindible para cierre forzado, reingresar y recuperar emergencia, verificar SHA y filas. Probar fin normal antes de exigir práctica extensa. Si falla, preservar evidencia y corregir, no repetir 14 min.
3. Sólo si supera seguridad: una práctica prospectiva EQ20Hz, FUSION activo, ocho motores simultáneos. Conservar CSV original. No repetir 50 Hz hasta resolver transporte. Comparar secuencias, retornos, extras, latencia proxy, costo y estabilidad, no solo porcentaje.
4. Objetivos pendientes: >=95% exactitud global, >=90% laterales, >=95% estocadas, >=98% saltos limpios, 0 falsos/duplicados injustificados, >=99.5% procesamiento, >=99% aceptación válida, P95 <=250ms proxy inercial y grabación segura Android. FUSION 94.16% replay20: global no logrado; laterales 90.32%, estocadas 96.67%, saltos limpios 100% en esa muestra. No afirmar validación de FPS, respuesta pantalla ni robustez física de R015.
5. Pendiente checkpoint fuente exacto: exportar fuentes propias locales, manifiestos y hashes, excluir vendor/datos privados, comparar con GitHub antes de publicar. Esta actualización documental no cambia rama de desarrollo ni fuentes runtime.

## Referencias metodológicas del paquete

- Dehghani et al. (2019), separación de ventanas/sujetos en HAR: https://doi.org/10.3390/s19225026
- SciPy Butterworth y retardo de grupo: https://docs.scipy.org/doc/scipy/reference/generated/scipy.signal.butter.html y https://docs.scipy.org/doc/scipy/reference/generated/scipy.signal.group_delay.html
- Unity persistentDataPath: https://docs.unity.cn/6000.3/Documentation/ScriptReference/Application-persistentDataPath.html
- Android almacenamiento específico: https://developer.android.com/training/data-storage/app-specific

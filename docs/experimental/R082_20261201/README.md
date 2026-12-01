# Evidencia experimental R0.8.2 — 01/12/2026

Fuente: dos CSV originales aportados por el usuario, íntegros SHA-256 del contenido anterior al footer. No publicar series inerciales originales, MAC ni payloads. Tablas derivadas y metodología reutilizable; no contienen las señales completas ni constituyen un dataset independiente de sujetos. Archivos originales privados: BIOFIT_RUNNER_20261201_174006_290833304b1a4256819a739485dff969.csv (LAB), BIOFIT_RUNNER_20261201_173308_299000ba0f2f456b8d0530f4f42a385e.csv (PRACTICE). Base runtime inspeccionada 723f69d917f0cf405f3a1b83f353884603758571. 195299 filas y 28826 RAW_AXES totales. 91 COMMAND de PRACTICE: 87 GAME_ACCEPTED, 4 GAME_REJECTED (3 RIGHT y 1 LEFT, LANE_LIMIT reportado en auditoría previa); las sombras no despachan. La aceptación no mide precisión biomecánica.

## Método reproducible

Leer CSV con separador punto y coma, comment '#' y 22 columnas. Verificar SHA-256 de bytes previos a '# END_BIOFIT sha256='. Agrupar por segment (no únicamente label). Para LAB restringir time_ms >= LABEL_START.time_ms + 2000 y time_ms < LABEL_END.time_ms - 2000; excluir SIN_ETIQUETA de métricas de gesto. Para PRACTICE conservar consignas completas y su orden; no recortar 2s de una consigna de 5s. Tiempos de emisión y etiquetado usan time_ms. CORE_AXES y CORE_EVENT son la entrada admitida por el clasificador activo, no duplicar sombras.

Comandos: extraer primera palabra de COMMAND.decision; en PRACTICE eliminar ADVANCE_ON/OFF solo para comparar secuencias discretas y velocidad, conservarlas para evaluación de marcha. ordered_match: subsecuencia esperada en orden, extras permitidos; accepted_ordered_match: igual restringiendo GAME_ACCEPTED; exact: igualdad de secuencia sin edges de avance. Para REPOSO se exige ausencia de comandos tras excluir edges; evaluar avance residual por separado. No hay ground truth de cada repetición física ni latencia real de despegue. Consignas son intención, no anotación de instante físico.

Cadencia: contar CORE_EVENT de cada pie; para gaps filtrar up_g >= .20, ordenar por segment y aligned_ms, seleccionar diferencias consecutivas entre pies distintos, .19 a .86 s inclusivos; reportar mediana por etiqueta. No equivale a cadencia del cuerpo en gestos no periódicos.

Pares: CORE_EVENT, por segmento y aligned_ms; construir candidatos izquierda/derecha con diferencia absoluta <=75 ms y max/min de UP sobre los umbrales; seleccionar por menor diferencia temporal sin reutilizar eventos. Es retrospectivo, no replay causal ni detección al despegue. Los CSV antiguos R05/R07 se contrastaron con recorte 2s; en R05 el par relajado aparece una vez en lateral derecho, en R07 una vez en trote. Excluir SIN_ETIQUETA de falsos positivos; R07 tiene 20 pares .45/.45 y 22 pares .40/.25 en SIN_ETIQUETA.

Reposo: mediana por segmento/pie de CORE_AXES ax_g/ay_g/az_g y gyro_norm_dps tras recorte 2s. Segmento 9 pie 1 tiene Z -1.353g y gyro 3.485 dps; no asumir sesgo constante, postura o gravedad sin diagnóstico adicional. Los AXES son datos procesados por firmware, no muestras crudas QMI de alta frecuencia.

Ver propuesta en ../../PROPUESTA_R09.md. No cambios de firmware, clasificador o UI en este commit. No subir CSV originales a GitHub sin una decisión explícita sobre publicación de datos personales.

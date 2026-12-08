# Inventario histórico y protección de evidencia

El repositorio es público. Los originales se conservaron en el archivo privado de continuidad BIOFIT_Historico_R0111_PRIVADO_2026-12-08.zip; solicitarlo al desarrollador si no lo adjuntó. No están incluidos en este commit. Contiene nombres descriptivos, mapeo original→archivo y SHA-256 de bytes completos; el footer de los CSV verifica contenido previo al footer. Conservar originales sin editar, no recalcular etiquetas ni reemplazar fuentes con datos derivados.

## Capturas principales (nombres lógicos)
- R0923_DIAG2_20Hz_20261205_022640.csv (98 filas); 50Hz_022803 (108); 100Hz_022943 (106, negociación bloqueada).
- DIAG2 históricos 004653 (694 filas), 021148 (114), 021400 (100), distinguir intentos de 100 y no inferir tasa real.
- R0923_LAB_20Hz_20261205_170553.csv (64884 filas), PRACTICE_20Hz_165909 (66005), LAB_50Hz_172538 (138122), PRACTICE_50Hz_171339 (160505).
- R010_PRACTICE_20Hz_20261205_215606.csv (85275).
- R011_PRACTICE_20Hz_BLOQUEO_RELOJ_20261208_180422.csv (59463).
- R0111_PRACTICE_20Hz_KHP2_20261208_185813.csv (85771).
- Historial anterior al 04/12: paquete relevo previo, Astra y dos CSV opcionales; no asumir que todos los CSV de estudios anteriores estén disponibles.

## Paquetes y scripts
Preservar DIAG1, DIAG2, analizador MTU HCI, comparativa 20/50/100, análisis XYZ host, análisis pares R010, histórico marcha 20Hz, candidatos R010/R011/R0111 con instaladores, SHA y pruebas, auditorías R010/R0111; trazas privadas dentro de los ZIP; resultados C# R011/R0111, logs de R010 (fallo reloj simulado corregido), resultados Python, capturas y orientación. Archivo R0111 20 miembros incluye reconstructores R010/R011/DIAG2, código .Early y replay. Reconstrucción exige base exacta y anclas; no reaplicar sobre código ya instalado. Preservar corrección local Program.cs que reinicia reloj simulado antes de prueba histórica R07 (evita contaminación R010); no debilitar guardas de producción.
No incluir Geometry Dash .rar en GitHub ni archivo de continuidad: tercero/licencia, no requerido por RUNNER. No publicar vendor Trash Dash. No subir MAC, nombres de máquina, rutas, datos crudos ni trazas sin evaluar privacidad; mantener derivados agregados públicos. Originales disponibles localmente no equivalen a publicación. 

## Verificación del archivo privado
69 archivos fuente, 13 CSV principales con 661.245 filas, hashes completos y footers verificados, ZIP y miembros comprobados. Archivo 47.419.866 bytes; SHA-256 75f1d48baa796be2bd9aa8736784f0f5a816016fac1d7130b282224590e3a143. [Índice de CSV](INDICE_CSV.csv). Los CSV históricos dentro de paquetes previos no se suman a estas 661.245 filas. El ZIP se entrega al desarrollador por separado.

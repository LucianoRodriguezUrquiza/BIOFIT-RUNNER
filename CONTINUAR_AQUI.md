**12/12/2026 — R0.16 candidato de traducción al español (pendiente de aplicación y prueba en Unity).** [Control R016](docs/CONTROL_R016_ES.md). R015 biomecánica en pausa por decisión del usuario hasta montaje portátil; FUSION/FILTRO2 preservados. Prioridad interfaz, niveles y jugabilidad. Paquete privado basado en fuentes locales exportadas, 82 textos, 36 sustituciones C#, 56 ajustes tipográficos; 12/12 tests de instalador y auditoría YAML superados. No se compiló Unity ni APK. Aplicar solo el parche reversible con hashes exactos, verificar visualmente; no reinstalar, reflashear, repetir prácticas ni tocar filtros. La documentación física R015 sigue vigente como evidencia, no como orden de practicar otra vez. El runtime exacto sigue pendiente de checkpoint público verificable.

**12/12/2026 — Corte vigente: R0.15 validada físicamente en dos prácticas completas.** [Auditoría física R015](docs/R015_VALIDACION_FISICA.md). 324 consignas, 301 sin bloqueos: FILTRO2 250/301, FUSION 245/301; FUSION 68/72 tradicionales última sesión, 56/56 saltos presentes y55/56 limpios conjunto, sin JUMP extra. FUSION principal provisional EQ20Hz, FILTRO2 alternativa; MULTIRATE y ASTRA dependencias/referencias. APK R015 ya instalada y usada con ASTRA activo. No recompilar, reinstalar, reflashear ni repetir PRACTICE larga por defecto. Priorizar montaje portátil y juego libre breve con FUSION; avanzar diseño de gameplay. Seguridad de pausa/fin comprobada en estas sesiones, cierre forzado/recuperación pendiente. Latencia y combos/estocada izquierda pendientes; no declarar producto definitivo. Checkpoint fuente exacto local aún pendiente. Los apartados del 11/12 y anteriores se conservan como historial; sus pasos de compilación y práctica ya no son instrucciones vigentes.

# BIOFIT GAME — continuar desde R0.15 (11/12/2026)

**Este es el punto de entrada vigente.** Para continuar en una nueva conversación, leer en orden:

1. [Contexto maestro R0.15](docs/CONTEXTO_MAESTRO_R015.md) — arquitectura, estado exacto, dependencias, decisiones, protocolo, seguridad, inventario y prompt.
2. [Validación host R0.15](docs/R015_VALIDACION_HOST.md) — datos y resultados detallados, errores de instalación, pruebas y próximos pasos.
3. [Validación host R0.14](docs/R014_VALIDACION_HOST.md) y [Control R0.14](docs/CONTROL_R014.md) — referencias técnicas anteriores.

**Estado al corte:** R015 local instalado; Python 128 OK/1 omitida, C# y replay 10 trazas superados. FUSION 652/731, FILTRO2 646/731, MULTIRATE 642/731. Pendiente una APK R015 y prueba de seguridad Android antes de práctica prospectiva EQ20Hz. No reaplicar instalador ni firmware, no repetir 50Hz. GitHub documenta el desarrollo; no contiene el checkpoint completo verificable del runtime local. Los siguientes cortes se conservan como historial, NO como instrucciones actuales.

---

> **11/12/2026 — R0.15 instalado localmente y validado en host:** [R015_VALIDACION_HOST.md](docs/R015_VALIDACION_HOST.md). 128 pruebas Python aprobadas, una omitida; C# y replay 10 trazas superados. FUSION 652/731, FILTRO2 646/731, MULTIRATE 642/731. Próximo: una compilación APK, prueba corta de seguridad con ambos trackers y recuperación antes de práctica prospectiva EQ20Hz. No reinstalar ni reflashear. Código runtime exacto aún no publicado; los apartados previos son históricos.

> **R0.14 supera pruebas host y replay integrado (10/12/2026).** Leer [R014_VALIDACION_HOST.md](docs/R014_VALIDACION_HOST.md). Compilar una APK; ASTRA HIBRIDO activo, seis motores paralelos. Validación Android pendiente.

> **10/12/2026 — R0.14 candidato experimental agrupado.** Leer [CONTROL_R014.md](docs/CONTROL_R014.md) primero. Seis motores, adquisición avanzada y latencia inercial→comando→estado/pose interna; paquete local entregado, replay C# y APK pendientes. Última prueba física sigue siendo R013; no confundir documentación con fuente runtime publicada.

> **Actualización: R0.13 supera compilación y replay host, pendiente APK/práctica.** Leer [R013_VALIDACION_HOST.md](docs/historial/2026-12-08/R013_VALIDACION_HOST.md) antes del corte anterior. INTEGRAL candidato, no versión definitiva.

> **Corte más reciente: R0.12 física y R0.13 candidato (08/12/2026).** Leer primero [R012_R013_CONTINUIDAD.md](docs/historial/2026-12-08/R012_R013_CONTINUIDAD.md). R013 aún pendiente de replay C# y APK; R012 es la última prueba física. Los documentos R0111 siguientes son históricos. No confundir rama documental con fuente instalada.

# BIOFIT GAME — Relevo de continuidad al 8 de diciembre de 2026

**Leer primero.** Este es un archivo histórico y de continuidad, no una nueva especificación ni una release compilable R0.11.1. La rama de desarrollo publicada permanece en R0.9.2.3 (40b8012f407be68986471e2c3fc2b6a5689fa15f); la APK R0.11.1 se construyó y ensayó desde cambios locales aún no publicados al momento de este relevo. No confundir los archivos de este commit documental con la fuente local. Antes de editar, verificar HEAD y recuperar el checkpoint local o los paquetes exactos.

1. [Contexto técnico vigente](docs/historial/2026-12-08/CONTEXTO_MAESTRO.md)
2. [Historial de motores, variantes y decisiones](docs/historial/2026-12-08/MOTORES_Y_DECISIONES.md)
3. [Resultados experimentales y limitaciones](docs/historial/2026-12-08/RESULTADOS.md)
4. [Inventario de evidencia privada y recuperación](docs/historial/2026-12-08/INVENTARIO.md)
5. [Plan de continuidad y criterios de aceptación](docs/historial/2026-12-08/CONTINUACION.md)

La documentación histórica previa (docs/CONTROL_R*, docs/experimental, docs/REGISTRO_AVANCES.md, docs/RELEVO_PROYECTO.md) se preserva. Si contradice este corte en el estado vigente, prevalece la evidencia fechada y el código real. No se publicó ningún CSV crudo, datos de dispositivos, logs personales ni activos de terceros. El archivo privado se conserva aparte; pedirlo al desarrollador si no está disponible.

## Para iniciar otra IA
«Continuá BIOFIT GAME desde esta rama de historial. Leé CONTINUAR_AQUI.md y los cinco documentos enlazados, verificá las fuentes y versiones exactas, y no reconstruyas el proyecto desde cero. La prioridad de RUNNER es reconocimiento temprano de salto y discriminación estocada/lateral, no rehacer BLE. Separá observación, replay, sondeo, hipótesis y validación física. No hagas push ni compilaciones innecesarias; agrupá cambios y verificá regresiones y datos históricos antes de una sola APK. Esperá mi objetivo concreto.»

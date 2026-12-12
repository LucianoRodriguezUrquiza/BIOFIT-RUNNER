**12/12/2026 — Corte vigente: R0.15 validada físicamente en dos prácticas completas.** [Auditoría física R015](R015_VALIDACION_FISICA.md). 324 consignas, 301 sin bloqueos: FILTRO2 250/301, FUSION 245/301; FUSION 68/72 tradicionales última sesión, 56/56 saltos presentes y55/56 limpios conjunto, sin JUMP extra. FUSION principal provisional EQ20Hz, FILTRO2 alternativa; MULTIRATE y ASTRA dependencias/referencias. APK R015 ya instalada y usada con ASTRA activo. No recompilar, reinstalar, reflashear ni repetir PRACTICE larga por defecto. Priorizar montaje portátil y juego libre breve con FUSION; avanzar diseño de gameplay. Seguridad de pausa/fin comprobada en estas sesiones, cierre forzado/recuperación pendiente. Latencia y combos/estocada izquierda pendientes; no declarar producto definitivo. Checkpoint fuente exacto local aún pendiente. Los apartados del 11/12 y anteriores se conservan como historial; sus pasos de compilación y práctica ya no son instrucciones vigentes.

# BIOFIT GAME — punto de relevo R0.15
Corte: 11 de diciembre de 2026, después de la validación host de R015 y antes de compilar su APK.

## 1. Qué es este proyecto y qué no hay que rehacer
BIOFIT GAME es una plataforma de exergaming donde el smartphone actúa como consola. RUNNER es el videojuego de carrera y control corporal actualmente en validación, basado en Unity/Trash Dash. La evolución incluye DASH, otros juegos, controladores manuales, modo pantalla normal/TV y posteriormente VR móvil. Prioridad actual: dos tobillos, movimientos discretos y marcha; no anticipar la integración de muñecas, mandos o VR hasta consolidar el núcleo. Hardware: Waveshare ESP32-S3-LCD-1.47B con IMU QMI8658, BLE; dos trackers para la etapa actual y hasta cuatro en el proyecto global. Android de pruebas: Poco X3. Unity local 6000.3.28f1, proyecto BIOFIT-RUNNER-UNITY. No reinstalar Trash Dash ni alterar las mecánicas originales para corregir un clasificador.

## 2. Estado real: distinguir tres capas
| Capa | Último estado conocido al corte |
|---|---|
| Firmware | FW300 AXREV2/BMD7, no se modificó en R014/R015. |
| Proyecto Unity local | R015 corregido instalado, regresiones Python/C# y replay superados. |
| APK Android | Última versión física documentada R014; R015 todavía no confirmada compilada/instalada. |
| GitHub main | Documentación actualizada; no contiene un checkpoint verificable de todo el runtime R015 local. |
| Rama biofit-runner-movimiento | Base histórica R0923: 40b8012f407be68986471e2c3fc2b6a5689fa15f; comprobar HEAD antes de asumir vigencia. |

No deducir el código instalado de la rama documental. No ejecutar git pull, reset, clean, switch, merge ni reaplicar instaladores sin inspección del árbol y autorización. No desinstalar Android ni borrar datos: el almacenamiento privado contiene grabaciones. No confundir un paquete candidato con una release verificada en teléfono.

## 3. Lectura priorizada
1. [R015_VALIDACION_HOST.md](R015_VALIDACION_HOST.md): evidencia vigente, tablas físicas R014 y replay R015, seguridad, instalación, archivos privados, limitaciones, próximos pasos.
2. [R014_VALIDACION_HOST.md](R014_VALIDACION_HOST.md) y [CONTROL_R014.md](CONTROL_R014.md): algoritmos originales, reglas, parámetros, protocolo, telemetría y contexto histórico.
3. [Historial R012/R013](historial/2026-12-08/R012_R013_CONTINUIDAD.md), [contexto maestro](historial/2026-12-08/CONTEXTO_MAESTRO.md), [motores y decisiones](historial/2026-12-08/MOTORES_Y_DECISIONES.md), [resultados](historial/2026-12-08/RESULTADOS.md), [inventario](historial/2026-12-08/INVENTARIO.md).
4. [REGISTRO_AVANCES.md](REGISTRO_AVANCES.md), [ESTADO_ACTUAL.md](ESTADO_ACTUAL.md), [RELEVO_PROYECTO.md](RELEVO_PROYECTO.md): bitácora longitudinal; los apartados antiguos no son instrucciones actuales. [Método de trabajo](METODO_DE_TRABAJO.md).
5. Para editar código: inspeccionar fuentes locales exactas/manifiestos, no extrapolar a partir del nombre de una versión. Los documentos históricos pueden estar desactualizados.

## 4. Arquitectura y puntos de intervención
Cadena: IMU muestreada internamente a ~224 Hz → firmware (calibración/marco corporal, AXES, UP/LIFT, STATUS; AXREF 20 Hz a tasas altas) → BLE → decodificación, alineación temporal y frescura bilateral → cola/relay → motores de reconocimiento → selección de un único motor para despacho → adapter/hook nativo Unity → personaje. Telemetría LAB paralela, CSV semicolon de 22 campos, cierre SHA-256. Ver CONTROL_R014 para parámetros completos y R015_VALIDACION_HOST para delta. Las rutas publicadas antiguas se encuentran bajo Assets/BIOFIT-RUNNER/Scripts/Motion; la implementación exacta R015 debe obtenerse del proyecto local. Revisar especialmente BiofitRunnerBleDiagnostic, LabCapture, PracticeUi, NativeAdapter, relays/candidatos R014/R015, protocolos y contratos en tests/MovementReplay. No tocar simultáneamente firmware, BLE y biomecánica salvo diagnóstico que lo justifique. La implementación nativa vendor se mantiene local y se modifica mediante los instaladores validados; no publicar assets ajenos.

Ocho motores: 0 R12_ARBITRO, 1 ASTRA_HIBRIDO, 2 R14_FASES, 3 R14_INERCIAL, 4 R14_MULTIRATE, 5 R14_INTEGRAL, 6 R15_FILTRO2, 7 R15_FUSION. Todos evalúan en captura; solamente el activo despacha. Referencias históricas congeladas. FUSION enruta laterales MULTIRATE y salto/estocada ASTRA, con veto causal de 300 ms; FILTRO2 estudia Butterworth de orden 2. FASES rápido, pero menos robusto: no integrarlo indiscriminadamente. No generar retorno opuesto por obligación, ni usar etiquetas, carriles o conocimiento de la consigna para decidir la clase.

## 5. Hallazgos vigentes
- R014 físico: 20 Hz incompleta (147/162 completas), 50 Hz completa (162/162), ambos archivos principales íntegros. No hace falta repetir 50 Hz por la aparente pérdida. 137 consignas puntuables por sesión, 116 comunes sin bloqueo. MULTIRATE 126/137 vs 109/137 en vivo. 20 Hz preferente por estabilidad y concordancia; frecuencia confundida con orientación, fatiga, AXREF, carga y filtrado.
- R015 host: 128 Python OK, 1 skip JDK, C# reporta 866 aserciones del contador principal y contratos nuevos, 10 trazas. 731 consignas puntuadas sin duplicar traza08: FUSION 652, FILTRO2 646, MULTIRATE 642. FUSION replay20 129/137, salto limpio27/27, laterales28/31, estocadas29/30, 0 falsos saltos. Adelanto relativo de salto ~120 ms frente a MULTIRATE en replay20. No hay validación física R015; no declarar 95% logrado ni latencia absoluta validada.
- Riesgos abiertos: estabilidad bilateral (sobre todo a 50 Hz), residuos gravitatorios, retornos lentos, rearme tras salto, combos, latencia P95. R014 cerraba PRACTICE con CORE_NOT_READY_3S; R015 elimina esa expulsión, congela protocolo, mantiene grabación y espera 1s estable. Guardado automático antes de volver al menú, exportación asíncrona y recuperación de parcial: contratos de escritorio aprobados, pendientes Android.
- No asumir que una muestra de baja velocidad angular es inmovilidad; no inferir posición absoluta por integración de IMU. Referencia onset es estimada, pose interna no es imagen en pantalla. No interpretar porcentaje de aciertos en ventanas como tasa de éxito de usuarios independientes: corpus del mismo participante, conocido durante el desarrollo.

## 6. Próxima acción exacta
Si no hay resultados posteriores al corte, no instalar otro paquete ni volver a ejecutar PowerShell de instalación. Abrir Unity → BIOFIT RUNNER → 1. Abrir Main → 2. Compilar APK Android (fecha y hora). Salida: Builds/BIOFIT_RUNNER_yyyyMMdd_HHmmss.apk dentro de raíz del proyecto. Instalar sobre R014 (com.biofitgame.runner). Configurar FUSION, EQUILIBRADO, 20 Hz, CORE OK.

Prueba de seguridad breve en reposo:
- iniciar LAB/PRACTICE, interrumpir un tracker 20s durante consigna, confirmar misma consigna y contador congelado; reconectar y verificar continuación tras estabilidad;
- repetir con el otro, comprobar ausencia de órdenes mientras el gate está cerrado;
- SALIR y comprobar archivo privado verificable, copia Descargas si exportó correctamente;
- captura prescindible para cierre forzado y recuperación de emergencia; comprobar SHA y filas, conservar original;
- verificar finalización automática normal; si falla, registrar evidencia y corregir sin pedir ejercicio largo.
Solo tras superar seguridad: una práctica completa EQ20 Hz con FUSION activo y ocho sombras. No pedir 50 Hz aún. Si el usuario ya realizó alguno de estos pasos, estudiar sus nuevos logs/CSV antes de repetirlo.

Protocolo de práctica: 0–6:15 tradicional (75x5s); 6:15–6:35 descanso; 6:35–8:59 salida/hold/retorno (16 ciclos de tres fases x3s); 8:59–9:19 descanso; 9:19–11:19 amplitud variable (20x6s); 11:19–11:39 descanso; 11:39–12:59 combos (10x8s); 12:59–14:11 negativos (6x12s). Lateral tradicional: pequeño salto hacia lado y otro de retorno; salida separada: solo salir; mantener: quieto; cómodo: retorno habitual con salto; lento: paso lateral sin salto; suave: menor amplitud. Combos en orden, marcha/trote en el lugar. No perseguir errores del personaje; sin cámara obligatoria; asumir montaje/consignas según usuario, marcar incertidumbres. Evitar notificaciones, tensión de cable y fatiga; conservar archivos incluso incompletos.

## 7. Evidencia privada indispensable
La documentación pública es suficiente para retomar decisiones y plan, no para reconstruir/verificar byte a byte código local ni reanalizar señales sin archivos. Mantener disponibles fuera del repo:
- BIOFIT_RUNNER_R015_candidato_corregido.zip (no candidato inicial ni R0141); RESULTADOS_R015(1).zip exitoso y respaldo local/manifiesto. SHA y procedimiento detallados en R015_VALIDACION_HOST.
- R014 candidato, RESULTADOS_R014_FINAL.zip, fix Program.cs y respaldo; R013 y anteriores según inventarios.
- CSV principales R014 20 y 50 Hz (identificadores 232928 y 234247 del 11/12/2026); piloto y duplicados separados, no duplicar observaciones. Si se necesita reanalizar: pedir los originales, no reconstruirlos desde porcentajes.
- Exportación verificable del checkpoint de fuentes propias R015 local, todavía pendiente. Excluir vendor, Library/Temp/Builds, credenciales, datos personales, CSV y archivos privados. Verificar hashes y diff antes de publicar. Nunca pedir acceso remoto ni credenciales por chat.

## 8. Método para continuar
Calidad y robustez antes que rapidez, autonomía con supuestos explícitos. Diagnóstico reproducible, línea base y criterios antes de cambiar, literatura/primarias pertinentes, alternativas causales, validar por sesión, mantener referencias. Separar física, replay C#, simulación Python, análisis matemático y estimaciones. Probar casos límite, regresión, pérdida de enlace, cierre y recuperación, no usar datos de ajuste como prueba independiente. No forzar resultados ni afirmar pruebas no ejecutadas. Agrupar cambios y minimizar instalaciones/compilaciones y ejercicio; no reducir la validación indispensable. Criterios objetivo: >=95% exactitud, >=90% laterales, >=95% estocadas, >=98% saltos limpios, 0 falsos/duplicados injustificados, >=99.5% muestras recibidas procesadas, >=99% aceptación válida, P95 proxy <=250ms y grabación segura. Actualizar documentación después de cada avance con fecha, evidencia, archivos, resultados, limitaciones y próximo paso. No publicar fuentes o datos privados sin autorización.

## 9. Prompt breve para nueva conversación
«Continuá el proyecto BIOFIT GAME / BIOFIT RUNNER desde https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER (main). Leé CONTINUAR_AQUI.md, docs/CONTEXTO_MAESTRO_R015.md y docs/R015_VALIDACION_HOST.md primero, y los documentos históricos pertinentes. El estado al 11/12/2026 es R015 instalado y validado en host; pendiente APK y seguridad Android, salvo que te aporte evidencia posterior. No reconstruyas desde cero, no confundas documentación con código instalado, no repitas prácticas ni compilaciones sin motivo. Conservá los ocho motores, FW300 y evidencia privada. Trabajá con rigor científico, pruebas causales y cambios reversibles. Antes de editar, verificá fuentes y versiones exactas. Mi objetivo concreto ahora es el que te indique a continuación.»

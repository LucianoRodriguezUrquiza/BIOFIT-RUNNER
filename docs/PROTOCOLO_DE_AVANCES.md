# BIOFIT RUNNER — Protocolo obligatorio de avances e informes

**Desde 28/11/2026.** La solicitud del usuario es permanente: **cada paso debe quedar documentado y reportado de forma explícita**, también al retomar el proyecto en una nueva conversación. No es una nueva opción del menú de Unity; es un procedimiento de desarrollo y una comprobación de GitHub Actions.

## Antes de un lote

1. Leer `README.md`, `docs/INICIO_NUEVA_CONVERSACION.md`, `docs/ESTADO_ACTUAL.md` y `docs/REGISTRO_AVANCES.md`; verificar HEAD y rama reales.
2. Definir objetivo, archivos, invariantes, riesgos, alcance de pruebas y estado previo. No repetir instalaciones o pasos ya validados.
3. Mantener el repo **único y público**, la carpeta Unity única, `main` estable y los recursos originales de Trash Dash solo locales.

## Al implementar / al finalizar CADA lote

1. Modificar código propio en la rama activa, con cambios acotados y pruebas disponibles. El asistente publica el commit en GitHub.
2. Añadir una entrada fechada en `docs/REGISTRO_AVANCES.md` que registre **petición, cambios, archivos, commit, errores, pruebas, estado de validación y pendientes**; nunca borrar el historial.
3. Actualizar `docs/ESTADO_ACTUAL.md` para reflejar exactamente lo que **sí funciona**, lo que está **implementado pero sin validar**, y el **próximo paso**.
4. Si hay cambio relevante en arquitectura, método, aceptación o ruta de continuación, actualizar `docs/INICIO_NUEVA_CONVERSACION.md`, `docs/RELEVO_PROYECTO.md` y `README.md`.
5. Inspeccionar pruebas CI y no confundirlas con validación Editor/Android/hardware. Entregar al usuario un **INFORME DE AVANCE** en la respuesta, con código, commit, pruebas, limitaciones y comando PowerShell cuando corresponda.
6. Cuando el usuario pruebe una entrega, **registrar su aceptación o los errores reales** tanto en RCA como en ESTADO_ACTUAL. No dejar la conclusión exclusivamente en el chat.

## Formato fijo: INFORME DE AVANCE

```text
BIOFIT RUNNER — INFORME DE AVANCE
Fecha / lote:
Objetivo:
Implementado:
Archivos modificados:
Repositorio / rama / commit:
Pruebas de CI: éxito | fallo | pendiente / no ejecutadas
Prueba en Unity Editor: validado | parcial | no probado
Prueba de nueva APK Android: validado | no probado
Prueba BLE/IMU física: validado | no probado
Riesgos / pendientes:
Estado real de aceptación:
Próximo paso y comando para el usuario:
```

Se emplean **evidencias específicas**, no palabras vagas. «Usuario confirmó que anda en su mayoría» significa **validación general positiva de Editor con alcance no exhaustivo**; no validar retrospectivamente la APK nueva, sensores o cada pantalla.

## Control visible de GitHub Actions

Se incorpora `tools/check_progress_report.py` al pipeline de CI. Cuando un push/PR cambie `Assets/BIOFIT-RUNNER/`, `tools/`, `tests/` o `.github/workflows/`, el mismo conjunto de cambios debe incluir:
- `docs/REGISTRO_AVANCES.md`
- `docs/ESTADO_ACTUAL.md`

De lo contrario, **la comprobación CI informa un error**. Es un control de presencia/trazabilidad, **no** una verificación de veracidad o calidad del registro. No bloquea por sí solo un push si el repositorio no tiene branch protection. Cambios únicamente documentales están permitidos; aceptaciones explícitas del usuario sí deben actualizar RCA/estado.

## Separación obligatoria de evidencia

| Nivel | Afirmación permitida |
|---|---|
| GitHub publicado | El código existe en la rama/commit verificado |
| CI aprobada | Se cumplieron pruebas estáticas, no necesariamente compilación Unity |
| Unity Editor validado | El usuario probó el juego o cambio en Unity, con el alcance declarado |
| APK Android validada | Hay build e instalación/ejecución real en Android de esa versión |
| BLE/QMI8658 validado | Se probaron trackers y movimientos reales; no inferirlo de un simulador |

**Modo habitual del usuario:** guardar y cerrar Unity; `cd "C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY"; git pull --ff-only`; abrir Unity; menú `BIOFIT RUNNER > 1. Abrir Main (luego Play)`; Play. No más instaladores individuales ni menús 3–6.

**Referencias:** [ESTADO_ACTUAL.md](ESTADO_ACTUAL.md), [REGISTRO_AVANCES.md](REGISTRO_AVANCES.md), [FLUJO_UNICO_PUBLICO.md](FLUJO_UNICO_PUBLICO.md), [INICIO_NUEVA_CONVERSACION.md](INICIO_NUEVA_CONVERSACION.md).
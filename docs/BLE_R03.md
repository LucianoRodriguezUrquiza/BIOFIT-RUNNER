> **Histórico:** R0.4 añade enlace al controlador mediante migración local; ver [CONTROL_CORPORAL_R04.md](CONTROL_CORPORAL_R04.md).
>
# BIOFIT RUNNER — BLE R0.3 (configuración automática y menú nativo)

29/11/2026. Rama biofit-runner-movimiento. R0.2 demostró GATT y FW231 bilateral, AXES recuperados tras reinicio; BMD0 bloqueaba. El firmware [FW231](https://github.com/LucianoRodriguezUrquiza/BIOFIT-GAME-Firmware/tree/58372c5927c75792395a68606ff9f40fd061fc5b) declara BMD RAM-only (reinicio vuelve a 0), D,GET, D,P,mask,token, ACK D,Q,token y aplicación por quietud250ms con expiración10s. No se flashea ni guarda NVS.

## Flujo
- Inicio Android intenta conectar una vez; Unity Editor (target Android) solo permite vista previa UI. Permisos antes de comprobar adaptador. Si Bluetooth apagado, activar y pulsar Buscar y conectar. Conexión por las dos MAC conocidas (editables desconectado), no escaneo general. Reintento reconstruye enlaces de ambos, sin reiniciar juego.
- GATT STATUS/TRANSPORT/EVENT/AXES/CONFIG. Preflight exige identidades por paquetes, FW231 y CAL/EJES fresco bilateral antes de solicitar perfiles. D,GET si 7 aplicado no escribe. Espera solicitud anterior pendiente; usa token siguiente no cero, exige ACK exacto y luego lectura con mismo token, active=target=7,state=0. Cada pie tiene tiempo máximo; si no confirma, sesión bloqueada y enlaces conservados para diagnóstico. Aplicar BMD7 reintenta sin reiniciar app. Relay bloqueado durante operación, requiere AXES y reloj recientes en ambos. No persistencia de perfil, no SAVE, no modificación firmware.
- Solo acceso Settings > BLE: se localiza ABOUT de forma única bajo ancestro con textos SETTINGS y DELETE DATA, cambia etiqueta y sustituye UnityEvent (también persistent listeners); no mueve su RectTransform ni cambia sprites. No hay botón superior ni OnGUI. Se crea subpanel uGUI sobre Settings con fondo/skin y fuente de botones originales, botones clonados de ABOUT, cierre X que restaura estados de los hijos, diagnóstico avanzado con contadores X/Y/Z/gyro y MAC editables desconectado. No se cambia Main.unity ni assets originales; About original no accesible por ese botón. Si no hay coincidencia única, log y no toca UI (sin fallback flotante). El estilo final y jerarquía reales requieren Play en instalación local; no hay acceso a esa escena desde GitHub.

## Verificación
1. Unity cerrado, git pull --ff-only desde carpeta existente. No repetir script de instalación. Abrir Unity, Android activo, Play. Abrir Settings, debe aparecer BLE en lugar de ABOUT; pulsar, probar X y diagnóstico, cerrar Settings. Consola sin errores y sin advertencia de ABOUT no localizado. No se solicita BLE desde Editor.
2. Compilar APK mediante menú habitual (minSdk >=29). Probar inicio con Bluetooth apagado, habilitarlo, volver y usar BUSCAR Y CONECTAR, sin reiniciar juego. Mantener ambos pies apoyados durante BMD. Verificar BMD7 bilateral y sesión lista, señales frescas. Probar reinicio de placas, reconectar, confirmar 7 nuevamente. Probar desconexión y reintento. Si falla, informar panel avanzado y consola/logcat si disponible.
3. Probar comandos aislados solo en diagnóstico. El control real del gato y selector clásico/corporal permanecen pendientes del siguiente lote; no asumir StartMove/StopMove sin cuerpos locales. No afirmar detección física por CI.

Revisión preventiva antes de publicar: gate adicional profilesConfirmed solo tras negociación bilateral completa, cambio de objeto de sesión por reinicio bloquea negociación, validación de MAC, restauración de listener/etiqueta si se abandona escena, estados de desconexión explicativos. Sin prueba local Unity ni Android de R0.3.


**CI verificada:** CI del código `ef991cc5599bbe219154fbeecd7fab185df16f69`: [run 46300965312](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46300965312) aprobada; 57 pruebas Python, 47 aserciones C# .NET 8, control RCA aprobado (job 141465538621). No incluye ejecución Unity/Android ni pruebas físicas de R0.3.


**Comprobación visual en Unity Editor:** 29/11/2026, usuario sincronizó `b9f4efe` y aportó capturas de BLE y BLE - DIAGNOSTICO abiertas, con botones nativos y sin acceso flotante. No se ha verificado exhaustivamente navegación, consola, resoluciones ni APK R0.3. Se indica compilar y probar auto BMD7 y reconexión Android.

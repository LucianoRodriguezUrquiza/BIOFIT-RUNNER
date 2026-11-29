> **Histórico:** R0.3 reemplaza el panel flotante por Settings > BLE y automatiza BMD7. Ver [BLE_R03.md](BLE_R03.md).
>
# BIOFIT RUNNER — BLE R0.2 (diagnóstico, no control del gato)

**Rama biofit-runner-movimiento · 29/11/2026.** Base R0.1 de detectores aceptada generalmente en Unity. Este lote añade un receptor Android opt-in que permite probar los dos tobillos y observar comandos semánticos, sin alterar el controlador original de Trash Dash ni Main.unity.

## Dependencia y preparación local

Se reutiliza UniBLE v0.1.1, el mismo enlace Git de Packages/manifest.json de BIOFIT DASH/main. [Fuente MIT](https://github.com/yoshidan/UniBLE/tree/v0.1.1); no se copia ni redistribuye el paquete. Packages/ permanece ignorada en Runner. Con Unity cerrado, ejecutar una vez tools/Preparar-RunnerBle.ps1 después de git pull --ff-only. Hace backup de manifest.json, agrega exclusivamente la dependencia si falta, rechaza otra versión y muestra una inspección de declaraciones de los controladores originales, sin modificarlos. Unity resolverá el paquete al abrir; necesita acceso a GitHub. No hacer commit de Packages ni de assets originales.

## Prueba Android

1. Abrir Unity con el proyecto habitual. Verificar resolución del paquete y cero errores rojos. El juego y dos comandos del menú BIOFIT RUNNER deben seguir intactos.
2. Compilar APK con el menú existente (Addressables). Conservar la APK anterior; instalar la nueva únicamente para esta prueba.
3. Desde el menú del juego, sin iniciar una partida, abrir el pequeño botón BIOFIT BLE. Encender ambos tobillos; cerrar DASH/u otro cliente BLE; permitir dispositivos cercanos. Las MAC conocidas de DASH se muestran editables. Pulsar CONECTAR DOS TOBILLOS.
4. Reportar FW, BMD, CAL/EJES, STATUS/AXES/UP, anclas de reloj y estado de sesión de ambos. Si ambos tienen FW231, perfil activo/objetivo 7 aplicado, AXIS_OK, calibración válida, IMU OK, AXES confirmado y fresco y reloj estimado con 8 anclas recientes, se habilita el relay aislado. Si no, telemetría disponible cuando el enlace lo permite pero ningún gesto se entrega al bridge. No reflashear ni recalibrar sin conocer los resultados.
5. Solo si sesión habilitada: quietud, pasos alternados, detenerse, laterales completos, salto bilateral y estocada posterior en pruebas separadas. Registrar el último comando/contador, no interpretar conteos como validación biomecánica. Desconectar al terminar.

## Contratos e invariantes

STATUS 20 bytes v2, ID@1, flags@2, ms@6; flags 0x0c CAL/IMU, 0x10 calibrando, 0x20 ejes. TRANSPORT página v2/página3: FW u16@18. CONFIG D,GET -> P,active,target,token,state; state=0 y active=target=7. AXSTREAM,1 -> OK,AXSTREAM,1; AXSTREAM,0 best effort al desconectar. EVENT/AXES según R0.1. Se consulta perfil sin SET/SAVE ni modificación persistente, sin activar IsolateLiftTx. FW231 es requisito conservador de este diagnóstico, no afirmación sobre las placas instaladas. Las MAC deben corresponder a ID 1/2 real; los paquetes cruzados no cuentan.

Se portó el estimador de reloj de DASH (ventana 32 s, 8 STATUS recientes, offset mínimo observado). El reloj es una estimación por demora BLE, no sincronía física exacta. Los callbacks encolan copias y timestamp monotónico; el hilo principal valida frescura, identidad, secuencia y flags, transforma al reloj Unity, y entrega solo con sesión bilateral actual. STATUS debe progresar en 1 s, AXES alineado en 0.75 s; límite preliminar de frescura 250 ms (DASH). Pérdida de enlace, cola saturada, pausa, reinicio de sensor o pérdida de requisitos invalida la sesión; no hay fallback a reloj no alineado. Desconexión best effort, se informa si AXSTREAM OFF no confirmado en log. No cambios en umbrales de R0.1.

**Límite:** el componente se crea en runtime Android con su propio bridge y relay (sin UnityEvents conectados a TrackManager); los comandos son solo diagnóstico. El gato sigue con control original. No se supone la API de Trash Dash 2.0.0 local. La inspección de declaraciones PowerShell es solo un primer inventario para el siguiente lote; enviar su salida por chat, no publicar código original. No se ha probado APK nueva, permisos reales, GATT ni placas en este lote. CI compila el protocolo/sesión y replay sintético .NET, no Unity/UniBLE Android.

CI del commit de implementación `21fa74913d66c9ca7dd7a79b5994e2d683ad3c67`: [run 46293851252](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46293851252) aprobada con **52 tests Python, 40 aserciones C#** y comprobación RCA, verificados en log del job 141443263061. **CI final del código:** [GitHub Actions 46294075988](https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/actions/runs/46294075988), commit `4f241c767d890708b00d6d19460335b1372b4148`, exitosa; tests Python, compilación/replay .NET 8 y control RCA aprobados. Sin ejecución real de Unity, PowerShell Windows, APK ni BLE físico. Unity/Android/BLE real siguen sin probar.

Fuentes: BIOFIT DASH/main Assets/BIOFIT/Scripts/BiofitBLEMonitor.cs, BiofitBmdProtocol.cs, BiofitClockAligner.cs, BiofitTrackerReadiness.cs, BiofitEventGate.cs; firmware candidato FW231 58372c5927c75792395a68606ff9f40fd061fc5b; MOVIMIENTOS_R01.md. No se modifica DASH ni firmware.


## Incidencia de compilación local — 29/11/2026

UniBlePlugin declara minSdk 29; el primer intento de APK del usuario falló por minSdk 25. Antes de compilar, configurar Edit > Project Settings > Player > Android > Other Settings > Identification > Minimum API Level = Android 10/API 29 o superior. Conservar Target API Level. No usar overrideLibrary ni alterar el manifest de UniBLE. La APK R0.2 queda pendiente hasta confirmar nueva compilación. La APK anterior permanece conservada.


**Resultado posterior:** el usuario confirmó compilación exitosa de la APK R0.2 el 29/11/2026 después de la indicación de corregir minSdk. Pendientes instalación y ensayo físico. No confundir éxito de build con validación del receptor o control del gato.


**Primer enlace físico 29/11/2026:** GATT OK y FW231 ambos. Perfil 0 ambos; izquierda CAL/EJES NO y AXES0, derecha CAL/EJES OK y AXES416; STATUS/UP ambos. Sesión bloqueada, cero comandos; no se ha probado detección. Resolver calibración/mapa izquierdo y configurar BMD7 con la APK DASH existente, confirmar ambos antes de volver a Runner. El gato no recibe comandos en R0.2 por diseño.


**Segunda prueba física tras reinicio:** CAL/EJES OK bilateral, AXES218/177, STATUS118/97, FW231 y GATT OK en ambos. BMD0 ambos, sesión bloqueada. No se requiere recalibración manual mientras se mantenga CAL/EJES OK. Aplicar BMD7 mediante DASH y comprobar de nuevo la sesión; no apagar placas entre aplicaciones. No se confirma causa del estado anterior ni clasificación de gestos.

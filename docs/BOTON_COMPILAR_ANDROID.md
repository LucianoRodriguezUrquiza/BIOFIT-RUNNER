# BIOFIT RUNNER — Menú de acceso Main y compilación APK

**Vigente 28/11/2026.** La instalación y sincronización Git están completadas. NO copiar manualmente los scripts ni ejecutar los instaladores históricos. Ver [FLUJO_UNICO_PUBLICO.md](FLUJO_UNICO_PUBLICO.md).

## Dos opciones del menú superior BIOFIT RUNNER

1. **`1. Abrir Main (luego Play)`**: abre directamente `Assets/UnityTechnologies/Endless Runner/Scenes/Main.unity`. Si Play está activo, solicita detenerlo; si la escena actualmente abierta tiene modificaciones, Unity ofrece guardar antes de cambiarla. Si Main ya está abierta, no hace nada. El usuario debe **presionar Play** luego. No modifica la escena.
2. **`2. Compilar APK Android (fecha y hora)`**: con Android activo y Play detenido, pregunta por cambios sin guardar; construye los Addressables para Android, luego llama `BuildPipeline.BuildPlayer`. Usa Main y Shop, no la escena promocional Start. El APK lleva nombre y hora local en `Builds/BIOFIT_RUNNER_yyyyMMdd_HHmmss.apk` y paquete `com.biofitgame.runner`.

Los menús antiguos de `Verificar base Android` y parches del tutorial 3–6 se retiraron. Su código histórico se conserva sin `MenuItem`, para auditoría, sin revertir los cambios visuales guardados localmente.

## Usar desde la carpeta actual

Con Unity cerrado:

```powershell
cd "C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY"
git pull --ff-only
git status
git log -1 --oneline
```

Después abrir Unity, verificar únicamente las dos opciones, elegir **Abrir Main** y pulsar Play. No hace falta producir una APK nueva para esta prueba del Editor.

## Detalles de Android y precauciones

- Primero `AddressableAssetSettingsDefaultObject.Settings` y `AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult ...)`, después BuildPlayer.
- La clase `AddressableAssetSettingsDefaultObject` usa `UnityEditor.AddressableAssets`. El import omitido causó CS0103 y Safe Mode; se corrigió en commit `11bd359` y Unity volvió a abrir sin errores rojos según el usuario.
- Si no hay Addressables o falla el build, mostrar Console; no asumir APK válida. Se restauran después de la compilación el nombre del producto, paquete, y flags de salida.
- No se cambian `EditorBuildSettings.scenes`, ProjectSettings originales, assets de Unity Technologies ni firmware/BLE.
- **La compilación automática actual no está validada aún en Android.** La APK jugable confirmada por el usuario era de una compilación previa con Addressables construidos manualmente.
- Mantener `Builds/` ignorada por Git. No sobreescribir la instalación local de Trash Dash ni publicar material original del Asset Store.

## Incidencia anterior: APK sin gato ni escenario

Se observó menú/HUD sin personajes/pista cuando no se habían compilado Addressables Android. Construir Addressables hizo jugable una APK posterior, según la evidencia del usuario. Si reaparece, examinar Addressables Groups, rutas locales y mensajes de Console/logcat antes de tocar la lógica de juego.

**CI estática no equivale a Unity, compilación APK real ni validación BLE.**
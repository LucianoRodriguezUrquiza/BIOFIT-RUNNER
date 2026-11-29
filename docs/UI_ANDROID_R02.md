> **HISTÓRICO R0.2:** estos análisis preceden ajustes de Canvas/texto y tutorial R0.3–R0.5 que ya fueron realizados localmente. El estado actual está en [INICIO_NUEVA_CONVERSACION.md](INICIO_NUEVA_CONVERSACION.md). No aplicar de nuevo pruebas correctivas ni crear APK solo por esto.

# BIOFIT RUNNER — Análisis de interfaz vertical Android R0.2

## Evidencia del 28/11/2026
El usuario reporta juego Android jugable tras compilar los Addressables: escenario, gato y obstáculos visibles. El tutorial oscurece el menú hasta finalizar entrenamiento; tras completarlo aparece normal. Las cuatro capturas tienen 691x1536 pixeles (9:20). Defectos: título GAME OVER truncado a ambos lados, barra inferior del menú y texto CLICK TO START TUTORIAL recortados; Settings funcional pero casi sin margen.

## Causa probable que requiere confirmación en Asset Store 2.0.0
En la escena histórica Assets/Scenes/Main.unity del repo oficial Unity-Technologies/EndlessRunnerSampleGame hay 4 componentes CanvasScaler: tres referencia 720x1280 y uno 600x800, todos Scale With Screen Size y Match Width Or Height=1 (Height). Si la edición 2.0.0 retiene el ajuste, la pantalla 9:20 proporciona solo ~576 unidades horizontales equivalentes sobre una referencia de 720: ~20% menos. El código histórico LoadoutState.cs activa tutorialBlocker solo si tutorialDone es false. No atribuir automáticamente estos valores al paquete 2.0.0 no inspeccionado.

## Prueba correctiva no destructiva
1. Unity en modo Edit: abrir Main, sin reinstalar ni borrar archivos locales.
2. En Game View sustituir 16:9 Aspect por proporción 9:20 o resolución 1080x2400. Confirmar recortes antes de otra APK.
3. En Hierarchy localizar todos los Canvas de menú, HUD, GameOver y tutorial; registrar sus Canvas Scaler (UI Scale Mode, Reference Resolution, Match). Revisar Shop si tiene Canvas propios.
4. Si UI Scale Mode es Scale With Screen Size y Match=1, probar Match=0 (Width) de manera reversible, sobre un Canvas por vez. No modificar Reference Resolution ni código original a ciegas.
5. Verificar 9:16 y 9:20. Si persiste, ajustar los RectTransform anchoring, tamaño de tipografías y márgenes individualmente; comprobar área segura Screen.safeArea.
6. Probar menú, tutorial, Settings, Shop, pausa y Game Over en Editor antes de generar una sola APK de prueba.
7. Documentar valores antes/después y los resultados físicos. No tocar firmware/BLE, Android input ni físicas del runner.

## Estado
Diagnóstico preliminar respaldado por capturas y repo histórico, aún no implementado ni validado en el proyecto local 2.0.0. La corrección Addressables sí fue probada funcionalmente por el usuario. main del repositorio GitHub no se modifica.

Fuentes: https://github.com/Unity-Technologies/EndlessRunnerSampleGame/blob/master/Assets/Scenes/Main.unity ; https://docs.unity3d.com/es/current/Manual/script-CanvasScaler.html ; https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/screen/safearea

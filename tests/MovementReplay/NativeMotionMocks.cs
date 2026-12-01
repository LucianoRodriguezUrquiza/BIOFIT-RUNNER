// Synthetic host fixtures, NOT Unity or the original Trash Dash source.
namespace UnityEngine.Scripting { public sealed class PreserveAttribute:System.Attribute{} }
namespace UnityEngine
{
    public static class Time {public static float time;public static float timeScale=1;public static double realtimeSinceStartupAsDouble;}
    public static class AudioListener {public static bool pause;}
    public static class Mathf {public static float Max(float a,float b)=>System.Math.Max(a,b);}
}
public sealed class TrackManager
{
    public CharacterInputController characterController=new CharacterInputController();
    public bool isActiveAndEnabled=true,isLoaded=true;
    public float timeToStart=-1,worldDistance,minSpeed=5,speed=5,maxSpeed=10;
    public bool isTutorial;
}
public sealed class CharacterInputController
{
    public bool isActiveAndEnabled=true,Moving;
    public int currentLife=3;
    public string Last;
    public string BiofitR07Snapshot()=>"lane=1|jump=False|slide=False|running=True|life="+currentLife;
    public void BiofitSetMovingVisual(bool value){Moving=value;}
    public bool BiofitDispatchGesture(string command){Last=command;return true;}
}

namespace UnityEngine
{
    public sealed class DefaultExecutionOrder:System.Attribute{public DefaultExecutionOrder(int n){}}
    public sealed class SerializeField:System.Attribute{}
    public class MonoBehaviour{protected T GetComponent<T>() where T:class=>null;}
    public static class Debug{public static void Log(object s,object c=null){} public static void LogError(object s){}}
    public class Object
    {
        public static object LastClone;
        public static void Destroy(GameObject o){o.SetActive(false);}
        public static T[] FindObjectsByType<T>(FindObjectsInactive inactive,FindObjectsSortMode sort)=>typeof(T)==typeof(SettingPopup)?(T[])(object)SettingPopup.All:System.Array.Empty<T>();
        public static T Instantiate<T>(T source,Transform parent,bool keep) where T:new(){var result=new T();LastClone=result;return result;}
    }
    public enum FindObjectsInactive{Include}
    public enum FindObjectsSortMode{None}
    public struct Vector3{public static Vector3 one=>new Vector3();}
    public struct Vector2
    {
        public static Vector2 zero=>new Vector2(0,0);public static Vector2 one=>new Vector2(1,1);
        public float x,y;public Vector2(float x,float y){this.x=x;this.y=y;}
        public static Vector2 operator +(Vector2 a,Vector2 b)=>new Vector2(a.x+b.x,a.y+b.y);
    }
    public class Transform {public Transform parent; public int siblingIndex;public int GetSiblingIndex()=>siblingIndex;public void SetSiblingIndex(int i){siblingIndex=i;} public bool IsChildOf(Transform t)=>false;}
    public struct Rect{public float width;}
    public class RectTransform:Transform
    {
        public enum Axis{Horizontal,Vertical}
        public Rect rect=new Rect{width=100};
        public Vector2 pivot=new Vector2(.5f,.5f),anchoredPosition,anchorMin,anchorMax,offsetMin,offsetMax;public Vector3 localScale;
        public void SetSizeWithCurrentAnchors(Axis axis,float size){rect.width=size;}
    }
    public class GameObject
    {
        public Transform transform=new RectTransform();
        public bool activeInHierarchy=true;public bool activeSelf=>activeInHierarchy;
        public void SetActive(bool active){activeInHierarchy=active;}
        public T AddComponent<T>() where T:new()=>new T();
    }
}
namespace UnityEngine.UI
{
    public class LayoutElement{public bool ignoreLayout;}
    public enum HorizontalWrapMode{Wrap}
    public enum VerticalWrapMode{Truncate}
    public class Text{public UnityEngine.RectTransform rectTransform=new UnityEngine.RectTransform();public UnityEngine.Transform transform=>rectTransform;public HorizontalWrapMode horizontalOverflow;public VerticalWrapMode verticalOverflow;public string text;public bool resizeTextForBestFit;public int resizeTextMinSize,resizeTextMaxSize,fontSize=24;}
    public class Button
    {
        public string name;
        public UnityEngine.GameObject gameObject=new UnityEngine.GameObject();
        public UnityEngine.Transform transform=>gameObject.transform;
        public bool interactable=true;
        private readonly Text label=new Text();
        public T GetComponent<T>() where T:class=>null;
        public T GetComponentInChildren<T>(bool all) where T:class=>label as T;
        public class ButtonClickedEvent
        {
            private event System.Action clicked;
            public void AddListener(System.Action a){clicked+=a;}
            public void Invoke(){clicked?.Invoke();}
        }
        public ButtonClickedEvent onClick=new ButtonClickedEvent();
    }
}
public class SettingPopup{public static SettingPopup[] All=System.Array.Empty<SettingPopup>();public UnityEngine.GameObject gameObject=new UnityEngine.GameObject();}
public class MissionUI{public UnityEngine.GameObject gameObject=new UnityEngine.GameObject();}
public class Leaderboard{public UnityEngine.GameObject gameObject=new UnityEngine.GameObject();}
namespace UnityEngine.SceneManagement {public struct Scene{public bool isLoaded;}public static class SceneManager{public static bool ShopLoaded;public static Scene GetSceneByName(string name)=>new Scene{isLoaded=ShopLoaded};}}
public class LoadoutState
{
    public MissionUI missionPopup;public Leaderboard leaderboard;
    public GameState Game;
    public void StartGame()
    {
        Game=new GameState();BiofitRunnerPracticeNative.BeginGame(Game);
        BiofitRunnerNativeMotion.BeginRun(Game.trackManager);
        BiofitRunnerNativeMotion.StartRun(Game.trackManager);
    }
}
public class GameState
{
    public TrackManager trackManager=new TrackManager();
    public void QuitToLoadout(){BiofitRunnerNativeMotion.EndRun(trackManager);BiofitRunnerPracticeNative.EndGame(this);}
}
namespace Biofit.Runner
{
    public class BiofitRunnerInputBridge
    {
        public event System.Action<string> ActionDispatched;
        public bool Advancing;
        public void SendSpeed(bool running)=>ActionDispatched?.Invoke(running?"RUN":"WALK");
        public void SendLeft()=>ActionDispatched?.Invoke("LEFT");
        public void SendRight()=>ActionDispatched?.Invoke("RIGHT");
        public void SendJump()=>ActionDispatched?.Invoke("JUMP");
        public void SendSlide()=>ActionDispatched?.Invoke("SLIDE");
        public void SetAdvancing(bool value){if(value==Advancing)return;Advancing=value;ActionDispatched?.Invoke(value?"ADVANCE_ON":"ADVANCE_OFF");}
    }
}

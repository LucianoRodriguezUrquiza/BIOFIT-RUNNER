// Synthetic host fixtures, NOT Unity or the original Trash Dash source.
namespace UnityEngine.Scripting { public sealed class PreserveAttribute:System.Attribute{} }
namespace UnityEngine
{
    public static class Time {public static float time;public static float timeScale=1;}
    public static class AudioListener {public static bool pause;}
    public static class Mathf {public static float Max(float a,float b)=>System.Math.Max(a,b);}
}
public sealed class TrackManager
{
    public CharacterInputController characterController=new CharacterInputController();
    public bool isActiveAndEnabled=true,isLoaded=true;
    public float timeToStart=-1,worldDistance,minSpeed=5;
}
public sealed class CharacterInputController
{
    public bool isActiveAndEnabled=true,Moving;
    public int currentLife=3;
    public string Last;
    public void BiofitSetMovingVisual(bool value){Moving=value;}
    public bool BiofitDispatchGesture(string command){Last=command;return true;}
}

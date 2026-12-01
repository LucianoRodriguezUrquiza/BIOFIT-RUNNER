#if UNITY_ANDROID
using System;
using UnityEngine;
using UnityEngine.UI;
namespace Biofit.Runner.Motion
{
    // Persistent overlay, only while the actual native GameState is PRACTICE.
    internal sealed class BiofitRunnerPracticeUi : IDisposable
    {
        private readonly GameObject root;
        private readonly Text title,detail,clock,status;
        private readonly Image progress;
        public BiofitRunnerPracticeUi(Action exit)
        {
            root=new GameObject("BIOFIT PRACTICE HUD",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            UnityEngine.Object.DontDestroyOnLoad(root);
            var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=30000;
            var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1080,1920);scaler.matchWidthOrHeight=.5f;
            var top=Panel("Prompt",.035f,.71f,.965f,.965f);
            title=Label(top,"",.04f,.54f,.96f,.90f,62);
            detail=Label(top,"",.04f,.30f,.96f,.55f,38);
            clock=Label(top,"",.04f,.10f,.96f,.30f,43);
            var bar=new GameObject("Progress",typeof(RectTransform),typeof(Image));
            bar.transform.SetParent(top,false);Place((RectTransform)bar.transform,.04f,.025f,.96f,.06f);
            progress=bar.GetComponent<Image>();progress.color=new Color32(236,194,74,255);progress.type=Image.Type.Filled;progress.fillMethod=Image.FillMethod.Horizontal;progress.raycastTarget=false;
            var bottom=Panel("Session",.035f,.025f,.965f,.12f);
            status=Label(bottom,"",.02f,.04f,.74f,.96f,29);
            var btn=new GameObject("SALIR",typeof(RectTransform),typeof(Image),typeof(Button));
            btn.transform.SetParent(bottom,false);Place((RectTransform)btn.transform,.76f,.13f,.98f,.87f);
            btn.GetComponent<Image>().color=new Color32(97,103,110,255);
            btn.GetComponent<Button>().onClick.AddListener(()=>exit());
            Label(btn.transform,"SALIR",.04f,.04f,.96f,.96f,32);
        }
        private Transform Panel(string name,float x,float y,float x1,float y1)
        {
            var o=new GameObject(name,typeof(RectTransform),typeof(Image));o.transform.SetParent(root.transform,false);
            Place((RectTransform)o.transform,x,y,x1,y1);var i=o.GetComponent<Image>();i.color=new Color32(24,31,35,235);i.raycastTarget=false;return o.transform;
        }
        private static void Place(RectTransform r,float x,float y,float x1,float y1)
        {r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x1,y1);r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;}
        private static Text Label(Transform parent,string s,float x,float y,float x1,float y1,int size)
        {
            var o=new GameObject("Text",typeof(RectTransform),typeof(Text));o.transform.SetParent(parent,false);
            var t=o.GetComponent<Text>();Place(t.rectTransform,x,y,x1,y1);
            t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontStyle=FontStyle.Bold;t.color=Color.white;
            t.alignment=TextAnchor.MiddleCenter;t.resizeTextForBestFit=true;t.resizeTextMinSize=18;t.resizeTextMaxSize=size;t.fontSize=size;t.raycastTarget=false;t.text=s;return t;
        }
        public void Show(string move,string help,double remaining,double elapsed,int index,string info,bool recording)
        {
            title.text=move;detail.text=help;
            clock.text="PRACTICE "+index+"/50 | "+Math.Ceiling(remaining)+" s | "+TimeSpan.FromSeconds(Math.Min(300,elapsed)).ToString(@"mm\:ss")+" / 05:00";
            progress.fillAmount=(float)Math.Max(0,Math.Min(1,elapsed/300));
            status.text=(recording?"GRABANDO":"SIN GRABACION")+"\n"+info;
        }
        public void Dispose(){if(root!=null){root.SetActive(false);UnityEngine.Object.Destroy(root);}}
    }
    internal sealed class BiofitRunnerPlayChoiceUi : IDisposable
    {
        private readonly GameObject root;
        private readonly Text status;
        public BiofitRunnerPlayChoiceUi(bool practice,Action<bool> start,Action back)
        {
            root=new GameObject("BIOFIT PLAY CHOICE",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=31000;
            var scaler=root.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1080,1920);
            var panel=Node("Modal",root.transform,0,0,1,1);
            var bg=panel.gameObject.AddComponent<Image>();bg.color=new Color32(22,28,31,245);bg.raycastTarget=true;
            Label(panel,practice?"PRACTICE":"CAMINAR / CORRER",.08f,.72f,.92f,.88f,60);
            status=Label(panel,"",.08f,.59f,.92f,.72f,36);
            if(practice)Button(panel,"INICIAR PRACTICE",.1f,.43f,.9f,.56f,()=>start(false));
            else
            {
                Button(panel,"ACTIVADO\nControl corporal",.1f,.43f,.9f,.56f,()=>start(false));
                Button(panel,"DESACTIVADO\nAvance automatico",.1f,.27f,.9f,.40f,()=>start(true));
            }
            Button(panel,"VOLVER",.22f,.10f,.78f,.21f,back);
        }
        private static RectTransform Node(string n,Transform parent,float x,float y,float x1,float y1)
        {
            var o=new GameObject(n,typeof(RectTransform));o.transform.SetParent(parent,false);
            var r=(RectTransform)o.transform;r.anchorMin=new Vector2(x,y);r.anchorMax=new Vector2(x1,y1);r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;return r;
        }
        private static Text Label(Transform p,string s,float x,float y,float x1,float y1,int size)
        {
            var t=Node("Text",p,x,y,x1,y1).gameObject.AddComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontStyle=FontStyle.Bold;t.color=Color.white;t.alignment=TextAnchor.MiddleCenter;t.resizeTextForBestFit=true;t.resizeTextMinSize=18;t.resizeTextMaxSize=size;t.fontSize=size;t.text=s;t.raycastTarget=false;return t;
        }
        private static void Button(Transform p,string text,float x,float y,float x1,float y1,Action click)
        {
            var r=Node(text,p,x,y,x1,y1);var im=r.gameObject.AddComponent<Image>();im.color=new Color32(87,112,76,255);
            var b=r.gameObject.AddComponent<Button>();b.targetGraphic=im;b.onClick.AddListener(()=>click());
            Label(r,text,.04f,.04f,.96f,.96f,42);
        }
        public void Status(string s){if(status!=null)status.text=s;}
        public void Dispose(){if(root!=null){root.SetActive(false);UnityEngine.Object.Destroy(root);}}
    }
}
#endif

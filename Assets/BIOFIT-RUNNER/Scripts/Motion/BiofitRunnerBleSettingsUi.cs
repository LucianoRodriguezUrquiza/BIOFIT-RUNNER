#if UNITY_ANDROID
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Biofit.Runner.Motion
{
    // Native uGUI skin, no source asset/scene write. Reuses exactly the original ABOUT button.
    internal sealed class BiofitRunnerBleSettingsUi : IDisposable
    {
        private readonly BiofitRunnerBleDiagnostic owner;
        private Button about, connect, apply, disconnect, mode;
        private Text aboutLabel, status, footL, footR, command;
        private RectTransform panel;
        private GameObject page;
        private readonly List<GameObject> hidden=new List<GameObject>();
        private readonly List<bool> previous=new List<bool>();
        private Text originalTitle;
        private Button.ButtonClickedEvent originalClick;
        private string originalLabel;
        private Image originalBackground;
        private InputField macL,macR;
        private bool advanced, logged;
        private float nextFind, nextRefresh;
        private string scenePath;
        private const string MainPath="Assets/UnityTechnologies/Endless Runner/Scenes/Main.unity";

        public BiofitRunnerBleSettingsUi(BiofitRunnerBleDiagnostic owner) { this.owner=owner; }
        private static bool IsText(Text t,string value) =>
            t!=null && string.Equals(t.text.Trim(),value,StringComparison.OrdinalIgnoreCase);
        private static Text FindLabel(Component c,string value)
        {
            foreach(var t in c.GetComponentsInChildren<Text>(true)) if(IsText(t,value)) return t;
            return null;
        }
        private void TryBind(Scene scene)
        {
            var candidates=new List<Button>();
            var labels=new List<Text>();
            var panels=new List<RectTransform>();
            foreach(var root in scene.GetRootGameObjects())
                foreach(var b in root.GetComponentsInChildren<Button>(true))
                {
                    var label=FindLabel(b,"ABOUT");
                    if(label==null) continue;
                    for(Transform t=b.transform.parent;t!=null;t=t.parent)
                    {
                        var rect=t as RectTransform;
                        if(rect==null) continue;
                        if(FindLabel(rect,"SETTINGS")!=null && FindLabel(rect,"DELETE DATA")!=null)
                        {
                            candidates.Add(b); labels.Add(label); panels.Add(rect); break;
                        }
                    }
                }
            if(candidates.Count!=1)
            {
                if(!logged) { logged=true; Debug.LogWarning("[BIOFIT RUNNER BLE] ABOUT de Settings no localizado de forma unica; no se cambia la UI. Candidatos="+candidates.Count); }
                return;
            }
            about=candidates[0]; aboutLabel=labels[0]; panel=panels[0];
            originalTitle=FindLabel(panel,"SETTINGS");
            originalBackground=panel.GetComponent<Image>();
            if(originalBackground==null)
            {
                float best=0;
                foreach(var image in panel.GetComponentsInChildren<Image>(true))
                {
                    if(image.GetComponentInParent<Button>(true)!=null || image.sprite==null) continue;
                    var r=image.rectTransform.rect;
                    float area=Mathf.Abs(r.width*r.height);
                    if(area>best) {best=area;originalBackground=image;}
                }
            }
            // Replace the original About click, including persistent listeners.
            originalClick=about.onClick; originalLabel=aboutLabel.text;
            about.onClick=new Button.ButtonClickedEvent();
            about.onClick.AddListener(Open);
            aboutLabel.text="BLE";
            Debug.Log("[BIOFIT RUNNER BLE] Settings > ABOUT sustituido por BLE: "+panel.name);
        }
        public void Tick()
        {
            Scene scene=SceneManager.GetActiveScene();
            if(scene.path!=scenePath)
            {
                Dispose(); scenePath=scene.path; logged=false; nextFind=0;
            }
            if(scene.path!=MainPath) return;
            if(about==null && Time.unscaledTime>=nextFind)
            {
                nextFind=Time.unscaledTime+0.75f;
                TryBind(scene);
            }
            if(page!=null && (panel==null || !panel.gameObject.activeInHierarchy))
            {
                Close(); return;
            }
            if(page!=null && Time.unscaledTime>=nextRefresh)
            {
                nextRefresh=Time.unscaledTime+0.2f;
                Refresh();
            }
        }
        private static void Place(RectTransform r,float x0,float y0,float x1,float y1)
        {
            r.anchorMin=new Vector2(x0,y0);r.anchorMax=new Vector2(x1,y1);
            r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
            r.localScale=Vector3.one;r.localRotation=Quaternion.identity;
        }
        private static void CopyImage(Image from,Image to)
        {
            if(from==null) {to.color=new Color32(211,211,211,255);return;}
            to.sprite=from.sprite;to.type=from.type;to.fillCenter=from.fillCenter;
            to.pixelsPerUnitMultiplier=from.pixelsPerUnitMultiplier;
            Color c=from.color;c.a=1;to.color=c;
        }
        private Text Label(string value,float x0,float y0,float x1,float y1,int max,bool heading=false)
        {
            var go=new GameObject("BLE label",typeof(RectTransform),typeof(Text));
            go.transform.SetParent(page.transform,false);
            var t=go.GetComponent<Text>();
            Place(t.rectTransform,x0,y0,x1,y1);
            var source=heading && originalTitle!=null?originalTitle:aboutLabel;
            t.font=heading?source.font:Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontStyle=heading?source.fontStyle:FontStyle.Bold;
            t.color=heading?source.color:new Color32(40,40,40,255);
            t.alignment=heading?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
            t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;
            t.resizeTextForBestFit=true;t.resizeTextMinSize=12;t.resizeTextMaxSize=max;
            t.fontSize=max;t.raycastTarget=false;t.text=value;
            return t;
        }
        private Button NativeButton(string name,float x0,float y0,float x1,float y1,Action clicked)
        {
            // Clone the real ABOUT sprite, border, shadow, font and selectable colors.
            var b=UnityEngine.Object.Instantiate(about,page.transform,false);
            b.gameObject.name="BIOFIT "+name;
            b.onClick=new Button.ButtonClickedEvent();
            b.onClick.AddListener(()=>clicked());
            b.interactable=true;
            Place((RectTransform)b.transform,x0,y0,x1,y1);
            var text=b.GetComponentInChildren<Text>(true);
            if(text!=null)
            {
                text.text=name;text.alignment=TextAnchor.MiddleCenter;
                text.resizeTextForBestFit=true;text.resizeTextMinSize=12;
                text.resizeTextMaxSize=Mathf.Max(16,aboutLabel.fontSize);
                if(text.transform!=b.transform)
                {
                    Place(text.rectTransform,0,0,1,1);
                    text.rectTransform.offsetMin=new Vector2(6,3);
                    text.rectTransform.offsetMax=new Vector2(-6,-3);
                }
                text.raycastTarget=false;
            }
            b.gameObject.SetActive(true);
            return b;
        }
        private InputField MacField(string value,float y0,float y1)
        {
            var go=new GameObject("BLE MAC",typeof(RectTransform),typeof(Image),typeof(InputField));
            go.transform.SetParent(page.transform,false);
            Place((RectTransform)go.transform,.08f,y0,.92f,y1);
            var image=go.GetComponent<Image>();
            CopyImage(about.targetGraphic as Image,image);
            var textGo=new GameObject("Address",typeof(RectTransform),typeof(Text));
            textGo.transform.SetParent(go.transform,false);
            var t=textGo.GetComponent<Text>();
            Place(t.rectTransform,.04f,.08f,.96f,.92f);
            t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize=25;t.resizeTextForBestFit=true;t.resizeTextMinSize=12;t.resizeTextMaxSize=25;
            t.color=new Color32(35,35,35,255);t.alignment=TextAnchor.MiddleLeft;
            t.supportRichText=false;t.raycastTarget=false;
            var input=go.GetComponent<InputField>();
            input.targetGraphic=image;input.textComponent=t;input.characterLimit=17;
            input.lineType=InputField.LineType.SingleLine;input.text=value;
            input.onEndEdit.AddListener(_=>SaveMacs());
            return input;
        }
        private void SaveMacs()
        {
            if(macL!=null&&macR!=null) owner.SetAddresses(macL.text,macR.text);
        }
        private void Open()
        {
            if(page!=null || panel==null) return;
            hidden.Clear();previous.Clear();
            for(int i=0;i<panel.childCount;i++)
            {
                var obj=panel.GetChild(i).gameObject;
                hidden.Add(obj);previous.Add(obj.activeSelf);
            }
            advanced=false;
            BuildPage();
            foreach(var obj in hidden) if(obj!=null) obj.SetActive(false);
            page.transform.SetAsLastSibling();
        }
        private void BuildPage()
        {
            if(page!=null) {page.SetActive(false);UnityEngine.Object.Destroy(page);}
            macL=null;macR=null;connect=null;apply=null;disconnect=null;mode=null;
            page=new GameObject("BIOFIT BLE Settings",typeof(RectTransform),typeof(Image));
            page.transform.SetParent(panel,false);
            Place((RectTransform)page.transform,0,0,1,1);
            CopyImage(originalBackground,page.GetComponent<Image>());
            page.GetComponent<Image>().raycastTarget=true;
            NativeButton("X",.035f,.86f,.16f,.97f,Close);
            Label(advanced?"BLE - DIAGNOSTICO":"BLE",.19f,.86f,.94f,.97f,42,true);
            if(!advanced)
            {
                mode=NativeButton("CONTROL: BIOFIT",.06f,.745f,.94f,.85f,owner.ToggleControlMode);
                status=Label("",.06f,.64f,.94f,.745f,24);
                footL=Label("",.06f,.53f,.94f,.64f,24);
                footR=Label("",.06f,.42f,.94f,.53f,24);
                Label("BMD7: UMBRAL 0,12 g / REARME / GRAVEDAD\nLIFT TX OFF - configuracion automatica",.06f,.335f,.94f,.42f,20);
                connect=NativeButton("BUSCAR Y CONECTAR",.06f,.235f,.94f,.33f,owner.Connect);
                apply=NativeButton("APLICAR BMD7",.06f,.125f,.49f,.225f,owner.RetryProfile);
                disconnect=NativeButton("DESCONECTAR",.51f,.125f,.94f,.225f,owner.Disconnect);
                NativeButton("DIAGNOSTICO AVANZADO",.06f,.015f,.94f,.115f,()=>{advanced=true;BuildPage();});
                command=null;
            }
            else
            {
                status=Label("",.06f,.765f,.94f,.85f,24);
                footL=Label("",.06f,.60f,.94f,.765f,23);
                footR=Label("",.06f,.435f,.94f,.60f,23);
                command=Label("",.06f,.365f,.94f,.435f,23);
                Label("MAC IZQUIERDA",.08f,.32f,.92f,.365f,20);
                macL=MacField(owner.LeftMac,.25f,.32f);
                Label("MAC DERECHA",.08f,.20f,.92f,.25f,20);
                macR=MacField(owner.RightMac,.13f,.20f);
                NativeButton("VOLVER",.06f,.015f,.94f,.115f,()=>{SaveMacs();advanced=false;BuildPage();});
            }
            Refresh();
        }
        private void Refresh()
        {
            if(status==null) return;
            status.text=owner.Status+" | "+owner.GameplayStatus;
            if(mode!=null){mode.interactable=owner.CanChangeMode;var mt=mode.GetComponentInChildren<Text>(true);if(mt!=null)mt.text=owner.BodyMode?"CONTROL: BIOFIT":"CONTROL: CLASICO";}
            status.color=owner.Ready?new Color32(25,100,45,255):new Color32(48,48,48,255);
            footL.text=owner.FootSummary(1,advanced);footR.text=owner.FootSummary(2,advanced);
            if(connect!=null) connect.interactable=!owner.Busy;
            if(apply!=null) apply.interactable=!owner.Busy && owner.Connected;
            if(disconnect!=null) disconnect.interactable=owner.Busy||owner.Connected;
            if(command!=null) command.text="COMANDO: "+owner.LastCommand;
            if(macL!=null) macL.interactable=!owner.Busy&&!owner.Connected;
            if(macR!=null) macR.interactable=!owner.Busy&&!owner.Connected;
        }
        private void Close()
        {
            SaveMacs();
            if(page!=null) {page.SetActive(false);UnityEngine.Object.Destroy(page);page=null;}
            for(int i=0;i<hidden.Count;i++) if(hidden[i]!=null) hidden[i].SetActive(previous[i]);
            hidden.Clear();previous.Clear();macL=null;macR=null;
        }
        public void Dispose()
        {
            Close();
            if(about!=null && originalClick!=null) about.onClick=originalClick;
            if(aboutLabel!=null && originalLabel!=null) aboutLabel.text=originalLabel;
            originalClick=null;originalLabel=null;about=null;aboutLabel=null;panel=null;originalTitle=null;originalBackground=null;
        }
    }
}
#endif

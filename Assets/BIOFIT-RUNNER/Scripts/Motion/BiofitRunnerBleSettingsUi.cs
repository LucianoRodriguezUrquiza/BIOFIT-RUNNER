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
        private Button about, connect, apply, disconnect, mode, testsButton, labStart, labStop, labExport, labArchive, labRecover, labSaf, labClose;
        private readonly List<Button> labMoves=new List<Button>();
        private Text labState,labInfo,labFile;
        private bool labPage,filterPage,motorPage;
        private Text filterStatus;
        private Button axesFilterButton;
        private Text axesFilterLabel;
        private readonly List<Button> filterButtons=new List<Button>();
        private readonly List<Text> choiceTitles=new List<Text>();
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
            AddTestsButton();
            Debug.Log("[BIOFIT RUNNER BLE] Settings > ABOUT sustituido por BLE: "+panel.name);
        }
        private void AddTestsButton()
        {
            var source=(RectTransform)about.transform;
            // Same sibling, anchors, size and appearance as the existing BLE button.
            testsButton=UnityEngine.Object.Instantiate(about,source.parent,false);
            testsButton.name="BIOFIT PRUEBAS";
            testsButton.onClick=new Button.ButtonClickedEvent();
            testsButton.onClick.AddListener(()=>OpenPage(true));
            var rect=(RectTransform)testsButton.transform;
            rect.anchoredPosition=source.anchoredPosition+new Vector2(source.rect.width+12f,0);
            var layout=testsButton.GetComponent<LayoutElement>();
            if(layout==null)layout=testsButton.gameObject.AddComponent<LayoutElement>();
            layout.ignoreLayout=true;
            var text=testsButton.GetComponentInChildren<Text>(true);
            if(text!=null){text.text="PRUEBAS";text.resizeTextForBestFit=true;text.resizeTextMinSize=12;text.resizeTextMaxSize=aboutLabel.fontSize;}
            testsButton.gameObject.SetActive(about.gameObject.activeSelf);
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
            if(testsButton!=null&&page==null)testsButton.interactable=owner.CanChangeMode;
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
        private void Open()=>OpenPage(false);
        private void OpenPage(bool lab)
        {
            if(page!=null || panel==null) return;
            hidden.Clear();previous.Clear();
            for(int i=0;i<panel.childCount;i++)
            {
                var obj=panel.GetChild(i).gameObject;
                hidden.Add(obj);previous.Add(obj.activeSelf);
            }
            advanced=false;labPage=lab;filterPage=false;motorPage=false;
            BuildPage();
            foreach(var obj in hidden) if(obj!=null) obj.SetActive(false);
            page.transform.SetAsLastSibling();
        }
        private void BuildPage()
        {
            if(page!=null) {page.SetActive(false);UnityEngine.Object.Destroy(page);}
            macL=null;macR=null;connect=null;apply=null;disconnect=null;mode=null;
            filterButtons.Clear();choiceTitles.Clear();filterStatus=null;axesFilterButton=null;axesFilterLabel=null;
            labMoves.Clear();labStart=null;labStop=null;labExport=null;labArchive=null;labRecover=null;labSaf=null;labClose=null;labState=null;labInfo=null;labFile=null;
            page=new GameObject("BIOFIT BLE Settings",typeof(RectTransform),typeof(Image));
            page.transform.SetParent(panel,false);
            Place((RectTransform)page.transform,0,0,1,1);
            CopyImage(originalBackground,page.GetComponent<Image>());
            page.GetComponent<Image>().raycastTarget=true;
            if(labPage){BuildLab();return;}
            if(motorPage){BuildMotors();return;}
            if(filterPage){BuildFilters();return;}
            NativeButton("X",.035f,.86f,.16f,.97f,Close);
            Label(advanced?"BLE - DIAGNOSTICO":"BLE",.19f,.86f,.94f,.97f,42,true);
            if(!advanced)
            {
                mode=NativeButton("CONTROL: BIOFIT",.06f,.745f,.94f,.85f,owner.ToggleControlMode);
                status=Label("",.06f,.64f,.94f,.745f,24);
                footL=Label("",.06f,.53f,.94f,.64f,24);
                footR=Label("",.06f,.42f,.94f,.53f,24);
                Label("BMD7: UMBRAL 0,12 g / REARME / GRAVEDAD\nLIFT TX ON - configuracion automatica",.06f,.335f,.94f,.42f,20);
                connect=NativeButton("BUSCAR Y CONECTAR",.06f,.235f,.94f,.33f,owner.Connect);
                apply=NativeButton("APLICAR BMD7",.06f,.125f,.49f,.225f,owner.RetryProfile);
                disconnect=NativeButton("DESCONECTAR",.51f,.125f,.94f,.225f,owner.Disconnect);
                NativeButton("DIAGNOSTICO",.06f,.015f,.49f,.115f,()=>{advanced=true;BuildPage();});
                NativeButton("FILTROS",.51f,.015f,.94f,.115f,()=>{filterPage=true;BuildPage();});
                command=null;
            }
            else
            {
                Place((RectTransform)page.transform,0,-.20f,1,1.20f);
                status=Label("",.06f,.77f,.94f,.85f,23);
                footL=Label("",.06f,.57f,.94f,.77f,21);
                footR=Label("",.06f,.37f,.94f,.57f,21);
                command=Label("",.06f,.315f,.94f,.37f,18);
                Label("MAC IZQUIERDA",.08f,.275f,.92f,.315f,19);
                macL=MacField(owner.LeftMac,.21f,.275f);
                Label("MAC DERECHA",.08f,.165f,.92f,.21f,19);
                macR=MacField(owner.RightMac,.105f,.165f);
                NativeButton("VOLVER",.06f,.015f,.94f,.095f,()=>{SaveMacs();advanced=false;BuildPage();});
            }
            Refresh();
        }
        // Selection rows retain the native clickable sprite but use an independent
        // page-level caption. The inherited ABOUT text can disappear when BestFit
        // cannot fit its minimum glyph height into a compact button.
        private void ChoiceButton(string name,float x0,float y0,float x1,float y1,Action clicked)
        {
            var b=NativeButton(name,x0,y0,x1,y1,clicked);
            foreach(var inherited in b.GetComponentsInChildren<Text>(true))
                inherited.enabled=false;
            var title=Label(name,x0+.025f,y0+.006f,x1-.025f,y1-.006f,30);
            title.gameObject.name="BIOFIT titulo "+name;
            title.alignment=TextAnchor.MiddleCenter;
            title.resizeTextMinSize=8;
            title.horizontalOverflow=HorizontalWrapMode.Wrap;
            title.verticalOverflow=VerticalWrapMode.Overflow;
            title.raycastTarget=false;
            title.transform.SetAsLastSibling();
            filterButtons.Add(b);choiceTitles.Add(title);
        }
        private void RefreshChoices(int selected,int secondary=-1)
        {
            for(int i=0;i<filterButtons.Count;i++)
            {
                var b=filterButtons[i];bool active=i==selected||i==secondary;
                b.interactable=owner.CanChangeFilter;
                if(b.targetGraphic!=null)
                    b.targetGraphic.color=active?new Color32(105,105,105,255):about.targetGraphic.color;
                choiceTitles[i].color=active?Color.white:new Color32(30,30,30,255);
            }
        }
        private void BuildFilters()
        {
            Place((RectTransform)page.transform,0,-.20f,1,1.20f);
            NativeButton("X",.035f,.88f,.16f,.98f,Close);
            Label("FILTROS R0.9.2.2",.19f,.88f,.94f,.98f,38,true);
            filterStatus=Label("",.06f,.76f,.94f,.875f,22);
            NativeButton("ALGORITMOS",.06f,.65f,.94f,.75f,()=>{motorPage=true;BuildPage();});
            Label("SENSIBILIDAD",.06f,.56f,.48f,.645f,22);
            Label("FRECUENCIA AXES",.52f,.56f,.94f,.645f,22);
            string[] names={"EQUILIBRADO","SENSIBLE","ESTABLE"};
            int[] rates={20,50,100};
            for(int i=0;i<3;i++){
                int index=i;float top=.55f-i*.10f;
                ChoiceButton(names[i],.06f,top-.085f,.48f,top,()=>owner.SelectFilter(index));
            }
            for(int i=0;i<3;i++){
                int hz=rates[i];float top=.55f-i*.10f;
                ChoiceButton(hz+" Hz",.52f,top-.085f,.94f,top,()=>owner.SelectRate(hz));
            }
            axesFilterButton=NativeButton("ANTIALIAS",.06f,.175f,.94f,.25f,owner.ToggleAxesFilter);
            axesFilterLabel=axesFilterButton.GetComponentInChildren<Text>(true);
            Label("AXREF 20 Hz: automatico a 50/100 Hz (KH y C86)",.06f,.11f,.94f,.17f,19);
            NativeButton("VOLVER",.06f,.015f,.94f,.105f,()=>{filterPage=false;BuildPage();});
            RefreshFilters();
        }
        private void RefreshFilters()
        {
            filterStatus.text="MOTOR: "+owner.MotorName+" | "+owner.FilterName+"\n"+owner.AcquisitionSummary+(owner.CanChangeFilter?"":" | BLOQUEADO");
            int rate=owner.AxesRate==20?3:owner.AxesRate==50?4:5;
            RefreshChoices(owner.FilterIndex,rate);
            if(axesFilterButton!=null)axesFilterButton.interactable=owner.CanChangeFilter&&owner.AxesRate>20;
            if(axesFilterLabel!=null)axesFilterLabel.text=owner.AxesRate==20?"ANTIALIAS: LEGACY 20 Hz":"ANTIALIAS: "+(owner.AxesFiltered?"ON":"OFF");
        }
        private void BuildMotors()
        {
            // Taller than Settings but smaller than the tested PRUEBAS panel.
            Place((RectTransform)page.transform,0,-.20f,1,1.20f);
            NativeButton("X",.035f,.88f,.16f,.98f,Close);
            Label("ALGORITMOS",.19f,.88f,.94f,.98f,38,true);
            filterStatus=Label("",.06f,.79f,.94f,.87f,25);
            string[] names={"KH ORIGINAL","KH-1 S_GUARD","KH-2 L_PASO","KH-3 AX_DIR","KH-4 LIFT_C"};
            string[] descriptions={"Referencia KH R0.9.1 a 20 Hz","Estocada anticipada","Separacion marcha/lateral","Estocada direccional sin UP","Salto anticipado por LIFT + C86"};
            for(int i=0;i<names.Length;i++)
            {
                int index=i;float top=.775f-i*.130f;
                ChoiceButton(names[i],.06f,top-.085f,.94f,top,()=>owner.SelectMotor(index));
                var description=Label(descriptions[i],.08f,top-.121f,.92f,top-.088f,19);
                description.resizeTextMinSize=8;
                description.verticalOverflow=VerticalWrapMode.Overflow;
            }
            NativeButton("VOLVER",.06f,.015f,.94f,.105f,()=>{motorPage=false;BuildPage();});
            RefreshMotors();
        }
        private void RefreshMotors()
        {
            filterStatus.text="ACTIVO: "+owner.MotorName+" | "+owner.FilterName+(owner.CanChangeFilter?"":" | BLOQUEADO");
            RefreshChoices(owner.MotorIndex);
        }
        private void BuildLab()
        {
            // Taller than Settings, same native skin, enough room for four rows.
            Place((RectTransform)page.transform,0,-.30f,1,1.30f);
            labClose=NativeButton("X",.035f,.91f,.16f,.98f,Close);
            Label("PRUEBAS",.19f,.91f,.94f,.98f,42,true);
            labInfo=Label("",.06f,.84f,.94f,.91f,25);
            labStart=NativeButton("INICIAR GRABACION",.06f,.77f,.94f,.835f,owner.StartLab);
            labStop=NativeButton("FINALIZAR",.06f,.69f,.49f,.76f,owner.FinishLab);
            labExport=NativeButton("EXPORTAR CSV",.51f,.69f,.94f,.76f,()=>owner.ExportLab(false));
            var bg=new GameObject("Estado de grabacion",typeof(RectTransform),typeof(Image));
            bg.transform.SetParent(page.transform,false);Place((RectTransform)bg.transform,.06f,.51f,.94f,.68f);
            bg.GetComponent<Image>().color=new Color32(47,51,53,255);
            bg.GetComponent<Image>().raycastTarget=false;
            labState=Label("",.08f,.515f,.92f,.675f,28);labState.color=Color.white;
            string[] names={"CAMINAR","TROTAR","LATERAL IZQ.","LATERAL DER.","ESTOCADA IZQ.","ESTOCADA DER.","SALTAR","REPOSO"};
            for(int i=0;i<names.Length;i++)
            {
                string value=BiofitRunnerLabCapture.Labels[i];float x=i%2==0?.06f:.51f;float y=.425f-(i/2)*.085f;
                labMoves.Add(NativeButton(names[i],x,y,x+.43f,y+.075f,()=>owner.LabelLab(value)));
            }
            labArchive=NativeButton("HISTORIAL / SIGUIENTE",.06f,.10f,.94f,.165f,owner.CycleArchive);
            labRecover=NativeButton("RECUPERAR",.06f,.028f,.49f,.093f,owner.RecoverLab);
            labSaf=NativeButton("GUARDAR COMO",.51f,.028f,.94f,.093f,()=>owner.ExportLab(true));
            labFile=Label("",.06f,.001f,.94f,.027f,14);
            RefreshLab();
        }
        private void RefreshLab()
        {
            bool rec=owner.Lab.Recording;
            labInfo.text=(owner.Ready?"2/2 TRACKERS LISTOS":"SESION NO LISTA")+" | "+owner.MotorName+" | "+owner.FilterName+" | filas "+owner.Lab.Rows+(rec?"\nX: salir sin detener. PRACTICE en inicio.":"");
            labState.text=(rec?"GRABANDO":owner.Lab.Saving?"GUARDANDO":owner.LabMessage)+
                "\nMOVIMIENTO: "+(rec?owner.Lab.Label:"—")+
                "\nTIEMPO: "+TimeSpan.FromSeconds(owner.Lab.SegmentTime).ToString(@"mm\:ss\.ff")+" | TOTAL "+TimeSpan.FromSeconds(owner.Lab.Total).ToString(@"mm\:ss");
            labFile.text=owner.SelectedArchive;
            labStart.interactable=owner.LabCanStart;labStop.interactable=rec;
            labExport.interactable=owner.CanArchive&&owner.HasArchive&&!owner.ArchivePartial;
            labSaf.interactable=labExport.interactable;
            labArchive.interactable=owner.CanArchive;labRecover.interactable=owner.CanArchive&&owner.ArchivePartial;
            labClose.interactable=!owner.Lab.Saving&&!owner.ExportBusy;
            for(int i=0;i<labMoves.Count;i++)
            {
                var b=labMoves[i];b.interactable=rec;
                var graphic=b.targetGraphic;
                if(graphic!=null)graphic.color=rec&&owner.Lab.Label==BiofitRunnerLabCapture.Labels[i]?new Color32(145,145,145,255):about.targetGraphic.color;
                // Selectable color tint can otherwise wash out the latched indication.
                var t=b.GetComponentInChildren<Text>(true);
                if(t!=null)t.color=rec&&owner.Lab.Label==BiofitRunnerLabCapture.Labels[i]?new Color32(45,45,45,255):aboutLabel.color;
            }
        }
        private void Refresh()
        {
            if(labPage){RefreshLab();return;}
            if(motorPage){RefreshMotors();return;}
            if(filterPage){RefreshFilters();return;}
            if(status==null) return;
            status.text=owner.Status+" | "+owner.GameplayStatus;
            if(mode!=null){mode.interactable=owner.CanChangeMode&&!owner.LabBusy;var mt=mode.GetComponentInChildren<Text>(true);if(mt!=null)mt.text=owner.BodyMode?"CONTROL: BIOFIT":"CONTROL: CLASICO";}
            status.color=owner.Ready?new Color32(25,100,45,255):new Color32(48,48,48,255);
            footL.text=owner.FootSummary(1,advanced);footR.text=owner.FootSummary(2,advanced);
            if(connect!=null) connect.interactable=!owner.Busy;
            if(apply!=null) apply.interactable=!owner.Busy && owner.Connected;
            if(disconnect!=null) disconnect.interactable=owner.Busy||owner.Connected||owner.ConnectionRequested;
            if(command!=null) command.text="COMANDO: "+owner.LastCommand+"\nJUEGO: "+owner.GameCommandSummary+" | "+owner.RecoverySummary;
            if(macL!=null) macL.interactable=!owner.Busy&&!owner.Connected;
            if(macR!=null) macR.interactable=!owner.Busy&&!owner.Connected;
        }
        private void Close()
        {
            SaveMacs();
            if(page!=null) {page.SetActive(false);UnityEngine.Object.Destroy(page);page=null;}
            for(int i=0;i<hidden.Count;i++) if(hidden[i]!=null) hidden[i].SetActive(previous[i]);
            hidden.Clear();previous.Clear();macL=null;macR=null;labPage=false;filterPage=false;motorPage=false;
        }
        public void Dispose()
        {
            Close();
            if(testsButton!=null){testsButton.gameObject.SetActive(false);UnityEngine.Object.Destroy(testsButton.gameObject);testsButton=null;}
            if(about!=null && originalClick!=null) about.onClick=originalClick;
            if(aboutLabel!=null && originalLabel!=null) aboutLabel.text=originalLabel;
            originalClick=null;originalLabel=null;about=null;aboutLabel=null;panel=null;originalTitle=null;originalBackground=null;
        }
    }
}
#endif

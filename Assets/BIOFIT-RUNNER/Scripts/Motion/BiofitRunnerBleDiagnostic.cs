#if UNITY_ANDROID
using System;
using System.Collections.Concurrent;
using System.Text;
using System.IO;
using System.Linq;
using UnityEngine.Scripting;
using System.Threading;
using System.Threading.Tasks;
using UniBLE;
using UnityEngine;

namespace Biofit.Runner.Motion
{
    // R0.4: BLE and semantic dispatch to the locally installed native game hooks.
    [DefaultExecutionOrder(-200)]
    public sealed class BiofitRunnerBleDiagnostic : MonoBehaviour
    {
        private sealed class Link
        {
            public byte Id;
            public IBleDevice Device;
            public IBleCharacteristic Config;
            public readonly object Gate = new object();
            public TaskCompletionSource<byte[]> Reply;
            public string Prefix;
            public bool AxesRequested;
        }
        private struct Packet
        {
            public byte Id, Kind;
            public byte PairMember; // 0 single, 1 first, 2 second
            public int Generation;
            public long Ticks;
            public byte[] Bytes;
        }
        private readonly ConcurrentQueue<Packet> queue = new ConcurrentQueue<Packet>();
        private readonly BiofitRunnerBleSession session = new BiofitRunnerBleSession();
        private readonly Link[] links = { new Link { Id=1 }, new Link { Id=2 } };
        private BiofitRunnerMotionRelay relay;
        private BiofitRunnerInputBridge bridge;
        private CancellationTokenSource connectCancel;
        private bool busy, connected, destroying, paused, profilesConfirmed;
        private int selectedRate=20;
        private bool axesFiltered=true;
        private double nextRateLog;
        private int generation, queued, overflow;
        private double timeBase;
        private string status="Pulsa BUSCAR Y CONECTAR", lastAction="—";
        private string connectStage="IDLE";
        private BiofitRunnerBleSettingsUi settingsUi;
        private BiofitRunnerNativeAdapter native;
        private int nativeEpoch=-1;
        private bool editorAdvance;
        private int actions;
        private readonly BiofitRunnerReconnectPolicy reconnect=new BiofitRunnerReconnectPolicy();
        private readonly BiofitRunnerBleRecovery recovery=new BiofitRunnerBleRecovery();
        private string lastRecovery="-";
        private int autoReopens;
        private bool wasReady;
        private BiofitRunnerPracticeProtocol protocol;
        private BiofitRunnerPracticeUi practiceUi;
        private BiofitRunnerPlayChoiceUi playChoice;
        private bool choiceTraining;
        private double practiceSeen,nextGameSnapshot,nextStorageCheck;
        private bool observedRun;
        internal bool AutoReconnectWanted=>reconnect.Armed;
        internal bool ConnectionRequested=>reconnect.Wanted;
        internal bool ExportBusy=>labExport||labRecovery;
        internal readonly BiofitRunnerLabCapture Lab=new BiofitRunnerLabCapture();
        private bool labExport,labRecovery,labReady;
        private double labStartedAt;
        private string labMessage="",selectedArchive="";
        private string LabDirectory=>Path.Combine(Application.persistentDataPath,"RunnerLab");
        internal bool LabBusy=>Lab.Recording||Lab.Saving||labExport||labRecovery;
        internal bool LabCanStart=>!LabBusy&&!busy&&(Ready||TransportCaptureEligible)&&CanChangeMode&&!Application.isEditor;
        private bool TransportCaptureEligible=>selectedRate==100&&connected&&profilesConfirmed&&!paused&&session.ConfigurationOk(1)&&session.ConfigurationOk(2);
        internal string LabMessage=>string.IsNullOrEmpty(labMessage)?Lab.Message:labMessage;
        internal string SelectedArchive=>string.IsNullOrEmpty(selectedArchive)?"Sin archivo seleccionado":Path.GetFileName(selectedArchive);
        internal bool HasArchive=>!string.IsNullOrEmpty(selectedArchive);
        internal bool ArchivePartial=>HasArchive&&selectedArchive.EndsWith(".partial",StringComparison.Ordinal);
        internal bool CanArchive=>!LabBusy;
        // Known tracker addresses from the user's DASH configuration; editable locally.
        private string left="80:45:6B:35:DE:61", right="28:84:85:55:6B:B9";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            var go=new GameObject("BIOFIT RUNNER R0.8");
            DontDestroyOnLoad(go);
            go.AddComponent<BiofitRunnerInputBridge>();
            go.AddComponent<BiofitRunnerMotionRelay>();
            go.AddComponent<BiofitRunnerBleDiagnostic>();
        }
        private void Awake()
        {
            bridge=GetComponent<BiofitRunnerInputBridge>();
            relay=GetComponent<BiofitRunnerMotionRelay>();
            bridge.ActionDispatched+=OnAction;
            timeBase=Time.realtimeSinceStartupAsDouble-TicksToSeconds(System.Diagnostics.Stopwatch.GetTimestamp());
            left=PlayerPrefs.GetString("BiofitRunner.LeftMac",left);
            right=PlayerPrefs.GetString("BiofitRunner.RightMac",right);
            native=new BiofitRunnerNativeAdapter();
            relay.SelectFilter((BiofitRunnerMovementCoreR06.FilterProfile)PlayerPrefs.GetInt("BiofitRunner.FilterR06",0));
            relay.SelectMotor(0); // KH original at cold start
            session.ConfigureRate(selectedRate,axesFiltered);relay.SetRate(selectedRate);
            settingsUi=new BiofitRunnerBleSettingsUi(this);
        }
        // R0.7.1: no BLE request, permission dialog or automatic connection at startup.
        private static double TicksToSeconds(long ticks) => ticks/(double)System.Diagnostics.Stopwatch.Frequency;
        private double BleNow()=>timeBase+TicksToSeconds(System.Diagnostics.Stopwatch.GetTimestamp());
        private int gameAccepted,gameRejected;
        private string lastGameCommand="—";
        internal string GameCommandSummary=>lastGameCommand+" | OK "+gameAccepted+" / RECH "+gameRejected;
        internal bool CanChangeFilter=>CanChangeMode&&!LabBusy&&!busy;
        internal string FilterName=>relay.Filter.ToString().ToUpperInvariant();
        internal int FilterIndex=>(int)relay.Filter;
        internal string MotorName=>relay.MotorName;
        internal int MotorIndex=>relay.MotorIndex;
        internal int AxesRate=>selectedRate;
        internal bool AxesFiltered=>axesFiltered;
        internal string AcquisitionSummary
        {
            get
            {
                var l=session.Get(1);var r=session.Get(2);
                string applied=profilesConfirmed&&l.AppliedRate==selectedRate&&r.AppliedRate==selectedRate?selectedRate+" Hz confirmado":"pendiente";
                return "AXES "+selectedRate+" Hz | "+applied+" | I "+l.EffectiveHz.ToString("F1",System.Globalization.CultureInfo.InvariantCulture)+" / D "+r.EffectiveHz.ToString("F1",System.Globalization.CultureInfo.InvariantCulture)+" Hz";
            }
        }
        internal void SelectRate(int rate)
        {
            if(!CanChangeFilter||(rate!=20&&rate!=50&&rate!=100)||rate==selectedRate)return;
            selectedRate=rate;ReconnectAcquisition();
        }
        internal void ToggleAxesFilter()
        {
            if(!CanChangeFilter||selectedRate==20)return;
            axesFiltered=!axesFiltered;ReconnectAcquisition();
        }
        private async void ReconnectAcquisition()
        {
            // Reopen both GATT links rather than reuse subscriptions with packets in flight.
            // Manual choice is allowed only outside gameplay/capture.
            bool reopen=connected&&reconnect.Wanted&&!Application.isEditor;
            native?.SetSession(false);relay.SetValidatedMotionSession(false);
            if(reopen)
            {
                busy=true;
                try{await Cleanup();}
                catch(Exception e){status="Cambio AXES bloqueado: "+e.Message;reopen=false;}
                finally{busy=false;}
            }
            session.ConfigureRate(selectedRate,axesFiltered);relay.SetRate(selectedRate);
            status="AXES solicitado "+selectedRate+" Hz; "+(reopen?"reconectando":"BUSCAR Y CONECTAR");
            if(reopen&&reconnect.Wanted&&!paused&&!destroying)ConnectAttempt(false);
        }
        internal void SelectMotor(int index)
        {
            if(!CanChangeFilter||index<0||index>4)return;
            native?.SetSession(false);
            relay.SelectMotor(index);
            relay.SetValidatedMotionSession(ReadyAfterReset());
        }
        internal void SelectFilter(int index)
        {
            if(!CanChangeFilter||index<0||index>2)return;
            native?.SetSession(false);
            relay.SelectFilter((BiofitRunnerMovementCoreR06.FilterProfile)index);
            PlayerPrefs.SetInt("BiofitRunner.FilterR06",index);PlayerPrefs.Save();
            relay.SetValidatedMotionSession(ReadyAfterReset());
        }
        private void OnAction(string action)
        {
            lastAction=action;actions++;
            bool delivered=false;
            string before=Lab.Recording&&native!=null?native.Snapshot():"";
            if(native!=null&&native.Available&&native.RunExists&&!paused)
            {
                // Reject a command emitted before a new round/pause boundary.
                if(nativeEpoch==native.Epoch && (Ready||Application.isEditor||action=="ADVANCE_OFF"))
                    delivered=native.Dispatch(action,nativeEpoch);
            }
            if(Lab.Recording)
            {
                double at=BiofitRunnerLabCapture.Now,receipt=relay.CommandReceipt;
                if(double.IsNaN(receipt))receipt=at;
                string outcome=delivered?"GAME_ACCEPTED":native==null||!native.RunExists?"NOT_DISPATCHED":!Ready?"BLE_GATE_REJECTED":!native.Active?"RUN_NOT_ACTIVE":!native.Body?"CLASSIC_MODE":nativeEpoch!=native.Epoch?"EPOCH_REJECTED":"GAME_REJECTED";
                Lab.Evaluation("COMMAND",at,receipt,0,null,relay.CommandAligned-timeBase,-1,action+" "+outcome,
                    relay.DetailedState+"|before="+before+"|after="+(native==null?"NO_NATIVE":native.Snapshot()));
            }
            if(native!=null&&native.Active&&native.Body)
            {
                if(delivered)gameAccepted++;else gameRejected++;
                lastGameCommand=action+(delivered?" [JUEGO]":" [RECHAZADO]");
            }
            lastAction=action+(delivered?" [JUEGO]":" [DETECTADO]");
            Debug.Log("[BIOFIT RUNNER R0.9.2 "+MotorName+"] "+lastAction);
        }
        private void SyncGameplayBoundary()
        {
            if(native==null||!native.Available)return;
            int epoch=native.Epoch;
            if(epoch!=nativeEpoch)
            {
                nativeEpoch=epoch;editorAdvance=false;
                native.SetSession(false);
                relay.SetValidatedMotionSession(false);
            }
            // Relay's validation remains independent for diagnostics outside gameplay.
            native.SetSession(!paused&&native.Active&&(Application.isEditor||Ready));
            native.AllowPractice(!paused&&!native.RunExists&&!Lab.Saving&&!ExportBusy&&!Lab.Faulted&&(Application.isEditor||(Lab.Recording&&Ready)));
        }
        private void EditorControls()
        {
#if UNITY_EDITOR
            if(!Application.isEditor||native==null||!native.Available||!native.Body||!native.Active||paused)return;
            bool forward=false,l=false,r=false,j=false,s=false;
#if ENABLE_INPUT_SYSTEM
            var k=UnityEngine.InputSystem.Keyboard.current;
            if(k!=null){forward=k.wKey.isPressed;l=k.digit1Key.wasPressedThisFrame;r=k.digit2Key.wasPressedThisFrame;j=k.digit3Key.wasPressedThisFrame;s=k.digit4Key.wasPressedThisFrame;}
#elif ENABLE_LEGACY_INPUT_MANAGER
            forward=Input.GetKey(KeyCode.W);l=Input.GetKeyDown(KeyCode.Alpha1);r=Input.GetKeyDown(KeyCode.Alpha2);
            j=Input.GetKeyDown(KeyCode.Alpha3);s=Input.GetKeyDown(KeyCode.Alpha4);
#endif
            if(forward!=editorAdvance){editorAdvance=forward;bridge.SetAdvancing(forward);}
            if(l)bridge.SendLeft();if(r)bridge.SendRight();if(j)bridge.SendJump();if(s)bridge.SendSlide();
#endif
        }
        private static string PacketKind(byte kind)=>kind==1?"STATUS":kind==2?"TRANSPORT":kind==3?"EVENT":kind==4?"AXES":kind==5?"AXREF":"CONFIG";
        private void OnLabObservation(string kind,double aligned,double receipt,byte foot,byte[] bytes,string decision,string state)
        {
            double now=BiofitRunnerLabCapture.Now;
            if(double.IsNaN(receipt))receipt=now;
            Lab.Evaluation("CORE_"+kind,now,receipt,foot,bytes,aligned-timeBase,foot==0?-1:session.Get(foot).Profile,decision,state);
        }
        internal void StartLab()
        {
            if(!LabCanStart)return;
            long free=FreeBytes();
            if(free>=0&&free<256L*1024*1024){labMessage="Espacio insuficiente: libera al menos 256 MB";return;}
            // Reset once per entire session, NEVER on label change; capture recurring latch failures.
            relay.SetValidatedMotionSession(false);
            relay.SetValidatedMotionSession(ReadyAfterReset());
            selectedArchive="";labMessage="";
            labStartedAt=BiofitRunnerLabCapture.Now;
            if(Lab.Start(LabDirectory,labStartedAt))
            {
                relay.SetParallel(true,false);
                relay.Observation+=OnLabObservation;
                Lab.Note("SESSION",BiofitRunnerLabCapture.Now,"START_READY="+Ready,relay.ClassifierState);
                Lab.Note("CAPTURE_MODE",BiofitRunnerLabCapture.Now,Ready?"LABORATORY":"TRANSPORT_START_BLOCKED");
                Lab.Note("CONFIG_SNAPSHOT",BiofitRunnerLabCapture.Now,"R0.9.2 MOTOR="+MotorName+" | FILTER="+FilterName+" | AXRATE="+selectedRate+" | AXFILTER="+(selectedRate>20&&axesFiltered)+" | AXREF="+(selectedRate>20)+" | C86="+BiofitRunnerC86.ModelHash+" | "+FootSummary(1,true)+" | "+FootSummary(2,true),relay.ClassifierState);
                labReady=Ready;
            }
        }
        private bool ReadyAfterReset()=>connected&&!busy&&!paused&&profilesConfirmed&&recovery.Ready&&session.Ready(BleNow());
        internal void LabelLab(string label){if(protocol==null)Lab.Select(label,BiofitRunnerLabCapture.Now);}
        internal async void FinishLab()
        {
            if(!Lab.Recording)return;
            await FinishLabTask("USER_STOP");
        }
        private async Task FinishLabTask(string reason)
        {
            if(!Lab.Recording)return;
            relay.Observation-=OnLabObservation;
            relay.SetParallel(false);
            await Lab.Finish(BiofitRunnerLabCapture.Now,reason);
            selectedArchive=string.IsNullOrEmpty(Lab.SavedPath)?Lab.PartialPath:Lab.SavedPath;
            labMessage=reason=="USER_STOP"?"":Lab.Message+" | "+reason;
        }
        internal void CycleArchive()
        {
            if(!CanArchive)return;
            try
            {
                var files=Directory.Exists(LabDirectory)?Directory.GetFiles(LabDirectory,"BIOFIT_RUNNER_*").Where(p=>p.EndsWith(".csv",StringComparison.Ordinal)||p.EndsWith(".csv.partial",StringComparison.Ordinal)).OrderByDescending(File.GetLastWriteTimeUtc).ToArray():Array.Empty<string>();
                if(files.Length==0){selectedArchive="";labMessage="No hay archivos privados";return;}
                int index=Array.IndexOf(files,selectedArchive);
                selectedArchive=files[(index+1)%files.Length];labMessage="Archivo seleccionado";
            }
            catch(Exception e){labMessage="Historial: "+e.Message;}
        }
        internal async void RecoverLab()
        {
            if(!CanArchive||!ArchivePartial)return;
            labRecovery=true;labMessage="Recuperando parcial...";
            try{string source=selectedArchive;selectedArchive=await Task.Run(()=>BiofitRunnerLabFile.Recover(source));labMessage="Recuperado; original parcial conservado";}
            catch(Exception e){labMessage="No se recupero: "+e.Message;}
            finally{labRecovery=false;}
        }
        internal async void ExportLab(bool alternate)
        {
            if(!CanArchive||!HasArchive||ArchivePartial)return;
            labExport=true;labMessage="Verificando CSV privado...";
            string source=selectedArchive;
            try
            {
                if(!await Task.Run(()=>BiofitRunnerLabFile.Verify(source)))throw new IOException("CSV incompleto o SHA256 incorrecto");
                if(Application.isEditor){labMessage="CSV privado: "+source;labExport=false;return;}
                using(var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using(var activity=player.GetStatic<AndroidJavaObject>("currentActivity"))
                using(var exporter=new AndroidJavaClass("com.biofit.runner.export.BiofitRunnerExportBridge"))
                    exporter.CallStatic(alternate?"startSaf":"startDownloads",activity,new string[]{source},gameObject.name);
                labMessage=alternate?"Elegir destino Android":"Exportando a Descargas...";
            }
            catch(Exception e){labExport=false;labMessage="Error exportacion: "+e.Message+"; privado conservado";}
        }
        [Preserve] public void OnBiofitRunnerExportResult(string value)
        {
            if(!labExport)return;
            labMessage=(value??"").Replace('|',' ');
            if(value!=null&&(value.StartsWith("DONE|",StringComparison.Ordinal)||value.StartsWith("ERROR|",StringComparison.Ordinal)||value.StartsWith("CANCEL|",StringComparison.Ordinal)))
            {labExport=false;labMessage+=value.StartsWith("DONE|",StringComparison.Ordinal)?" - copia verificada":" - privado conservado";}
        }
        private void Push(byte id, byte kind, byte[] data,int epoch)
        {
            if (data==null || epoch!=Volatile.Read(ref generation)) return;
            long ticks=System.Diagnostics.Stopwatch.GetTimestamp();
            if(kind==4&&BiofitRunnerPacketDecoder.TrySplitAxesPair(data,id,out var first,out var second))
            {
                EnqueuePacket(id,kind,first,epoch,ticks,1);
                EnqueuePacket(id,kind,second,epoch,ticks,2);
                return;
            }
            EnqueuePacket(id,kind,data,epoch,ticks,0);
        }
        private void EnqueuePacket(byte id,byte kind,byte[] data,int epoch,long ticks,byte pairMember)
        {
            if(epoch!=Volatile.Read(ref generation))return;
            Lab.Packet("RAW_"+PacketKind(kind),TicksToSeconds(ticks),id,data);
            if (Interlocked.Increment(ref queued)>512)
            {
                Interlocked.Decrement(ref queued); Interlocked.Exchange(ref overflow,1); return;
            }
            queue.Enqueue(new Packet { Id=id,Kind=kind,Generation=epoch,
                Ticks=ticks,PairMember=pairMember,Bytes=(byte[])data.Clone() });
        }
        private static void ConfigReply(Link link,byte[] data)
        {
            if (data==null || data.Length>20) return;
            string s=Encoding.ASCII.GetString(data);
            lock(link.Gate)
                if (link.Reply!=null && (s.StartsWith("ERR,",StringComparison.Ordinal) ||
                    (link.Prefix.StartsWith("D,Q,",StringComparison.Ordinal) ? s==link.Prefix : s.StartsWith(link.Prefix,StringComparison.Ordinal))))
                    link.Reply.TrySetResult((byte[])data.Clone());
        }
        private static async Task<byte[]> Query(Link link,string cmd,string prefix,CancellationToken token)
        {
            using(var deadline=CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                deadline.CancelAfter(TimeSpan.FromSeconds(5));
                var waiter=new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
                lock(link.Gate) { link.Prefix=prefix; link.Reply=waiter; }
                try
                {
                    using(deadline.Token.Register(()=>waiter.TrySetCanceled()))
                    {
                        await link.Config.WriteAsync(Encoding.ASCII.GetBytes(cmd),true,deadline.Token);
                        byte[] reply=await waiter.Task;
                        if(Encoding.ASCII.GetString(reply).StartsWith("ERR,",StringComparison.Ordinal)) throw new InvalidOperationException(Encoding.ASCII.GetString(reply));
                        return reply;
                    }
                }
                finally { lock(link.Gate) { link.Reply=null; link.Prefix=null; } }
            }
        }
        private async Task ConnectOne(IBleAdapter adapter,Link link,string address,int epoch,CancellationToken token)
        {
            using(var deadline=CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                deadline.CancelAfter(TimeSpan.FromSeconds(25)); var ct=deadline.Token;
                status="Conectando tobillo "+link.Id;
                link.Device=await adapter.GetDeviceAsync(address,ct);
                if(link.Device.ConnectionState==BleConnectionState.Connecting || link.Device.ConnectionState==BleConnectionState.Disconnecting)
                    throw new InvalidOperationException("Enlace nativo pendiente; reintentar cuando termine");
                if(link.Device.ConnectionState==BleConnectionState.Connected) await link.Device.DisconnectAsync(ct);
                await link.Device.ConnectAsync(ct);
                if(link.Device.ConnectionState!=BleConnectionState.Connected) throw new InvalidOperationException("GATT no conectado");
                session.SetConnected(link.Id,true);
                var svc=await link.Device.GetServiceAsync(BiofitRunnerBleSession.ServiceUuid,ct);
                link.Config=await svc.GetCharacteristicAsync(BiofitRunnerPacketDecoder.ConfigUuid,ct);
                var st=await svc.GetCharacteristicAsync(BiofitRunnerBleSession.StatusUuid,ct);
                var tx=await svc.GetCharacteristicAsync(BiofitRunnerBleSession.TransportUuid,ct);
                var ev=await svc.GetCharacteristicAsync(BiofitRunnerPacketDecoder.EventUuid,ct);
                var ax=await svc.GetCharacteristicAsync(BiofitRunnerPacketDecoder.AxesUuid,ct);
                await st.SubscribeAsync(b=>Push(link.Id,1,b,epoch),ct);
                await tx.SubscribeAsync(b=>Push(link.Id,2,b,epoch),ct);
                await ev.SubscribeAsync(b=>Push(link.Id,3,b,epoch),ct);
                await ax.SubscribeAsync(b=>Push(link.Id,4,b,epoch),ct);
                if(selectedRate>20){var reference=await svc.GetCharacteristicAsync(BiofitRunnerPacketDecoder.ReferenceUuid,ct);await reference.SubscribeAsync(b=>Push(link.Id,5,b,epoch),ct);}
                await link.Config.SubscribeAsync(b=>{ if(epoch==Volatile.Read(ref generation)){Lab.Packet("RAW_CONFIG",BiofitRunnerLabCapture.Now,link.Id,b);ConfigReply(link,b);} },ct);
                // DASH disables the high-rate raw stream before negotiating BMD.
                // AXSTREAM is enabled only after the per-foot profile/calibration stage.
                await Query(link,"STREAM,0","OK,STREAM,0",ct);
                await Query(link,"AXSTREAM,0","OK,AXSTREAM,0",ct);
                ct.ThrowIfCancellationRequested();
            }
        }
        internal void Connect()
        {
            if(busy||destroying||paused||Lab.Saving||ExportBusy)return;
            if(Application.isEditor){status="Vista previa Unity: BLE real en Android";return;}
            if(!ValidMac(left.Trim())||!ValidMac(right.Trim())||string.Equals(left.Trim(),right.Trim(),StringComparison.OrdinalIgnoreCase))
            {status="MAC invalidas o repetidas; revisar diagnostico";return;}
            if(Ready){status="2/2 TRACKERS LISTOS";return;}
            reconnect.Request(); // only the explicit BUSCAR Y CONECTAR button arms a new manual attempt
            autoReopens=0;lastRecovery="MANUAL";
            ConnectAttempt(false);
        }
        private async void ConnectAttempt(bool automatic)
        {
            if(Application.isEditor) { status="Vista previa Unity: BLE real en Android"; return; }
            if (busy || destroying || paused || !reconnect.Wanted || (automatic&&!reconnect.Armed)) return;
            if (string.IsNullOrWhiteSpace(left) || string.IsNullOrWhiteSpace(right) ||
                string.Equals(left.Trim(),right.Trim(),StringComparison.OrdinalIgnoreCase))
            { status="Direcciones de ambos tobillos deben ser distintas"; return; }
            if(automatic)autoReopens++;
            busy=true; connectStage="PERMISOS"; status=automatic?"Reconectando: pies quietos":"Permisos Bluetooth";
            Debug.Log("[BIOFIT BLE R0.8.2] "+(automatic?"AUTO":"MANUAL")+" inicio");
            Lab.Note("BLE_RECONNECT",BiofitRunnerLabCapture.Now,(automatic?"RETRY":"CONNECT")+"|attempt="+reconnect.Attempts);
            connectCancel=new CancellationTokenSource();
            var token=connectCancel.Token;
            try
            {
                if(connected||links[0].Device!=null||links[1].Device!=null) await Cleanup();
                token.ThrowIfCancellationRequested();
                int epoch=Interlocked.Increment(ref generation);
                var adapter=BleManager.Adapter;
                using(var permission=CancellationTokenSource.CreateLinkedTokenSource(token))
                {
                    permission.CancelAfter(TimeSpan.FromSeconds(45));
                    if(!automatic&&!await adapter.RequestPermissionAsync(permission.Token)) throw new InvalidOperationException("Permitir dispositivos cercanos");
                    // Android can complete the permission callback before Unity receives resume.
                    connectStage="ESPERA_RESUME";
                    while(paused)await Task.Delay(100,permission.Token);
                    connectStage="BLUETOOTH";
                    if(!await adapter.IsAvailableAsync(permission.Token)) throw new InvalidOperationException("Activar Bluetooth");
                }
                // Android permission dialogs can briefly pause Unity before GATT exists.
                if(paused) throw new InvalidOperationException("Volver a la aplicacion y reintentar");
                connectStage="GATT_IZQ";await ConnectOne(adapter,links[0],left.Trim(),epoch,token);
                connectStage="GATT_DER";await ConnectOne(adapter,links[1],right.Trim(),epoch,token);
                token.ThrowIfCancellationRequested();
                connected=true; status="Enlaces abiertos; verificando sesion";
                // Only 100 Hz requests higher BLE priority. Existing GATT links
                // are used; no vendor package replacement or second connection.
                if(selectedRate==100)
                {
                    connectStage="BLE_PRIORITY";
                    foreach(var link in links)
                    {
                        token.ThrowIfCancellationRequested();
                        RequestHighPriority(link);
                    }
                }
                connectStage="CAL_BMD";await ConfigureProfiles(token);
                token.ThrowIfCancellationRequested();
                // Restore R0.6 manual recovery: keep GATT open if calibration/BMD fails.
                // Only an already-authorized automatic attempt is retried on configuration failure.
                if(automatic&&!profilesConfirmed)throw new InvalidOperationException(status);
                if(!profilesConfirmed){status+=" | APLICAR BMD7";Debug.LogWarning("[BIOFIT BLE R0.8.2] "+status);}
                else connectStage="ESPERA_AXES_RELOJ";
            }
            catch(Exception e)
            {
                string failure=connectStage+": "+(e is OperationCanceledException?"tiempo agotado o cancelado":e.GetBaseException().Message);
                await Cleanup();
                status=reconnect.Wanted?"Conexion no completada: "+failure:"Desconectado manualmente";
                Debug.LogWarning("[BIOFIT BLE R0.7.1] "+status);
            }
            finally
            {
                connectCancel.Dispose(); connectCancel=null; busy=false;
                if(!connected&&!destroying&&reconnect.Armed){reconnect.Lost(Time.realtimeSinceStartupAsDouble);Lab.Note("BLE_RECONNECT",BiofitRunnerLabCapture.Now,"RETRY_SCHEDULED|"+status);}
            }
        }
        private void RequestHighPriority(Link link)
        {
            if(selectedRate!=100||Application.isEditor||link.Device==null||
                link.Device.ConnectionState!=BleConnectionState.Connected)return;
            var f=session.Get(link.Id);
            try
            {
                using(var helper=new AndroidJavaClass("com.biofit.runner.ble.BiofitRunnerBlePriority"))
                    f.PriorityRequest=helper.CallStatic<string>("request",link.Device.Id,selectedRate);
            }
            catch(Exception e){f.PriorityRequest="NO_DISPONIBLE_"+e.GetType().Name;}
            // This is only a request result, never evidence of link rate.
            Debug.Log("[BIOFIT BLE R0.9.2.2] "+FootName(link)+" "+f.PriorityRequest);
            Lab.Note("BLE_PRIORITY",BiofitRunnerLabCapture.Now,FootName(link)+"|"+f.PriorityRequest);
        }
        private string FootName(Link link)=>link.Id==1?"IZQ":"DER";
        private async Task WaitFoot(Link link,Func<BiofitRunnerBleSession.FootState,bool> condition,int seconds,CancellationToken token,string failure)
        {
            double end=BleNow()+seconds;
            while(true)
            {
                token.ThrowIfCancellationRequested();
                var f=session.Get(link.Id);double now=BleNow();
                if(link.Device==null||link.Device.ConnectionState!=BleConnectionState.Connected||!f.Connected)
                    throw new InvalidOperationException("Enlace perdido "+FootName(link));
                if(f.Firmware!=0&&(!BiofitRunnerBleSession.Supported(f.Firmware)||(selectedRate>20&&f.Firmware!=300)))
                    throw new InvalidOperationException("FW incompatible "+FootName(link));
                if(BiofitRunnerBleSession.Supported(f.Firmware)&&f.StatusCurrent(now)&&condition(f))return;
                if(now>=end)throw new TimeoutException(FootName(link)+": "+failure);
                await Task.Delay(100,token);
            }
        }
        private static async Task ExpectConfig(Link link,string cmd,string expected,CancellationToken token)
        {
            var b=await Query(link,cmd,expected,token);
            if(Encoding.ASCII.GetString(b)!=expected)throw new InvalidOperationException("ACK incorrecto "+cmd);
        }
        private async Task<int> NegotiateMtu(Link link,CancellationToken token)
        {
            var f=session.Get(link.Id);
            try
            {
                using(var helper=new AndroidJavaClass("com.biofit.runner.ble.BiofitRunnerBlePriority"))
                    f.MtuRequest=helper.CallStatic<string>("requestMtu",link.Device.Id,selectedRate);
            }
            catch(Exception e){f.MtuRequest="NO_DISPONIBLE_"+e.GetType().Name;}
            status=FootName(link)+": negociando MTU para AXPAIR";
            string last="-";
            for(int attempt=0;attempt<3;attempt++)
            {
                await Task.Delay(350,token);
                try
                {
                    var reply=await Query(link,"AXMTU","AXMTU,",token);
                    last=Encoding.ASCII.GetString(reply);
                    if(last.StartsWith("AXMTU,",StringComparison.Ordinal)&&int.TryParse(last.Substring(6),out int mtu)&&mtu>=45&&mtu<=517)
                    {Lab.Note("BLE_MTU",BiofitRunnerLabCapture.Now,FootName(link)+"|"+f.MtuRequest+"|"+last);return mtu;}
                }
                catch(OperationCanceledException) when(token.IsCancellationRequested){throw;}
                catch(Exception e){last=e.Message;}
            }
            throw new InvalidOperationException(FootName(link)+": MTU insuficiente para AXPAIR ("+f.MtuRequest+" / "+last+")");
        }
        private async Task ConfigureOne(Link link,CancellationToken token)
        {
            string name=FootName(link);
            status=name+": esperando FW300 y CAL; pies quietos";
            await WaitFoot(link,f=>f.BasicCalibrationOk,15,token,"CAL/IMU no disponible; revisar postura y alimentacion");
            var initial=session.Get(link.Id);
            session.SetStreaming(link.Id,false);
            await ExpectConfig(link,"AXSTREAM,0","OK,AXSTREAM,0",token);
            await ExpectConfig(link,"STREAM,0","OK,STREAM,0",token);
            if(initial.Firmware==300)
            {
                var rev=Encoding.ASCII.GetString(await Query(link,"AXREV","AXREV,300,",token));
                int revision=rev=="AXREV,300,1"?1:rev=="AXREV,300,2"?2:0;
                if(revision==0)throw new InvalidOperationException(name+": revision FW300 no compatible");
                if(selectedRate==100&&revision!=2)throw new InvalidOperationException(name+": 100 Hz requiere FW300 AXREV2");
                await ExpectConfig(link,"AXCAP","AXCAP,300,20,50,100",token);
                session.ConfirmRevision(link.Id,revision);
                string rate=selectedRate.ToString(System.Globalization.CultureInfo.InvariantCulture);
                string filter=axesFiltered?"1":"0",reference=selectedRate>20?"1":"0";
                await ExpectConfig(link,"AXRATE,"+rate,"OK,AXRATE,"+rate,token);
                await ExpectConfig(link,"AXFILTER,"+filter,"OK,AXFILTER,"+filter,token);
                await ExpectConfig(link,"AXREF,"+reference,"OK,AXREF,"+reference,token);
                await ExpectConfig(link,"AXRATE","AXRATE,"+rate,token);
                await ExpectConfig(link,"AXFILTER","AXFILTER,"+filter,token);
                await ExpectConfig(link,"AXREF","AXREF,"+reference,token);
                if(revision==2)
                {
                    int mtu=selectedRate==100?await NegotiateMtu(link,token):23;
                    string paired=selectedRate==100?"1":"0";
                    await ExpectConfig(link,"AXPAIR,"+paired,"OK,AXPAIR,"+paired,token);
                    await ExpectConfig(link,"AXPAIR","AXPAIR,"+paired,token);
                    session.ConfirmPair(link.Id,selectedRate==100,mtu);
                }
            }
            else if(selectedRate!=20)throw new InvalidOperationException("FW231 solo 20 Hz");
            session.ConfirmRate(link.Id,selectedRate);
            // BMD needs quiet, NOT an anatomical axis map. Keep it independent of XYZ,
            // as in DASH. RUNNER keeps mask 7, not DASH mask 15 (different event stream).
            status=name+": aplicando BMD7; pies quietos";
            session.SetProfile(link.Id,null);
            using(var deadline=CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                deadline.CancelAfter(TimeSpan.FromSeconds(27));
                var confirmed=await BiofitRunnerBmdNegotiation.EnsureAsync(
                    (cmd,prefix,ct)=>Query(link,cmd,prefix,ct),ct=>Task.Delay(250,ct),deadline.Token);
                deadline.Token.ThrowIfCancellationRequested();
                if(!object.ReferenceEquals(initial,session.Get(link.Id)))
                    throw new InvalidOperationException(name+": tracker reiniciado");
                session.SetProfile(link.Id,confirmed);
            }
            if(initial.NeedsAxisRestore(BleNow()))
            {
                // CAL is documented in FW231. It remeasures gravity and tries the saved
                // axis map; no AXIS,RESET, AXIS,APPLY, SAVE or new yaw is issued.
                status=name+": restaurando XYZ; pies apoyados, montaje original";
                var ack=await Query(link,"CAL","OK,CAL",token);
                if(Encoding.ASCII.GetString(ack)!="OK,CAL")throw new InvalidOperationException(name+": CAL sin ACK");
                // Give the firmware time to start processing CAL before checking STATUS.
                await Task.Delay(1500,token);
                await WaitFoot(link,f=>f.BasicCalibrationOk,15,token,"CAL pendiente; inmovilizar");
                if(!object.ReferenceEquals(initial,session.Get(link.Id)))
                    throw new InvalidOperationException(name+": tracker reiniciado");
                // A failed restore is not a transport failure. Still enable stream and
                // preserve BMD readback/diagnostic; the motion gate remains closed.
                var readback=await Query(link,BiofitRunnerBleSession.ProfileQuery,"P,",token);
                session.SetProfile(link.Id,readback);
                if(initial.Profile!=BiofitRunnerBleSession.RequiredMask)
                    throw new InvalidOperationException(name+": BMD7 no confirmado tras CAL");
            }
            // At 100 Hz negotiate both links before either stream begins.
            if(selectedRate!=100)await StartStream(link,token);
        }
        private async Task StartStream(Link link,CancellationToken token)
        {
            string name=FootName(link);var initial=session.Get(link.Id);
            link.AxesRequested=true;
            var stream=await Query(link,BiofitRunnerPacketDecoder.EnableAxes,"OK,AXSTREAM,1",token);
            if(Encoding.ASCII.GetString(stream)!="OK,AXSTREAM,1")throw new InvalidOperationException("AXSTREAM sin ACK");
            if(initial.Firmware==300)await ExpectConfig(link,"AXSTREAM","AXSTREAM,1",token);
            session.SetStreaming(link.Id,true);
            if(!object.ReferenceEquals(initial,session.Get(link.Id)))
                throw new InvalidOperationException(name+": tracker reiniciado");
        }
        private async Task ConfigureProfiles(CancellationToken token)
        {
            profilesConfirmed=false;
            native?.SetSession(false);
            relay.SetValidatedMotionSession(false);
            var failures=new System.Collections.Generic.List<string>();
            // Complete both independent handshakes even if one tracker has a problem.
            foreach(var link in links)
            {
                token.ThrowIfCancellationRequested();
                try{await ConfigureOne(link,token);}
                catch(OperationCanceledException) when(token.IsCancellationRequested){throw;}
                catch(Exception e){failures.Add(FootName(link)+": "+(e is OperationCanceledException?"tiempo agotado":e.Message));}
            }
            if(selectedRate==100&&failures.Count==0)
            {
                foreach(var link in links)
                {
                    token.ThrowIfCancellationRequested();
                    try{await StartStream(link,token);}
                    catch(OperationCanceledException) when(token.IsCancellationRequested){throw;}
                    catch(Exception e){failures.Add(FootName(link)+" STREAM: "+e.Message);break;}
                }
            }
            token.ThrowIfCancellationRequested();
            profilesConfirmed=failures.Count==0&&session.Get(1).Firmware==session.Get(2).Firmware&&links.All(l=>session.Get(l.Id).Profile==BiofitRunnerBleSession.RequiredMask&&session.Get(l.Id).Streaming&&session.Get(l.Id).AppliedRate==selectedRate&&session.ConfigurationOk(l.Id));
            if(!profilesConfirmed)
            {
                foreach(var l in links)
                {
                    session.SetStreaming(l.Id,false);
                    try{if(l.Config!=null&&l.Device!=null&&l.Device.ConnectionState==BleConnectionState.Connected)await ExpectConfig(l,"AXSTREAM,0","OK,AXSTREAM,0",token);}
                    catch(OperationCanceledException) when(token.IsCancellationRequested){throw;}
                    catch(Exception e){failures.Add(FootName(l)+" STOP: "+e.Message);}
                }
                status="Configuracion bloqueada: "+string.Join(" / ",failures);
                return;
            }
            UpdateConfigurationStatus(BleNow());
        }
        private bool AxisRestorePending(double now)=>profilesConfirmed&&links.All(l=>{
            var f=session.Get(l.Id);return f.Connected&&BiofitRunnerBleSession.Supported(f.Firmware)&&f.Profile==BiofitRunnerBleSession.RequiredMask&&f.Streaming&&f.StatusCurrent(now)&&f.BasicCalibrationOk;
        })&&links.Any(l=>session.Get(l.Id).NeedsAxisRestore(now));
        private void UpdateConfigurationStatus(double now)
        {
            if(!profilesConfirmed)return;
            var missing=links.Where(l=>session.Get(l.Id).NeedsAxisRestore(now)).Select(FootName).ToArray();
            status=missing.Length!=0?"XYZ NO "+string.Join("/",missing)+": alinear montaje y APLICAR BMD7":
                session.Ready(now)?"Verificando flujo estable": "GATT activo; control detenido: "+session.BlockReason(now);
        }
        internal void RetryProfile()
        {
            if(Application.isEditor){status="Vista previa Unity: BLE real en Android";return;}
            if(busy||destroying||paused||LabBusy)return;
            if(!connected||!reconnect.Wanted){status="Primero BUSCAR Y CONECTAR";return;}
            ReconnectAcquisition();
        }
        internal bool Busy=>busy;
        internal bool Connected=>connected;
        internal bool Ready=>relay!=null&&relay.ValidatedSession;
        internal bool BodyMode=>native==null||native.Body;
        internal bool CanChangeMode=>native!=null&&native.Available&&!native.RunExists;
        internal string GameplayStatus=>native==null||!native.Available?"HOOK NO DISPONIBLE":(native.Body?(native.Advancing?"AVANZANDO":"DETENIDO"):"CLASICO");
        internal void ToggleControlMode()
        {
            if(!LabBusy&&native!=null&&native.SetBody(!native.Body))SyncGameplayBoundary();
        }
        internal string Status=>Ready?"2/2 TRACKERS LISTOS | AUTO ACTIVO | "+selectedRate+" Hz":status+(reconnect.Armed?" | AUTO ACTIVO":" | AUTO OFF");
        internal string RecoverySummary=>"AUTO "+autoReopens+" | intento "+reconnect.Attempts+" | ultima: "+lastRecovery;
        internal string LastCommand=>lastAction+" | total "+actions;
        internal string LeftMac=>left;
        internal string RightMac=>right;
        internal void SetAddresses(string l,string r)
        {
            if(busy||connected||Lab.Recording)return;
            string a=(l??"").Trim(),b=(r??"").Trim();
            if(!ValidMac(a)||!ValidMac(b)||string.Equals(a,b,StringComparison.OrdinalIgnoreCase))
            { status="MAC invalidas o repetidas; no se guardaron";return; }
            if(a==left&&b==right)return;
            reconnect.Cancel(); // a changed identity needs a new manual connection
            left=a;right=b;
            PlayerPrefs.SetString("BiofitRunner.LeftMac",left);PlayerPrefs.SetString("BiofitRunner.RightMac",right);
            PlayerPrefs.Save();
        }
        private static bool ValidMac(string mac)
        {
            if(mac.Length!=17)return false;
            for(int i=0;i<17;i++)
                if(i%3==2?mac[i]!=':':!Uri.IsHexDigit(mac[i]))return false;
            return true;
        }
        internal string FootSummary(byte id,bool advanced)
        {
            var f=session.Get(id);var a=f.LastAxes;double now=BleNow();
            string basic=(id==1?"IZQUIERDO":"DERECHO")+" | "+(f.Connected?"GATT OK":"SIN ENLACE")+" | FW "+(f.Firmware==0?"?":f.Firmware.ToString())+(f.Firmware==300?" rev "+(f.Revision==0?"?":f.Revision.ToString()):"")+
                "\nBMD "+(f.Profile<0?"?":f.Profile.ToString())+" | CAL "+(f.StatusCurrent(now)?f.CalibrationStatus:"?")+" | XYZ "+(f.StatusCurrent(now)?(f.AnatomicalAxesOk?"OK":"NO"):"?");
            basic+=" | AX "+(f.AppliedRate==0?"?":f.AppliedRate.ToString())+" Hz / "+f.EffectiveHz.ToString("F1",System.Globalization.CultureInfo.InvariantCulture)+" Hz RX";
            if(!advanced)return basic+" | AXES "+(f.AxesCurrent(now)?"OK":"NO");
            return basic+" | reloj "+session.RecentClockSamples(id)+"/8"+
                " | F "+f.Flags.ToString("X2")+
                "\nSTATUS "+f.StatusCount+" | AXES "+f.AxesCount+" | REF "+f.ReferenceCount+" | UP "+f.UpCount+" | LIFT "+f.LiftCount+" | huecos AX "+f.AxesGaps+" | descartes "+f.Rejected+
                "\nAX valid "+f.AxesAccepted+"/"+f.AxesCount+" REF "+f.RefAccepted+"/"+f.ReferenceCount+
                " | RX/valid ms "+Age(f.AxesRxAge(now))+"/"+Age(f.AxesValidAge(now))+
                " | ST "+Age(f.StatusRxAge(now))+" | REF "+Age(f.RefRxAge(now))+"/"+Age(f.RefValidAge(now))+
                "\nRECH t/reloj/orden "+f.TimingRejected+"/"+f.ClockRejected+"/"+f.OrderRejected+" | "+f.LastReject+
                "\nMTU "+f.PeerMtu+" | "+f.MtuRequest+" | PAIR "+(f.PairEnabled?"ON":"OFF")+" | lotes/sueltos "+f.PairCount+"/"+f.PairSingles+
                "\nPRIO "+f.PriorityRequest+" | edad AX/REF "+Ms(f.AxesSensorAgeMs)+"/"+Ms(f.RefSensorAgeMs)+
                " | cola "+Ms(f.AxesQueueMs)+"/"+Ms(f.RefQueueMs)+" ms"+
                "\nMAX edad AX/REF "+Ms(f.AxesSensorAgeMaxMs)+"/"+Ms(f.RefSensorAgeMaxMs)+
                " | AGE NO "+f.AxesAgeRejected+"/"+f.RefAgeRejected+" | notify/gap "+f.FwNotifyMaxMs+"/"+f.FwTransportGapMs+" ms | err "+f.FwNotifyErrors+
                "\nFW AX sel/int/skip "+f.FwSelected+"/"+f.FwAttempts+"/"+f.FwSkipped+" | edad max "+f.FwMaxAgeMs+" ms | IMU "+f.ImuHz+" Hz | clip "+f.NearClip+
                string.Format("\nX {0:F2}g Y {1:F2}g Z {2:F2}g | G {3:F1} dps",a.ForwardG,a.LeftG,a.UpG,a.GyroDps);
        }
        private static string Ms(double n)=>double.IsNaN(n)||double.IsInfinity(n)?"-":n.ToString("F0",System.Globalization.CultureInfo.InvariantCulture);
        private static string Age(double seconds)=>double.IsInfinity(seconds)?"-":Math.Max(0,seconds*1000).ToString("F0",System.Globalization.CultureInfo.InvariantCulture);
        private void Invalidate()
        {
            if(Lab.Recording)Lab.Note("BLE_LINK",BiofitRunnerLabCapture.Now,"INVALIDATE",relay.ClassifierState);
            connected=false; profilesConfirmed=false;wasReady=false;recovery.Reset();reconnect.Interrupted(); Interlocked.Increment(ref generation);
            native?.SetSession(false);
            if(relay!=null) relay.SetValidatedMotionSession(false);
            session.Reset(1); session.Reset(2);
            while(queue.TryDequeue(out _)) Interlocked.Decrement(ref queued);
            Interlocked.Exchange(ref overflow,0);
        }
        private async Task Cleanup()
        {
            Invalidate();
            foreach(var link in links)
            {
                if(link.Device!=null)
                {
                    try
                    {
                        using(var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(5)))
                        {
                            if(link.AxesRequested && link.Config!=null && link.Device.ConnectionState==BleConnectionState.Connected)
                                await link.Config.WriteAsync(Encoding.ASCII.GetBytes("AXSTREAM,0"),true,timeout.Token);
                        }
                    }
                    catch(Exception e) { Debug.LogWarning("[BIOFIT] AXSTREAM OFF no confirmado: "+e.Message); }
                    try
                    {
                        using(var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(5)))
                            if(link.Device.ConnectionState!=BleConnectionState.Disconnected)
                                await link.Device.DisconnectAsync(timeout.Token);
                    }
                    catch(Exception e) { Debug.LogWarning("[BIOFIT] Desconexion no confirmada: "+e.Message); }
                }
                link.Config=null; link.Device=null; link.AxesRequested=false;
            }
        }
        internal void Disconnect(){reconnect.Cancel();Stop("Desconectado manualmente");}
        private async void Stop(string reason)
        {
            lastRecovery=reason;
            if(busy)
            {
                connectCancel?.Cancel(); Invalidate(); return;
            }
            busy=true;
            try { await Cleanup(); status=reason; }
            finally { busy=false; if(!destroying&&reconnect.Armed)reconnect.Lost(Time.realtimeSinceStartupAsDouble); }
        }
        private void Update()
        {
            SyncGameplayBoundary();
            if(Lab.Faulted){if(native!=null&&native.Practice)EndPractice("WRITER_ERROR");else _=FinishLabTask("WRITER_ERROR");}
            TickPlayChoice();
            TickPractice();
            settingsUi?.Tick();
            double now=BleNow();
            if(!Application.isEditor&&!busy&&!connected&&!paused&&!destroying&&reconnect.Take(now))ConnectAttempt(true);
            if(Interlocked.Exchange(ref overflow,0)!=0)
            { Lab.Note("OVERFLOW",BiofitRunnerLabCapture.Now,"BLE_QUEUE_OVERFLOW"); Stop(reconnect.Armed?"Cola saturada; reconectando":"Cola saturada; BUSCAR Y CONECTAR"); return; }
            if(connected)
            {
                foreach(var l in links)
                    if(l.Device==null || l.Device.ConnectionState!=BleConnectionState.Connected)
                    { Lab.Note("BLE_LINK",BiofitRunnerLabCapture.Now,"LINK_LOST|foot="+l.Id); Stop(reconnect.Armed?"Enlace perdido; reconectando, pies quietos":"Enlace perdido; BUSCAR Y CONECTAR"); return; }
            }
            for(int n=0;n<128 && queue.TryDequeue(out Packet p);n++)
            {
                Interlocked.Decrement(ref queued);
                if(p.Generation!=Volatile.Read(ref generation)){Lab.Note("BLE_DROP",BiofitRunnerLabCapture.Now,"OLD_GENERATION");continue;}
                double cb=timeBase+TicksToSeconds(p.Ticks);double aligned=0;
                // The callback may have arrived DURING this Update. Read the
                // SAME monotonic clock after dequeue; do not clamp timestamps.
                double packetNow=BleNow();
                bool eligible=false;
                switch(p.Kind)
                {
                    case 1: eligible=session.ObserveStatus(p.Id,p.Bytes,cb,packetNow); break;
                    case 2: if(packetNow>=cb && packetNow-cb<=BiofitRunnerBleSession.MaxAge) eligible=session.ObserveTransport(p.Id,p.Bytes); break;
                    case 3: eligible=p.Bytes.Length==16&&p.Bytes[2]==4?session.ObserveLift(p.Id,p.Bytes,cb,packetNow,out aligned):session.ObserveUp(p.Id,p.Bytes,cb,packetNow,out aligned); break;
                    case 4:
                        if(p.PairMember==1&&!session.ObservePair(p.Id))break;
                        if(p.PairMember==2&&(session.Rate!=100||!session.Get(p.Id).PairEnabled))break;
                        if(p.PairMember==0&&p.Bytes.Length==20&&p.Bytes[0]==2)session.ObservePairSingle(p.Id);
                        eligible=session.ObserveAxes(p.Id,p.Bytes,cb,packetNow,out aligned);break;
                    case 5: eligible=session.ObserveReference(p.Id,p.Bytes,cb,packetNow,out aligned); break;
                }
                // A hard invalidation clears pending commands immediately. The
                // transient freshness decision is taken once after draining.
                if(relay.ValidatedSession&&((p.Kind==1&&(!session.Get(p.Id).CalibrationOk||!session.ConfigurationOk(p.Id)))||
                    (p.Kind==2&&!session.ConfigurationOk(p.Id))))
                {recovery.ResetReady();relay.SetValidatedMotionSession(false);}
                bool ready=relay.ValidatedSession&&connected&&!busy&&!paused&&profilesConfirmed&&session.Ready(packetNow);
                if(Lab.Recording)Lab.Evaluation("BLE_"+PacketKind(p.Kind),BiofitRunnerLabCapture.Now,TicksToSeconds(p.Ticks),p.Id,p.Bytes,eligible&&p.Kind>=3?aligned-timeBase:double.NaN,session.Get(p.Id).Profile,(eligible?"ELIGIBLE":"REJECTED_OR_NON_UP")+(ready?"|READY":"|GATE_BLOCKED"),relay.ClassifierState);
                if(eligible && ready && p.Kind>=3 && (!Lab.Recording || TicksToSeconds(p.Ticks)>=labStartedAt))
                {
                    bool accepted=p.Kind==4 ? relay.EnqueueAxesPacket(p.Bytes,aligned,TicksToSeconds(p.Ticks)) : p.Kind==5?relay.EnqueueReferencePacket(p.Bytes,aligned,TicksToSeconds(p.Ticks)):relay.EnqueueEventPacket(p.Bytes,aligned,TicksToSeconds(p.Ticks));
                    if(!accepted) { Lab.Note("OVERFLOW",BiofitRunnerLabCapture.Now,"RELAY_QUEUE_OVERFLOW"); Stop(reconnect.Armed?"Cola del clasificador saturada; reconectando":"Cola del clasificador saturada; BUSCAR Y CONECTAR"); return; }
                }
            }
            now=BleNow();
            bool valid=connected&&!busy&&!paused&&profilesConfirmed&&session.Ready(now);
            bool current=recovery.Observe(now,valid);
            if(current!=relay.ValidatedSession) relay.SetValidatedMotionSession(current);
            if(Lab.Recording&&current!=labReady){labReady=current;Lab.Note("SESSION",BiofitRunnerLabCapture.Now,current?"READY":"BLOCKED",relay.ClassifierState);}
            if(current)
            {
                reconnect.ConfirmHealthy(now);connectStage="READY";
                if(!wasReady){Debug.Log("[BIOFIT BLE R0.7.1] BILATERAL_READY | AUTO ACTIVO");Lab.Note("BLE_RECONNECT",BiofitRunnerLabCapture.Now,"BILATERAL_READY|BMD7|CAL_AXES|CLOCK|AXRATE="+selectedRate+"");}
            }
            else reconnect.Interrupted();
            // A closed motion gate does not itself justify disconnecting GATT.
            // Only an expected stream silent for 8s, or lost verified config,
            // persisting 2s more, requests a reconnect. CAL/XYZ is not a radio fault.
            string evidence=connected&&!busy&&!paused&&reconnect.Armed&&profilesConfirmed&&!AxisRestorePending(now)?
                session.TransportFault(now):"";
            if(recovery.ShouldReconnect(now,evidence)){
                lastRecovery=evidence;Lab.Note("BLE_RECONNECT",BiofitRunnerLabCapture.Now,"WATCHDOG_TRANSPORT|"+evidence);
                Debug.LogWarning("[BIOFIT BLE R0.9.2.1] "+evidence);
                Stop("Recuperando transporte: "+evidence);return;
            }
            if(connected&&!busy&&!current&&profilesConfirmed)UpdateConfigurationStatus(now);
            if(Lab.Recording&&now>=nextRateLog){nextRateLog=now+1;Lab.Note("AXRATE_METRICS",BiofitRunnerLabCapture.Now,AcquisitionSummary+" | "+FootSummary(1,true)+" | "+FootSummary(2,true),relay.ClassifierState);}
            wasReady=current;
            SyncGameplayBoundary();
            EditorControls();
        }
        private void TickPlayChoice()
        {
            if(native==null||!native.PracticeAvailable)return;
            if(native.RunExists){playChoice?.Dispose();playChoice=null;return;}
            int request=native.TakeMenuRequest();
            if(request==0)return;
            playChoice?.Dispose();choiceTraining=request==2;
            if(choiceTraining&&Lab.Recording&&Ready)
            {
                string outcome=native.StartSelected(true,false);
                if(outcome=="OK")return;
                playChoice=new BiofitRunnerPlayChoiceUi(true,StartChoice,CloseChoice);
                playChoice.Status(outcome);return;
            }
            playChoice=new BiofitRunnerPlayChoiceUi(choiceTraining,StartChoice,CloseChoice);
            playChoice.Status(Application.isEditor?"VISTA PREVIA":!Ready?"Primero conecta ambos trackers":choiceTraining&&!Lab.Recording?"Inicia grabacion en PRUEBAS o pulsa INICIAR":"2/2 TRACKERS LISTOS");
        }
        private void CloseChoice(){playChoice?.Dispose();playChoice=null;}
        private void StartChoice(bool automatic)
        {
            if(native==null||native.RunExists){playChoice?.Status("PARTIDA ACTIVA");return;}
            if(!Ready&&!Application.isEditor){playChoice?.Status("SETTINGS > BLE > BUSCAR Y CONECTAR");return;}
            if(choiceTraining&&!Lab.Recording&&!Application.isEditor)
            {
                StartLab();
                if(!Lab.Recording){playChoice?.Status("No se pudo iniciar CSV: "+LabMessage);return;}
            }
            native.AllowPractice(Application.isEditor||(Lab.Recording&&Ready));
            string result=native.StartSelected(choiceTraining,automatic);
            if(result=="OK")CloseChoice();else playChoice?.Status(result);
        }
        private long FreeBytes()
        {
#if !UNITY_EDITOR
            try{using(var fs=new AndroidJavaObject("android.os.StatFs",Application.persistentDataPath))return fs.Call<long>("getAvailableBytes");}
            catch(Exception){}
#endif
            return BiofitRunnerLabCapture.AvailableBytes(Application.persistentDataPath);
        }
        private void TickPractice()
        {
            if(native==null||!native.PracticeAvailable)return;
            double at=BiofitRunnerLabCapture.Now;
            if(native.RunExists&&!observedRun){observedRun=true;Lab.Note("CAPTURE_MODE",at,native.Practice?"PRACTICE":"PLAY",native.Snapshot());Lab.Note("GAME_START",at,native.Practice?"PRACTICE":"PLAY",native.Snapshot());}
            else if(!native.RunExists&&observedRun)
            {
                observedRun=false;Lab.Note("GAME_END",at,"RETURN_MENU",native.Snapshot());
                if(Lab.Recording&&protocol==null)_=FinishLabTask("PLAY_END");
            }
            if(Lab.Recording&&native.RunExists&&at>=nextGameSnapshot)
            {
                nextGameSnapshot=at+.10;Lab.Note("GAME_STATE",at,Ready?"READY":"BLE_BLOCKED",native.Snapshot());
            }
            if(Lab.Recording&&at>=nextStorageCheck)
            {
                nextStorageCheck=at+10;long free=FreeBytes();
                Lab.Note("STORAGE",at,"free="+free+"|pending="+Lab.Pending+"|rows="+Lab.Rows);
                if(free>=0&&free<16L*1024*1024)
                {if(native.Practice)EndPractice("LOW_STORAGE");else _=FinishLabTask("LOW_STORAGE");return;}
            }
            if(!native.Practice)
            {
                if(protocol!=null)EndPractice("PRACTICE_EXIT",false);
                practiceUi?.Dispose();practiceUi=null;return;
            }
            if(!Lab.Recording&&!Application.isEditor)
            {
                // Capture stopped or interrupted: no silent continuation without evidence.
                if(!Lab.Saving)native.QuitPractice();
                return;
            }
            if(practiceUi==null)
            {
                practiceUi=new BiofitRunnerPracticeUi(()=>EndPractice("USER_EXIT"));
                practiceSeen=at;
                Lab.Note("PRACTICE_ENTER",at,"WAITING_NATIVE",native.Snapshot());
            }
            if(protocol==null)
            {
                if(native.PracticePlaying&&(Ready||Application.isEditor))
                {
                    protocol=new BiofitRunnerPracticeProtocol();
                    protocol.Changed+=OnPrompt;
                    Lab.Note("PRACTICE_START",at,"50 PROMPTS|300s|motor="+MotorName+"|profile="+FilterName,native.Snapshot());
                    protocol.Begin(at);
                }
                else
                {
                    practiceUi.Show("PREPARANDO PRACTICE","Pies quietos; esperando partida y BLE",0,0,0,Status,Lab.Recording);
                    if(at-practiceSeen>120)EndPractice("START_TIMEOUT");
                    return;
                }
            }
            protocol.Tick(at);
            if(protocol.Finished){EndPractice("PRACTICE_COMPLETE");return;}
            var p=protocol.Current;
            string warning=!native.PracticePlaying?"PARTIDA EN PAUSA":!Ready&&!Application.isEditor?"RECONEXION: PIES QUIETOS":"";
            practiceUi.Show(p.Title,warning.Length!=0?warning:p.Detail,Math.Max(0,protocol.Boundary-at),at-protocol.Start,protocol.Index+1,
                warning.Length!=0?warning+" | "+Status:LastCommand,Lab.Recording);
        }
        private void OnPrompt(int index,BiofitRunnerPracticeProtocol.Prompt p,double scheduled,bool startPrompt)
        {
            double at=BiofitRunnerLabCapture.Now;
            string detail="index="+(index+1)+"|label="+p.Label+"|expected="+p.Expected+"|seconds="+p.Seconds+
                "|scheduled_offset="+(scheduled-protocol.Start).ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+
                "|late_ms="+((at-scheduled)*1000).ToString("F1",System.Globalization.CultureInfo.InvariantCulture)+
                "|ready="+Ready+"|nativePlaying="+native.PracticePlaying;
            if(startPrompt)Lab.Instruction(p.Label,at,detail);
            else Lab.Note("PROMPT_END",at,detail,native.Snapshot());
        }
        private void EndPractice(string reason,bool quit=true)
        {
            if(protocol!=null)
            {
                if(!protocol.Finished)Lab.Note("PROMPT_ABORT",BiofitRunnerLabCapture.Now,"index="+(protocol.Index+1)+"|"+reason,native.Snapshot());
                protocol.Changed-=OnPrompt;protocol=null;
            }
            Lab.Note("PRACTICE_END",BiofitRunnerLabCapture.Now,reason,native==null?"":native.Snapshot());
            native?.SetSession(false);
            if(Lab.Recording)_=FinishLabTask(reason);
            practiceUi?.Dispose();practiceUi=null;
            if(quit)native?.QuitPractice();
        }
        private void OnApplicationPause(bool value)
        {
            paused=value;
            if(value&&Lab.Recording){if(native!=null&&native.Practice)EndPractice("APP_PAUSE",false);else _=FinishLabTask("APP_PAUSE");}
            if(value){recovery.Reset();native?.SetSession(false);relay.SetValidatedMotionSession(false);editorAdvance=false;}
            // Do not cancel the permission dialog itself; no GATT is open then.
            if(value && (connected||links[0].Device!=null||links[1].Device!=null)) Stop("Aplicacion en pausa");
            if(!value&&!connected&&!busy&&reconnect.Armed)reconnect.Lost(Time.realtimeSinceStartupAsDouble);
        }
        private void OnDestroy()
        {
            destroying=true;
            reconnect.Cancel();
            practiceUi?.Dispose();playChoice?.Dispose();
            if(Lab.Recording)_=FinishLabTask("DESTROY");
            if(relay!=null)relay.Observation-=OnLabObservation;
            native?.SetSession(false);
            settingsUi?.Dispose();
            if(bridge!=null) bridge.ActionDispatched-=OnAction;
            if(busy||connected) Disconnect();
        }

    }
}
#endif

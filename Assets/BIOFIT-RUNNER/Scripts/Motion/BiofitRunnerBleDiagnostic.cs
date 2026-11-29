#if UNITY_ANDROID
using System;
using System.Collections.Concurrent;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UniBLE;
using UnityEngine;

namespace Biofit.Runner.Motion
{
    // Diagnostic-only bootstrap: no scene edit, no TrackManager calls.
    // The semantic bridge is private to this object and has no gameplay listeners.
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
        private bool busy, open, connected, destroying, paused;
        private int generation, queued, overflow;
        private double timeBase;
        private string status="Sin conectar", lastAction="—";
        private int actions;
        // Known tracker addresses from the user's DASH configuration; editable locally.
        private string left="80:45:6B:35:DE:61", right="28:84:85:55:6B:B9";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (Application.isEditor) return;
            var go=new GameObject("BIOFIT RUNNER BLE R0.2 (diagnostic)");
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
        }
        private static double TicksToSeconds(long ticks) => ticks/(double)System.Diagnostics.Stopwatch.Frequency;
        private void OnAction(string action) { lastAction=action; actions++; Debug.Log("[BIOFIT RUNNER BLE R0.2] "+action); }
        private void Push(byte id, byte kind, byte[] data,int epoch)
        {
            if (data==null || epoch!=Volatile.Read(ref generation)) return;
            if (Interlocked.Increment(ref queued)>512)
            {
                Interlocked.Decrement(ref queued); Interlocked.Exchange(ref overflow,1); return;
            }
            queue.Enqueue(new Packet { Id=id,Kind=kind,Generation=epoch,
                Ticks=System.Diagnostics.Stopwatch.GetTimestamp(),Bytes=(byte[])data.Clone() });
        }
        private static void ConfigReply(Link link,byte[] data)
        {
            if (data==null || data.Length>20) return;
            string s=Encoding.ASCII.GetString(data);
            lock(link.Gate)
                if (link.Reply!=null && s.StartsWith(link.Prefix,StringComparison.Ordinal))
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
                        return await waiter.Task;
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
                await link.Config.SubscribeAsync(b=>ConfigReply(link,b),ct);
                // Read profile only: never change BMD bits, calibration or NVS.
                try
                {
                    var profile=await Query(link,BiofitRunnerBleSession.ProfileQuery,"P,",ct);
                    session.SetProfile(link.Id,profile);
                }
                catch(OperationCanceledException) when(!ct.IsCancellationRequested)
                { session.SetProfile(link.Id,null); }
                link.AxesRequested=true; // best-effort AXSTREAM,0 even if acknowledgement is lost
                var ack=await Query(link,BiofitRunnerPacketDecoder.EnableAxes,"OK,AXSTREAM,1",ct);
                session.SetStreaming(link.Id,Encoding.ASCII.GetString(ack)=="OK,AXSTREAM,1");
                ct.ThrowIfCancellationRequested();
            }
        }
        private async void Connect()
        {
            if (busy || connected || destroying) return;
            if (string.IsNullOrWhiteSpace(left) || string.IsNullOrWhiteSpace(right) ||
                string.Equals(left.Trim(),right.Trim(),StringComparison.OrdinalIgnoreCase))
            { status="Direcciones de ambos tobillos deben ser distintas"; return; }
            busy=true; status="Permisos Bluetooth"; lastAction="—"; actions=0;
            int epoch=Interlocked.Increment(ref generation);
            connectCancel=new CancellationTokenSource();
            var token=connectCancel.Token;
            try
            {
                var adapter=BleManager.Adapter;
                using(var permission=CancellationTokenSource.CreateLinkedTokenSource(token))
                {
                    permission.CancelAfter(TimeSpan.FromSeconds(45));
                    if(!await adapter.RequestPermissionAsync(permission.Token)) throw new InvalidOperationException("Permitir dispositivos cercanos");
                    if(!await adapter.IsAvailableAsync(permission.Token)) throw new InvalidOperationException("Activar Bluetooth");
                }
                // Android permission dialogs can briefly pause Unity before GATT exists.
                if(paused) throw new InvalidOperationException("Volver a la aplicacion y reintentar");
                await ConnectOne(adapter,links[0],left.Trim(),epoch,token);
                await ConnectOne(adapter,links[1],right.Trim(),epoch,token);
                token.ThrowIfCancellationRequested();
                connected=true; status="Enlaces abiertos; verificando sesion";
            }
            catch(Exception e)
            {
                status="Conexion no completada: "+e.Message;
                await Cleanup();
            }
            finally
            {
                connectCancel.Dispose(); connectCancel=null; busy=false;
            }
        }
        private void Invalidate()
        {
            connected=false; Interlocked.Increment(ref generation);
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
        private async void Disconnect()
        {
            if(busy)
            {
                connectCancel?.Cancel(); Invalidate(); return;
            }
            busy=true;
            try { await Cleanup(); status="Desconectado"; }
            finally { busy=false; }
        }
        private void Update()
        {
            if(Interlocked.Exchange(ref overflow,0)!=0)
            { status="Cola saturada; desconectar y reconectar"; Disconnect(); return; }
            if(connected)
            {
                foreach(var l in links)
                    if(l.Device==null || l.Device.ConnectionState!=BleConnectionState.Connected)
                    { status="Enlace perdido"; Disconnect(); return; }
            }
            double now=Time.realtimeSinceStartupAsDouble;
            for(int n=0;n<128 && queue.TryDequeue(out Packet p);n++)
            {
                Interlocked.Decrement(ref queued);
                if(p.Generation!=Volatile.Read(ref generation)) continue;
                double cb=timeBase+TicksToSeconds(p.Ticks); double aligned=0;
                // Stopwatch and Unity epochs are bridged at Awake. Clamp tiny rounding
                // error only; never replace sensor time with frame arrival.
                if(cb>now && cb-now<0.01d) cb=now;
                bool eligible=false;
                switch(p.Kind)
                {
                    case 1: session.ObserveStatus(p.Id,p.Bytes,cb,now); break;
                    case 2: session.ObserveTransport(p.Id,p.Bytes); break;
                    case 3: eligible=session.ObserveUp(p.Id,p.Bytes,cb,now,out aligned); break;
                    case 4: eligible=session.ObserveAxes(p.Id,p.Bytes,cb,now,out aligned); break;
                }
                bool ready=connected && session.Ready(now);
                if(ready!=relay.ValidatedSession) relay.SetValidatedMotionSession(ready);
                if(eligible && ready)
                {
                    bool accepted=p.Kind==4 ? relay.EnqueueAxesPacket(p.Bytes,aligned) : relay.EnqueueEventPacket(p.Bytes,aligned);
                    if(!accepted) { status="Cola del clasificador saturada"; Disconnect(); return; }
                }
            }
            bool current=connected && session.Ready(now);
            if(current!=relay.ValidatedSession) relay.SetValidatedMotionSession(current);
        }
        private void OnApplicationPause(bool value)
        {
            paused=value;
            // Do not cancel the permission dialog itself; no GATT is open then.
            if(value && (connected||links[0].Device!=null||links[1].Device!=null)) Disconnect();
        }
        private void OnDestroy()
        {
            destroying=true;
            if(bridge!=null) bridge.ActionDispatched-=OnAction;
            if(busy||connected) Disconnect();
        }
        private GUIStyle labelStyle, buttonStyle, fieldStyle;
        private void InitStyles()
        {
            if(labelStyle!=null) return;
            labelStyle=new GUIStyle(GUI.skin.label){fontSize=24,wordWrap=true};
            buttonStyle=new GUIStyle(GUI.skin.button){fontSize=24};
            fieldStyle=new GUIStyle(GUI.skin.textField){fontSize=24};
        }
        private void Label(string text) { GUILayout.Label(text,labelStyle); }
        private void ShowFoot(byte id,double now)
        {
            var f=session.Get(id); var a=f.LastAxes;
            Label((id==1?"IZQUIERDO":"DERECHO")+" | "+(f.Connected?"GATT OK":"—")+" | FW "+(f.Firmware==0?"?":f.Firmware.ToString()));
            Label("BMD "+(f.Profile<0?"?":f.Profile.ToString())+" | CAL/EJES "+(f.StatusCurrent(now)&&f.CalibrationOk?"OK":"NO")+" | reloj "+session.RecentClockSamples(id)+"/8");
            Label("STATUS "+f.StatusCount+" | AXES "+f.AxesCount+" | UP "+f.UpCount+" | descartes "+f.Rejected);
            Label(string.Format("X {0:F2}g   Y {1:F2}g   Z {2:F2}g",a.ForwardG,a.LeftG,a.UpG));
        }
        private Vector2 scroll;
        private void OnGUI()
        {
            if(Application.isEditor) return;
            InitStyles();
            Rect safe=Screen.safeArea; float scale=Mathf.Max(0.5f,safe.width/720f);
            Matrix4x4 previous=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(new Vector3(safe.x,Screen.height-safe.yMax,0),Quaternion.identity,new Vector3(scale,scale,1));
            float h=safe.height/scale;
            if(!open)
            {
                if(GUI.Button(new Rect(12,12,208,68),"BIOFIT BLE",buttonStyle)) open=true;
            }
            else
            {
                GUILayout.BeginArea(new Rect(12,12,696,Mathf.Max(100,h-24)),GUI.skin.box);
                scroll=GUILayout.BeginScrollView(scroll);
                Label("BIOFIT RUNNER | BLE R0.2 — DIAGNOSTICO");
                Label("Probar desde el menu, no durante una partida. No controla al gato.");
                Label(status);
                GUI.enabled=!busy&&!connected;
                Label("MAC izquierda"); left=GUILayout.TextField(left,fieldStyle,GUILayout.Height(50));
                Label("MAC derecha"); right=GUILayout.TextField(right,fieldStyle,GUILayout.Height(50));
                if(GUILayout.Button("CONECTAR DOS TOBILLOS",buttonStyle,GUILayout.Height(66))) Connect();
                GUI.enabled=busy||connected;
                if(GUILayout.Button("DESCONECTAR / CANCELAR",buttonStyle,GUILayout.Height(58))) Disconnect();
                GUI.enabled=true;
                double now=Time.realtimeSinceStartupAsDouble;
                ShowFoot(1,now); ShowFoot(2,now);
                Label(relay.ValidatedSession?"SESION R0.1 HABILITADA (solo comandos de diagnostico)":"SESION BLOQUEADA: requiere FW231/BMD7/ejes/relojes/AXES en ambos");
                Label("Ultimo comando: "+lastAction+" | total "+actions);
                if(GUILayout.Button("CERRAR PANEL",buttonStyle,GUILayout.Height(58))) open=false;
                GUILayout.EndScrollView(); GUILayout.EndArea();
            }
            GUI.matrix=previous;
        }
    }
}
#endif

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Biofit.Runner.Motion
{
    /// <summary>
    /// Entrada de señales normalizadas ya alineadas temporalmente. NO abre BLE
    /// ni altera la escena original de Trash Dash. El futuro receptor BLE debe
    /// comprobar identidades de ambos tobillos, perfil BMD confirmado = 7,
    /// configuración AXES y alineación de relojes ANTES de habilitar control.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class BiofitRunnerMotionRelay : MonoBehaviour
    {
        [SerializeField] private BiofitRunnerInputBridge inputBridge;
        [SerializeField] private bool verboseDiagnostic;
        private readonly object gate = new object();
        private readonly Queue<Packet> packets = new Queue<Packet>();
        private readonly BiofitRunnerMovementCoreR08 classifier = new BiofitRunnerMovementCoreR08();
        private bool validatedSession;
        private bool parallel;
        private readonly BiofitRunnerMovementCoreR08[] shadows={new BiofitRunnerMovementCoreR08(),new BiofitRunnerMovementCoreR08(),new BiofitRunnerMovementCoreR08()};
        private Packet currentPacket;
        private bool processingPacket;
        private double tickTime;
        public void SetParallel(bool enabled)
        {
            parallel=false;
            for(int i=0;i<shadows.Length;i++)shadows[i].SetProfile((BiofitRunnerMovementCoreR06.FilterProfile)i);
            parallel=enabled;
        }
        private void ShadowNote(int i,string kind,string decision)
        {
            if(!parallel||i==(int)classifier.Profile)return;
            var c=shadows[i];
            double t=processingPacket?currentPacket.AlignedSeconds:Time.realtimeSinceStartupAsDouble;
            double receipt=processingPacket?currentPacket.ReceiptSeconds:double.NaN;
            Observation?.Invoke("SHADOW_"+kind,t,receipt,0,null,decision,c.DetailSnapshot);
        }

        private struct Packet
        {
            public byte[] Data;
            public double AlignedSeconds,ReceiptSeconds;
            public bool Axes;
        }

        public event Action<string,double,double,byte,byte[],string,string> Observation;
        public string ClassifierState=>classifier.StateSnapshot;
        public string DetailedState=>classifier.DetailSnapshot;
        public double CommandAligned=>processingPacket?currentPacket.AlignedSeconds:Time.realtimeSinceStartupAsDouble;
        public double CommandReceipt=>processingPacket?currentPacket.ReceiptSeconds:double.NaN;
        public BiofitRunnerMovementCoreR06.FilterProfile Filter=>classifier.Profile;
        public void SelectFilter(BiofitRunnerMovementCoreR06.FilterProfile profile)
        {
            SetValidatedMotionSession(false);
            classifier.SetProfile(profile);
        }
        public bool ValidatedSession { get { return validatedSession; } }

        private void Awake()
        {
            if (inputBridge == null)
                inputBridge = GetComponent<BiofitRunnerInputBridge>();
            classifier.ActionEmitted += OnAction;
            classifier.Diagnostic += OnDiagnostic;
            for(int i=0;i<shadows.Length;i++)
            {
                int index=i;
                shadows[i].SetProfile((BiofitRunnerMovementCoreR06.FilterProfile)i);
                shadows[i].ActionEmitted+=a=>ShadowNote(index,"COMMAND",a.ToString());
                shadows[i].Diagnostic+=s=>ShadowNote(index,"DIAGNOSTIC",s);
            }
        }

        // Llamar exclusivamente desde el hilo principal cuando el receptor
        // BLE haya confirmado FW/perfil y ambas identidades izquierda/derecha.
        public void SetValidatedMotionSession(bool ready)
        {
            bool previous=validatedSession;
            validatedSession = ready && inputBridge != null;
            if(previous!=validatedSession)Observation?.Invoke("GATE",Time.realtimeSinceStartupAsDouble,double.NaN,0,null,validatedSession?"READY":"BLOCKED",classifier.StateSnapshot);
            if (!validatedSession)
            {
                lock (gate) packets.Clear();
                classifier.Reset();
                if(parallel)foreach(var c in shadows)c.Reset();
                if (inputBridge != null) inputBridge.SetAdvancing(false);
            }
        }

        // El proveedor BLE puede encolar desde un callback NO-Unity.
        // No acceder a objetos Unity desde dicho callback.
        public bool EnqueueAxesPacket(byte[] data, double alignedUnitySeconds,double receiptSeconds=double.NaN)
        {
            return Enqueue(data, alignedUnitySeconds, true,receiptSeconds);
        }
        public bool EnqueueEventPacket(byte[] data, double alignedUnitySeconds,double receiptSeconds=double.NaN)
        {
            return Enqueue(data, alignedUnitySeconds, false,receiptSeconds);
        }
        private bool Enqueue(byte[] data, double time, bool axes,double receiptSeconds)
        {
            if (data == null || double.IsNaN(time) || double.IsInfinity(time))
                return false;
            byte[] copy = (byte[])data.Clone();
            lock (gate)
            {
                if (packets.Count >= 256) // fail closed; no movimiento antiguo
                {
                    packets.Clear();
                    return false;
                }
                packets.Enqueue(new Packet { Data = copy,
                    AlignedSeconds = time, Axes = axes,ReceiptSeconds=receiptSeconds });
            }
            return true;
        }

        private void Update()
        {
            if (!validatedSession) return;
            for (int n = 0; n < 100; n++)
            {
                Packet packet;
                lock (gate)
                {
                    if (packets.Count == 0) break;
                    packet = packets.Dequeue();
                }
                currentPacket=packet;processingPacket=true;
                if (packet.Axes)
                {
                    AnkleAxes sample;
                    ushort sequence;
                    uint sensorMs;
                    if (BiofitRunnerPacketDecoder.TryAxes(packet.Data,
                        packet.AlignedSeconds, out sample, out sequence, out sensorMs))
                    {
                        bool ok=classifier.FeedAxes(sample);
                        Observation?.Invoke("AXES",packet.AlignedSeconds,packet.ReceiptSeconds,sample.Foot,packet.Data,(ok?"FEED_OK|":"FEED_REJECTED|")+classifier.LastAxesReason,classifier.DetailSnapshot);
                        if(parallel)for(int i=0;i<shadows.Length;i++)if(i!=(int)classifier.Profile)
                        {
                            var c=shadows[i];bool accepted=c.FeedAxes(sample);
                            Observation?.Invoke("SHADOW_AXES",packet.AlignedSeconds,packet.ReceiptSeconds,sample.Foot,packet.Data,(accepted?"FEED_OK|":"FEED_REJECTED|")+c.LastAxesReason,c.DetailSnapshot);
                        }
                    }
                }
                else
                {
                    byte foot; uint sensorMs; ushort sequence; float upG;
                    if (BiofitRunnerPacketDecoder.TryUp(packet.Data,
                        out foot, out sensorMs, out sequence, out upG))
                    {
                        bool ok=classifier.FeedUp(foot, packet.AlignedSeconds, upG);
                        Observation?.Invoke("EVENT",packet.AlignedSeconds,packet.ReceiptSeconds,foot,packet.Data,ok?"PAIR_ACCEPTED":classifier.LastUpReason,classifier.DetailSnapshot);
                        if(parallel)for(int i=0;i<shadows.Length;i++)if(i!=(int)classifier.Profile)
                        {
                            var c=shadows[i];bool accepted=c.FeedUp(foot,packet.AlignedSeconds,upG);
                            Observation?.Invoke("SHADOW_EVENT",packet.AlignedSeconds,packet.ReceiptSeconds,foot,packet.Data,accepted?"PAIR_ACCEPTED":c.LastUpReason,c.DetailSnapshot);
                        }
                    }
                }
                processingPacket=false;
            }
            tickTime=Time.realtimeSinceStartupAsDouble;
            classifier.Tick(tickTime);
            if(parallel)for(int i=0;i<shadows.Length;i++)if(i!=(int)classifier.Profile)shadows[i].Tick(tickTime);
        }

        private void OnAction(MotionAction a)
        {
            if (!validatedSession || inputBridge == null) return;
            switch (a)
            {
                case MotionAction.Left: inputBridge.SendLeft(); break;
                case MotionAction.Right: inputBridge.SendRight(); break;
                case MotionAction.Jump: inputBridge.SendJump(); break;
                case MotionAction.Slide: inputBridge.SendSlide(); break;
                case MotionAction.AdvanceOn: inputBridge.SetAdvancing(true); break;
                case MotionAction.AdvanceOff: inputBridge.SetAdvancing(false); break;
                case MotionAction.Walk: inputBridge.SendSpeed(false); break;
                case MotionAction.Run: inputBridge.SendSpeed(true); break;
            }
        }
        private void OnDiagnostic(string s)
        {
            Observation?.Invoke("DIAGNOSTIC",processingPacket?currentPacket.AlignedSeconds:Time.realtimeSinceStartupAsDouble,processingPacket?currentPacket.ReceiptSeconds:double.NaN,0,null,s,classifier.DetailSnapshot);
            if (verboseDiagnostic) Debug.Log("[BIOFIT RUNNER MOTION] "+s,this);
        }
        private void OnDisable()
        {
            SetValidatedMotionSession(false);
        }
    }
}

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
        private readonly BiofitRunnerC86 c86=new BiofitRunnerC86();
        private BiofitRunnerMovementCoreR09[] motors;
        private int motor;
        private bool resetting;
        public int MotorIndex=>motor;
        public string MotorName=>motor==0?"R08":motors[motor-1].Motor.ToString();
        public void SelectMotor(int value)
        {
            if(value<0||value>4)return;
            SetValidatedMotionSession(false);motor=value;
        }
        private bool NeedVariants=>parallel||motor!=0;
        private bool legacyParallel;
        private static string ActionToken(MotionAction a)=>a==MotionAction.AdvanceOn?"ADVANCE_ON":a==MotionAction.AdvanceOff?"ADVANCE_OFF":a.ToString().ToUpperInvariant();
        private double available;
        private string lastModelSnapshot="";
        private void MotorNote(int index,string kind,string decision)
        {
            if(!parallel)return;
            var c=motors[index];
            Observation?.Invoke("MOTOR_"+kind,processingPacket?currentPacket.AlignedSeconds:available,
                processingPacket?currentPacket.ReceiptSeconds:double.NaN,0,null,decision,
                "motor="+c.Motor+"|active="+(motor==index+1)+"|"+c.DetailSnapshot+"|"+c86.Snapshot);
        }
        private void ReferenceNote(MotionAction a)
        {
            if(parallel)Observation?.Invoke("MOTOR_COMMAND",CommandAligned,CommandReceipt,0,null,ActionToken(a)+(motor==0?" ACTIVE_PROPOSAL":" NOT_DISPATCHED"),"motor=R08|active="+(motor==0)+"|"+classifier.DetailSnapshot);
            if(motor==0)OnAction(a);
        }
        private void VariantAction(int i,MotionAction a)
        {
            MotorNote(i,"COMMAND",ActionToken(a)+(motor==i+1?" ACTIVE_PROPOSAL":" NOT_DISPATCHED"));
            if(motor==i+1)OnAction(a);
        }
        private void AdvanceModel(double t,bool inclusive){if(NeedVariants)c86.Advance(t,inclusive);}
        private static double Axis(byte[] b,int i)=>unchecked((short)(b[i]|b[i+1]<<8));

        private bool parallel;
        private readonly BiofitRunnerMovementCoreR08[] shadows={new BiofitRunnerMovementCoreR08(),new BiofitRunnerMovementCoreR08(),new BiofitRunnerMovementCoreR08()};
        private Packet currentPacket;
        private bool processingPacket;
        private double tickTime;
        public void SetParallel(bool enabled,bool compareLegacyProfiles=true)
        {
            parallel=false;
            for(int i=0;i<shadows.Length;i++)shadows[i].SetProfile((BiofitRunnerMovementCoreR06.FilterProfile)i);
            parallel=enabled;legacyParallel=enabled&&compareLegacyProfiles;
            // Capture starts from the same clean epoch for all five motors.
            if(enabled){bool ready=validatedSession;SetValidatedMotionSession(false);SetValidatedMotionSession(ready);}
        }
        private void ShadowNote(int i,string kind,string decision)
        {
            if(!legacyParallel||i==(int)classifier.Profile)return;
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
        public string ClassifierState=>"motor="+MotorName+"|"+(motor==0?classifier.StateSnapshot:motors[motor-1].StateSnapshot);
        public string DetailedState=>"motor="+MotorName+"|"+(motor==0?classifier.DetailSnapshot:motors[motor-1].DetailSnapshot+"|"+c86.Snapshot);
        public double CommandAligned=>processingPacket?currentPacket.AlignedSeconds:Time.realtimeSinceStartupAsDouble;
        public double CommandReceipt=>processingPacket?currentPacket.ReceiptSeconds:double.NaN;
        public BiofitRunnerMovementCoreR06.FilterProfile Filter=>classifier.Profile;
        public void SelectFilter(BiofitRunnerMovementCoreR06.FilterProfile profile)
        {
            SetValidatedMotionSession(false);
            classifier.SetProfile(profile);
            if(motors!=null)foreach(var c in motors)c.SetProfile(profile);
        }
        public bool ValidatedSession { get { return validatedSession; } }

        private void Awake()
        {
            if (inputBridge == null)
                inputBridge = GetComponent<BiofitRunnerInputBridge>();
            motors=new[]{new BiofitRunnerMovementCoreR09(BiofitRunnerMovementCoreR09.Variant.K08,c86.Context),
                new BiofitRunnerMovementCoreR09(BiofitRunnerMovementCoreR09.Variant.KJ,c86.Context),
                new BiofitRunnerMovementCoreR09(BiofitRunnerMovementCoreR09.Variant.H,c86.Context),
                new BiofitRunnerMovementCoreR09(BiofitRunnerMovementCoreR09.Variant.KH,c86.Context)};
            for(int i=0;i<motors.Length;i++)
            {
                int index=i;
                motors[i].ActionEmitted+=a=>VariantAction(index,a);
                motors[i].Diagnostic+=s=>MotorNote(index,"DIAGNOSTIC",s);
            }
            classifier.ActionEmitted += ReferenceNote;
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
            if(previous!=validatedSession){c86.Gate(Time.realtimeSinceStartupAsDouble,validatedSession);lastModelSnapshot="";}
            if (!validatedSession)
            {
                resetting=true;
                lock (gate) packets.Clear();
                classifier.Reset();
                if(motors!=null)foreach(var c in motors)c.Reset();
                resetting=false;
                if(legacyParallel)foreach(var c in shadows)c.Reset();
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
                available=Time.realtimeSinceStartupAsDouble;
                AdvanceModel(available,false);
                if (packet.Axes)
                {
                    AnkleAxes sample;
                    ushort sequence;
                    uint sensorMs;
                    if (BiofitRunnerPacketDecoder.TryAxes(packet.Data,
                        packet.AlignedSeconds, out sample, out sequence, out sensorMs))
                    {
                        if(NeedVariants)c86.FeedAxes(sample.Foot-1,sample.Time,available,
                            Axis(packet.Data,8)/1000.0,Axis(packet.Data,10)/1000.0,Axis(packet.Data,12)/1000.0,
                            Axis(packet.Data,14)/10.0,Axis(packet.Data,16)/10.0,Axis(packet.Data,18)/10.0);
                        bool ok=classifier.FeedAxes(sample);
                        if(NeedVariants)for(int i=0;i<motors.Length;i++)
                        {
                            var c=motors[i];c.SetWall(available);c.FeedAxes(sample);
                        }
                        Observation?.Invoke("AXES",packet.AlignedSeconds,packet.ReceiptSeconds,sample.Foot,packet.Data,(ok?"FEED_OK|":"FEED_REJECTED|")+classifier.LastAxesReason,"motor=R08|"+classifier.DetailSnapshot);
                        if(legacyParallel)for(int i=0;i<shadows.Length;i++)if(i!=(int)classifier.Profile)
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
                        if(NeedVariants)c86.FeedUp(foot-1,packet.AlignedSeconds,available,Axis(packet.Data,12)/1000.0);
                        bool ok=classifier.FeedUp(foot, packet.AlignedSeconds, upG);
                        if(NeedVariants)for(int i=0;i<motors.Length;i++)
                        {
                            var c=motors[i];c.SetWall(available);c.FeedUp(foot,packet.AlignedSeconds,upG);
                        }
                        Observation?.Invoke("EVENT",packet.AlignedSeconds,packet.ReceiptSeconds,foot,packet.Data,ok?"PAIR_ACCEPTED":classifier.LastUpReason,"motor=R08|"+classifier.DetailSnapshot);
                        if(legacyParallel)for(int i=0;i<shadows.Length;i++)if(i!=(int)classifier.Profile)
                        {
                            var c=shadows[i];bool accepted=c.FeedUp(foot,packet.AlignedSeconds,upG);
                            Observation?.Invoke("SHADOW_EVENT",packet.AlignedSeconds,packet.ReceiptSeconds,foot,packet.Data,accepted?"PAIR_ACCEPTED":c.LastUpReason,c.DetailSnapshot);
                        }
                    }
                }
                processingPacket=false;
            }
            tickTime=Time.realtimeSinceStartupAsDouble;
            available=tickTime;AdvanceModel(tickTime,false);
            classifier.Tick(tickTime);
            if(NeedVariants)foreach(var c in motors)c.Tick(tickTime);
            AdvanceModel(tickTime,true);
            if(parallel&&c86.Snapshot!=lastModelSnapshot){lastModelSnapshot=c86.Snapshot;Observation?.Invoke("C86",tickTime,double.NaN,0,null,"SCORE",lastModelSnapshot);}
            if(legacyParallel)for(int i=0;i<shadows.Length;i++)if(i!=(int)classifier.Profile)shadows[i].Tick(tickTime);
        }

        private void OnAction(MotionAction a)
        {
            if (resetting || !validatedSession || inputBridge == null) return;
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
            Observation?.Invoke("DIAGNOSTIC",processingPacket?currentPacket.AlignedSeconds:Time.realtimeSinceStartupAsDouble,processingPacket?currentPacket.ReceiptSeconds:double.NaN,0,null,s,"motor=R08|"+classifier.DetailSnapshot);
            if (verboseDiagnostic) Debug.Log("[BIOFIT RUNNER MOTION] "+s,this);
        }
        private void OnDisable()
        {
            SetValidatedMotionSession(false);
        }
    }
}

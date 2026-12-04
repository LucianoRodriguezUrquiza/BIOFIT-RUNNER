using System;
using System.Collections.Generic;
using UnityEngine;
namespace Biofit.Runner.Motion
{
    [DefaultExecutionOrder(-100)]
    public sealed class BiofitRunnerMotionRelay:MonoBehaviour
    {
        [SerializeField] private BiofitRunnerInputBridge inputBridge;
        [SerializeField] private bool verboseDiagnostic;
        readonly object gate=new object();
        readonly Queue<Packet> packets=new Queue<Packet>();
        readonly BiofitRunnerC86 c86=new BiofitRunnerC86();
        BiofitRunnerMovementCoreR09 historical;
        BiofitRunnerMovementCoreR092[] variants;
        readonly BiofitRunnerMovementCoreR08[] shadows={new BiofitRunnerMovementCoreR08(),new BiofitRunnerMovementCoreR08(),new BiofitRunnerMovementCoreR08()};
        static readonly string[] Names={"KH","KH1_S_GUARD","KH2_L_PASO","KH3_AX_DIR","KH4_LIFT_C"};
        bool validatedSession,parallel,legacyParallel,resetting,processingPacket;
        int motor,rate=20;
        double available,epochStart;
        Packet currentPacket;
        string lastModelSnapshot="";
        BiofitRunnerMovementCoreR06.FilterProfile profile;
        struct Packet{public byte[] Data;public double AlignedSeconds,ReceiptSeconds;public byte Kind;}
        public event Action<string,double,double,byte,byte[],string,string> Observation;
        public int MotorIndex=>motor;
        public string MotorName=>Names[motor];
        public BiofitRunnerMovementCoreR06.FilterProfile Filter=>profile;
        public string ClassifierState=>"motor="+MotorName+"|"+(motor==0?historical.StateSnapshot:variants[motor-1].StateSnapshot);
        public string DetailedState=>"motor="+MotorName+"|"+(motor==0?historical.DetailSnapshot:variants[motor-1].DetailSnapshot)+"|"+c86.Snapshot;
        public double CommandAligned=>processingPacket?currentPacket.AlignedSeconds:Time.realtimeSinceStartupAsDouble;
        public double CommandReceipt=>processingPacket?currentPacket.ReceiptSeconds:double.NaN;
        public bool ValidatedSession=>validatedSession;
        public void SelectMotor(int value){if(value<0||value>4)return;SetValidatedMotionSession(false);motor=value;}
        public void SelectFilter(BiofitRunnerMovementCoreR06.FilterProfile value){
            SetValidatedMotionSession(false);
            profile=Enum.IsDefined(typeof(BiofitRunnerMovementCoreR06.FilterProfile),value)?value:BiofitRunnerMovementCoreR06.FilterProfile.Equilibrado;
            historical?.SetProfile(profile);if(variants!=null)foreach(var v in variants)v.SetProfile(profile);
        }
        public void SetRate(int value){
            if(value!=20&&value!=50&&value!=100)throw new ArgumentOutOfRangeException(nameof(value));
            SetValidatedMotionSession(false);rate=value;if(variants!=null)foreach(var v in variants)v.Rate=value;
        }
        public void SetParallel(bool enabled,bool compareLegacyProfiles=true){
            parallel=enabled;legacyParallel=enabled&&compareLegacyProfiles;
            resetting=true;for(int i=0;i<shadows.Length;i++)shadows[i].SetProfile((BiofitRunnerMovementCoreR06.FilterProfile)i);resetting=false;
            if(enabled){bool ready=validatedSession;SetValidatedMotionSession(false);SetValidatedMotionSession(ready);}
        }
        static string Token(MotionAction a)=>a==MotionAction.AdvanceOn?"ADVANCE_ON":a==MotionAction.AdvanceOff?"ADVANCE_OFF":a.ToString().ToUpperInvariant();
        string Detail(int i)=>i==0?historical.DetailSnapshot:variants[i-1].DetailSnapshot;
        void Note(int i,string kind,string reason){
            if(resetting||!parallel)return;
            Observation?.Invoke("MOTOR_"+kind,CommandAligned,CommandReceipt,0,null,reason,"motor="+Names[i]+"|active="+(motor==i)+"|rate="+(i==0?20:rate)+"|"+Detail(i)+"|"+c86.Snapshot);
        }
        void ActionFrom(int i,MotionAction a){
            if(resetting)return;
            Note(i,"COMMAND",Token(a)+(motor==i?" ACTIVE_PROPOSAL":" NOT_DISPATCHED"));
            if(motor==i)OnAction(a);
        }
        void ShadowNote(int i,string kind,string decision){
            if(resetting||!legacyParallel||i==(int)profile)return;
            Observation?.Invoke("SHADOW_"+kind,CommandAligned,CommandReceipt,0,null,decision,shadows[i].DetailSnapshot);
        }
        void Awake(){
            if(inputBridge==null)inputBridge=GetComponent<BiofitRunnerInputBridge>();
            historical=new BiofitRunnerMovementCoreR09(BiofitRunnerMovementCoreR09.Variant.KH,c86.Context);
            historical.ActionEmitted+=a=>ActionFrom(0,a);historical.Diagnostic+=s=>Note(0,"DIAGNOSTIC",s);
            variants=new BiofitRunnerMovementCoreR092[4];
            for(int i=0;i<4;i++){
                int index=i+1;
                var v=new BiofitRunnerMovementCoreR092(BiofitRunnerMovementCoreR092.Variant.KH,c86.Context){Research=(BiofitRunnerMovementCoreR092.Policy)i,Rate=rate};
                variants[i]=v;v.ActionEmitted+=a=>ActionFrom(index,a);v.Diagnostic+=s=>Note(index,"DIAGNOSTIC",s);
            }
            for(int i=0;i<shadows.Length;i++){
                int j=i;shadows[i].ActionEmitted+=a=>ShadowNote(j,"COMMAND",a.ToString());shadows[i].Diagnostic+=s=>ShadowNote(j,"DIAGNOSTIC",s);
            }
        }
        public void SetValidatedMotionSession(bool ready){
            bool previous=validatedSession;
            validatedSession=ready&&inputBridge!=null;
            double now=Time.realtimeSinceStartupAsDouble;
            if(previous!=validatedSession){
                c86.Gate(now,validatedSession);lastModelSnapshot="";
                epochStart=now;
                Observation?.Invoke("GATE",now,double.NaN,0,null,validatedSession?"READY":"BLOCKED",historical?.StateSnapshot??"RESET");
            }
            if(!validatedSession){
                resetting=true;lock(gate)packets.Clear();
                historical?.Reset();if(variants!=null)foreach(var v in variants)v.Reset();
                foreach(var s in shadows)s.Reset();resetting=false;
                if(inputBridge!=null)inputBridge.SetAdvancing(false);
            }
        }
        public bool EnqueueAxesPacket(byte[] data,double alignedUnitySeconds,double receiptSeconds=double.NaN)=>Enqueue(data,alignedUnitySeconds,4,receiptSeconds);
        public bool EnqueueReferencePacket(byte[] data,double alignedUnitySeconds,double receiptSeconds=double.NaN)=>Enqueue(data,alignedUnitySeconds,5,receiptSeconds);
        public bool EnqueueEventPacket(byte[] data,double alignedUnitySeconds,double receiptSeconds=double.NaN)=>Enqueue(data,alignedUnitySeconds,3,receiptSeconds);
        bool Enqueue(byte[] data,double time,byte kind,double receipt){
            if(data==null||double.IsNaN(time)||double.IsInfinity(time))return false;
            lock(gate){if(packets.Count>=512){packets.Clear();return false;}packets.Enqueue(new Packet{Data=(byte[])data.Clone(),AlignedSeconds=time,ReceiptSeconds=receipt,Kind=kind});}return true;
        }
        static double Axis(byte[] b,int i)=>unchecked((short)(b[i]|b[i+1]<<8));
        bool Need(int i)=>parallel||motor==i;
        void Update(){
            if(!validatedSession)return;
            for(int n=0;n<256;n++){
                Packet p;lock(gate){if(packets.Count==0)break;p=packets.Dequeue();}
                currentPacket=p;processingPacket=true;available=Time.realtimeSinceStartupAsDouble;
                if(p.AlignedSeconds<epochStart-.001||p.AlignedSeconds>available+.05||available-p.AlignedSeconds>.25){processingPacket=false;continue;}
                c86.Advance(available,false);
                if(p.Kind==4||p.Kind==5){
                    if(BiofitRunnerPacketDecoder.TryAxes(p.Data,p.AlignedSeconds,out var sample,out _,out _)){
                        bool reference=rate==20?p.Kind==4:p.Kind==5;
                        if(reference){
                            c86.FeedAxes(sample.Foot-1,sample.Time,available,Axis(p.Data,8)/1000,Axis(p.Data,10)/1000,Axis(p.Data,12)/1000,Axis(p.Data,14)/10,Axis(p.Data,16)/10,Axis(p.Data,18)/10);
                            historical.SetWall(available);historical.FeedAxes(sample);
                            if(legacyParallel)for(int i=0;i<shadows.Length;i++)if(i!=(int)profile)shadows[i].FeedAxes(sample);
                        }
                        if(p.Kind==4)for(int i=0;i<variants.Length;i++)if(Need(i+1)){variants[i].SetWall(available);variants[i].FeedAxes(sample);}
                        if(parallel)Observation?.Invoke(p.Kind==5?"AXREF":"AXES",sample.Time,p.ReceiptSeconds,sample.Foot,p.Data,"FEED|"+(reference?"HISTORICAL":"RESEARCH"),DetailedState);
                    }
                }else if(BiofitRunnerPacketDecoder.TryUp(p.Data,out byte foot,out _,out _,out float g)){
                    c86.FeedUp(foot-1,p.AlignedSeconds,available,g);
                    historical.SetWall(available);historical.FeedUp(foot,p.AlignedSeconds,g);
                    for(int i=0;i<variants.Length;i++)if(Need(i+1)){variants[i].SetWall(available);variants[i].FeedUp(foot,p.AlignedSeconds,g);}
                    if(legacyParallel)for(int i=0;i<shadows.Length;i++)if(i!=(int)profile)shadows[i].FeedUp(foot,p.AlignedSeconds,g);
                    if(parallel)Observation?.Invoke("EVENT",p.AlignedSeconds,p.ReceiptSeconds,foot,p.Data,"UP",DetailedState);
                }else if(BiofitRunnerPacketDecoder.TryLift(p.Data,out byte liftFoot,out _,out _,out float liftG)){
                    if(Need(4)){variants[3].SetWall(available);variants[3].FeedLift(liftFoot,p.AlignedSeconds,liftG);}
                    if(parallel)Observation?.Invoke("EVENT",p.AlignedSeconds,p.ReceiptSeconds,liftFoot,p.Data,"LIFT",DetailedState);
                }
                processingPacket=false;
            }
            available=Time.realtimeSinceStartupAsDouble;c86.Advance(available,false);
            historical.Tick(available);for(int i=0;i<variants.Length;i++)if(Need(i+1))variants[i].Tick(available);
            c86.Advance(available,true);
            if(parallel&&c86.Snapshot!=lastModelSnapshot){lastModelSnapshot=c86.Snapshot;Observation?.Invoke("C86",available,double.NaN,0,null,"SCORE",lastModelSnapshot);}
            if(legacyParallel)for(int i=0;i<shadows.Length;i++)if(i!=(int)profile)shadows[i].Tick(available);
        }
        void OnAction(MotionAction a){
            if(resetting||!validatedSession||inputBridge==null)return;
            switch(a){
                case MotionAction.Left:inputBridge.SendLeft();break;case MotionAction.Right:inputBridge.SendRight();break;
                case MotionAction.Jump:inputBridge.SendJump();break;case MotionAction.Slide:inputBridge.SendSlide();break;
                case MotionAction.AdvanceOn:inputBridge.SetAdvancing(true);break;case MotionAction.AdvanceOff:inputBridge.SetAdvancing(false);break;
                case MotionAction.Walk:inputBridge.SendSpeed(false);break;case MotionAction.Run:inputBridge.SendSpeed(true);break;
            }
            if(verboseDiagnostic)Debug.Log("[BIOFIT RUNNER R092] "+MotorName+" "+a,this);
        }
        void OnDisable(){SetValidatedMotionSession(false);}
    }
}

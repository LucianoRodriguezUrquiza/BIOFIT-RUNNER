using System;
using System.Globalization;
using System.Collections.Generic;

namespace Biofit.Runner.Motion
{
    // R0.8: bounded causal evidence, per-foot bias, independent gait hold.
    // All times are aligned seconds. Labels never enter this class.
    public sealed class BiofitRunnerMovementCoreR08
    {
        public const double GaitTimeout=2.5, FreshLimit=.50;
        const double Never=-1e12;
        private sealed class Foot
        {
            public double T=Never, Up=Never, Strong=Never, A=Never, Onset=Never, Done=Never, AbsZ=Never, Firm=Never;
            public double G,Bx,By,Bz,Px,Py,Pz,X,Y,Z,UpG;
            public double FirstY,PeakX,PeakY,PeakZ,EnergyX,EnergyY,EnergyZ;
            public double PeakNegX,PeakPosZ,PeakNegZ;
            public int N;
            public bool Open;
            public void Begin(double t){Onset=t;FirstY=PeakX=PeakY=PeakZ=EnergyX=EnergyY=EnergyZ=PeakNegX=PeakPosZ=PeakNegZ=0;N=0;Open=true;}
        }
        private struct Episode
        {
            public byte Id; public double Start,End,Y,X,Z,NegX,FirstY; public bool HasUp;
        }
        private Foot l=new Foot(),r=new Foot();
        private readonly List<Episode> pending=new List<Episode>(8);
        private readonly Queue<double> intervals=new Queue<double>(5);
        private double clock=Never,lastJump=Never,lastSlide=Never,lastSide=Never,lastStep=Never,lastGait=Never,lastPair=Never,weakPair=Never;
        private byte stepFoot,slideFoot;
        private int steps;
        private bool advancing,running;
        public BiofitRunnerMovementCoreR06.FilterProfile Profile{get;private set;}
        public bool Advancing=>advancing;
        public bool Running=>running;
        public double EventTime=>clock;
        public string LastUpReason{get;private set;}="RESET";
        public string LastAxesReason{get;private set;}="RESET";
        public event Action<MotionAction> ActionEmitted;
        public event Action<string> Diagnostic;
        private double StepFloor=>Profile==BiofitRunnerMovementCoreR06.FilterProfile.Sensible?.18:Profile==BiofitRunnerMovementCoreR06.FilterProfile.Estable?.25:.20;
        private double SideFloor=>Profile==BiofitRunnerMovementCoreR06.FilterProfile.Sensible?.28:Profile==BiofitRunnerMovementCoreR06.FilterProfile.Estable?.40:.33;
        private double SlideFloor=>Profile==BiofitRunnerMovementCoreR06.FilterProfile.Sensible?.19:Profile==BiofitRunnerMovementCoreR06.FilterProfile.Estable?.30:.24;
        private static string F(double v)=>v.ToString("F3",CultureInfo.InvariantCulture);
        private static string Vec(double x,double y,double z)=>F(x)+","+F(y)+","+F(z);
        public string StateSnapshot=>"R08|profile="+Profile+"|steps="+steps+"|advance="+advancing+"|run="+running+"|cadenceGap="+F(Median())+"|pending="+pending.Count+"|lastUP="+LastUpReason;
        public string DetailSnapshot=>StateSnapshot+"|relL="+Vec(l.X,l.Y,l.Z)+"|relR="+Vec(r.X,r.Y,r.Z)+"|baseL="+Vec(l.Bx,l.By,l.Bz)+"|baseR="+Vec(r.Bx,r.By,r.Bz)+"|lastAxes="+LastAxesReason;
        private Foot Get(byte id)=>id==1?l:r;
        private Foot Other(byte id)=>id==1?r:l;
        private static bool Finite(double v)=>!double.IsNaN(v)&&!double.IsInfinity(v);
        private static bool Valid(byte id)=>id==1||id==2;
        private bool Fresh()=>l.T>Never&&r.T>Never&&clock-Math.Min(l.T,r.T)<=FreshLimit;
        private void Fire(MotionAction a)=>ActionEmitted?.Invoke(a);
        private void Note(string s)=>Diagnostic?.Invoke(s);
        public void SetProfile(BiofitRunnerMovementCoreR06.FilterProfile p){Profile=Enum.IsDefined(typeof(BiofitRunnerMovementCoreR06.FilterProfile),p)?p:BiofitRunnerMovementCoreR06.FilterProfile.Equilibrado;Reset();}
        private void ClearSteps(){steps=0;stepFoot=0;lastStep=Never;intervals.Clear();}
        private void Stop(){if(advancing){advancing=false;running=false;Fire(MotionAction.AdvanceOff);}ClearSteps();lastGait=Never;}
        public void Reset(){Stop();l=new Foot();r=new Foot();pending.Clear();clock=lastJump=lastSlide=lastSide=lastPair=weakPair=Never;slideFoot=0;LastAxesReason=LastUpReason="RESET";}
        private double Median(){if(intervals.Count==0)return 0;var a=intervals.ToArray();Array.Sort(a);return a[a.Length/2];}
        private void Step(byte id,double t)
        {
            if(t<=lastStep){LastUpReason="STEP_ORDER";return;}
            double gap=t-lastStep;
            if(gap<.19){LastUpReason="STEP_NEAR_DUPLICATE";return;}
            if(stepFoot!=0&&stepFoot!=id&&gap<=.86)
            {
                double m=Median();
                if(intervals.Count>=2&&(gap<m*.65||gap>m*1.65)){intervals.Clear();steps=1;}
                else{steps++;intervals.Enqueue(gap);if(intervals.Count>5)intervals.Dequeue();}
            }
            else if(advancing&&stepFoot==id&&gap>=.54&&gap<=1.50){lastGait=clock;LastUpReason="STEP_MISSING_TOLERATED";lastStep=t;return;}
            else{intervals.Clear();steps=1;}
            stepFoot=id;lastStep=t;LastUpReason="STEP_CANDIDATE";
            if(steps>=3&&intervals.Count>=2)
            {
                lastGait=clock;double m=Median();
                bool nextRun=running?m<.44:m<=.40;
                if(!advancing){advancing=true;running=nextRun;Fire(MotionAction.AdvanceOn);Fire(running?MotionAction.Run:MotionAction.Walk);}
                else if(nextRun!=running){running=nextRun;Fire(running?MotionAction.Run:MotionAction.Walk);}
            }
        }
        private static double Clamp(double v)=>Math.Max(-1.5,Math.Min(1.5,v));
        public bool FeedAxes(AnkleAxes a)
        {
            if(!Valid(a.Foot)||!Finite(a.Time)||!Finite(a.ForwardG)||!Finite(a.LeftG)||!Finite(a.UpG)||!Finite(a.GyroDps)||a.GyroDps<0){LastAxesReason="INVALID";return false;}
            if(!a.AxisReady){Reset();LastAxesReason="NOT_CALIBRATED";return false;}
            var f=Get(a.Foot);if(a.Time<=f.T||a.Time<clock-FreshLimit){LastAxesReason="STALE";return false;}
            double dt=Math.Min(.10,a.Time-f.T);
            if(a.Time-f.T>FreshLimit){f.Open=false;f.A=f.Up=f.Strong=Never;}
            f.T=a.Time;clock=Math.Max(clock,a.Time);f.G=a.GyroDps;
            double x=a.ForwardG,y=a.LeftG,z=a.UpG,dx=x-f.Px,dy=y-f.Py,dz=z-f.Pz;
            if(f.G<35&&dx*dx+dy*dy+dz*dz<.18*.18){double alpha=dt/.35;f.Bx=Clamp(f.Bx+alpha*(x-f.Bx));f.By=Clamp(f.By+alpha*(y-f.By));f.Bz=Clamp(f.Bz+alpha*(z-f.Bz));}
            f.Px=x;f.Py=y;f.Pz=z;f.X=x-=f.Bx;f.Y=y-=f.By;f.Z=z-=f.Bz;
            if(Math.Abs(z)>=.95)f.AbsZ=a.Time;
            bool active=f.G>38&&Math.Max(Math.Abs(x),Math.Max(Math.Abs(y),Math.Abs(z)))>.24;
            if(active){if(!f.Open&&a.Time-f.Done>.10&&a.Time-f.A>.14)f.Begin(a.Time);f.A=a.Time;}
            LastAxesReason=active?"ACTIVITY":"STABLE";
            if(f.Open)
            {
                if(f.FirstY==0&&Math.Abs(y)>.22)f.FirstY=y;
                f.PeakX=Math.Max(f.PeakX,Math.Abs(x));f.PeakY=Math.Max(f.PeakY,Math.Abs(y));f.PeakZ=Math.Max(f.PeakZ,Math.Abs(z));
                f.PeakNegX=Math.Max(f.PeakNegX,-x);f.PeakPosZ=Math.Max(f.PeakPosZ,z);f.PeakNegZ=Math.Max(f.PeakNegZ,-z);
                f.EnergyX+=Math.Abs(x);f.EnergyY+=Math.Abs(y);f.EnergyZ+=Math.Abs(z);f.N++;
                if(a.Time-f.Onset>=.22)
                {
                    f.Open=false;f.Done=a.Time;
                    if(f.N>=3&&a.Time-f.Onset<=.40&&Fresh())
                    {
                        var e=new Episode{Id=a.Foot,Start=f.Onset,End=a.Time,Y=f.PeakY,X=f.PeakX,Z=f.PeakZ,NegX=f.PeakNegX,FirstY=f.FirstY,HasUp=f.Up>=f.Onset-.18};
                        if(pending.Count<8)pending.Add(e);
                        LastAxesReason="EPISODE|peak="+Vec(e.X,e.Y,e.Z)+"|firstY="+F(e.FirstY)+"|negX="+F(e.NegX);
                    }
                }
            }
            Resolve();Expire(clock);return true;
        }
        public bool FeedUp(byte id,double t,float g)
        {
            if(!Valid(id)||!Finite(t)||!Finite(g)||g<.12f||t<clock-FreshLimit){LastUpReason="INVALID";return false;}
            var f=Get(id);var o=Other(id);
            if(t<=f.Up){LastUpReason="DUPLICATE";return false;}
            f.Up=t;f.UpG=g;clock=Math.Max(clock,t);
            if(g>=StepFloor)f.Strong=t;
            if(g>=.45f)f.Firm=t;
            LastUpReason="CONTEXT";
            if(!Fresh()){LastUpReason="OTHER_STALE";return false;}
            // High bilateral UP strongly separated the labelled jumps in both recordings.
            // A weak synchronized pair may be early lift: require vertical activity in both,
            // never accept a weak pair alone. Strong pair is a fallback (possibly landing).
            bool pair=Math.Abs(t-o.Up)<=.075&&Math.Max(t,o.Up)-lastPair>.12;
            bool strong=g>=.45f&&o.UpG>=.45;
            if(pair&&!strong&&g<.50f&&o.UpG<.50&&Math.Abs(t-o.Up)<=.060&&
                clock-Math.Max(l.Firm,r.Firm)>.65&&!(advancing&&clock-lastGait<1.20)&&
                !(steps>=3&&clock-lastStep<.60)&&clock-lastJump>.85)
                weakPair=Math.Max(t,o.Up);
            if(pair&&strong)
            {
                lastPair=Math.Max(t,o.Up);weakPair=Never;
                if(clock-lastJump>.85)
                {lastJump=clock;pending.Clear();ClearSteps();Fire(MotionAction.Jump);LastUpReason="JUMP_STRONG_PAIR";Note(LastUpReason);return true;}
                LastUpReason="JUMP_REFRACTORY";return false;
            }
            if(g>=StepFloor&&clock-lastJump>.65&&clock-lastSlide>.35&&clock-lastSide>.35)Step(id,t);
            Resolve();Expire(clock);return false;
        }
        private void Resolve()
        {
            if(!Fresh()){pending.Clear();weakPair=Never;return;}
            if(weakPair>Never)
            {
                if(clock-weakPair>.22)weakPair=Never;
                else if(Math.Min(l.AbsZ,r.AbsZ)>=weakPair-.12)
                {
                    weakPair=Never;
                    if(clock-lastJump>.85){lastJump=clock;pending.Clear();ClearSteps();Fire(MotionAction.Jump);Note("JUMP_EARLY_PAIR");return;}
                }
                else return;
            }
            for(int i=0;i<pending.Count;)
            {
                var e=pending[i];var f=Get(e.Id);var o=Other(e.Id);
                double age=clock-e.End;
                if(age>.80){pending.RemoveAt(i);Note("EPISODE_EXPIRED");continue;}
                // Do not fire a gesture while a new regular alternating cadence is established.
                // The 2.5s locomotion hold is intentionally NOT a veto.
                bool rhythmic=steps>=3&&clock-lastStep<.52;
                if(clock-lastJump<.85||rhythmic){pending.RemoveAt(i);Note(rhythmic?"VETO_RHYTHM":"VETO_JUMP");continue;}
                bool lateral=e.Y>=SideFloor&&e.Y>=e.X*.62&&e.Y>=e.Z*.48;
                bool directional=e.Id==1?e.FirstY>0:e.FirstY<0;
                bool otherUp=o.Up>=e.Start-.10&&o.Up<=e.Start+.82;
                bool ownUp=f.Up>=e.Start-.18&&f.Up<=e.Start+.82;
                bool otherActivity=o.A>=e.Start+.05;
                bool earlierOther=o.Onset>=e.Start-.42&&o.Onset<e.Start-.06;
                // First foot can have little Y (observed right leader); follower's
                // signed lateral lobe can confirm the direction of the earlier episode.
                bool pairSupport=false;
                foreach(var q in pending)
                {
                    if(q.Id==e.Id||q.Start-e.Start<-.06||q.Start-e.Start>.70)continue;
                    bool qSide=q.Y>=SideFloor&&q.Y>=q.X*.62&&q.Y>=q.Z*.48;
                    bool qDirection=e.Id==1?q.FirstY>0:q.FirstY<0;
                    if((lateral&&directional)||(qSide&&qDirection))pairSupport=true;
                    break;
                }
                bool direct=lateral&&directional&&otherActivity;
                if((pairSupport||direct)&&ownUp&&otherUp&&!earlierOther&&clock-lastSide>.68&&clock-lastSlide>.42)
                {
                    lastSide=clock;pending.Clear();ClearSteps();Fire(e.Id==1?MotionAction.Left:MotionAction.Right);Note("SIDE_BILATERAL_LEADER_"+e.Id);return;
                }
                if(age<.52){i++;continue;}
                // Lunge evidence: posterior acceleration + one-sided UP, not zero acceleration at support.
                if(ownUp&&!otherUp&&o.Up<e.Start-.45&&e.NegX>=SlideFloor&&clock-lastSlide>1.60&&clock-lastSide>.60)
                {
                    
                    lastSlide=clock;slideFoot=e.Id;pending.Clear();ClearSteps();Fire(MotionAction.Slide);Note("SLIDE_UNILATERAL_"+e.Id);return;
                }
                if(age>.68){pending.RemoveAt(i);Note("GESTURE_NO_CONFIRMATION");}
                else i++;
            }
        }
        private void Expire(double now)
        {
            if(now-Math.Min(l.T,r.T)>FreshLimit){Stop();pending.Clear();weakPair=Never;l.Open=r.Open=false;l.Up=r.Up=Never;return;}
            if(advancing&&now-lastGait>=GaitTimeout)Stop();
        }
        public void Tick(double now){if(Finite(now))Expire(Math.Max(now,clock));}
    }
}

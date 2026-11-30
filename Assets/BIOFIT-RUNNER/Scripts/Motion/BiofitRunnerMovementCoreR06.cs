using System;
using System.Collections.Generic;
using System.Globalization;

namespace Biofit.Runner.Motion
{
    // R0.6: causal, independent gesture states; no access to experimental labels.
    // R0.1/R0.5 core is retained for historical regression tests, not used by the relay.
    public sealed class BiofitRunnerMovementCoreR06
    {
        public enum FilterProfile { Equilibrado=0, Sensible=1, Estable=2 }
        public const double GaitTimeout=1.15, FreshLimit=.50;
        private const double Never=-1e12, EpisodeWindow=.18, ActivityGap=.22,
            SlideConfirm=.36, SlideFallback=1.55, SideFallback=1.05;
        private sealed class Foot
        {
            public double Time=Never, Active=Never, Onset=Never, Weak=Never, LastUp=Never, ZPos=Never, ZNeg=Never;
            public double Bx,By,Bz,Px,Py,Pz,X,Y,Z,Gyro;
            public double Sx,Sy,Sz,Ax,Ay,Az;
            public int Samples;
            public bool EpisodeDone=true;
            public void Begin(double t)
            { Onset=t;Sx=Sy=Sz=Ax=Ay=Az=0;Samples=0;EpisodeDone=false; }
        }
        private struct Candidate
        {
            public byte Foot;public double At;public bool Side;
        }
        private Foot left=new Foot(),right=new Foot();
        private readonly List<Candidate> pending=new List<Candidate>(4);
        private double clock=Never,lastSide=Never,lastSlide=Never,lastJump=Never,lastGait=Never,lastStep=Never;
        private byte sideLeader,slideFoot,stepFoot;
        private bool follower,returned,advancing;
        private int steps;
        public FilterProfile Profile {get;private set;}=FilterProfile.Equilibrado;
        public bool Advancing=>advancing;
        public double EventTime=>clock;
        public string LastUpReason {get;private set;}="RESET";
        public string LastAxesReason{get;private set;}="RESET";
        public string DetailSnapshot=>StateSnapshot+"|relL="+Vec(left.X,left.Y,left.Z)+"|relR="+Vec(right.X,right.Y,right.Z)+
            "|episodeL="+Episode(left)+"|episodeR="+Episode(right)+"|jumpWeak="+Age(left.Weak)+","+Age(right.Weak)+
            "|jumpPos="+Age(left.ZPos)+","+Age(right.ZPos)+"|jumpNeg="+Age(left.ZNeg)+","+Age(right.ZNeg)+
            "|otherActive="+Age(left.Active)+","+Age(right.Active)+"|lastAxes="+LastAxesReason;
        private string Age(double at)=>at<=Never?"NA":(clock-at).ToString("F3",CultureInfo.InvariantCulture);
        private static string Episode(Foot f)=>f.Samples==0?"NA":Vec(f.Sx/f.Samples,f.Sy/f.Samples,f.Sz/f.Samples)+"/"+Vec(f.Ax/f.Samples,f.Ay/f.Samples,f.Az/f.Samples)+"/"+f.Samples;
        public event Action<MotionAction> ActionEmitted;
        public event Action<string> Diagnostic;
        private double SideY=>Profile==FilterProfile.Sensible?.33:Profile==FilterProfile.Estable?.43:.38;
        private double SideRatio=>Profile==FilterProfile.Estable?.75:.68;
        private double SideHold=>Profile==FilterProfile.Sensible?.65:Profile==FilterProfile.Estable?.80:.72;
        private double SlideX=>Profile==FilterProfile.Sensible?.20:Profile==FilterProfile.Estable?.30:.25;
        private double StepFloor=>Profile==FilterProfile.Sensible?.40:Profile==FilterProfile.Estable?.60:.50;
        public string StateSnapshot=>"R06|profile="+Profile+"|sideLeader="+sideLeader+"|follower="+follower+
            "|sideReady="+SideReady()+"|slideFoot="+slideFoot+"|return="+returned+"|slideReady="+SlideReady()+
            "|pending="+pending.Count+"|steps="+steps+"|advance="+advancing+"|lastUP="+LastUpReason+
            "|baseL="+Vec(left.Bx,left.By,left.Bz)+"|baseR="+Vec(right.Bx,right.By,right.Bz);
        private static string Vec(double x,double y,double z)=>string.Format(CultureInfo.InvariantCulture,"{0:F3},{1:F3},{2:F3}",x,y,z);
        private static bool Finite(double x)=>!double.IsNaN(x)&&!double.IsInfinity(x);
        private static bool Valid(byte id)=>id==1||id==2;
        private Foot Get(byte id)=>id==1?left:right;
        private Foot Other(byte id)=>id==1?right:left;
        private bool Fresh(Foot f)=>f.Time>Never&&clock-f.Time<=FreshLimit;
        private bool BothFresh()=>Fresh(left)&&Fresh(right);
        private bool SideReady()=>clock-lastSide>SideHold&&(follower||clock-lastSide>=SideFallback);
        private bool SlideReady()=>clock-lastSlide>SlideFallback||(returned&&clock-lastSlide>.95);
        private void Fire(MotionAction a)=>ActionEmitted?.Invoke(a);
        private void Note(string s)=>Diagnostic?.Invoke(s);
        public void SetProfile(FilterProfile p)
        {
            if(!Enum.IsDefined(typeof(FilterProfile),p))p=FilterProfile.Equilibrado;
            Profile=p;Reset();
        }
        public void Reset()
        {
            SetAdvance(false);left=new Foot();right=new Foot();pending.Clear();
            clock=lastSide=lastSlide=lastJump=lastGait=lastStep=Never;
            sideLeader=slideFoot=stepFoot=0;follower=returned=false;steps=0;LastUpReason="RESET";LastAxesReason="RESET";
        }
        private void SetAdvance(bool on)
        {
            if(advancing==on)return;
            advancing=on;Fire(on?MotionAction.AdvanceOn:MotionAction.AdvanceOff);
        }
        private void ClearSteps()
        {steps=0;stepFoot=0;lastStep=Never;}
        private void StopGait()
        {ClearSteps();lastGait=Never;SetAdvance(false);}
        private static double Bound(double x)=>Math.Max(-1.5,Math.Min(1.5,x));
        public bool FeedAxes(AnkleAxes a)
        {
            LastAxesReason="INVALID_AXES";
            if(!Valid(a.Foot)||!Finite(a.Time)||!Finite(a.ForwardG)||!Finite(a.LeftG)||
                !Finite(a.UpG)||!Finite(a.GyroDps)||a.GyroDps<0)return false;
            if(!a.AxisReady){Reset();Note("AXIS_NO_CALIBRADO");return false;}
            Foot f=Get(a.Foot);
            if(a.Time<=f.Time||a.Time<clock-FreshLimit){LastAxesReason="STALE_OR_DUPLICATE";return false;}
            LastAxesReason="AXES_NO_EPISODE";
            clock=Math.Max(clock,a.Time);
            double dt=Math.Max(.001,Math.Min(.15,a.Time-f.Time));
            if(a.Time-f.Time>FreshLimit){f.EpisodeDone=true;f.Active=Never;f.ZPos=f.ZNeg=f.Weak=Never;}
            f.Time=a.Time;f.Gyro=a.GyroDps;
            double x=a.ForwardG,y=a.LeftG,z=a.UpG;
            double dx=x-f.Px,dy=y-f.Py,dz=z-f.Pz;
            // Relative bias only while angular speed and sample variation are low.
            // Never integrate acceleration into a claimed position.
            if(f.Gyro<35&&dx*dx+dy*dy+dz*dz<.18*.18)
            {
                double alpha=Math.Min(1,dt/.35);
                f.Bx=Bound(f.Bx+alpha*(x-f.Bx));f.By=Bound(f.By+alpha*(y-f.By));f.Bz=Bound(f.Bz+alpha*(z-f.Bz));
            }
            f.Px=x;f.Py=y;f.Pz=z;
            x-=f.Bx;y-=f.By;z-=f.Bz;f.X=x;f.Y=y;f.Z=z;
            bool activity=f.Gyro>50&&Math.Max(Math.Abs(x),Math.Max(Math.Abs(y),Math.Abs(z)))>.30;
            if(activity)
            {
                LastAxesReason="ACTIVE";
                if(a.Time-f.Active>ActivityGap)f.Begin(a.Time);
                f.Active=a.Time;
            }
            if(!f.EpisodeDone)
            {
                LastAxesReason="EPISODE_ACCUMULATING";
                f.Sx+=x;f.Sy+=y;f.Sz+=z;f.Ax+=Math.Abs(x);f.Ay+=Math.Abs(y);f.Az+=Math.Abs(z);f.Samples++;
                if(a.Time-f.Onset>=EpisodeWindow)
                {
                    f.EpisodeDone=true;
                    // Minimum 3 samples; never classify a single impulse or a gap.
                    if(f.Samples>=3&&a.Time-f.Onset<=.35) ClassifyEpisode(a.Foot,f);
                    else LastAxesReason="EPISODE_INSUFFICIENT_OR_GAP";
                }
            }
            if(z>.60&&z>Math.Max(Math.Abs(x),Math.Abs(y))*.85&&f.Gyro>45)f.ZPos=a.Time;
            if(z<-.48)f.ZNeg=a.Time;
            Resolve();Expire(clock);
            return true;
        }
        private void ClassifyEpisode(byte id,Foot f)
        {
            double n=f.Samples,x=f.Sx/n,y=f.Sy/n,z=f.Sz/n,ax=f.Ax/n,ay=f.Ay/n,az=f.Az/n;
            // First directional lobe, not later braking peak. The accompanying
            // foot can rearm, but does not emit a second command for the same move.
            if(sideLeader!=0&&id!=sideLeader&&clock-lastSide<SideFallback&&
                (sideLeader==1?1:-1)*y>=.20&&!follower)
            {follower=true;Note("R06_LATERAL_ACOMPANANTE");}
            if(slideFoot==id&&clock-lastSlide>.35&&x>.25&&!returned)
            {returned=true;Note("R06_ESTOCADA_RETORNO");}
            if(!BothFresh()){LastAxesReason="EPISODE_OTHER_STALE";return;}
            int sign=id==1?1:-1;
            LastAxesReason="EPISODE|sideAmp="+(sign*y>=SideY)+"|sideX="+(Math.Abs(y)>ax*.90)+"|sideZ="+(Math.Abs(y)>Math.Max(Math.Abs(z),az*.45)*SideRatio)+"|sideReady="+SideReady()+"|sideCross="+(clock-lastJump>.65&&clock-lastSlide>.85)+"|slideAmp="+(-x>=SlideX)+"|slideY="+(-x>ay*.95)+"|slideZ="+(-x>az*.45)+"|slideSupport="+(clock-Other(id).Active>.40)+"|slideReady="+SlideReady()+"|slideCross="+(clock-lastSide>.75&&clock-lastJump>.65);
            if(sign*y>=SideY&&Math.Abs(y)>ax*.90&&Math.Abs(y)>Math.Max(Math.Abs(z),az*.45)*SideRatio&&
                SideReady()&&clock-lastJump>.65&&clock-lastSlide>.85)
                pending.Add(new Candidate{Foot=id,At=clock,Side=true});
            if(-x>=SlideX&&-x>ay*.95&&-x>az*.45&&clock-Other(id).Active>.40&&
                SlideReady()&&clock-lastSide>.75&&clock-lastJump>.65)
                pending.Add(new Candidate{Foot=id,At=clock,Side=false});
        }
        public bool FeedUp(byte id,double t,float g)
        {
            if(!Valid(id)||!Finite(t)||!Finite(g)||g<.12f||t<clock-FreshLimit)
            {LastUpReason="INVALID_OR_STALE";return false;}
            Foot f=Get(id);
            if(t<=f.LastUp){LastUpReason="UP_DUPLICATE";return false;}
            f.LastUp=t;clock=Math.Max(clock,t);
            LastUpReason="UP_CONTEXT_ONLY";
            // In this recording weak, tightly paired UP occur at lift; strong
            // UP mainly correspond to landing/steps. Confirm flight with AXES.
            if(g<.50f){f.Weak=t;LastUpReason="UP_LIFT_CANDIDATE";}
            if(BothFresh()&&g>=StepFloor&&clock-lastJump>.75&&clock-lastSide>.80&&clock-lastSlide>.65)
            {
                if(t>lastStep)
                {
                    double gap=t-lastStep;
                    if(stepFoot!=id&&gap>=.19&&gap<=.80)steps++;
                    else if(stepFoot==id&&gap>=.58&&gap<=1.15&&steps>=3)steps=Math.Max(3,steps-1);
                    else steps=1;
                    lastStep=t;stepFoot=id;LastUpReason="UP_STEP_CANDIDATE";
                    if(steps>=3){lastGait=clock;SetAdvance(true);}
                }
                else LastUpReason="UP_STEP_OUT_OF_ORDER";
            }
            double before=lastJump;Resolve();Expire(clock);
            return lastJump!=before;
        }
        private static bool Close(double a,double b,double gap)=>a>Never&&b>Never&&Math.Abs(a-b)<gap;
        private void Resolve()
        {
            if(!BothFresh()){pending.Clear();return;}
            // Jump is confirmed by bilateral lift + positive Z and subsequent
            // bilateral negative Z. No permanent lateral/slide latch can veto it.
            if(Close(left.Weak,right.Weak,.075)&&clock-Math.Min(left.Weak,right.Weak)<.50&&
               Close(left.ZPos,right.ZPos,.11)&&clock-Math.Min(left.ZPos,right.ZPos)<.50&&
               Close(left.ZNeg,right.ZNeg,.13)&&clock-Math.Min(left.ZNeg,right.ZNeg)<.18&&
               Math.Min(left.ZNeg,right.ZNeg)>Math.Max(left.ZPos,right.ZPos)-.02&&
               clock-lastJump>.85&&clock-lastSide>.35&&clock-lastSlide>.35)
            {
                lastJump=clock;pending.Clear();steps=0;LastUpReason="JUMP_PHASE_CONFIRMED";
                left.Weak=right.Weak=Never;
                Fire(MotionAction.Jump);Note("R06_JUMP_PHASE_CONFIRMED");
            }
            // Candidates only live for a bounded interval; no timeout emits a
            // gesture by itself. Re-evaluate actual opposite-foot activity.
            for(int i=0;i<pending.Count;)
            {
                Candidate c=pending[i];double age=clock-c.At;
                if(age>(c.Side?.25:.62)){pending.RemoveAt(i);Note("R07_CANDIDATE_EXPIRED");continue;}
                if(age<(c.Side?0:SlideConfirm)){i++;continue;}
                pending.RemoveAt(i);
                if(clock-lastJump<.55){Note("R07_CANDIDATE_RECENT_JUMP");continue;}
                if(c.Side&&SideReady()&&clock-lastSlide>.85)
                {
                    if(sideLeader!=0&&!follower)Note("R06_LATERAL_RECUPERACION_ACOTADA");
                    lastSide=clock;sideLeader=c.Foot;follower=false;steps=0;
                    Fire(c.Foot==1?MotionAction.Left:MotionAction.Right);Note("R06_LATERAL_LIDER_"+c.Foot);
                }
                else if(!c.Side&&clock-Other(c.Foot).Active>.40&&SlideReady()&&clock-lastSide>.75)
                {
                    lastSlide=clock;slideFoot=c.Foot;returned=false;steps=0;
                    Fire(MotionAction.Slide);Note("R06_ESTOCADA_UNILATERAL_"+c.Foot);
                }
                else Note("R07_CANDIDATE_REJECTED_"+(c.Side?"SIDE":"SLIDE")+"|otherQuiet="+(clock-Other(c.Foot).Active>.40)+"|sideReady="+SideReady()+"|slideReady="+SlideReady());
            }
        }
        private void Expire(double now)
        {
            if(advancing&&(now-lastGait>GaitTimeout||now-Math.Min(left.Time,right.Time)>FreshLimit))StopGait();
            if(now-Math.Min(left.Time,right.Time)>FreshLimit)
            {
                pending.Clear();ClearSteps();left.Weak=right.Weak=Never;
                left.ZPos=right.ZPos=left.ZNeg=right.ZNeg=Never;
                left.EpisodeDone=right.EpisodeDone=true;
            }
        }
        public void Tick(double now)
        {
            // Tick uses the receiver clock, not the CSV label or cadence as speed.
            // Never create a gesture on Tick; only cancel stale evidence.
            if(Finite(now))Expire(Math.Max(now,clock));
        }
    }
}

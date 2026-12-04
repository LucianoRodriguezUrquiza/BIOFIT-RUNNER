using System;
namespace Biofit.Runner.Motion
{
    // Selected policies from Astra R092 Politicas.cs. 20 Hz behavior retained;
    // rapid AXES uses time-based lateral window, expanded history and separate C86.
    public sealed partial class BiofitRunnerMovementCoreR092
    {
        public enum Policy { Guard, ReserveStepSide, AxDirection, LiftContext }
        public Policy Research {get;set;}
        public int Rate {get;set;}=20;
        private int MinSamples(int at20)=>Rate==20?at20:1+(int)Math.Ceiling((at20-1)*Rate/20.0);
        private double reserveAfter=Never,lastEarly=Never;
        private readonly double[] liftTime={Never,Never},liftG={0,0};
        private void ResetLift(){liftTime[0]=liftTime[1]=Never;liftG[0]=liftG[1]=0;}
        public void FeedLift(byte id,double time,double strength)
        {
            if(Research!=Policy.LiftContext||!Valid(id)||!Finite(time)||!Finite(strength)||
               !Fresh()||time<clock-.30||time>wall+.05||wall-time>.25||strength<.12)return;
            int i=id-1,j=1-i;
            if(time<=liftTime[i])return;
            liftTime[i]=time;liftG[i]=strength;
            if(Math.Abs(time-liftTime[j])>.080||Math.Min(strength,liftG[j])<.12||
               clock-lastJump<=.85||context(wall)!="JUMP"||(steps>=3&&clock-lastStep<.52))return;
            ResetLift();lastEarly=lastJump=clock;CancelDeferred("JUMP");pending.Clear();ClearSteps();
            Fire(MotionAction.Jump);Note("LIFT_PAR");
        }
        private bool AllowAxes(Episode e,Foot f,Foot other)
        {
            if(Research!=Policy.AxDirection)return true;
            double first=0,min=0,s1=0,s2=0;int n=0,m=0;
            foreach(var v in f.Window)if(v.T>=e.Start-.06)
            {if(first==0&&Math.Abs(v.X)>=.18)first=v.X;min=Math.Min(min,v.X);s1+=v.G*v.G;n++;}
            foreach(var v in other.Window)if(v.T>=e.Start-.06){s2+=v.G*v.G;m++;}
            return n>=MinSamples(3)&&m>=MinSamples(3)&&first<0&&min<=-.28&&Math.Sqrt(s1/n)>=2*Math.Max(12,Math.Sqrt(s2/m));
        }
        private bool TryGuard(Episode e,Foot f,Foot o,bool own,bool other)
        {
            if(Research!=Policy.Guard)return false;
            if(!own||other||o.Up>=e.Start-.45||clock<reserveAfter||clock-lastSlide<=1.60||clock-lastSide<=.60||
               e.NegX<.30||e.NegX<.85*Math.Max(.20,e.Y)||context(wall)!="SLIDE")return false;
            int n=0,m=0;double sum=0,opp=0,peak=0;
            foreach(var v in f.Window)if(v.T>=e.Start-.06){sum+=v.G*v.G;peak=Math.Max(peak,v.G);n++;}
            foreach(var v in o.Window)if(v.T>=e.Start-.06){opp+=v.G*v.G;m++;}
            if(n<MinSamples(3)||m<MinSamples(2))return false;
            double g=Math.Sqrt(opp/m);
            if(peak<65||g>45||Math.Sqrt(sum/n)<1.8*Math.Max(12,g))return false;
            lastSlide=clock;slideFoot=e.Id;reserveAfter=e.End+.52+1.60;
            pending.Clear();ClearSteps();Fire(MotionAction.Slide);Note("S_GUARD");return true;
        }
        private bool ReserveStep(byte id)
        {
            if(Research!=Policy.ReserveStepSide||!Fresh()||context(wall)!="SIDE")return false;
            var f=Get(id);var a=f.Window;double y=0,z=0;
            int skip=Rate==20?Math.Max(0,a.Count-5):0;
            foreach(var sample in a){
                if(skip>0){skip--;continue;}
                if(Rate!=20&&sample.T<f.T-.200001)continue;
                y=Math.Max(y,Math.Abs(sample.Y));z=Math.Max(z,Math.Abs(sample.Z));
            }
            return y>=.33&&y>=.80*Math.Max(.20,z);
        }
    }
}

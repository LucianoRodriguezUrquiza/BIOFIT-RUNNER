using System;
using System.Collections.Generic;
namespace Biofit.Runner.Motion
{
    // Deterministic, label-only experiment. No instruction is an input to a detector.
    public sealed class BiofitRunnerPracticeProtocol
    {
        public struct Prompt
        {
            public string Label,Title,Detail,Expected;
            public int Seconds;
            public Prompt(string label,string title,string detail,string expected,int seconds)
            {Label=label;Title=title;Detail=detail;Expected=expected;Seconds=seconds;}
        }
        public const int Duration=300;
        public static Prompt[] Build()
        {
            var rest=new Prompt("REPOSO","REPOSO","Pies quietos","NONE",5);
            var l=new Prompt("LATERAL_IZQUIERDO","LATERAL IZQUIERDO","Ida y regreso al centro","LEFT RIGHT",5);
            var r=new Prompt("LATERAL_DERECHO","LATERAL DERECHO","Ida y regreso al centro","RIGHT LEFT",5);
            var j=new Prompt("SALTO","SALTA","Un salto bilateral","JUMP",5);
            var a=new Prompt("ESTOCADA_IZQUIERDA","ESTOCADA IZQUIERDA","Pie izquierdo atras y retorno","SLIDE",5);
            var b=new Prompt("ESTOCADA_DERECHA","ESTOCADA DERECHA","Pie derecho atras y retorno","SLIDE",5);
            var w=new Prompt("CAMINAR","CAMINA EN EL LUGAR","Continuamente durante 10 segundos","ADVANCE_ON WALK; ADVANCE_OFF tras pausa",10);
            var t=new Prompt("TROTAR","TROTA EN EL LUGAR","Continuamente durante 10 segundos","ADVANCE_ON; ADVANCE_OFF al terminar",10);
            return new[]{rest,l,j,b,w,r,a,t,j,r,rest,a,l,b,t,j,r,w,b,l,a,rest,r,j,w,l,a,t,b,r,j,l,rest,w,a,b,j,t,r,l,b,a,w,j,r,t,l,a,b,rest};
        }
        private readonly Prompt[] prompts=Build();
        public int Index{get;private set;}=-1;
        public double Start{get;private set;}
        public double Boundary{get;private set;}
        public bool Finished{get;private set;}
        public Prompt Current=>prompts[Index];
        public int Count=>prompts.Length;
        public event Action<int,Prompt,double,bool> Changed; // true=start; false=end
        public void Begin(double now)
        {
            if(Index>=0||Finished)throw new InvalidOperationException("Protocolo ya iniciado");
            Start=now;Index=0;Boundary=now+prompts[0].Seconds;Changed?.Invoke(Index,Current,now,true);
        }
        public void Tick(double now)
        {
            if(Index<0||Finished)return;
            while(now>=Boundary)
            {
                double at=Boundary;Changed?.Invoke(Index,Current,at,false);
                if(Index+1==prompts.Length){Finished=true;return;}
                Index++;Boundary=at+Current.Seconds;Changed?.Invoke(Index,Current,at,true);
            }
        }
    }
    public sealed class BiofitRunnerReconnectPolicy
    {
        public bool Wanted{get;private set;}
        public bool EverReady{get;private set;}
        public double Due{get;private set;}=double.PositiveInfinity;
        public int Attempts{get;private set;}
        public bool Armed=>Wanted&&EverReady;
        private double healthySince=double.NaN;
        public void Interrupted(){healthySince=double.NaN;}
        // Arm after a validated session; reset retry backoff only after 10s of uninterrupted readiness.
        public void ConfirmHealthy(double now){if(!Wanted)return;EverReady=true;Due=double.PositiveInfinity;if(double.IsNaN(healthySince))healthySince=now;if(now-healthySince>=10)Attempts=0;}
        // A manual request starts a new authorization cycle. Neither launch,
        // partial GATT nor a failed manual attempt grants retry authority.
        public void Request(){Wanted=true;EverReady=false;Attempts=0;Due=double.PositiveInfinity;Interrupted();}
        public void Cancel(){Wanted=false;EverReady=false;Due=double.PositiveInfinity;Attempts=0;Interrupted();}
        public void Confirm(){if(!Wanted)return;EverReady=true;Attempts=0;Due=double.PositiveInfinity;}
        public void Lost(double now)
        {
            if(!Armed)return;
            Interrupted();Due=now+Math.Min(8,Math.Pow(2,Math.Min(Attempts,3)));
        }
        public bool Take(double now)
        {
            if(!Armed||now<Due)return false;
            Due=double.PositiveInfinity;Attempts++;return true;
        }
    }
    // Separate the motion gate from link recovery. Never keep a stale motion
    // gate open to hide radio jitter. Reopening requires sustained valid data.
    public sealed class BiofitRunnerBleRecovery
    {
        public const double StableSeconds=.5, FaultConfirmSeconds=2, SilenceSeconds=8;
        private double validSince=double.NaN,faultSince=double.NaN;
        private string fault="";
        public bool Ready{get;private set;}
        public void ResetReady(){Ready=false;validSince=double.NaN;}
        public void Reset(){ResetReady();faultSince=double.NaN;fault="";}
        public bool Observe(double now,bool valid)
        {
            if(!valid){ResetReady();return false;}
            if(double.IsNaN(validSince))validSince=now;
            Ready=now-validSince>=StableSeconds;return Ready;
        }
        public bool ShouldReconnect(double now,string evidence)
        {
            if(string.IsNullOrEmpty(evidence)){fault="";faultSince=double.NaN;return false;}
            if(evidence!=fault||double.IsNaN(faultSince)){fault=evidence;faultSince=now;return false;}
            return now-faultSince>=FaultConfirmSeconds;
        }
    }

}

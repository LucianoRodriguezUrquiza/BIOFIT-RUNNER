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
        // A manual request starts a new authorization cycle. Neither launch,
        // partial GATT nor a failed manual attempt grants retry authority.
        public void Request(){Wanted=true;EverReady=false;Attempts=0;Due=double.PositiveInfinity;}
        public void Cancel(){Wanted=false;EverReady=false;Due=double.PositiveInfinity;Attempts=0;}
        public void Confirm(){if(!Wanted)return;EverReady=true;Attempts=0;Due=double.PositiveInfinity;}
        public void Lost(double now)
        {
            if(!Armed)return;
            Due=now+Math.Min(8,Math.Pow(2,Math.Min(Attempts,3)));
        }
        public bool Take(double now)
        {
            if(!Armed||now<Due)return false;
            Due=double.PositiveInfinity;Attempts++;return true;
        }
    }
}

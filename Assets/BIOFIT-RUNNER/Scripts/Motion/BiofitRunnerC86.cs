using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
namespace Biofit.Runner.Motion
{
    // C86 from Astra R09 modelo86.json: 694 IEEE754 little-endian doubles,
    // mean, scale, row-major weights, bias. No retraining or rounding.
    public sealed class BiofitRunnerC86
    {
        public const string ModelHash="6a6440959043eebe0d0600e4a86a51d5c089cbbac5cbcc31ca4839ce9153524a";
        internal const string PackedModel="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";
        private static readonly string[] Classes={"JUMP","REST","RUN","SIDE","SLIDE","WALK"};
        readonly double[] coefficients=new double[694];
        readonly double[,] previous=new double[2,3],reference=new double[2,3],signal=new double[2,6];
        readonly double[] lastAxes=new double[2],lastUp=new double[2],quiet=new double[2];
        readonly float[] history=new float[144];
        readonly double[] features=new double[86], probabilities=new double[6], gaps=new double[128];
        struct Up {public double T,G;public int Foot,Id;}
        readonly List<Up> ups=new List<Up>(128);
        const double Never=-1e9;
        double resetAt,next,olderT=Never,latestT=Never,olderP,latestP,olderMargin,latestMargin;
        int olderClass=-1,latestClass=-1,sequence;
        bool gate,previousValid,forced;
        public string Snapshot{get;private set;}="C86_NOT_READY";
        public BiofitRunnerC86()
        {
            var bytes=Convert.FromBase64String(PackedModel);
            using(var sha=SHA256.Create())
            {
                if(bytes.Length!=5552||BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","").ToLowerInvariant()!=ModelHash)
                    throw new InvalidOperationException("C86 model integrity");
            }
            for(int i=0;i<coefficients.Length;i++)
            {
                ulong bits=0;for(int j=0;j<8;j++)bits|=(ulong)bytes[i*8+j]<<(8*j);
                coefficients[i]=BitConverter.Int64BitsToDouble(unchecked((long)bits));
            }
            for(int j=0;j<86;j++)if(coefficients[86+j]<=0)throw new InvalidOperationException("C86 scale");
            Gate(0,false);
        }
        void Clear(double now)
        {
            resetAt=now;for(int f=0;f<2;f++){lastAxes[f]=lastUp[f]=Never;quiet[f]=double.PositiveInfinity;}
            Array.Clear(previous,0,previous.Length);Array.Clear(reference,0,reference.Length);
            Array.Clear(signal,0,signal.Length);Array.Clear(history,0,history.Length);ups.Clear();
            olderT=latestT=Never;olderClass=latestClass=-1;previousValid=false;forced=true;Snapshot="C86_NOT_READY";
        }
        public void Gate(double now,bool ready){gate=ready;Clear(now);next=Math.Ceiling(now*20-1e-8)/20;}
        bool Accept(int f,double t,double available)=>gate&&f>=0&&f<2&&t>=resetAt-.001&&available-t<=.30&&t<=available+.05;
        public void FeedAxes(int f,double t,double available,double x,double y,double z,double gx,double gy,double gz)
        {
            if(double.IsNaN(x+y+z+gx+gy+gz)||double.IsInfinity(x+y+z+gx+gy+gz))return;
            if(!Accept(f,t,available)||t<=lastAxes[f])return;
            double delta=t-lastAxes[f],dx=x-previous[f,0],dy=y-previous[f,1],dz=z-previous[f,2];
            if(delta>.50)quiet[f]=double.PositiveInfinity;
            bool stable=gx*gx+gy*gy+gz*gz<144&&dx*dx+dy*dy+dz*dz<.075*.075;
            quiet[f]=stable?Math.Min(quiet[f],t):double.PositiveInfinity;
            double alpha=1-Math.Exp(-Math.Min(delta,.1)/.70);
            for(int j=0;j<3;j++)
            {
                double a=j==0?x:j==1?y:z;
                if(stable&&t-quiet[f]>=.30)reference[f,j]+=alpha*(a-reference[f,j]);
                previous[f,j]=a;signal[f,j]=a-reference[f,j];
                signal[f,j+3]=(j==0?gx:j==1?gy:gz)/100;
            }
            lastAxes[f]=t;
        }
        public void FeedUp(int f,double t,double available,double g)
        {
            if(!Accept(f,t,available)||t<=lastUp[f]||g<.12||double.IsNaN(g)||double.IsInfinity(g))return;
            lastUp[f]=t;if(ups.Count==128)ups.RemoveAt(0);ups.Add(new Up{T=t,G=g,Foot=f,Id=++sequence});
        }
        // Process only ticks strictly before a candidate; no future samples.
        public void Advance(double now,bool inclusive)
        {
            if(!gate)return;
            if(now-next>1){Clear(now);next=Math.Ceiling(now*20-1e-8)/20;}
            while(next<now-1e-9||(inclusive&&next<=now+1e-9)){Tick(next);next+=.05;}
        }
        static int Compare(Up a,Up b){int c=a.T.CompareTo(b.T);if(c==0)c=a.Foot.CompareTo(b.Foot);if(c==0)c=a.G.CompareTo(b.G);return c==0?a.Id.CompareTo(b.Id):c;}
        void Tick(double t)
        {
            ups.RemoveAll(e=>t-e.T>2.1);
            bool valid=gate&&t-Math.Min(lastAxes[0],lastAxes[1])<=.50;
            if(previousValid&&!valid)Clear(t);
            if(!valid||forced)Array.Clear(history,0,history.Length);
            Array.Copy(history,12,history,0,132);
            for(int f=0;f<2;f++)for(int j=0;j<6;j++)history[132+6*f+j]=valid?(float)signal[f,j]:0;
            previousValid=valid;forced=false;
            Compute(t);
            if(!valid){olderClass=latestClass=-1;Snapshot="C86_NOT_READY";return;}
            olderT=latestT;olderP=latestP;olderClass=latestClass;olderMargin=latestMargin;
            int best=0,second=-1;for(int i=1;i<6;i++){if(probabilities[i]>probabilities[best]){second=best;best=i;}else if(second<0||probabilities[i]>probabilities[second])second=i;}
            latestT=t;latestClass=best;latestP=probabilities[best];latestMargin=latestP-probabilities[second];
            Snapshot="C86|t="+t.ToString("F6",CultureInfo.InvariantCulture)+"|"+string.Join(",",Array.ConvertAll(probabilities,x=>x.ToString("F6",CultureInfo.InvariantCulture)))+"|top="+Classes[best];
        }
        public string Context(double wall)
        {
            if(olderClass<0||latestClass<0||latestT>=wall||wall-latestT>.075||latestT-olderT>.075||olderClass!=latestClass||Math.Min(olderP,latestP)<.60||Math.Min(olderMargin,latestMargin)<.20)return "";
            return Classes[latestClass];
        }
        void Compute(double now)
        {
            Array.Clear(features,0,86);
            for(int a=0;a<12;a++)
            {
                double sum=0,energy=0,min=history[a],max=min,variation=0;int flips=0;
                for(int i=0;i<12;i++)
                {
                    float v=history[i*12+a];sum+=v;energy+=(double)v*v;min=Math.Min(min,v);max=Math.Max(max,v);
                    if(i==0)continue;float p=history[(i-1)*12+a];variation+=Math.Abs((double)v-p);
                    if((BitConverter.SingleToInt32Bits(v)<0)!=(BitConverter.SingleToInt32Bits(p)<0))flips++;
                }
                features[a]=Math.Sqrt(energy/12);features[12+a]=sum/12;features[24+a]=min;features[36+a]=max;features[48+a]=variation/11;features[60+a]=flips/11.0;
            }
            for(int a=0;a<6;a++){double cross=0;for(int i=0;i<12;i++)cross+=(double)history[i*12+a]*history[i*12+6+a];features[72+a]=cross/12/(features[a]*features[6+a]+.02);}
            ups.Sort(Compare);int n=0;double sync=1;Up prior=default;bool hasPrior=false;
            foreach(var e in ups)
            {
                if(now-e.T>1.6||e.G<.20)continue;
                if(hasPrior&&prior.Foot!=e.Foot&&e.T-prior.T>=.19&&e.T-prior.T<=.86)gaps[n++]=e.T-prior.T;
                prior=e;hasPrior=true;
                if(now-e.T>.75)continue;
                features[81+e.Foot]++;features[83+e.Foot]=Math.Max(features[83+e.Foot],e.G);
                foreach(var b in ups)if(b.Foot!=e.Foot&&b.G>=.20&&now-b.T<=.75)sync=Math.Min(sync,Math.Abs(e.T-b.T));
            }
            Array.Sort(gaps,0,n);features[78]=n;features[85]=sync;
            if(n>0){features[79]=(gaps[(n-1)/2]+gaps[n/2])/2;double m=0,sq=0;for(int i=0;i<n;i++)m+=gaps[i]/n;for(int i=0;i<n;i++)sq+=(gaps[i]-m)*(gaps[i]-m);features[80]=Math.Sqrt(sq/n);}
            double mx=double.NegativeInfinity;
            for(int k=0;k<6;k++){double logit=coefficients[688+k];for(int j=0;j<86;j++)logit+=coefficients[172+k*86+j]*((features[j]-coefficients[j])/coefficients[86+j]);probabilities[k]=logit;mx=Math.Max(mx,logit);}
            double total=0;for(int k=0;k<6;k++){probabilities[k]=Math.Exp(probabilities[k]-mx);total+=probabilities[k];}for(int k=0;k<6;k++)probabilities[k]/=total;
        }
        // Test hooks are internal and used by the desktop replay only.
        internal void EvaluatePattern(float[] window,double now,double[][] events)
        {
            if(window.Length!=144)throw new ArgumentException("pattern window");
            Array.Copy(window,history,144);ups.Clear();
            foreach(var e in events)ups.Add(new Up{T=e[0],Foot=(int)e[1],G=e[2],Id=(int)e[3]});
            Compute(now);
        }
        internal bool PatternTick(double now){Tick(now);return previousValid;}
        public double[] FeatureSnapshot()=>(double[])features.Clone();
        public double[] ProbabilitySnapshot()=>(double[])probabilities.Clone();
    }
}

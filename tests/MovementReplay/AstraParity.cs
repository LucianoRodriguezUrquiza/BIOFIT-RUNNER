using System;
using System.IO;
using System.Text.Json;
using Biofit.Runner.Motion;

internal static class AstraParity
{
    public class Up {public double t,g;public int foot,id;}
    public class Pattern {public string name;public double now;public float[] window;public Up[] ups;public double[] features,probabilities;}
    public class Packet {public string kind;public int foot;public double t,wall;public double[] v;}
    public class Tick {public double t;public bool valid;public double[] features;}
    public class Stream {public Packet[] packets;public Tick[] ticks;}
    private static void Compare(string name,double[] actual,double[] expected)
    {
        if(actual.Length!=expected.Length)throw new Exception(name+" length");
        for(int i=0;i<actual.Length;i++)if(!double.IsFinite(actual[i])||Math.Abs(actual[i]-expected[i])>1e-5)
            throw new Exception(name+" index="+i+" actual="+actual[i]+" expected="+expected[i]);
    }
    public static int Run(string dir)
    {
        var opt=new JsonSerializerOptions{IncludeFields=true};
        var patterns=JsonSerializer.Deserialize<Pattern[]>(File.ReadAllText(Path.Combine(dir,"fixtures.json")),opt);
        var c=new BiofitRunnerC86();
        foreach(var p in patterns)
        {
            var up=Array.ConvertAll(p.ups,e=>new[]{e.t,(double)e.foot,e.g,(double)e.id});
            c.EvaluatePattern(p.window,p.now,up);
            Compare(p.name+" features",c.FeatureSnapshot(),p.features);
            Compare(p.name+" probabilities",c.ProbabilitySnapshot(),p.probabilities);
        }
        var stream=JsonSerializer.Deserialize<Stream>(File.ReadAllText(Path.Combine(dir,"flujo_patron.json")),opt);
        c=new BiofitRunnerC86();int ix=0;
        foreach(var t in stream.ticks)
        {
            while(ix<stream.packets.Length&&stream.packets[ix].wall<=t.t+1e-9)
            {
                var p=stream.packets[ix++];
                if(p.kind=="ON"||p.kind=="OFF")c.Gate(p.wall,p.kind=="ON");
                if(p.kind=="A")c.FeedAxes(p.foot,p.t,p.wall,p.v[0],p.v[1],p.v[2],p.v[3],p.v[4],p.v[5]);
                if(p.kind=="U")c.FeedUp(p.foot,p.t,p.wall,p.v[0]);
            }
            if(c.PatternTick(t.t)!=t.valid)throw new Exception("C86 gate at "+t.t);
            Compare("C86 stream "+t.t,c.FeatureSnapshot(),t.features);
        }
        Console.WriteLine("R09 Astra parity: "+patterns.Length+" patterns and "+stream.ticks.Length+" stream ticks OK.");
        return 0;
    }
}

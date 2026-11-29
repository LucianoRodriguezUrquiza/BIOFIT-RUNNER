using System;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Biofit.Runner.Motion
{
    // FW231 RAM-only profile protocol; ACK is not evidence of application.
    public static class BiofitRunnerBmdNegotiation
    {
        public const int Mask=7;
        public struct Profile
        {
            public int Active, Target, Token, State;
            public bool Applied(int mask) => Active==mask && Target==mask && State==0;
        }
        public static bool TryParse(byte[] bytes,out Profile p)
        {
            p=default;
            if(bytes==null||bytes.Length<5||bytes.Length>20)return false;
            var f=Encoding.ASCII.GetString(bytes).Split(',');
            if(f.Length!=5||f[0]!="P")return false;
            var v=new int[4];
            for(int i=0;i<4;i++)
                if(!int.TryParse(f[i+1],NumberStyles.None,CultureInfo.InvariantCulture,out v[i])||v[i]>65535)return false;
            if(v[0]>15||v[1]>15||v[3]>2)return false;
            p=new Profile{Active=v[0],Target=v[1],Token=v[2],State=v[3]};return true;
        }
        public static int NextToken(int previous)=>previous==65535?1:previous+1;
        private static Profile Parse(byte[] b)
        {
            if(!TryParse(b,out var p))throw new InvalidOperationException("Respuesta BMD invalida");
            return p;
        }
        public static async Task<byte[]> EnsureAsync(Func<string,string,CancellationToken,Task<byte[]>> query,
            Func<CancellationToken,Task> wait,CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            byte[] bytes=await query("D,GET","P,",token);
            var p=Parse(bytes);
            for(int n=0;p.State==1&&n<44;n++)
            {
                token.ThrowIfCancellationRequested();await wait(token);
                bytes=await query("D,GET","P,",token);p=Parse(bytes);
            }
            if(p.Applied(Mask))return bytes;
            if(p.State==1)throw new TimeoutException("BMD anterior pendiente");
            int id=NextToken(p.Token);
            string ack="D,Q,"+id.ToString(CultureInfo.InvariantCulture);
            byte[] response=await query("D,P,7,"+id.ToString(CultureInfo.InvariantCulture),ack,token);
            if(response==null||Encoding.ASCII.GetString(response)!=ack)throw new InvalidOperationException("BMD: ACK incorrecto");
            for(int n=0;n<44;n++)
            {
                token.ThrowIfCancellationRequested();
                bytes=await query("D,GET","P,",token);p=Parse(bytes);
                if(p.Token==id)
                {
                    if(p.Applied(Mask))return bytes;
                    if(p.State==2)throw new TimeoutException("BMD: quietud insuficiente; pies apoyados");
                }
                await wait(token);
            }
            throw new TimeoutException("BMD7 no confirmado");
        }
    }
}

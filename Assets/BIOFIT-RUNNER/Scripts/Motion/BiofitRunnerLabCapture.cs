using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Biofit.Runner.Motion
{
    // R0.5: uniform semicolon CSV; no Unity calls or disk IO in BLE callback.
    // Architecture adapted from DASH BiofitSessionFile/CaptureArchive (97afe78).
    public sealed class BiofitRunnerLabFile
    {
        public const string Header="session_id;row_type;time_ms;receipt_ms;sensor_ms;aligned_ms;label;segment;foot;sequence;ax_g;ay_g;az_g;gx_dps;gy_dps;gz_dps;gyro_norm_dps;up_g;profile;decision;detector_state;payload_hex";
        public const int Columns=22;
        private static readonly UTF8Encoding Utf8=new UTF8Encoding(false,true);
        private static readonly CultureInfo Inv=CultureInfo.InvariantCulture;
        private readonly BlockingCollection<string> queue;
        private readonly Task worker;
        private readonly object gate=new object();
        private bool closed;
        private int rejected,rows;
        private string error="";
        public string Path {get;}
        public string Partial=>Path+".partial";
        public string Error=>Volatile.Read(ref error);
        public int Rejected=>Volatile.Read(ref rejected);
        public int Rows=>Volatile.Read(ref rows);
        public int Pending=>queue.Count;
        public Task Completion=>worker;
        public BiofitRunnerLabFile(string path,int capacity=8192)
        {
            Path=path;
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
            // Fail immediately if directory is not writable; header is durable before recording.
            var f=new FileStream(Partial,FileMode.CreateNew,FileAccess.Write,FileShare.Read);
            try {var bytes=Utf8.GetBytes(Header+"\n");f.Write(bytes,0,bytes.Length);f.Flush(true);}
            catch {f.Dispose();throw;}
            queue=new BlockingCollection<string>(capacity);
            worker=Task.Run(()=>Write(f));
        }
        public bool Add(string row)
        {
            lock(gate)
            {
                if(closed||Error.Length!=0||!queue.TryAdd(row))
                {
                    Interlocked.Increment(ref rejected);
                    if(!closed)Interlocked.CompareExchange(ref error,"Cola de escritura llena o archivo no disponible","");
                    return false;
                }
                Interlocked.Increment(ref rows);return true;
            }
        }
        public Task Finish()
        {
            lock(gate){if(!closed){closed=true;queue.CompleteAdding();}}
            return worker;
        }
        public Task Abort(string reason)
        {
            Interlocked.CompareExchange(ref error,reason,"");return Finish();
        }
        private static void HashLine(HashAlgorithm sha,string line)
        {var b=Utf8.GetBytes(line+"\n");sha.TransformBlock(b,0,b.Length,b,0);}
        private static string Hex(byte[] bytes)=>BitConverter.ToString(bytes).Replace("-","").ToLowerInvariant();
        private void Write(FileStream f)
        {
            try
            {
                using(f)
                using(var w=new StreamWriter(f,Utf8,4096,true))
                using(var sha=SHA256.Create())
                {
                    w.NewLine="\n";HashLine(sha,Header);
                    var flush=Stopwatch.StartNew();
                    while(!queue.IsCompleted)
                    {
                        if(queue.TryTake(out string row,100)){w.WriteLine(row);HashLine(sha,row);}
                        if(flush.ElapsedMilliseconds>=1000){w.Flush();f.Flush(true);flush.Restart();}
                    }
                    w.Flush();f.Flush(true);
                    if(Error.Length!=0)throw new IOException(Error);
                    string summary="# rows="+Rows.ToString(Inv);
                    w.WriteLine(summary);HashLine(sha,summary);
                    sha.TransformFinalBlock(Array.Empty<byte>(),0,0);
                    w.WriteLine("# END_BIOFIT sha256="+Hex(sha.Hash));
                    w.Flush();f.Flush(true);
                }
                if(!Verify(Partial))throw new InvalidDataException("CSV privado no verificado");
                File.Move(Partial,Path);
            }
            catch(Exception e){Interlocked.Exchange(ref error,e.Message);}
            finally{f.Dispose();}
        }
        public static bool Verify(string path)
        {
            try
            {
                // Hash is defined over exact LF bytes. Reject CR/BOM or a truncated footer before parsing.
                using(var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read))
                {
                    if(f.Length<1)return false;
                    if(f.ReadByte()!=Header[0])return false;
                    int last=Header[0],n;var buffer=new byte[65536];
                    while((n=f.Read(buffer,0,buffer.Length))>0){for(int i=0;i<n;i++)if(buffer[i]==13)return false;last=buffer[n-1];}
                    if(last!=10)return false;
                }
                using(var r=new StreamReader(path,Utf8))
                using(var sha=SHA256.Create())
                {
                    string line=r.ReadLine();if(line!=Header)return false;
                    HashLine(sha,line);int rows=0;bool count=false;
                    while((line=r.ReadLine())!=null)
                    {
                        if(line.StartsWith("# END_BIOFIT sha256=",StringComparison.Ordinal))
                        {
                            sha.TransformFinalBlock(Array.Empty<byte>(),0,0);
                            return count&&r.ReadLine()==null&&line=="# END_BIOFIT sha256="+Hex(sha.Hash);
                        }
                        if(count)return false;
                        if(line.StartsWith("# rows=",StringComparison.Ordinal))
                        {if(line!="# rows="+rows.ToString(Inv))return false;count=true;}
                        else{if(!ValidRow(line))return false;rows++;}
                        HashLine(sha,line);
                    }
                }
            }
            catch(Exception){}
            return false;
        }
        private static bool ValidRow(string row)=>!string.IsNullOrEmpty(row)&&row.IndexOf('\uFFFD')<0&&!row.StartsWith("#",StringComparison.Ordinal)&&row.Split(';').Length==Columns;
        // Recovery is explicit, creates a NEW marked CSV and never overwrites the partial.
        public static async Task<string> Recover(string source)
        {
            if(!source.EndsWith(".csv.partial",StringComparison.Ordinal))throw new ArgumentException("No es parcial");
            string dest=source.Substring(0,source.Length-12)+"_RECOVERED_"+Guid.NewGuid().ToString("N")+".csv";
            BiofitRunnerLabFile output=null;
            try
            {
                using(var r=new StreamReader(source,new UTF8Encoding(false,false)))
                {
                    if(r.ReadLine()!=Header)throw new InvalidDataException("Encabezado parcial invalido");
                    output=new BiofitRunnerLabFile(dest);
                    string line,pending=null,id="RECOVERED";
                    // Keep only fully framed rows; final line must have a newline (or a following line).
                    while((line=r.ReadLine())!=null)
                    {
                        if(pending!=null&&ValidRow(pending))
                        {
                            id=pending.Split(';')[0];
                            while(!output.AddForRecovery(pending))await Task.Delay(10).ConfigureAwait(false);
                        }
                        if(!ValidRow(line)){pending=null;break;}
                        pending=line;
                    }
                    // Conservatively omit the last unconfirmed row from an interrupted file.
                    string[] mark=new string[Columns];mark[0]=id;mark[1]="REC_RECOVERED";
                    mark[19]="PARTIAL_RECOVERY_LAST_ROW_MAY_BE_OMITTED";
                    while(!output.AddForRecovery(string.Join(";",mark)))await Task.Delay(10).ConfigureAwait(false);
                }
                await output.Finish().ConfigureAwait(false);
                if(output.Error.Length!=0||!Verify(dest))throw new IOException(output.Error);
                return dest;
            }
            catch(Exception e){if(output!=null)await output.Abort("RECOVERY_FAILED: "+e.Message).ConfigureAwait(false);throw;}
            finally{if(output!=null)await output.Finish().ConfigureAwait(false);}
        }
        private bool AddForRecovery(string row)
        {
            lock(gate)
            {
                if(closed||Error.Length!=0)throw new IOException("Recuperacion: "+Error);
                if(!queue.TryAdd(row))return false;
                Interlocked.Increment(ref rows);return true;
            }
        }
    }

    // Label changes and callback rows share one lock and a monotonic clock.
    // All labels are experimental blocks, NOT automatic per-repetition truth.
    public sealed class BiofitRunnerLabCapture
    {
        public static readonly string[] Labels={"CAMINAR","TROTAR","LATERAL_IZQUIERDO","LATERAL_DERECHO","ESTOCADA_IZQUIERDA","ESTOCADA_DERECHA","SALTO","REPOSO"};
        private static readonly CultureInfo Inv=CultureInfo.InvariantCulture;
        private readonly object gate=new object();
        private BiofitRunnerLabFile file;
        private string id="",label="SIN_ETIQUETA",message="Sin grabacion";
        private double start,segmentStart,stop;
        private int segment;
        private bool recording,saving;
        private readonly List<Tuple<double,string,int>> timeline=new List<Tuple<double,string,int>>();
        public static double Now=>Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency;
        public bool Recording{get{lock(gate)return recording;}}
        public bool Saving{get{lock(gate)return saving;}}
        public string Label{get{lock(gate)return label;}}
        public string Message{get{lock(gate)return message;}}
        public string SavedPath{get;private set;}="";
        public string PartialPath{get;private set;}="";
        public double Total{get{lock(gate)return start==0?0:Math.Max(0,(recording?Now:stop)-start);}}
        public double SegmentTime{get{lock(gate)return start==0?0:Math.Max(0,(recording?Now:stop)-segmentStart);}}
        public int Rows{get{lock(gate)return file==null?0:file.Rows;}}
        public int Pending{get{lock(gate)return file==null?0:file.Pending;}}
        public bool Faulted{get{lock(gate)return recording&&file!=null&&file.Error.Length!=0;}}
        private static string N(double x)=>double.IsNaN(x)||double.IsInfinity(x)?"":x.ToString("0.000",Inv);
        private static string Safe(string s)=>(s??"").Replace(';',',').Replace('"','\'').Replace('\r',' ').Replace('\n',' ');
        private static int U16(byte[] b,int i)=>b[i]|b[i+1]<<8;
        private static uint U32(byte[] b,int i)=>(uint)b[i]|(uint)b[i+1]<<8|(uint)b[i+2]<<16|(uint)b[i+3]<<24;
        private static short I16(byte[] b,int i)=>unchecked((short)U16(b,i));
        public static long AvailableBytes(string directory)
        {
            try{return new DriveInfo(System.IO.Path.GetPathRoot(System.IO.Path.GetFullPath(directory))).AvailableFreeSpace;}
            catch{return -1;}
        }
        public bool Start(string directory,double at)
        {
            lock(gate)
            {
                if(recording||saving)return false;
                try
                {
                    Directory.CreateDirectory(directory);
                    // Refuse a known low-space volume before exercise; Android may not expose DriveInfo.
#if !UNITY_ANDROID
                    long free=AvailableBytes(directory);
                    if(free>=0&&free<128L*1024*1024){message="Espacio libre insuficiente (128 MB requeridos)";return false;}
#endif
                    id=DateTime.UtcNow.ToString("yyyyMMdd_HHmmss",Inv)+"_"+Guid.NewGuid().ToString("N");
                    file=new BiofitRunnerLabFile(System.IO.Path.Combine(directory,"BIOFIT_RUNNER_"+id+".csv"));
                    SavedPath="";PartialPath=file.Partial;start=segmentStart=at;stop=at;segment=0;label="SIN_ETIQUETA";
                    timeline.Clear();timeline.Add(Tuple.Create(at,label,segment));
                    recording=true;message="Grabando";
                    Write("REC_START",at,at,0,null,double.NaN,-1,"R0.9.2; FW300 AXREV1/BMD7; KH family; AXES/AXREF independent; lateral ida y vuelta; estocada retorno","");
                    Write("LABEL_START",at,at,0,null,double.NaN,-1,label,"");
                    return true;
                }
                catch(Exception e){message="Error al iniciar: "+e.Message;return false;}
            }
        }
        public void Select(string value,double at)
        {
            lock(gate)
            {
                if(!recording||Array.IndexOf(Labels,value)<0)return;
                string next=label==value?"SIN_ETIQUETA":value;
                // Repeated tap deselects; explicit rest is not inferred.
                Write("LABEL_END",at,at,0,null,double.NaN,-1,label,"");
                label=next;segment++;segmentStart=at;timeline.Add(Tuple.Create(at,label,segment));
                Write("LABEL_START",at,at,0,null,double.NaN,-1,label,"");
            }
        }
        // Scheduled prompt markers are recorded at actual display transition.
        // Repeated label creates a new segment, never toggles off or resets detectors.
        public void Instruction(string value,double at,string detail)
        {
            lock(gate)
            {
                if(!recording||Array.IndexOf(Labels,value)<0)return;
                Write("LABEL_END",at,at,0,null,double.NaN,-1,label,"");
                label=value;segment++;segmentStart=at;timeline.Add(Tuple.Create(at,label,segment));
                Write("LABEL_START",at,at,0,null,double.NaN,-1,label,"");
                Write("PROMPT_START",at,at,0,null,double.NaN,-1,detail,"");
            }
        }
        public void Packet(string kind,double receipt,byte foot,byte[] b)
        {lock(gate){if(recording&&receipt>=start)Write(kind,receipt,receipt,foot,b,double.NaN,-1,"RAW_RECEIVED","");}}
        public void Evaluation(string kind,double at,double receipt,byte foot,byte[] b,double aligned,int profile,string decision,string state="")
        {lock(gate){if(recording&&receipt>=start)Write(kind,at,receipt,foot,b,aligned,profile,decision,state);}}
        public void Note(string kind,double at,string decision,string state="")
        {lock(gate){if(recording)Write(kind,at,at,0,null,double.NaN,-1,decision,state);}}
        private void Write(string kind,double at,double receipt,byte foot,byte[] b,double aligned,int profile,string decision,string state)
        {
            var row=new string[BiofitRunnerLabFile.Columns];
            row[0]=id;row[1]=kind;row[2]=N((at-start)*1000);row[3]=N((receipt-start)*1000);
            row[5]=N((aligned-start)*1000);
            var tag=timeline[timeline.Count-1];
            for(int i=timeline.Count-1;i>=0;i--)if(timeline[i].Item1<=receipt){tag=timeline[i];break;}
            row[6]=tag.Item2;row[7]=tag.Item3.ToString(Inv);row[8]=foot==0?"":foot.ToString(Inv);
            row[18]=profile<0?"":profile.ToString(Inv);row[19]=Safe(decision);row[20]=Safe(state);
            if(b!=null)
            {
                row[21]=BitConverter.ToString(b).Replace("-","");
                if((kind.EndsWith("AXES",StringComparison.Ordinal)||kind.EndsWith("AXREF",StringComparison.Ordinal))&&BiofitRunnerPacketDecoder.TryAxes(b,receipt,out var a,out var seq,out var ms))
                {
                    row[4]=ms.ToString(Inv);row[9]=seq.ToString(Inv);
                    row[10]=N(a.ForwardG);row[11]=N(a.LeftG);row[12]=N(a.UpG);
                    row[13]=N(I16(b,14)/10d);row[14]=N(I16(b,16)/10d);row[15]=N(I16(b,18)/10d);row[16]=N(a.GyroDps);
                }
                else if(kind.EndsWith("EVENT",StringComparison.Ordinal)&&b.Length==16&&b[0]==2)
                {
                    row[4]=U32(b,6).ToString(Inv);row[9]=U16(b,4).ToString(Inv);
                    if(b[2]==3||b[2]==4)row[17]=N(I16(b,12)/1000d);
                }
                else if(kind.EndsWith("STATUS",StringComparison.Ordinal)&&b.Length==20&&b[0]==2)
                    row[4]=U32(b,6).ToString(Inv);
            }
            if(!file.Add(string.Join(";",row)))message="Error de escritura; parcial conservado";
        }
        public async Task Finish(double at,string reason)
        {
            BiofitRunnerLabFile closing;
            lock(gate)
            {
                if(!recording)return;
                Write("LABEL_END",at,at,0,null,double.NaN,-1,label,"");
                Write("REC_END",at,at,0,null,double.NaN,-1,reason,"");
                stop=at;recording=false;saving=true;closing=file;message="Guardando";
            }
            try
            {
                await closing.Finish().ConfigureAwait(false);
                lock(gate)
                {
                    if(closing.Error.Length==0&&BiofitRunnerLabFile.Verify(closing.Path))
                    {SavedPath=closing.Path;PartialPath="";message="CSV privado verificado";}
                    else message="PARCIAL CONSERVADO: "+closing.Error;
                }
            }
            finally{lock(gate)saving=false;}
        }
    }
}

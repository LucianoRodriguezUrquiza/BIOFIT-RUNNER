using System;
using System.Collections.Generic;
using Biofit.Runner.Motion;

internal static class Replay
{
    private static int passed;

    private static void Check(bool condition, string name)
    {
        if (!condition) throw new Exception("REPLAY FAILED: " + name);
        Console.WriteLine("OK " + name);
        passed++;
    }
    private static AnkleAxes Axis(byte foot, double t, float x=0f, float y=0f, float z=0f, float gyro=0f, bool ready=true)
    {
        return new AnkleAxes { Foot=foot, Time=t, ForwardG=x,
            LeftG=y, UpG=z, GyroDps=gyro, AxisReady=ready };
    }
    private static List<MotionAction> Listen(BiofitRunnerMovementCore c)
    {
        var result=new List<MotionAction>();
        c.ActionEmitted += a => result.Add(a);
        return result;
    }
    private static int Count(List<MotionAction> list, MotionAction action)
    {
        int n=0;
        foreach(var a in list)if(a==action)n++;
        return n;
    }
    private static void Pair(BiofitRunnerMovementCore c, double t)
    {
        c.FeedUp(1,t,0.14f);
        c.FeedUp(2,t+0.09,0.14f);
    }

    private static void LateralRequiresFollowerAndRearm()
    {
        var c=new BiofitRunnerMovementCore();
        var log=Listen(c);
        c.FeedAxes(Axis(1,0.00));
        c.FeedAxes(Axis(2,0.02));
        c.FeedAxes(Axis(1,0.10,y:0.23f));
        Check(Count(log,MotionAction.Left)==1,"Lateral izquierdo se ordena con pie líder, ANTES del seguidor");
        c.FeedAxes(Axis(1,0.14,y:0.28f));
        c.FeedAxes(Axis(1,0.18,y:0.02f));
        c.FeedAxes(Axis(1,0.21,y:0.24f));
        Check(Count(log,MotionAction.Left)==1,"Lateral repetido sin seguidor NO duplica");
        c.FeedAxes(Axis(2,0.22,y:0.14f)); // seguidor
        c.FeedAxes(Axis(1,0.31));
        c.FeedAxes(Axis(2,0.32));
        c.FeedAxes(Axis(1,0.42));
        c.FeedAxes(Axis(2,0.43));
        c.FeedAxes(Axis(1,0.55));
        c.FeedAxes(Axis(2,0.56));
        c.FeedAxes(Axis(1,0.62,y:0.22f));
        Check(Count(log,MotionAction.Left)==2,"Dos desplazamientos completos generan dos LEFT");
        Check(Count(log,MotionAction.Right)==0,"No se confunde seguidor derecho con RIGHT");
    }

    private static void RightLane()
    {
        var c=new BiofitRunnerMovementCore();
        var log=Listen(c);
        c.FeedAxes(Axis(1,0.0));
        c.FeedAxes(Axis(2,0.01));
        c.FeedAxes(Axis(2,0.08,y:-0.24f));
        Check(Count(log,MotionAction.Right)==1,"Pie derecho hacia -Y activa RIGHT");
        c.FeedAxes(Axis(1,0.2,y:-0.13f));
        Check(Count(log,MotionAction.Left)==0,"Seguidor izquierdo no activa LEFT");
    }

    private static void JumpBilateral()
    {
        var c=new BiofitRunnerMovementCore();
        var log=Listen(c);
        Check(!c.FeedUp(1,1.0,0.119f),"UP menor que 0.12 g se rechaza");
        Check(!c.FeedUp(1,1.1,0.15f),"UP unilateral no salta");
        Check(c.FeedUp(2,1.22,0.14f),"Dos UP en 120 ms saltan");
        Check(Count(log,MotionAction.Jump)==1,"Un par = un JUMP");
        c.FeedUp(1,1.50,0.15f);c.FeedUp(2,1.58,0.15f);
        Check(Count(log,MotionAction.Jump)==1,"Cooldown 900ms bloquea segundo par");
        Pair(c,2.15);
        Check(Count(log,MotionAction.Jump)==2,"Salto nuevo tras cooldown");
    }

    private static void SlideBackwardOneFoot()
    {
        var c=new BiofitRunnerMovementCore();
        var log=Listen(c);
        c.FeedAxes(Axis(1,0.0));
        c.FeedAxes(Axis(2,0.01));
        c.FeedAxes(Axis(2,0.10,x:-0.26f));
        Check(Count(log,MotionAction.Slide)==1,"Estocada derecha hacia -X activa SLIDE");
        c.FeedAxes(Axis(2,0.15,x:-0.28f));
        Check(Count(log,MotionAction.Slide)==1,"Una estocada no activa varios SLIDE");
        c.FeedAxes(Axis(2,0.30,x:+0.10f));
        c.FeedAxes(Axis(1,0.32));
        c.FeedAxes(Axis(2,0.34));
        c.FeedAxes(Axis(1,0.50));
        c.FeedAxes(Axis(2,0.55));
        c.FeedAxes(Axis(2,0.63,x:-0.25f));
        Check(Count(log,MotionAction.Slide)==2,"Nueva estocada después de retorno y ambos quietos");
    }

    private static void StepsAdvanceAtConstantCommand()
    {
        var c=new BiofitRunnerMovementCore();
        var log=Listen(c);
        c.FeedAxes(Axis(1,0.0));
        c.FeedAxes(Axis(2,0.01));
        for(int i=0;i<4;i++)
        {
            double time=0.25+i*0.35;
            byte foot=(byte)(i%2==0?1:2);
            c.FeedAxes(Axis(1,time-0.08));
            c.FeedAxes(Axis(2,time-0.07));
            c.FeedAxes(Axis(foot,time,z:0.16f));
            c.FeedAxes(Axis(foot,time+0.04));
        }
        Check(c.Advancing && Count(log,MotionAction.AdvanceOn)==1,
            "Cuatro pasos alternados -> avance continuo único");
        Check(Count(log,MotionAction.Jump)==0,"Pasos normales no emiten JUMP por sí solos");
        c.FeedAxes(Axis(1,1.45));
        c.FeedAxes(Axis(2,1.46));
        c.Tick(1.47);
        Check(c.Advancing,"Avance no depende de frecuencia una vez activado");
        c.Tick(3.5);
        Check(!c.Advancing && Count(log,MotionAction.AdvanceOff)==1,
            "Sin pasos recientes -> parada");
    }

    private static void FailClosedAndNoCrossTalk()
    {
        var c=new BiofitRunnerMovementCore();
        var log=Listen(c);
        c.FeedAxes(Axis(1,0));
        c.FeedAxes(Axis(2,0.01));
        c.FeedAxes(Axis(1,0.1,y:0.25f)); // lateral ON
        c.FeedUp(1,0.12,0.15f);c.FeedUp(2,0.2,0.15f);
        Check(Count(log,MotionAction.Jump)==0,"Paso lateral bloquea falso salto bilateral");
        c.FeedAxes(Axis(2,0.25,y:0.15f));
        c.FeedAxes(Axis(1,0.3));
        c.FeedAxes(Axis(2,0.32));
        c.FeedAxes(Axis(1,0.46));
        c.FeedAxes(Axis(2,0.48));
        Check(!c.FeedAxes(Axis(1,0.45,y:0.3f)),"Rechaza muestra vieja desordenada");
        Check(!c.FeedAxes(Axis(1,0.6,ready:false)),"Sin calibración AXIS, falla en modo seguro");
    }

    private static void DecodeActualFirmwarePackets()
    {
        var axis=new byte[20];
        axis[0]=2; axis[1]=1; axis[2]=7;axis[4]=0xE8;axis[5]=3; // ms=1000
        axis[8]=0x64;axis[9]=0; // +0.100g X
        axis[10]=0xF6;axis[11]=0xFF; // -0.010g Y
        axis[12]=0xC8;axis[13]=0; // +0.200g Z
        bool ok=BiofitRunnerPacketDecoder.TryAxes(axis,1.1,
            out AnkleAxes a,out ushort seq,out uint sensorMs);
        Check(ok&&a.Foot==1&&seq==7&&sensorMs==1000&&
            Math.Abs(a.ForwardG-.1f)<1e-5&&Math.Abs(a.LeftG+.01f)<1e-5&&
            Math.Abs(a.UpG-.2f)<1e-5,"AXES 20 bytes, signed little-endian, ejes anatomicos");

        var up=new byte[16];up[0]=2;up[1]=2;up[2]=3;
        up[4]=9;up[6]=0xE8;up[7]=0x03;up[12]=140;
        bool decoded=BiofitRunnerPacketDecoder.TryUp(up,
            out byte foot,out uint ms,out ushort sequence,out float zg);
        Check(decoded&&foot==2&&ms==1000&&sequence==9&&
            Math.Abs(zg-.14f)<1e-5,"UP_IMPULSE evento 16 bytes y tobillo derecho");
        Check(!BiofitRunnerPacketDecoder.TryAxes(new byte[19],1,out a,out seq,out sensorMs),
            "Paquetes BLE truncados se descartan");
    }


    private static void BleSessionGatesRealPackets()
    {
        var s=new BiofitRunnerBleSession();
        byte[] profile=System.Text.Encoding.ASCII.GetBytes("P,7,7,5,0");
        Check(BiofitRunnerBleSession.TryProfile(profile,out int mask,out bool applied)&&mask==7&&applied,"CONFIG perfil BMD7 aplicado");
        Check(!BiofitRunnerBleSession.TryProfile(System.Text.Encoding.ASCII.GetBytes("P,7,7,5,9"),out mask,out applied),"CONFIG invalido rechazado");
        Check(!s.Ready(1),"Sin BLE no hay sesion");
        for(byte foot=1;foot<=2;foot++)
        {
            s.SetConnected(foot,true); s.SetProfile(foot,profile); s.SetStreaming(foot,true);
            var tx=new byte[20]; tx[0]=2;tx[1]=foot;tx[2]=3;tx[18]=231;
            Check(s.ObserveTransport(foot,tx),"FW231 pagina transporte pie "+foot);
            for(int i=0;i<8;i++)
            {
                var b=new byte[20]; b[0]=2;b[1]=foot;b[2]=0x2c;
                byte[] ms=BitConverter.GetBytes((uint)(1000+i*100));
                Array.Copy(ms,0,b,6,4);
                double t=2+i*.1;
                s.ObserveStatus(foot,b,t,t);
            }
            var ax=new byte[20];ax[0]=2;ax[1]=foot;ax[2]=1;
            Array.Copy(BitConverter.GetBytes((uint)1700),0,ax,4,4);
            Check(s.ObserveAxes(foot,ax,2.71,2.71,out double aligned)&&Math.Abs(aligned-2.7)<.001,"AXES alineado pie "+foot);
            Check(!s.ObserveAxes(foot,ax,2.72,2.72,out aligned),"AXES duplicado pie "+foot);
            var wrong=(byte[])ax.Clone();wrong[1]=(byte)(3-foot);wrong[2]=2;
            Check(!s.ObserveAxes(foot,wrong,2.72,2.72,out aligned),"Identidad cruzada rechazada");
        }
        Check(s.Ready(2.72),"Sesion bilateral con perfiles, calibracion, FW y relojes");
        s.SetProfile(2,System.Text.Encoding.ASCII.GetBytes("P,15,15,5,0"));
        Check(!s.Ready(2.72),"Perfil incorrecto bloquea");
        s.SetProfile(2,profile);
        Check(!s.Ready(3.5),"AXES obsoleto bloquea");
        s.SetConnected(1,false);
        Check(!s.Ready(2.72),"Desconexion invalida");
    }


    private static void BmdHandshake()
    {
        byte[] B(string s)=>System.Text.Encoding.ASCII.GetBytes(s);
        var calls=new List<string>();
        var replies=new Queue<string>(new[]{"P,0,0,9,0","D,Q,10","P,0,7,10,1","P,7,7,10,0"});
        var result=BiofitRunnerBmdNegotiation.EnsureAsync(
            (cmd,prefix,ct)=>{calls.Add(cmd);return System.Threading.Tasks.Task.FromResult(B(replies.Dequeue()));},
            ct=>System.Threading.Tasks.Task.CompletedTask,System.Threading.CancellationToken.None).GetAwaiter().GetResult();
        Check(calls.Count==4&&calls[1]=="D,P,7,10"&&calls[2]=="D,GET","BMD0 solicita 7 y consulta despues de ACK");
        Check(BiofitRunnerBmdNegotiation.TryParse(result,out var p)&&p.Applied(7)&&p.Token==10,"BMD7 confirmado por token estado y objetivo");
        calls.Clear();
        result=BiofitRunnerBmdNegotiation.EnsureAsync(
            (cmd,prefix,ct)=>{calls.Add(cmd);return System.Threading.Tasks.Task.FromResult(B("P,7,7,10,0"));},
            ct=>System.Threading.Tasks.Task.CompletedTask,System.Threading.CancellationToken.None).GetAwaiter().GetResult();
        Check(calls.Count==1,"BMD7 ya aplicado no reescribe");
        Check(BiofitRunnerBmdNegotiation.NextToken(65535)==1,"Token modulo sin cero");
        replies=new Queue<string>(new[]{"P,0,0,9,0","D,Q,10","P,0,7,10,2"});
        bool failed=false;
        try{BiofitRunnerBmdNegotiation.EnsureAsync((cmd,prefix,ct)=>System.Threading.Tasks.Task.FromResult(B(replies.Dequeue())),
            ct=>System.Threading.Tasks.Task.CompletedTask,System.Threading.CancellationToken.None).GetAwaiter().GetResult();}
        catch(TimeoutException){failed=true;}
        Check(failed,"BMD vencido no se acepta");
        replies=new Queue<string>(new[]{"P,0,0,9,0","D,Q,11"});
        failed=false;
        try{BiofitRunnerBmdNegotiation.EnsureAsync((cmd,prefix,ct)=>System.Threading.Tasks.Task.FromResult(B(replies.Dequeue())),
            ct=>System.Threading.Tasks.Task.CompletedTask,System.Threading.CancellationToken.None).GetAwaiter().GetResult();}
        catch(InvalidOperationException){failed=true;}
        Check(failed,"ACK de token incorrecto no habilita");
        int reads=0;
        result=BiofitRunnerBmdNegotiation.EnsureAsync(
            (cmd,prefix,ct)=>{reads++;return System.Threading.Tasks.Task.FromResult(B(reads==1?"P,0,7,10,1":"P,7,7,10,0"));},
            ct=>System.Threading.Tasks.Task.CompletedTask,System.Threading.CancellationToken.None).GetAwaiter().GetResult();
        Check(reads==2,"Solicitud previa pendiente se espera sin sobrescribir");
    }


    private static void NativeGameplayGate()
    {
        var track=new TrackManager();
        var hook=typeof(BiofitRunnerNativeMotion);
        Check(BiofitRunnerNativeMotion.TrySetBodyMode(true),"Modo BIOFIT por defecto / seleccionable fuera de partida");
        BiofitRunnerNativeMotion.BeginRun(track);
        BiofitRunnerNativeMotion.SetSession(true);
        int epoch=BiofitRunnerNativeMotion.GetEpoch();
        Check(!BiofitRunnerNativeMotion.Submit("ADVANCE_ON",epoch)&&!BiofitRunnerNativeMotion.GateTrack(track),"No avance durante countdown");
        BiofitRunnerNativeMotion.StartRun(track);
        epoch=BiofitRunnerNativeMotion.GetEpoch();
        Check(!BiofitRunnerNativeMotion.GateTrack(track),"Partida empieza quieta aun con sesion BLE lista");
        Check(!BiofitRunnerNativeMotion.TrySetBodyMode(false),"No cambiar modo durante partida");
        Check(!BiofitRunnerNativeMotion.Submit("ADVANCE_ON",epoch-1),"Comando de partida anterior rechazado");
        Check(BiofitRunnerNativeMotion.Submit("ADVANCE_ON",epoch)&&BiofitRunnerNativeMotion.GateTrack(track)&&track.characterController.Moving,"Marcha habilita avance real");
        Check(BiofitRunnerNativeMotion.Submit("ADVANCE_OFF",epoch)&&!BiofitRunnerNativeMotion.GateTrack(track)&&!track.characterController.Moving,"Quietud detiene avance y animacion");
        foreach(var a in new[]{"LEFT","RIGHT","JUMP","SLIDE"})
            Check(BiofitRunnerNativeMotion.Submit(a,epoch)&&track.characterController.Last==a&&!BiofitRunnerNativeMotion.GateTrack(track),"Gesto "+a+" llega nativo sin iniciar avance");
        UnityEngine.Time.time=4;track.worldDistance=0;
        float start=BiofitRunnerNativeMotion.GestureStart(track);
        UnityEngine.Time.time=4.4f;
        Check(Math.Abs(BiofitRunnerNativeMotion.GestureDistance(track,start)-2f)<.001f&&track.worldDistance==0,"Gesto termina por tiempo sin distancia real");
        BiofitRunnerNativeMotion.Submit("ADVANCE_ON",epoch);
        BiofitRunnerNativeMotion.SetSession(false);
        Check(!BiofitRunnerNativeMotion.GateTrack(track),"Perdida de BLE frena");
        BiofitRunnerNativeMotion.SetSession(true);
        Check(!BiofitRunnerNativeMotion.GateTrack(track),"Reconectar no arranca hasta nueva marcha");
        BiofitRunnerNativeMotion.Submit("ADVANCE_ON",epoch);
        BiofitRunnerNativeMotion.StopRun(track);
        Check(!BiofitRunnerNativeMotion.GateTrack(track),"Pausa o game over bloquean movimiento");
        BiofitRunnerNativeMotion.StartRun(track);
        Check(!BiofitRunnerNativeMotion.GateTrack(track),"Reanudar requiere nuevos pasos");
        BiofitRunnerNativeMotion.EndRun(track);
        Check(BiofitRunnerNativeMotion.TrySetBodyMode(false),"Modo clasico seleccionable fuera de partida");
        BiofitRunnerNativeMotion.BeginRun(track);BiofitRunnerNativeMotion.StartRun(track);
        Check(BiofitRunnerNativeMotion.GateTrack(track),"Modo clasico conserva avance nativo");
        track.worldDistance=3;start=BiofitRunnerNativeMotion.GestureStart(track);track.worldDistance=4.5f;
        Check(Math.Abs(BiofitRunnerNativeMotion.GestureDistance(track,start)-1.5f)<.001f,"Clasico conserva progreso por distancia");
        BiofitRunnerNativeMotion.EndRun(track);BiofitRunnerNativeMotion.TrySetBodyMode(true);
    }

    private static void R04PhysicalGestureContracts()
    {
        foreach(byte foot in new byte[]{1,2})
        {
            var c=new BiofitRunnerMovementCore();var log=Listen(c);
            c.FeedAxes(Axis((byte)(3-foot),0.01,x:0.09f)); // other foot not perfectly quiet
            c.FeedAxes(Axis(foot,0.10,x:-0.26f));
            Check(Count(log,MotionAction.Slide)==1&&!c.Advancing,"Estocada de cualquiera de los dos pies sin marcha: "+foot);
        }
        var side=new BiofitRunnerMovementCore();var sideLog=Listen(side);
        side.FeedAxes(Axis(1,0));side.FeedAxes(Axis(2,0.01));
        side.FeedAxes(Axis(1,0.1,y:0.25f));
        side.FeedAxes(Axis(1,2.2));side.FeedAxes(Axis(2,2.21,y:0.14f));
        side.FeedAxes(Axis(1,2.3));side.FeedAxes(Axis(2,2.31));
        side.FeedAxes(Axis(1,2.55));side.FeedAxes(Axis(2,2.56));
        side.FeedAxes(Axis(1,2.62,y:0.24f));
        Check(Count(sideLog,MotionAction.Left)==2,"Acompanante tardio rearma sin emitir segundo lateral");
        var gait=new BiofitRunnerMovementCore();var logG=Listen(gait);
        gait.FeedAxes(Axis(1,0));gait.FeedAxes(Axis(2,.01));
        for(int i=0;i<4;i++)
        {
            double t=.2+i*.35;byte f=(byte)(i%2+1);
            gait.FeedAxes(Axis(1,t-.08));gait.FeedAxes(Axis(2,t-.07));
            gait.FeedAxes(Axis(f,t,z:.16f));gait.FeedAxes(Axis(f,t+.04));
        }
        Check(gait.Advancing,"Alternancia empieza avance");
        gait.FeedAxes(Axis(1,1.35));gait.FeedAxes(Axis(2,1.36));
        gait.FeedUp(1,1.37,.15f);gait.FeedUp(2,1.45,.15f);
        Check(gait.Advancing&&Count(logG,MotionAction.Jump)==1,"Salto conserva solo marcha reciente, no genera pasos");
        gait.FeedAxes(Axis(1,2.81));gait.FeedAxes(Axis(2,2.82));
        gait.Tick(2.83);
        Check(!gait.Advancing&&Count(logG,MotionAction.AdvanceOff)==1,"Gesto no prolonga avance sin pasos");
    }


    private static void LabRecordingAndRecovery()
    {
        var root=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"biofit-lab-"+Guid.NewGuid().ToString("N"));
        System.IO.Directory.CreateDirectory(root);
        try
        {
            var lab=new BiofitRunnerLabCapture();
            double at=BiofitRunnerLabCapture.Now;
            Check(BiofitRunnerLabCapture.Labels.Length==8&&Array.IndexOf(BiofitRunnerLabCapture.Labels,"CORRER")==-1,"8 etiquetas; TROTAR unifica correr; REPOSO explicito");
            Check(lab.Start(root,at)&&System.IO.File.Exists(lab.PartialPath),"Parcial creado antes de grabar");
            Check(!lab.Start(root,at),"No sobrescribir sesion abierta");
            var raw=new byte[20];raw[0]=2;raw[1]=1;raw[2]=5;raw[4]=42;raw[8]=100;raw[10]=200;raw[12]=44;raw[14]=10;raw[16]=20;raw[18]=30;
            lab.Select("CAMINAR",at+1);
            lab.Packet("RAW_AXES",at+1.1,1,raw);
            lab.Select("CAMINAR",at+2);
            Check(lab.Recording&&lab.Label=="SIN_ETIQUETA","Doble toque cierra etiqueta, no grabacion");
            lab.Select("TROTAR",at+3);
            lab.Evaluation("BLE_AXES",at+3.2,at+1.1,1,raw,at+1.05,7,"ELIGIBLE");
            lab.Packet("RAW_AXES",at+3.3,2,raw);
            lab.Select("LATERAL_IZQUIERDO",at+4);
            lab.Packet("RAW_AXES",at+4.1,1,raw);
            lab.Select("REPOSO",at+5);
            Check(lab.Label=="REPOSO"&&lab.Recording,"Reposo explicito conserva captura");
            lab.Select("REPOSO",at+5.5);
            Check(lab.Label=="SIN_ETIQUETA"&&lab.Recording,"Reposo tambien se puede deseleccionar");
            lab.Finish(at+6,"USER_STOP").GetAwaiter().GetResult();
            string path=lab.SavedPath;
            Check(!lab.Recording&&!lab.Saving&&BiofitRunnerLabFile.Verify(path),"Cierre, recuento y SHA verificados");
            var lines=System.IO.File.ReadAllLines(path);
            var samples=Array.FindAll(lines,x=>x.Contains(";RAW_AXES;"));
            Check(samples.Length==3,"Se conservaron paquetes de toda la sesion");
            Check(samples[0].Split(';')[6]=="CAMINAR"&&samples[1].Split(';')[6]=="TROTAR"&&samples[2].Split(';')[6]=="LATERAL_IZQUIERDO","Etiquetas por instante de recepcion");
            string[] evaluation=Array.Find(lines,x=>x.Contains(";BLE_AXES;")).Split(';');
            Check(evaluation[6]=="CAMINAR"&&evaluation[18]=="7"&&evaluation[13]=="1.000"&&evaluation[14]=="2.000"&&evaluation[15]=="3.000","Evaluacion tardia mantiene etiqueta y gyro XYZ");
            Check(Array.Exists(lines,x=>x.Contains(";LABEL_START;")&&x.Contains(";REPOSO;"))&&Array.Exists(lines,x=>x.Contains(";REC_END;")),"Marcadores de segmentos y cierre");
            string bad=System.IO.Path.Combine(root,"bad.csv");
            System.IO.File.WriteAllText(bad,System.IO.File.ReadAllText(path).Replace("RAW_AXES","RAW_FAKE"));
            Check(!BiofitRunnerLabFile.Verify(bad),"Corrupcion rechazada");
            System.IO.File.WriteAllText(bad,System.IO.File.ReadAllText(path).Replace("\n","\r\n"));
            Check(!BiofitRunnerLabFile.Verify(bad),"Alteracion de bytes CRLF rechazada");
            System.IO.File.WriteAllText(bad,System.IO.File.ReadAllText(path).TrimEnd('\n'));
            Check(!BiofitRunnerLabFile.Verify(bad),"Footer truncado rechazado");
            string partial=System.IO.Path.Combine(root,"BIOFIT_RUNNER_interrupted.csv.partial");
            System.IO.File.WriteAllText(partial,BiofitRunnerLabFile.Header+"\n"+samples[0]+"\n"+samples[1]+"\n"+"truncated");
            string recovered=BiofitRunnerLabFile.Recover(partial).GetAwaiter().GetResult();
            Check(System.IO.File.Exists(partial)&&BiofitRunnerLabFile.Verify(recovered),"Recuperacion crea otra copia y conserva parcial");
            Check(System.IO.File.ReadAllText(recovered).Contains("REC_RECOVERED")&&System.IO.File.ReadAllText(recovered).Contains(samples[1]),"Recuperacion marcada conserva filas completas");
            string previous=path;
            Check(lab.Start(root,at+10),"Nueva sesion independiente");
            lab.Finish(at+11,"USER_STOP").GetAwaiter().GetResult();
            Check(previous!=lab.SavedPath&&BiofitRunnerLabFile.Verify(previous),"Grabacion anterior no sobrescrita");
            var invalid=new BiofitRunnerLabFile(System.IO.Path.Combine(root,"invalid.csv"));
            invalid.Add("malformed");
            invalid.Finish().GetAwaiter().GetResult();
            Check(invalid.Error.Length>0&&System.IO.File.Exists(invalid.Partial)&&!System.IO.File.Exists(invalid.Path),"Archivo invalido no publicado y parcial conservado");
        }
        finally{System.IO.Directory.Delete(root,true);}
    }
    private static void LabDiagnosesLatchWithoutChangingThreshold()
    {
        var c=new BiofitRunnerMovementCore();var log=Listen(c);
        c.FeedAxes(Axis(1,0));c.FeedAxes(Axis(2,.01));
        c.FeedAxes(Axis(1,.10,y:.25f));
        c.FeedAxes(Axis(1,2.2));c.FeedAxes(Axis(2,2.21));
        Check(c.StateSnapshot.Contains("side=Locked")&&Count(log,MotionAction.Left)==1,"Reproduce lateral sin acompanante que queda bloqueado");
        Check(!c.FeedUp(1,2.3,.2f)&&c.LastUpReason=="UP_BLOCKED_BY_GESTURE","Expone rechazo UP por bloqueo cruzado");
        c.Reset();
        c.FeedAxes(Axis(1,0));c.FeedAxes(Axis(2,.01));c.FeedAxes(Axis(2,.1,x:-.25f));
        c.FeedAxes(Axis(2,.3));c.FeedAxes(Axis(1,.31));
        Check(c.StateSnapshot.Contains("slide=True")&&c.StateSnapshot.Contains("return=False"),"Expone estocada bloqueada sin retorno");
    }


    // R0.6 tests exercise the exact class wired into the runtime, not the historical core.
    private static List<MotionAction> ListenR06(BiofitRunnerMovementCoreR06 c)
    {
        var result=new List<MotionAction>();c.ActionEmitted+=result.Add;return result;
    }
    private static void FrameR06(BiofitRunnerMovementCoreR06 c,double t,
        float lx=0,float ly=0,float lz=0,float lg=0,float rx=0,float ry=0,float rz=0,float rg=0)
    {
        c.FeedAxes(Axis(1,t,lx,ly,lz,lg));c.FeedAxes(Axis(2,t+.002,rx,ry,rz,rg));c.Tick(t+.003);
    }
    private static void RestR06(BiofitRunnerMovementCoreR06 c,double start,double end,float lx=0,float ly=0,float rx=0,float ry=0)
    {
        for(int n=0;start+n*.05<=end+1e-8;n++)FrameR06(c,start+n*.05,lx:lx,ly:ly,rx:rx,ry:ry);
    }
    private static void MoveR06(BiofitRunnerMovementCoreR06 c,double start,byte id,float x,float y)
    {
        for(int n=0;n<5;n++)
        {
            double t=start+n*.05;
            if(id==1)FrameR06(c,t,lx:x,ly:y,lg:100);
            else FrameR06(c,t,rx:x,ry:y,rg:100);
        }
    }
    private static void JumpR06(BiofitRunnerMovementCoreR06 c,double t)
    {
        c.FeedUp(1,t,.30f);c.FeedUp(2,t+.01,.28f);
        FrameR06(c,t+.04,lz:1.4f,lg:100,rz:1.3f,rg:100);
        FrameR06(c,t+.09,lz:.3f,lg:100,rz:.25f,rg:100);
        FrameR06(c,t+.14,lz:-.8f,lg:80,rz:-.9f,rg:80);
    }
    private static void R06LateralRecovery()
    {
        var c=new BiofitRunnerMovementCoreR06();var log=ListenR06(c);
        RestR06(c,0,.50);
        MoveR06(c,.60,1,0,.85f);
        Check(Count(log,MotionAction.Left)==1&&Count(log,MotionAction.Right)==0,"R06 lateral lider antes de acompanante");
        MoveR06(c,.90,2,0,.80f);
        Check(Count(log,MotionAction.Left)==1&&Count(log,MotionAction.Right)==0&&c.StateSnapshot.Contains("follower=True"),"R06 acompanante rearma sin duplicar");
        RestR06(c,1.15,1.60);
        MoveR06(c,1.65,2,0,-.85f);
        Check(Count(log,MotionAction.Right)==1,"R06 retorno es nueva orden contraria");
        // Missing follower cannot block jumps or another real lateral forever.
        RestR06(c,1.90,2.50);
        JumpR06(c,2.55);
        Check(Count(log,MotionAction.Jump)==1,"R06 lateral sin seguidor no bloquea salto");
        RestR06(c,2.75,3.80);
        MoveR06(c,3.85,1,0,.90f);
        Check(Count(log,MotionAction.Left)==2,"R06 recuperacion acotada sin seguidor");
        RestR06(c,4.10,6.0);
        Check(Count(log,MotionAction.Left)==2&&Count(log,MotionAction.Right)==1,"R06 timeout no inventa gesto");
    }
    private static void R06LungeWithResidual()
    {
        foreach(byte foot in new byte[]{1,2})
        {
            var c=new BiofitRunnerMovementCoreR06();var log=ListenR06(c);
            RestR06(c,0,.90,lx:.04f,ly:-.26f,rx:.06f,ry:.35f);
            for(int rep=0;rep<3;rep++)
            {
                double t=1+rep*2;
                // Stable contralateral foot with nonzero bias; unilateral movement.
                for(int n=0;n<5;n++)
                    if(foot==1)FrameR06(c,t+n*.05,lx:-.8f,ly:-.26f,lg:100,rx:.06f,ry:.35f);
                    else FrameR06(c,t+n*.05,lx:.04f,ly:-.26f,rx:-.8f,ry:.35f,rg:100);
                RestR06(c,t+.25,t+.80,lx:.04f,ly:-.26f,rx:.06f,ry:.35f);
                Check(Count(log,MotionAction.Slide)==rep+1,"R06 estocada repetida pie "+foot+" rep "+rep);
                for(int n=0;n<5;n++)
                    if(foot==1)FrameR06(c,t+.90+n*.05,lx:.80f,ly:-.26f,lg:100,rx:.06f,ry:.35f);
                    else FrameR06(c,t+.90+n*.05,lx:.04f,ly:-.26f,rx:.80f,ry:.35f,rg:100);
                RestR06(c,t+1.15,t+1.90,lx:.04f,ly:-.26f,rx:.06f,ry:.35f);
                Check(Count(log,MotionAction.Slide)==rep+1,"R06 retorno no duplica estocada pie "+foot+" rep "+rep);
            }
            Check(Count(log,MotionAction.Left)+Count(log,MotionAction.Right)+Count(log,MotionAction.AdvanceOn)==0,"R06 apoyo residual no genera lateral ni marcha");
        }
        var c2=new BiofitRunnerMovementCoreR06();var l2=ListenR06(c2);
        RestR06(c2,0,.60);MoveR06(c2,.65,1,-.8f,0);
        MoveR06(c2,.95,2,0,0.65f);
        RestR06(c2,1.20,1.50);
        Check(Count(l2,MotionAction.Slide)==0,"R06 actividad contralateral veta falsa estocada");
        // A candidate must never complete from a wall-clock timeout without packets.
        var c3=new BiofitRunnerMovementCoreR06();var l3=ListenR06(c3);
        RestR06(c3,0,.60);MoveR06(c3,.65,1,-.9f,0);
        c3.Tick(3);
        Check(Count(l3,MotionAction.Slide)==0,"R06 sin datos no despacha candidato pendiente");
    }
    private static void R06GaitJumpAndStale()
    {
        var c=new BiofitRunnerMovementCoreR06();var log=ListenR06(c);
        RestR06(c,0,.60);
        c.FeedUp(1,.61,.9f);
        RestR06(c,.65,1.0);c.FeedUp(2,1.01,1.1f);
        Check(!c.Advancing,"R06 dos impulsos no inician marcha");
        RestR06(c,1.05,1.4);c.FeedUp(1,1.41,1.2f);
        Check(c.Advancing&&Count(log,MotionAction.AdvanceOn)==1,"R06 tres pasos alternados habilitan marcha");
        RestR06(c,1.45,1.8);c.FeedUp(2,1.81,.9f);
        RestR06(c,1.85,2.5);c.FeedUp(2,2.51,.95f);
        Check(c.Advancing&&Count(log,MotionAction.AdvanceOn)==1,"R06 tolera un paso perdido sin acelerar");
        RestR06(c,2.55,3.8);
        Check(!c.Advancing&&Count(log,MotionAction.AdvanceOff)==1,"R06 parada sin evidencia antes de nueva marcha");
        JumpR06(c,4.0);
        Check(Count(log,MotionAction.Jump)==1&&!c.Advancing,"R06 salto confirma fase sin avanzar");
        c.FeedUp(1,4.40,1.2f);c.FeedUp(2,4.42,1.4f);
        RestR06(c,4.45,5.0);
        Check(Count(log,MotionAction.Jump)==1&&!c.Advancing,"R06 aterrizaje no duplica salto");
        JumpR06(c,5.1);
        Check(Count(log,MotionAction.Jump)==2,"R06 segundo salto se rearma");
        RestR06(c,5.3,6.1);
        c.FeedUp(1,6.11,1f);RestR06(c,6.15,6.5);c.FeedUp(2,6.51,1f);
        RestR06(c,6.55,6.9);c.FeedUp(1,6.91,1f);
        Check(c.Advancing,"R06 reanuda marcha despues de saltos");
        c.Tick(7.5);Check(!c.Advancing,"R06 perdida AXES frena antes de timeout de pasos");
        Check(!c.FeedAxes(Axis(1,6.8)),"R06 muestra desordenada rechazada");
        Check(!c.FeedAxes(Axis(2,8,ready:false))&&!c.Advancing,"R06 calibracion invalida resetea");
        // Weak bilateral UP alone and unilateral negative Z are insufficient.
        RestR06(c,9,9.60);c.FeedUp(1,9.61,.3f);c.FeedUp(2,9.62,.3f);
        FrameR06(c,9.65,lz:1.2f,lg:100,rz:1.2f,rg:100);
        FrameR06(c,9.75,lz:-.8f,lg:90,rz:0,rg:20);
        RestR06(c,9.8,10.4);
        Check(Count(log,MotionAction.Jump)==2,"R06 pares UP o fase unilateral no bastan");
        c.SetProfile(BiofitRunnerMovementCoreR06.FilterProfile.Sensible);
        Check(c.Profile==BiofitRunnerMovementCoreR06.FilterProfile.Sensible&&!c.Advancing&&c.StateSnapshot.Contains("profile=Sensible"),"R06 seleccion perfil limpia estado");
        c.SetProfile((BiofitRunnerMovementCoreR06.FilterProfile)99);
        Check(c.Profile==BiofitRunnerMovementCoreR06.FilterProfile.Equilibrado,"R06 perfil invalido restaura equilibrado");
    }

    private static int ReplayR06Csv(string path,string profile)
    {
        if(!BiofitRunnerLabFile.Verify(path))throw new System.IO.InvalidDataException("CSV privado no verificado");
        var c=new BiofitRunnerMovementCoreR06();
        if(!Enum.TryParse<BiofitRunnerMovementCoreR06.FilterProfile>(profile,true,out var p)||
            !Enum.IsDefined(typeof(BiofitRunnerMovementCoreR06.FilterProfile),p))
            throw new ArgumentException("Perfil: Equilibrado, Sensible o Estable");
        c.SetProfile(p);
        var actions=new List<Tuple<double,MotionAction>>();
        var labels=new List<Tuple<double,string>>();
        c.ActionEmitted+=a=>actions.Add(Tuple.Create(c.EventTime,a));
        var inv=System.Globalization.CultureInfo.InvariantCulture;
        int axes=0,ups=0;
        foreach(string line in System.IO.File.ReadLines(path))
        {
            if(line.StartsWith("#")||line.StartsWith("session_id;"))continue;
            string[] f=line.Split(';');
            if(f[1]=="LABEL_START"){labels.Add(Tuple.Create(double.Parse(f[3],inv)/1000,f[6]));continue;}
            if(f[1]!="CORE_AXES"&&f[1]!="CORE_EVENT")continue;
            double t=double.Parse(f[5],inv)/1000;
            byte[] bytes=Convert.FromHexString(f[21]);
            if(f[1]=="CORE_AXES"&&BiofitRunnerPacketDecoder.TryAxes(bytes,t,out var sample,out _,out _))
            {c.FeedAxes(sample);axes++;}
            if(f[1]=="CORE_EVENT"&&BiofitRunnerPacketDecoder.TryUp(bytes,out byte foot,out _,out _,out float g))
            {c.FeedUp(foot,t,g);ups++;}
            // CSV has no exact frame boundaries. This is a causal approximation
            // using recorded processing time, not an Android/Unity simulation.
            c.Tick(double.Parse(f[2],inv)/1000);
        }
        c.Tick(c.EventTime+2);
        Console.WriteLine("R06 "+p+" AXES "+axes+" UP "+ups);
        var counts=new SortedDictionary<string,int>();
        foreach(var a in actions)
        {
            string label="SIN_ETIQUETA";
            foreach(var l in labels)if(l.Item1<=a.Item1)label=l.Item2;else break;
            string key=label+" "+a.Item2;
            counts[key]=counts.TryGetValue(key,out int n)?n+1:1;
            Console.WriteLine(a.Item1.ToString("F3",inv)+" "+key);
        }
        foreach(var pair in counts)Console.WriteLine(pair.Key+": "+pair.Value);
        return 0;
    }


    private static void R07ProtocolAndReconnect()
    {
        var p=new BiofitRunnerPracticeProtocol();var plan=BiofitRunnerPracticeProtocol.Build();
        var counts=new Dictionary<string,int>();
        int total=0;foreach(var x in plan){total+=x.Seconds;counts[x.Label]=counts.TryGetValue(x.Label,out int n)?n+1:1;}
        Check(plan.Length==50&&total==300,"R07 50 instrucciones exactamente 300 segundos");
        Check(counts["SALTO"]==7&&counts["LATERAL_IZQUIERDO"]==7&&counts["LATERAL_DERECHO"]==7&&counts["ESTOCADA_IZQUIERDA"]==7&&counts["ESTOCADA_DERECHA"]==7&&counts["CAMINAR"]==5&&counts["TROTAR"]==5&&counts["REPOSO"]==5,"R07 distribucion aprobada");
        Check(Array.TrueForAll(plan,x=>x.Seconds==((x.Label=="CAMINAR"||x.Label=="TROTAR")?10:5)),"R07 marcha 10s, otros 5s");
        Check(Array.TrueForAll(plan,x=>x.Label!="LATERAL_IZQUIERDO"||x.Expected=="LEFT RIGHT")&&Array.TrueForAll(plan,x=>x.Label!="LATERAL_DERECHO"||x.Expected=="RIGHT LEFT"),"R07 retorno lateral esperado");
        var events=new List<Tuple<int,bool,double>>();p.Changed+=(i,x,t,b)=>events.Add(Tuple.Create(i,b,t));
        p.Begin(100);p.Tick(104.999);Check(events.Count==1&&p.Index==0,"R07 primer cartel no termina antes de 5 segundos");
        p.Tick(105);Check(events.Count==3&&p.Index==1,"R07 cambio sin exigir deteccion");
        p.Tick(399.99);Check(!p.Finished&&p.Index==49,"R07 protocolo no acaba prematuramente");
        p.Tick(400);p.Tick(500);Check(p.Finished&&events.Count==100&&events[99].Item3==400,"R07 50 inicios y finales incluso con salto de frame");
        var q=new BiofitRunnerReconnectPolicy();
        q.Confirm();q.Lost(0);Check(!q.Armed&&!q.Take(100),"R071 inicio sin permiso manual no arma auto");
        q.Request();q.Lost(0);
        Check(!q.Take(100),"R07 no repetir permiso antes de primera sesion validada");
        q.Confirm();q.Lost(1);
        Check(!q.Take(1.99)&&q.Take(2)&&!q.Take(2),"R07 reconexion inicial unica con espera de 1s");
        q.Lost(5);Check(!q.Take(6.99)&&q.Take(7),"R07 reintento escalonado 2s");
        q.Lost(8);Check(q.Take(12),"R07 reintento escalonado 4s");
        q.Lost(13);Check(!q.Take(20.99)&&q.Take(21),"R07 limite 8s");
        q.Lost(23);Check(q.Take(31),"R07 sigue intentando con limite");
        q.Confirm();Check(q.Attempts==0&&!q.Take(100),"R07 validacion restablece intentos");
        q.Lost(101);q.Cancel();Check(!q.Take(1000)&&!q.Wanted&&!q.EverReady,"R07 desconexion manual cancela reconexion");
        q.Confirm();q.Lost(102);Check(!q.Armed&&!q.Take(1000),"R071 confirmacion tardia tras cancelar ignorada");
        q.Request();q.Lost(103);Check(!q.Armed&&!q.Take(1000),"R071 nuevo intento manual fallido no hereda permiso");
        q.Confirm();Check(q.Armed,"R071 primera validacion bilateral autoriza auto");
        q.Request();q.Lost(104);Check(!q.Armed&&!q.Take(1000),"R071 nueva solicitud manual revoca autorizacion anterior");
    }
    private static void R07LongCapture()
    {
        var root=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"biofit-practice-"+Guid.NewGuid().ToString("N"));
        System.IO.Directory.CreateDirectory(root);
        try
        {
            var lab=new BiofitRunnerLabCapture();double start=BiofitRunnerLabCapture.Now;
            Check(lab.Start(root,start),"R07 inicio privado antes de jugar");
            var protocol=new BiofitRunnerPracticeProtocol();
            protocol.Changed+=(i,p,t,b)=>{
                if(b)lab.Instruction(p.Label,t,"index="+(i+1)+"|expected="+p.Expected);
                else lab.Note("PROMPT_END",t,"index="+(i+1));
            };
            protocol.Begin(start+.1);
            var bytes=new byte[20];bytes[0]=2;bytes[1]=1;
            // 300 s synthetic, about 80k rows including 3 classifier observations.
            for(int i=0;i<6000;i++)
            {
                double t=start+.1+i*.05;protocol.Tick(t);
                if(i==2000)lab.Note("BLE_LINK",t,"LINK_LOST|foot=2");
                if(i==2200)lab.Note("BLE_RECONNECT",t,"BILATERAL_READY");
                if(i>=2000&&i<2200)continue;
                while(lab.Pending>4096&&!lab.Faulted)System.Threading.Thread.Sleep(1);
                for(byte foot=1;foot<=2;foot++)
                {
                    bytes[1]=foot;bytes[2]=(byte)(i&255);bytes[3]=(byte)(i>>8);
                    lab.Packet("RAW_AXES",t,foot,bytes);
                    lab.Evaluation("BLE_AXES",t,t,foot,bytes,t,7,"ELIGIBLE");
                    lab.Evaluation("CORE_AXES",t,t,foot,bytes,t,7,"FEED_OK","profile=Equilibrado|relL=.001,.002,.003");
                    lab.Evaluation("CORE_SHADOW_AXES",t,t,foot,bytes,t,7,"FEED_OK","profile=Sensible");
                    lab.Evaluation("CORE_SHADOW_AXES",t,t,foot,bytes,t,7,"FEED_OK","profile=Estable");
                }
                if(i%2==0)lab.Note("GAME_STATE",t,"READY","lane=1|speed=0.000|jump=False|slide=False");
            }
            protocol.Tick(start+300.1);lab.Finish(start+300.2,"PRACTICE_COMPLETE").GetAwaiter().GetResult();
            Check(!lab.Recording&&!lab.Saving&&BiofitRunnerLabFile.Verify(lab.SavedPath),"R07 cierre y SHA de captura 300s");
            var rows=System.IO.File.ReadAllLines(lab.SavedPath);
            Check(Array.FindAll(rows,x=>x.Contains(";PROMPT_START;")).Length==50&&Array.FindAll(rows,x=>x.Contains(";PROMPT_END;")).Length==50,"R07 instrucciones no dependen del clasificador");
            Check(Array.Exists(rows,x=>x.Contains("LINK_LOST"))&&Array.Exists(rows,x=>x.Contains("BILATERAL_READY")),"R07 mismo CSV conserva interrupcion y reconexion");
            Check(Array.FindAll(rows,x=>x.Contains(";CORE_SHADOW_AXES;")).Length==23200&&rows.Length>60000,"R07 captura paralela de larga duracion sin perder filas");
            Check(Array.Exists(rows,x=>x.Contains("PRACTICE_COMPLETE")),"R07 motivo cierre automatico");
            var second=new BiofitRunnerLabCapture();Check(second.Start(root,start+400),"R07 nueva sesion independiente");
            second.Instruction("SALTO",start+401,"first");second.Instruction("SALTO",start+406,"second");
            Check(second.Label=="SALTO","R07 etiqueta repetida automatica no alterna a sin etiqueta");
            second.Finish(start+407,"USER_EXIT").GetAwaiter().GetResult();
            Check(BiofitRunnerLabFile.Verify(second.SavedPath)&&BiofitRunnerLabFile.Verify(lab.SavedPath),"R07 salida anticipada y anterior conservadas");
        }
        finally{System.IO.Directory.Delete(root,true);}
    }
    private static void R07NativeAndRelay()
    {
        var owner=new LoadoutState();var run=new UnityEngine.UI.Button();
        var settings=new SettingPopup();settings.gameObject.SetActive(false);SettingPopup.All=new[]{settings};
        BiofitRunnerPracticeNative.SetAllowed(false);
        BiofitRunnerPracticeNative.BindMenu(owner,run,null,null);
        var practice=(UnityEngine.UI.Button)UnityEngine.Object.LastClone;
        Check(practice.interactable&&run.interactable,"R08 botones visibles, no rechazo silencioso");
        Check(practice.transform.GetSiblingIndex()==run.transform.GetSiblingIndex(),"R081 clon insertado en orden original");
        settings.gameObject.SetActive(true);BiofitRunnerPracticeNative.BindMenu(owner,run,null,null);
        Check(!practice.gameObject.activeSelf&&!practice.interactable,"R081 settings oculta practice");
        practice.onClick.Invoke();Check(BiofitRunnerPracticeNative.TakeMenuRequest()==0,"R081 no click detras de settings");
        settings.gameObject.SetActive(false);BiofitRunnerPracticeNative.BindMenu(owner,run,null,null);
        Check(practice.gameObject.activeSelf&&practice.interactable,"R081 vuelve al cerrar settings");
        owner.missionPopup=new MissionUI();BiofitRunnerPracticeNative.BindMenu(owner,run,null,null);
        Check(!practice.gameObject.activeSelf,"R081 missions oculta practice");
        owner.missionPopup.gameObject.SetActive(false);owner.leaderboard=new Leaderboard();BiofitRunnerPracticeNative.BindMenu(owner,run,null,null);
        Check(!practice.gameObject.activeSelf,"R081 leaderboard oculta practice");
        owner.leaderboard.gameObject.SetActive(false);UnityEngine.SceneManagement.SceneManager.ShopLoaded=true;BiofitRunnerPracticeNative.BindMenu(owner,run,null,null);
        Check(!practice.gameObject.activeSelf,"R081 store oculta practice");
        UnityEngine.SceneManagement.SceneManager.ShopLoaded=false;run.gameObject.SetActive(false);BiofitRunnerPracticeNative.BindMenu(owner,run,null,null);
        Check(!practice.gameObject.activeSelf,"R081 PLAY oculto implica practice oculto");
        run.gameObject.SetActive(true);BiofitRunnerPracticeNative.BindMenu(owner,run,null,null);
        Check(practice.gameObject.activeSelf,"R081 vuelve al menu principal");
        practice.onClick.Invoke();
        Check(BiofitRunnerPracticeNative.TakeMenuRequest()==2&&BiofitRunnerPracticeNative.StartSelected(true,false)!="OK","R08 practice informa requisito de captura");
        BiofitRunnerPracticeNative.SetAllowed(true);BiofitRunnerPracticeNative.BindMenu(owner,run,null,null);
        practice.onClick.Invoke();
        Check(BiofitRunnerPracticeNative.TakeMenuRequest()==2&&BiofitRunnerPracticeNative.StartSelected(true,false)=="OK","R08 practice arranca por selector");
        Check(BiofitRunnerPracticeNative.GetPractice()&&BiofitRunnerPracticeNative.GetPlaying(),"R07 practica usa ciclo nativo real (fixture)");
        var t=owner.Game.trackManager;
        BiofitRunnerNativeMotion.SetSession(true);int epoch=BiofitRunnerNativeMotion.GetEpoch();
        Check(!BiofitRunnerNativeMotion.GateTrack(t),"R07 arranca detenido");
        Check(BiofitRunnerNativeMotion.Submit("LEFT",epoch)&&BiofitRunnerPracticeNative.Snapshot().Contains("lane="),"R07 gestos nativos y snapshot");
        Check(BiofitRunnerNativeMotion.Submit("ADVANCE_ON",epoch)&&BiofitRunnerNativeMotion.GateTrack(t),"R07 avance corporal durante practica");
        BiofitRunnerNativeMotion.SetSession(false);
        Check(!BiofitRunnerNativeMotion.GateTrack(t),"R07 perdida BLE frena mundo");
        Check(BiofitRunnerPracticeNative.QuitPractice()&&!BiofitRunnerPracticeNative.GetPractice()&&!BiofitRunnerNativeMotion.GetRunExists(),"R07 salida limpia");
        BiofitRunnerPracticeNative.BindMenu(owner,run,null,null);
        run.onClick.Invoke();Check(BiofitRunnerPracticeNative.TakeMenuRequest()==1,"R08 PLAY abre selector");
        Check(BiofitRunnerPracticeNative.StartSelected(false,true)=="OK","R08 seleccion avance automatico");
        Check(!BiofitRunnerPracticeNative.GetPractice()&&BiofitRunnerNativeMotion.GetAutomatic(),"R08 PLAY no hereda practice");
        t=owner.Game.trackManager;BiofitRunnerNativeMotion.SetSession(true);epoch=BiofitRunnerNativeMotion.GetEpoch();
        Check(BiofitRunnerNativeMotion.GateTrack(t),"R08 automatico avanza sin pasos");
        Check(BiofitRunnerNativeMotion.Submit("JUMP",epoch)&&BiofitRunnerNativeMotion.Submit("ADVANCE_OFF",epoch)&&BiofitRunnerNativeMotion.GateTrack(t),"R08 automatico conserva salto e ignora parada marcha");
        BiofitRunnerNativeMotion.SetSession(false);Check(!BiofitRunnerNativeMotion.GateTrack(t),"R08 automatico frena sin BLE");
        owner.Game.QuitToLoadout();
        Check(BiofitRunnerPracticeNative.StartSelected(false,false)=="OK","R08 modo corporal");
        t=owner.Game.trackManager;BiofitRunnerNativeMotion.SetSession(true);epoch=BiofitRunnerNativeMotion.GetEpoch();
        Check(!BiofitRunnerNativeMotion.GateTrack(t),"R08 corporal arranca quieto");
        BiofitRunnerNativeMotion.Submit("ADVANCE_ON",epoch);BiofitRunnerNativeMotion.Submit("WALK",epoch);float slow=BiofitRunnerNativeMotion.BodySpeed(t);
        BiofitRunnerNativeMotion.Submit("RUN",epoch);Check(BiofitRunnerNativeMotion.BodySpeed(t)>slow,"R08 dos velocidades reales");owner.Game.QuitToLoadout();

        var relay=new BiofitRunnerMotionRelay();
        var input=new Biofit.Runner.BiofitRunnerInputBridge();
        var ty=typeof(BiofitRunnerMotionRelay);
        ty.GetField("inputBridge",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(relay,input);
        ty.GetMethod("Awake",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(relay,null);
        relay.SetParallel(true);relay.SetValidatedMotionSession(true);
        int live=0,shadow=0;input.ActionDispatched+=a=>{if(a=="ADVANCE_ON")live++;};
        relay.Observation+=(kind,t0,receipt,foot,payload,reason,state)=>{if(kind=="SHADOW_COMMAND"&&reason=="AdvanceOn")shadow++;};
        Action<double> tick=(time)=>{UnityEngine.Time.realtimeSinceStartupAsDouble=time;ty.GetMethod("Update",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(relay,null);};
        for(int i=0;i<33;i++)
        {
            double time=i*.05;
            for(byte foot=1;foot<=2;foot++){byte[] b=new byte[20];b[0]=2;b[1]=foot;relay.EnqueueAxesPacket(b,time);}
            if(i==8||i==16||i==24){byte[] up=new byte[16];up[0]=2;up[1]=(byte)(i==16?2:1);up[2]=3;up[12]=232;up[13]=3;relay.EnqueueEventPacket(up,time);}
            tick(time);
        }
        Check(live==1&&shadow==2,"R07 3 perfiles procesan mismos datos, solo uno despacha");
        relay.SetValidatedMotionSession(false);
        Check(!input.Advancing,"R07 gate invalida avance y estados paralelos");
    }


    private static void R08CadenceAndGesture()
    {
        var c=new BiofitRunnerMovementCoreR08();var log=new List<MotionAction>();c.ActionEmitted+=log.Add;
        Action<double> frame=t=>{c.FeedAxes(Axis(1,t));c.FeedAxes(Axis(2,t+.001));};
        for(int i=0;i<=20;i++)frame(i*.05);
        for(int i=0;i<7;i++){
            double at=1.05+i*.50;frame(at);c.FeedUp((byte)(i%2+1),at+.005,.32f);
            for(int n=1;n<10;n++)frame(at+n*.05);
        }
        Check(c.Advancing&&!c.Running&&Count(log,MotionAction.Walk)==1,"R08 caminar .50s");
        for(int i=0;i<12;i++){
            double at=4.55+i*.35;frame(at);c.FeedUp((byte)(i%2+2>2?1:2),at+.005,.35f);
            for(int n=1;n<7;n++)frame(at+n*.05);
        }
        Check(c.Advancing&&c.Running&&Count(log,MotionAction.Run)==1,"R08 trotar .35s y sin sprint");
        double end=4.55+11*.35+.005;
        for(int i=1;i<=40;i++)frame(end+i*.05);
        Check(c.Advancing,"R08 persiste dos segundos sin pasos");
        for(int i=41;i<=52;i++)frame(end+i*.05);
        Check(!c.Advancing,"R08 se detiene despues de 2.5s");
        frame(12);c.FeedUp(1,12.01,1.1f);c.FeedUp(2,12.03,1.2f);
        Check(Count(log,MotionAction.Jump)==1,"R08 par fuerte bilateral");
        frame(12.3);c.FeedUp(1,12.31,2f);c.FeedUp(2,12.33,2f);
        Check(Count(log,MotionAction.Jump)==1,"R08 no duplica aterrizaje");
        frame(13.2);c.FeedUp(1,13.21,1.1f);c.FeedUp(2,13.23,1.2f);
        Check(Count(log,MotionAction.Jump)==2,"R08 rearme salto");
        c.Reset();log.Clear();
        for(int i=0;i<3;i++){double t=20+i*.5;frame(t);c.FeedUp((byte)(i%2+1),t+.005,.3f);}
        Check(c.Advancing,"R08 marcha reiniciada");
        c.Tick(21.6);Check(!c.Advancing,"R08 BLE stale no espera 2.5s");
        c.Reset();log.Clear();for(int i=0;i<5;i++)frame(30+i*.05);
        for(int i=0;i<6;i++){double t=30.25+i*.05;c.FeedAxes(Axis(1,t,0,.8f,0,100));c.FeedAxes(Axis(2,t+.001));if(i==0)c.FeedUp(1,t+.01,.15f);}
        for(int i=0;i<6;i++){double t=30.55+i*.05;c.FeedAxes(Axis(1,t));c.FeedAxes(Axis(2,t+.001,0,.8f,0,100));if(i==0)c.FeedUp(2,t+.01,.16f);}
        Check(Count(log,MotionAction.Left)==1,"R08 lateral izquierdo confirma acompanante");
        for(int i=0;i<20;i++)frame(30.9+i*.05);
        for(int i=0;i<6;i++){double t=32+i*.05;c.FeedAxes(Axis(2,t,0,-.8f,0,100));c.FeedAxes(Axis(1,t+.001));if(i==0)c.FeedUp(2,t+.01,.15f);}
        for(int i=0;i<6;i++){double t=32.3+i*.05;c.FeedAxes(Axis(2,t));c.FeedAxes(Axis(1,t+.001,0,-.8f,0,100));if(i==0)c.FeedUp(1,t+.01,.16f);}
        Check(Count(log,MotionAction.Right)==1,"R08 lateral derecho y retorno");
        c.Reset();log.Clear();
        for(int i=0;i<5;i++)frame(40+i*.05);
        for(int i=0;i<6;i++){double t=40.25+i*.05;c.FeedAxes(Axis(2,t,-.65f,.7f,0,100));c.FeedAxes(Axis(1,t+.001));if(i==0)c.FeedUp(2,t+.01,.16f);}
        for(int i=0;i<20;i++)frame(40.55+i*.05);
        Check(Count(log,MotionAction.Slide)==1&&Count(log,MotionAction.Right)==0,"R08 estocada derecha con Y fuerte no es lateral");
    }

    private static int ReplayR08Csv(string path,string profile)
    {
        if(!BiofitRunnerLabFile.Verify(path))throw new System.IO.InvalidDataException("CSV privado no verificado");
        var c=new BiofitRunnerMovementCoreR08();
        if(!Enum.TryParse<BiofitRunnerMovementCoreR06.FilterProfile>(profile,true,out var p)||
            !Enum.IsDefined(typeof(BiofitRunnerMovementCoreR06.FilterProfile),p))
            throw new ArgumentException("Perfil: Equilibrado, Sensible o Estable");
        c.SetProfile(p);
        var actions=new List<Tuple<double,MotionAction>>();
        var labels=new List<Tuple<double,string>>();
        c.ActionEmitted+=a=>actions.Add(Tuple.Create(c.EventTime,a));
        var inv=System.Globalization.CultureInfo.InvariantCulture;
        int axes=0,ups=0;
        foreach(string line in System.IO.File.ReadLines(path))
        {
            if(line.StartsWith("#")||line.StartsWith("session_id;"))continue;
            string[] f=line.Split(';');
            if(f[1]=="LABEL_START"){labels.Add(Tuple.Create(double.Parse(f[3],inv)/1000,f[6]));continue;}
            if(f[1]!="CORE_AXES"&&f[1]!="CORE_EVENT")continue;
            double t=double.Parse(f[5],inv)/1000;
            byte[] bytes=Convert.FromHexString(f[21]);
            if(f[1]=="CORE_AXES"&&BiofitRunnerPacketDecoder.TryAxes(bytes,t,out var sample,out _,out _))
            {c.FeedAxes(sample);axes++;}
            if(f[1]=="CORE_EVENT"&&BiofitRunnerPacketDecoder.TryUp(bytes,out byte foot,out _,out _,out float g))
            {c.FeedUp(foot,t,g);ups++;}
            // CSV has no exact frame boundaries. This is a causal approximation
            // using recorded processing time, not an Android/Unity simulation.
            c.Tick(double.Parse(f[2],inv)/1000);
        }
        c.Tick(c.EventTime+2);
        Console.WriteLine("R08 "+p+" AXES "+axes+" UP "+ups);
        var counts=new SortedDictionary<string,int>();
        foreach(var a in actions)
        {
            string label="SIN_ETIQUETA";
            foreach(var l in labels)if(l.Item1<=a.Item1)label=l.Item2;else break;
            string key=label+" "+a.Item2;
            counts[key]=counts.TryGetValue(key,out int n)?n+1:1;
            Console.WriteLine(a.Item1.ToString("F3",inv)+" "+key);
        }
        foreach(var pair in counts)Console.WriteLine(pair.Key+": "+pair.Value);
        return 0;
    }

    private static void R082CalibrationSeparation()
    {
        var s=new BiofitRunnerBleSession();
        for(byte id=1;id<=2;id++)
        {
            s.SetConnected(id,true);s.SetStreaming(id,true);
            s.SetProfile(id,System.Text.Encoding.ASCII.GetBytes("P,7,7,1,0"));
            var tx=new byte[20];tx[0]=2;tx[1]=id;tx[2]=3;tx[18]=231;
            s.ObserveTransport(id,tx);
        }
        void Status(byte id,byte flags,uint ms,double t)
        {
            var b=new byte[20];b[0]=2;b[1]=id;b[2]=flags;
            Array.Copy(BitConverter.GetBytes(ms),0,b,6,4);
            Check(s.ObserveStatus(id,b,t,t),"R082 STATUS "+id+" flags "+flags);
        }
        Status(1,0xac,1000,1);
        Status(2,0x8c,1000,1);
        var l=s.Get(1);var r=s.Get(2);
        Check(l.BasicCalibrationOk&&l.AnatomicalAxesOk&&l.CalibrationOk,"R082 izquierdo completo");
        Check(r.BasicCalibrationOk&&!r.AnatomicalAxesOk&&!r.CalibrationOk,"R082 derecho CAL OK XYZ NO separado");
        Check(r.NeedsAxisRestore(1)&&!l.NeedsAxisRestore(1),"R082 CAL solo pie afectado");
        Check(r.Profile==7&&!s.Ready(1),"R082 BMD7 confirmado sin XYZ no habilita juego");
        Check(!r.NeedsAxisRestore(2.1),"R082 no decidir CAL con STATUS viejo");
        Status(2,0x98,1100,1.1);
        Check(!r.BasicCalibrationOk&&r.CalibrationStatus=="EN CURSO"&&!r.NeedsAxisRestore(1.1),"R082 CAL en curso no reiniciar");
        Status(2,0x84,1200,1.2);
        Check(!r.BasicCalibrationOk&&r.CalibrationStatus=="IMU NO","R082 IMU faltante");
        Status(2,0xac,1300,1.3);
        Check(r.CalibrationOk&&!r.NeedsAxisRestore(1.3),"R082 XYZ restaurado");
        Check(!s.Ready(1.3),"R082 requiere reloj y AXES reales");
        for(int i=0;i<12;i++)for(byte id=1;id<=2;id++)Status(id,0xac,(uint)(1400+i*100),1.4+i*.1);
        for(byte id=1;id<=2;id++)
        {
            var ax=new byte[20];ax[0]=2;ax[1]=id;ax[2]=1;
            Array.Copy(BitConverter.GetBytes((uint)2500),0,ax,4,4);
            Check(s.ObserveAxes(id,ax,2.51,2.51,out _),"R082 AXES fresco restaurado");
        }
        Check(s.Ready(2.51),"R082 recuperacion completa de gate");
        Status(2,0x8c,2600,2.6);
        Check(!s.Ready(2.6)&&r.NeedsAxisRestore(2.6),"R082 perder XYZ bloquea de inmediato");
    }
    private static void R09Contracts()
    {
        var model=new BiofitRunnerC86(); // validates packed original 694 doubles, hash, shape and scales
        model.Gate(0,true);
        for(int i=0;i<12;i++){double t=i*.05;for(int f=0;f<2;f++)model.FeedAxes(f,t,t,0,0,0,0,0,0);model.Advance(t,true);}
        var features=model.FeatureSnapshot();var probs=model.ProbabilitySnapshot();
        Check(features.Length==86&&probs.Length==6&&Math.Abs(features[85]-1)<1e-9,"R09 86 rasgos y seis clases");
        double[] expected={.00014768590012914336,.9919979717054086,1.1911229083269061e-7,.0006707539222686091,.007143959861768008,3.9509498134870894e-5};
        for(int i=0;i<6;i++)Check(Math.Abs(probs[i]-expected[i])<=1e-5,"R09 Astra caso_00 "+i);
        double sum=0;foreach(double p in probs){Check(p>=0&&p<=1,"R09 probabilidad finita");sum+=p;}Check(Math.Abs(sum-1)<1e-12,"R09 softmax");
        model.Gate(.6,false);Check(model.Context(.61)=="","R09 reinicio contexto");
        foreach(var variant in new[]{BiofitRunnerMovementCoreR09.Variant.K08,BiofitRunnerMovementCoreR09.Variant.KJ,BiofitRunnerMovementCoreR09.Variant.H,BiofitRunnerMovementCoreR09.Variant.KH})
        {
            var core=new BiofitRunnerMovementCoreR09(variant,t=>"");
            var actions=new List<MotionAction>();core.ActionEmitted+=actions.Add;
            core.SetWall(1);core.FeedAxes(Axis(1,1));core.FeedAxes(Axis(2,1));
            core.SetWall(1.01);core.FeedUp(1,1.01,.41f);core.SetWall(1.06);core.FeedUp(2,1.06,.26f);
            Check(Count(actions,MotionAction.Jump)==(variant==BiofitRunnerMovementCoreR09.Variant.K08?0:1),"R09 salto diferenciado "+variant);
            core.Reset();actions.Clear();
            for(int i=0;i<81;i++)
            {
                double t=2+i*.05;core.SetWall(t);core.FeedAxes(Axis(1,t));core.FeedAxes(Axis(2,t));
                if(i==5||i==13||i==21)core.FeedUp((byte)(i==13?2:1),t,.26f);
                core.Tick(t);
            }
            Check(Count(actions,MotionAction.AdvanceOn)==1&&Count(actions,MotionAction.AdvanceOff)==1,"R09 marcha y parada "+variant);
        }

        // Real relay with mocked bridge: all four engines see the same packets.
        // Exactly one stream reaches the bridge, regardless of selected motor.
        for(int selected=0;selected<5;selected++)
        {
            var relay=new BiofitRunnerMotionRelay();
            var input=new Biofit.Runner.BiofitRunnerInputBridge();
            var ty=typeof(BiofitRunnerMotionRelay);
            ty.GetField("inputBridge",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(relay,input);
            UnityEngine.Time.realtimeSinceStartupAsDouble=0;
            ty.GetMethod("Awake",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(relay,null);
            relay.SelectMotor(selected);relay.SetParallel(true,false);relay.SetValidatedMotionSession(true);
            int dispatch=0,proposals=0,observers=0;
            input.ActionDispatched+=a=>{if(a=="ADVANCE_ON")dispatch++;};
            relay.Observation+=(kind,t,receipt,foot,bytes,reason,state)=>{
                if(kind=="MOTOR_COMMAND"&&reason.StartsWith("ADVANCE_ON ")){
                    proposals++;if(reason.EndsWith("NOT_DISPATCHED"))observers++;
                }
            };
            for(int i=0;i<34;i++)
            {
                double at=i*.05;UnityEngine.Time.realtimeSinceStartupAsDouble=at;
                for(byte foot=1;foot<=2;foot++){byte[] b=new byte[20];b[0]=2;b[1]=foot;relay.EnqueueAxesPacket(b,at);}
                if(i==8||i==16||i==24){byte[] up=new byte[16];up[0]=2;up[1]=(byte)(i==16?2:1);up[2]=3;up[12]=4;up[13]=1;relay.EnqueueEventPacket(up,at);}
                ty.GetMethod("Update",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(relay,null);
            }
            Check(dispatch==1&&proposals==5&&observers==4,"R091 cinco propuestas y despacho unico "+selected);
            relay.SetValidatedMotionSession(false);Check(!input.Advancing,"R09 parada inmediata gate "+selected);
        }
    }
    private static void R091Contracts()
    {
        // Deadline truth table: recover SIDE with vertical ambiguity, do not
        // let a strong statistical competitor through without physical protection.
        Check(BiofitRunnerMovementCoreR09.KhDeadlineAccept(false,false,"SIDE",1,.65,false,false),"KH SIDE recuperado");
        Check(!BiofitRunnerMovementCoreR09.KhDeadlineAccept(false,false,"JUMP",2,1.4,true,true),"KH veto de salto");
        Check(!BiofitRunnerMovementCoreR09.KhDeadlineAccept(false,false,"RUN",2,1.4,true,true),"KH veto de marcha");
        Check(BiofitRunnerMovementCoreR09.KhDeadlineAccept(true,false,"JUMP",1,1.1,true,false),"KH retorno protegido");
        Check(!BiofitRunnerMovementCoreR09.KhDeadlineAccept(false,false,"",1,.70,true,true),"KH evidencia baja");
        Check(BiofitRunnerMovementCoreR09.KhDeadlineAccept(false,false,"",1,.81,true,false),"KH evidencia fisica media");
        Check(!BiofitRunnerMovementCoreR09.KhDeadlineAccept(false,false,"SIDE",0,2,true,true),"KH requiere signo");
        // Feed a unilateral longitudinal episode without any firmware UP.
        foreach(var variant in new[]{BiofitRunnerMovementCoreR09.Variant.KJ,BiofitRunnerMovementCoreR09.Variant.KH})
        foreach(string ctx in new[]{"SLIDE","WALK"})
        {
            var c=new BiofitRunnerMovementCoreR09(variant,t=>ctx);
            var actions=new List<MotionAction>();c.ActionEmitted+=actions.Add;
            for(int i=0;i<40;i++)
            {
                double t=1+i*.05;c.SetWall(t);
                c.FeedAxes(Axis(2,t));
                float x=i>=4&&i<=18?(i%2==0?-.65f:.65f):0;
                c.FeedAxes(Axis(1,t,x,0,0,i>=4&&i<=18?100:0));
                c.Tick(t);
            }
            Check(Count(actions,MotionAction.Slide)==(variant==BiofitRunnerMovementCoreR09.Variant.KH&&ctx=="SLIDE"?1:0),"KH estocada sin UP "+variant+" "+ctx);
            Check(Count(actions,MotionAction.Jump)==0&&Count(actions,MotionAction.AdvanceOn)==0,"KH ruta AXES no fabrica UP");
            c.Reset();actions.Clear();c.Tick(5);Check(actions.Count==0,"KH reset sin gesto diferido");
        }
    }
    private static void R092Contracts()
    {
        // Real session gate: independent sequences, rate readback, LIFT identity.
        void Put16(byte[] b,int i,int v){b[i]=(byte)v;b[i+1]=(byte)(v>>8);}
        void Put32(byte[] b,int i,uint v){for(int j=0;j<4;j++)b[i+j]=(byte)(v>>(8*j));}
        byte[] Ax(byte foot,int seq,uint ms){var b=new byte[20];b[0]=2;b[1]=foot;Put16(b,2,seq);Put32(b,4,ms);return b;}
        byte[] Event(byte foot,int seq,uint ms,byte kind){
            var b=new byte[16];b[0]=2;b[1]=foot;b[2]=kind;b[3]=kind==4?(byte)32:(byte)3;
            Put16(b,4,seq);Put32(b,6,ms);Put16(b,12,300);return b;
        }
        foreach(int rate in new[]{20,50,100})
        {
            var s=new BiofitRunnerBleSession();s.ConfigureRate(rate,true);
            for(byte id=1;id<=2;id++)
            {
                s.SetConnected(id,true);s.SetProfile(id,System.Text.Encoding.ASCII.GetBytes("P,7,7,1,0"));
                var tx=new byte[20];tx[0]=2;tx[1]=id;tx[2]=3;Put16(tx,18,300);s.ObserveTransport(id,tx);
                s.ConfirmRevision(id,rate==100?2:1);s.ConfirmRate(id,rate);s.ConfirmPair(id,rate==100,rate==100?64:23);s.SetStreaming(id,true);
                if(rate==100)Check(s.ObservePair(id),"R092 AXPAIR negotiated");
                for(int i=0;i<8;i++){
                    var status=new byte[20];status[0]=2;status[1]=id;status[2]=0x2c;Put32(status,6,(uint)(1000+i*100));
                    Check(s.ObserveStatus(id,status,1.01+i*.1,1.01+i*.1),"R092 STATUS");
                }
                Check(s.ObserveAxes(id,Ax(id,10,1710),1.73,1.73,out _),"R092 AXES");
                Check(!s.ObserveAxes(id,Ax(id,11,1710),1.74,1.74,out _),"R092 duplicated timestamp");
                Check(!s.ObserveAxes(id,Ax(id,10,1720),1.74,1.74,out _),"R092 duplicated sequence");
                if(rate!=20){
                    Check(!s.Ready(1.74),"R092 AXREF required before ready");
                    Check(s.ObserveReference(id,Ax(id,10,1710),1.74,1.74,out _),"R092 independent AXREF");
                }
                var lift=Event(id,20,1720,4);
                Check(!BiofitRunnerPacketDecoder.TryUp(lift,out _,out _,out _,out _),"R092 LIFT never UP");
                Check(s.ObserveLift(id,lift,1.74,1.74,out _),"R092 LIFT eligible");
                Check(!s.ObserveUp(id,Event(id,20,1720,3),1.74,1.74,out _),"R092 shared EVENT sequence");
                Check(s.Get(id).UpCount==0&&s.Get(id).LiftCount==1,"R092 typed counters");
            }
            Check(s.Ready(1.74),"R092 FW300 bilateral ready "+rate);
            s.ConfirmRevision(2,0);Check(!s.Ready(1.74),"R092 reject FW300 original");
            s.ConfirmRevision(2,rate==100?2:1);s.ConfirmRate(2,rate==20?50:20);Check(!s.Ready(1.74),"R092 rate mismatch");
            s.ConfirmRate(2,rate);Check(s.Ready(1.74),"R092 rate restored");
            if(rate>20){
                var telemetry=new byte[20];telemetry[0]=4;telemetry[1]=1;telemetry[2]=(byte)(rate==50?100:50);telemetry[3]=(byte)(rate==100?15:7);
                s.ObserveTransport(1,telemetry);Check(!s.Ready(1.74),"R092 contradictory telemetry blocks");
                telemetry[2]=(byte)rate;s.ObserveTransport(1,telemetry);Check(s.Ready(1.74),"R092 matching telemetry");
                Check(!s.Ready(2.01),"R092 high rate stale gate");
            }
            s.SetConnected(2,false);Check(!s.Ready(1.74),"R092 disconnect blocks");
        }
        var liftCore=new BiofitRunnerMovementCoreR092(BiofitRunnerMovementCoreR092.Variant.KH,t=>"JUMP")
            {Research=BiofitRunnerMovementCoreR092.Policy.LiftContext};
        var actions=new List<MotionAction>();liftCore.ActionEmitted+=actions.Add;
        liftCore.SetWall(1);liftCore.FeedAxes(Axis(1,1));liftCore.FeedAxes(Axis(2,1));
        liftCore.FeedLift(1,1.5,.3);liftCore.FeedLift(2,1.51,.3);
        Check(Count(actions,MotionAction.Jump)==0,"R092 reject future LIFT");
        liftCore.SetWall(1.03);liftCore.FeedLift(1,1.01,.3);liftCore.FeedLift(2,1.03,.3);
        Check(Count(actions,MotionAction.Jump)==1,"R092 contextual bilateral LIFT");
        liftCore.SetWall(1.18);liftCore.FeedUp(1,1.17,.55f);liftCore.FeedUp(2,1.18,.55f);
        Check(Count(actions,MotionAction.Jump)==1,"R092 LIFT then UP no duplicate");
        liftCore.Reset();actions.Clear();liftCore.SetWall(2);liftCore.FeedLift(1,2,.3);liftCore.FeedLift(2,2,.3);
        Check(actions.Count==0,"R092 reset needs fresh axes");
        // High-rate relay: primary input is not a second C86/legacy stream.
        var relay=new BiofitRunnerMotionRelay();var input=new Biofit.Runner.BiofitRunnerInputBridge();
        var ty=typeof(BiofitRunnerMotionRelay);
        ty.GetField("inputBridge",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(relay,input);
        UnityEngine.Time.realtimeSinceStartupAsDouble=0;
        ty.GetMethod("Awake",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(relay,null);
        relay.SetRate(100);relay.SetParallel(true,false);relay.SetValidatedMotionSession(true);
        int primary=0,refs=0;relay.Observation+=(kind,t,receipt,foot,b,decision,state)=>{
            if(kind=="AXES"&&decision=="FEED|RESEARCH")primary++;
            if(kind=="AXREF"&&decision=="FEED|HISTORICAL")refs++;
        };
        for(int i=0;i<101;i++){
            double at=i*.01;UnityEngine.Time.realtimeSinceStartupAsDouble=at;
            for(byte foot=1;foot<=2;foot++){
                relay.EnqueueAxesPacket(Ax(foot,i,(uint)(i*10)),at);
                if(i%5==0)relay.EnqueueReferencePacket(Ax(foot,i/5,(uint)(i*10)),at);
            }
            ty.GetMethod("Update",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(relay,null);
        }
        Check(primary==202&&refs==42,"R092 separate 100 Hz and 20 Hz reference routes");
        relay.SetValidatedMotionSession(false);Check(!input.Advancing,"R092 rate gate resets controller");
    }
    private static void R0921Recovery()
    {
        var g=new BiofitRunnerBleRecovery();
        Check(!g.Observe(0,true)&&!g.Observe(.49,true)&&g.Observe(.50,true),"R0921 stable startup .5s");
        Check(!g.Observe(.51,false)&&!g.Observe(.52,true)&&!g.Observe(1.01,true)&&g.Observe(1.03,true),"R0921 immediate loss, stable rearm");
        for(int i=0;i<300;i++){double t=2+i*.1;g.Observe(t,i%2==0);Check(!g.ShouldReconnect(t,""),"R0921 active RX never reconnects for gate flicker");}
        Check(!g.ShouldReconnect(40,"DER AXES_SILENT")&&!g.ShouldReconnect(41.99,"DER AXES_SILENT")&&g.ShouldReconnect(42,"DER AXES_SILENT"),"R0921 sustained transport fault only");
        Check(!g.ShouldReconnect(42.1,"")&&!g.ShouldReconnect(42.2,"DER AXES_SILENT"),"R0921 silence recovery cancels watchdog");
        g.Reset();Check(!g.Ready&&!g.ShouldReconnect(99,"DER AXES_SILENT"),"R0921 new connection resets health");
        var q=new BiofitRunnerReconnectPolicy();q.Request();q.ConfirmHealthy(0);q.Lost(1);
        Check(q.Take(2),"R0921 authorized reconnect");
        q.ConfirmHealthy(2.6);q.Interrupted();q.Lost(3);
        Check(q.Attempts==1&&!q.Take(4)&&q.Take(5),"R0921 brief READY does not reset backoff");
        q.ConfirmHealthy(6);q.ConfirmHealthy(16.01);Check(q.Attempts==0,"R0921 stable readiness resets backoff");
        var s=new BiofitRunnerBleSession();s.ConfigureRate(20,true);
        void Put16(byte[] b,int i,int v){b[i]=(byte)v;b[i+1]=(byte)(v>>8);}
        void Put32(byte[] b,int i,uint v){for(int j=0;j<4;j++)b[i+j]=(byte)(v>>(8*j));}
        byte[] Status(byte id,uint ms){var b=new byte[20];b[0]=2;b[1]=id;b[2]=0x2c;Put32(b,6,ms);return b;}
        byte[] Ax(byte id,int seq,uint ms){var b=new byte[20];b[0]=2;b[1]=id;Put16(b,2,seq);Put32(b,4,ms);return b;}
        for(byte id=1;id<=2;id++){
            s.SetConnected(id,true);s.SetProfile(id,System.Text.Encoding.ASCII.GetBytes("P,7,7,1,0"));
            var tx=new byte[20];tx[0]=2;tx[1]=id;tx[2]=3;Put16(tx,18,300);s.ObserveTransport(id,tx);
            s.ConfirmRevision(id,1);s.ConfirmRate(id,20);s.SetStreaming(id,true);
            for(int k=0;k<8;k++)Check(s.ObserveStatus(id,Status(id,(uint)(1000+100*k)),1.01+.1*k,1.012+.1*k),"R0921 anchors");
            Check(s.ObserveAxes(id,Ax(id,1,1710),1.73,1.732,out _),"R0921 first valid AXES");
        }
        Check(s.Ready(1.74),"R0921 session ready");
        // Callback during an Update: old frame clock rejects, dequeue clock accepts.
        Check(!s.ObserveAxes(1,Ax(1,2,1730),1.75,1.73,out _),"R0921 old frame time would reject callback");
        Check(s.ObserveAxes(1,Ax(1,2,1730),1.75,1.751,out _),"R0921 current dequeue time accepts");
        // Preserve age limit even if raw samples keep arriving. Fresh STATUS
        // and old sensor timestamps model a delayed stream, not an RF outage.
        for(int k=0;k<20;k++){
            double now=2.0+k*.1;uint ms=(uint)(2000+k*100);
            for(byte id=1;id<=2;id++)Check(s.ObserveStatus(id,Status(id,ms),now+.01,now+.012),"R0921 current STATUS");
            Check(!s.ObserveAxes(2,Ax(2,2+k,1711u+(uint)k),now+.012,now+.013,out _),"R0921 old sensor data not usable");
            Check(s.TransportFault(now+.013)=="","R0921 alive RX not transport silence");
        }
        Check(!s.Ready(3.92)&&s.Get(2).TimingRejected>0&&s.Get(2).AxesRxAge(3.92)<.1&&s.Get(2).AxesValidAge(3.92)>2,"R0921 distinguish RX and validated data");
        Check(s.TransportFault(12.0).Contains("STATUS_SILENT"),"R0921 silent STATUS eventually detected");
        // A valid packet after a burst restores the underlying session, without
        // altering BMD, revision, timestamps, or replaying old events.
        for(byte id=1;id<=2;id++){
            Check(s.ObserveStatus(id,Status(id,4000),4.01,4.012),"R0921 fresh anchors after gap");
            Check(s.ObserveAxes(id,Ax(id,50,4010),4.02,4.022,out _),"R0921 fresh AXES after gap");
        }
        Check(s.Ready(4.023),"R0921 same GATT becomes eligible again");
    }
    private static void R0923Pairs()
    {
        void P16(byte[] b,int i,int v){b[i]=(byte)v;b[i+1]=(byte)(v>>8);}
        void P32(byte[] b,int i,uint v){for(int j=0;j<4;j++)b[i+j]=(byte)(v>>(8*j));}
        var p=new byte[42];p[0]=0xA2;p[1]=2;p[2]=p[22]=2;p[3]=p[23]=1;
        P16(p,4,65535);P16(p,24,0);P32(p,6,0xfffffffbu);P32(p,26,5);
        P16(p,10,123);P16(p,30,-456);
        Check(BiofitRunnerPacketDecoder.TrySplitAxesPair(p,1,out var a,out var b),"R0923 valid wrap pair");
        Check(BiofitRunnerPacketDecoder.TryAxes(a,1,out var fa,out var sa,out var ma)&&sa==65535&&ma==0xfffffffbu&&Math.Abs(fa.ForwardG-.123)<.0001,"R0923 first exact");
        Check(BiofitRunnerPacketDecoder.TryAxes(b,1.01,out var fb,out var sb,out var mb)&&sb==0&&mb==5&&Math.Abs(fb.ForwardG+.456)<.0001,"R0923 second exact");
        Check(!BiofitRunnerPacketDecoder.TrySplitAxesPair(p,2,out _,out _),"R0923 wrong foot");
        var truncated=new byte[20];Array.Copy(p,truncated,20);
        Check(!BiofitRunnerPacketDecoder.TrySplitAxesPair(truncated,1,out _,out _)&&!BiofitRunnerPacketDecoder.TryAxes(truncated,1,out _,out _,out _),"R0923 truncation cannot look like single");
        P16(p,24,65535);Check(!BiofitRunnerPacketDecoder.TrySplitAxesPair(p,1,out _,out _),"R0923 duplicate sequence");
        P16(p,24,0);P32(p,26,0xfffffffbu);Check(!BiofitRunnerPacketDecoder.TrySplitAxesPair(p,1,out _,out _),"R0923 duplicate timestamp");
        P32(p,26,500);Check(!BiofitRunnerPacketDecoder.TrySplitAxesPair(p,1,out _,out _),"R0923 excessive pair interval");
        var s=new BiofitRunnerBleSession();s.ConfigureRate(100,true);
        s.SetConnected(1,true);s.SetStreaming(1,true);s.ConfirmPair(1,true,23);
        Check(!s.ObservePair(1),"R0923 MTU required");
        s.ConfirmPair(1,true,64);Check(s.ObservePair(1)&&s.Get(1).PairCount==1,"R0923 counted once");
        s.SetStreaming(1,false);Check(!s.ObservePair(1)&&s.Get(1).PairCount==0,"R0923 stop invalidates pair");
        s.Reset(1);Check(!s.Get(1).PairEnabled&&s.Get(1).PeerMtu==23,"R0923 reset MTU");
    }
    public static int Main(string[] args)
    {
        try
        {
            if(args.Length>=2&&args[0]=="--astra-parity")return AstraParity.Run(args[1]);
            if(args.Length>=2&&args[0]=="--csv-r08")return ReplayR08Csv(args[1],args.Length>=3?args[2]:"Equilibrado");
            if(args.Length>=2&&args[0]=="--csv")return ReplayR06Csv(args[1],args.Length>=3?args[2]:"Equilibrado");
            LateralRequiresFollowerAndRearm();
            RightLane();
            JumpBilateral();
            SlideBackwardOneFoot();
            StepsAdvanceAtConstantCommand();
            FailClosedAndNoCrossTalk();
            DecodeActualFirmwarePackets();
            BleSessionGatesRealPackets();
            BmdHandshake();
            R082CalibrationSeparation();
            NativeGameplayGate();
            R04PhysicalGestureContracts();
            LabRecordingAndRecovery();
            LabDiagnosesLatchWithoutChangingThreshold(); // historical R0.5 regression
            R06LateralRecovery();
            R06LungeWithResidual();
            R06GaitJumpAndStale();
            R07ProtocolAndReconnect();
            R07LongCapture();
            R07NativeAndRelay();
            R08CadenceAndGesture();
            R09Contracts();
            R091Contracts();
            R092Contracts();
            R0921Recovery();
            R0923Pairs();
            Console.WriteLine("BIOFIT RUNNER motion replay OK: "+passed+" assertions");
            return 0;
        }
        catch(Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }
}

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

    public static int Main()
    {
        try
        {
            LateralRequiresFollowerAndRearm();
            RightLane();
            JumpBilateral();
            SlideBackwardOneFoot();
            StepsAdvanceAtConstantCommand();
            FailClosedAndNoCrossTalk();
            DecodeActualFirmwarePackets();
            BleSessionGatesRealPackets();
            BmdHandshake();
            NativeGameplayGate();
            R04PhysicalGestureContracts();
            LabRecordingAndRecovery();
            LabDiagnosesLatchWithoutChangingThreshold();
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

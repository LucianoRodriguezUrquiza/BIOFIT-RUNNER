using System;
using System.Globalization;
using System.Text;

namespace Biofit.Runner.Motion
{
    // Experimental bilateral session gate. All calls run on the Unity main thread.
    // Clock estimates use STATUS arrival, not laboratory synchronization.
    public sealed class BiofitRunnerBleSession
    {
        public const string ServiceUuid = "f9710000-6d68-4b7d-a742-6fae7b5f0001";
        public const string StatusUuid = "f9710000-6d68-4b7d-a742-6fae7b5f0003";
        public const string TransportUuid = "f9710000-6d68-4b7d-a742-6fae7b5f0007";
        public const string ProfileQuery = "D,GET";
        public const int RequiredFirmware = 231;
        public const int RequiredMask = BiofitRunnerBmdNegotiation.Mask;
        public const double MaxAge = 0.25d;
        public const double AxesTimeout = 0.75d;
        public sealed class FootState
        {
            public bool Connected { get; internal set; }
            public int Firmware { get; internal set; }
            public int Profile { get; internal set; } = -1;
            public bool Streaming { get; internal set; }
            public byte Flags { get; internal set; }
            public int StatusCount { get; internal set; }
            public int AxesCount { get; internal set; }
            public int UpCount { get; internal set; }
            public int Rejected { get; internal set; }
            public AnkleAxes LastAxes { get; internal set; }
            internal double statusAt = double.NegativeInfinity;
            internal double axesAt = double.NegativeInfinity;
            internal bool hasStatus, hasAxesSeq, hasEventSeq;
            internal uint lastStatus;
            internal ushort axesSeq, eventSeq;
            public bool BasicCalibrationOk => (Flags & 0x1c) == 0x0c;
            public bool AnatomicalAxesOk => (Flags & 0x20) != 0;
            public bool CalibrationOk => BasicCalibrationOk && AnatomicalAxesOk;
            public string CalibrationStatus => (Flags & 0x08)==0?"IMU NO":(Flags & 0x10)!=0?"EN CURSO":BasicCalibrationOk?"OK":"NO";
            public bool NeedsAxisRestore(double now) => StatusCurrent(now) && BasicCalibrationOk && !AnatomicalAxesOk;
            public bool StatusCurrent(double now) => hasStatus && now >= statusAt && now-statusAt <= 1d;
            public bool AxesCurrent(double now) => now >= axesAt && now-axesAt <= AxesTimeout;
        }
        private readonly FootState[] feet = { new FootState(), new FootState() };
        private readonly BiofitRunnerClockAligner clock = new BiofitRunnerClockAligner();
        public FootState Get(byte id) => id == 1 || id == 2 ? feet[id-1] : throw new ArgumentOutOfRangeException(nameof(id));
        public void Reset(byte id)
        {
            if (id != 1 && id != 2) return;
            feet[id-1] = new FootState();
            clock.Reset(id);
        }
        public void SetConnected(byte id, bool connected)
        {
            if (!connected) Reset(id);
            else Get(id).Connected = true;
        }
        public static bool TryProfile(byte[] b, out int active, out bool applied)
        {
            active=-1; applied=false;
            if(!BiofitRunnerBmdNegotiation.TryParse(b,out var p)) return false;
            active=p.Active; applied=p.Applied(p.Active); return true;
        }
        public void SetProfile(byte id, byte[] b)
        {
            int mask; bool applied;
            Get(id).Profile = TryProfile(b,out mask,out applied) && applied ? mask : -1;
        }
        public void SetStreaming(byte id, bool enabled) { Get(id).Streaming = enabled; }
        private static ushort U16(byte[] b,int p) => (ushort)(b[p] | b[p+1]<<8);
        private static uint U32(byte[] b,int p) => (uint)b[p] | (uint)b[p+1]<<8 | (uint)b[p+2]<<16 | (uint)b[p+3]<<24;
        private static bool Finite(double n) => !double.IsNaN(n) && !double.IsInfinity(n);
        private static bool Fresh(double at,double now) => Finite(at) && Finite(now) && now>=at && now-at<=MaxAge;
        private static bool Header(byte[] b, int length, byte version, byte id) =>
            b!=null && b.Length==length && b[0]==version && b[1]==id && (id==1 || id==2);
        public bool ObserveStatus(byte id,byte[] b,double callback,double now)
        {
            var f=Get(id);
            if (!f.Connected || !Header(b,20,2,id) || !Fresh(callback,now)) return false;
            uint ms=U32(b,6);
            if (f.hasStatus && unchecked((int)(ms-f.lastStatus))<0)
            {
                Reset(id); f=Get(id); f.Connected=true;
                // A reboot requires a new CONFIG handshake before the gate opens.
            }
            if (f.hasStatus && ms==f.lastStatus) return false;
            f.hasStatus=true; f.lastStatus=ms; f.statusAt=callback; f.Flags=b[2]; f.StatusCount++;
            if (!f.CalibrationOk) f.axesAt=double.NegativeInfinity;
            clock.ObserveStatus(id,ms,callback);
            return true;
        }
        public bool ObserveTransport(byte id, byte[] b)
        {
            if (!Get(id).Connected || !Header(b,20,2,id) || b[2]!=3) return false;
            Get(id).Firmware=U16(b,18); return true;
        }
        private static bool NewSequence(ref bool has,ref ushort previous,ushort value)
        {
            if (has)
            {
                int delta=(ushort)(value-previous);
                if (delta==0 || delta>=32768) return false;
            }
            has=true; previous=value; return true;
        }
        private bool Map(byte id,uint ms,double callback,double now,out double aligned)
        {
            aligned=0;
            return Fresh(callback,now) && clock.TryMapEvent(id,ms,callback,out aligned) &&
                now-aligned<=MaxAge && aligned<=now+0.05d;
        }
        public bool ObserveAxes(byte id, byte[] b,double callback,double now,out double aligned)
        {
            aligned=0; var f=Get(id);
            AnkleAxes sample; ushort seq; uint ms;
            if (!f.Connected || !Header(b,20,2,id) || !Fresh(callback,now) ||
                !BiofitRunnerPacketDecoder.TryAxes(b,callback,out sample,out seq,out ms) ||
                !NewSequence(ref f.hasAxesSeq,ref f.axesSeq,seq))
            { f.Rejected++; return false; }
            f.AxesCount++; f.LastAxes=sample; // telemetry even before clock is ready
            if (!f.StatusCurrent(now) || !f.CalibrationOk || !Map(id,ms,callback,now,out aligned)) return false;
            f.axesAt=callback; return true;
        }
        public bool ObserveUp(byte id,byte[] b,double callback,double now,out double aligned)
        {
            aligned=0; var f=Get(id);
            byte foot; uint ms; ushort seq; float g;
            if (!f.Connected || !Fresh(callback,now) || !BiofitRunnerPacketDecoder.TryUp(b,out foot,out ms,out seq,out g) || foot!=id) return false;
            if (!NewSequence(ref f.hasEventSeq,ref f.eventSeq,seq)) { f.Rejected++; return false; }
            f.UpCount++;
            int firmwareQueue=(b[3]&0x80)!=0 ? U16(b,14) : 0;
            return firmwareQueue/1000d + now-callback<=MaxAge && Map(id,ms,callback,now,out aligned);
        }
        private bool ReadyFoot(byte id,double now)
        {
            var f=Get(id);
            return f.Connected && f.Firmware==RequiredFirmware && f.Profile==RequiredMask &&
                f.Streaming && f.CalibrationOk && f.StatusCurrent(now) && f.AxesCurrent(now);
        }
        public bool Ready(double now) => ReadyFoot(1,now) && ReadyFoot(2,now) && clock.IsReady(now);
        public int RecentClockSamples(byte id) => id==1 ? clock.LeftRecentSamples : clock.RightRecentSamples;
    }
}

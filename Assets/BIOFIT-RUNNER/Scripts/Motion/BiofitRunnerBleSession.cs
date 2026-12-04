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
        public const int RequiredFirmware = 300;
        public int Rate {get;private set;}=20;
        public bool Filtered {get;private set;}=true;
        public static bool Supported(int fw)=>fw==231||fw==300;
        public void ConfigureRate(int rate,bool filtered){if(rate!=20&&rate!=50&&rate!=100)throw new ArgumentOutOfRangeException(nameof(rate));Rate=rate;Filtered=filtered;Reset(1);Reset(2);}
        public void ConfirmRevision(byte id,int revision){Get(id).Revision=revision;}
        public void ConfirmRate(byte id,int rate){Get(id).AppliedRate=rate;}
        public void ConfirmPair(byte id,bool enabled,int mtu){var f=Get(id);f.PairEnabled=enabled;f.PeerMtu=mtu;}
        public bool ObservePair(byte id){var f=Get(id);if(Rate!=100||!f.Connected||!f.Streaming||!f.PairEnabled||f.PeerMtu<45)return Reject(f,"AXPAIR_UNEXPECTED");f.PairCount++;return true;}
        public void ObservePairSingle(byte id){var f=Get(id);if(Rate==100&&f.Streaming&&f.PairEnabled)f.PairSingles++;}
        public const int RequiredMask = BiofitRunnerBmdNegotiation.Mask;
        public const double MaxAge = 0.25d;
        public const double AxesTimeout = 0.75d;
        public sealed class FootState
        {
            public bool Connected { get; internal set; }
            public int Firmware { get; internal set; }
            public int Revision {get;internal set;}
            public bool PairEnabled {get;internal set;}
            public int PeerMtu {get;internal set;}=23;
            public int PairCount {get;internal set;}
            public int PairSingles {get;internal set;}
            public string MtuRequest {get;internal set;}="NORMAL";
            public int AppliedRate {get;internal set;}
            public int ReferenceCount {get;internal set;}
            public int LiftCount {get;internal set;}
            public int AxesGaps {get;internal set;}
            public int AxesAccepted {get;internal set;}
            public string PriorityRequest {get;internal set;}="NORMAL";
            public double AxesSensorAgeMs {get;internal set;}=double.NaN;
            public double RefSensorAgeMs {get;internal set;}=double.NaN;
            public double AxesSensorAgeMaxMs {get;internal set;}
            public double RefSensorAgeMaxMs {get;internal set;}
            public double AxesQueueMs {get;internal set;}=double.NaN;
            public double RefQueueMs {get;internal set;}=double.NaN;
            public int AxesAgeRejected {get;internal set;}
            public int RefAgeRejected {get;internal set;}
            public int FwNotifyMaxMs {get;internal set;}
            public int FwTransportGapMs {get;internal set;}
            public int FwNotifyErrors {get;internal set;}
            public int RefAccepted {get;internal set;}
            public int TimingRejected {get;internal set;}
            public int ClockRejected {get;internal set;}
            public int OrderRejected {get;internal set;}
            public int StatusRejected {get;internal set;}
            public string LastReject {get;internal set;}="-";
            internal double statusRx=double.NegativeInfinity,axesRx=double.NegativeInfinity,refRx=double.NegativeInfinity;
            public double StatusRxAge(double now)=>now-statusRx;
            public double AxesRxAge(double now)=>now-axesRx;
            public double RefRxAge(double now)=>now-refRx;
            public double AxesValidAge(double now)=>now-axesAt;
            public double RefValidAge(double now)=>now-referenceAt;
            public int ReportedRate {get;internal set;}
            public int ReportFlags {get;internal set;}
            public int FwSelected {get;internal set;}
            public int FwAttempts {get;internal set;}
            public int FwSkipped {get;internal set;}
            public int FwMaxAgeMs {get;internal set;}
            public int ImuHz {get;internal set;}
            public int NearClip {get;internal set;}
            internal bool hasAxesTime,hasRefTime,hasRefSeq;
            internal uint lastAxesMs,lastRefMs;
            internal ushort refSeq;
            internal double referenceAt=double.NegativeInfinity;
            private double rateStart=double.NaN;
            private int rateSamples;
            public double EffectiveHz {get;private set;}
            internal void SampleRate(double at){if(double.IsNaN(rateStart)){rateStart=at;rateSamples=0;}else if(at-rateStart>=1){EffectiveHz=rateSamples/(at-rateStart);rateStart=at;rateSamples=0;}rateSamples++;}
            public bool ReferenceCurrent(double now)=>now>=referenceAt&&now-referenceAt<=AxesTimeout;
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
        public void SetStreaming(byte id, bool enabled) { var f=Get(id);f.Streaming=enabled; if(!enabled){f.hasAxesSeq=f.hasRefSeq=f.hasAxesTime=f.hasRefTime=false;f.axesAt=f.referenceAt=double.NegativeInfinity;f.PairCount=f.PairSingles=0;f.ReportedRate=0;f.ReportFlags=0;} }
        private static ushort U16(byte[] b,int p) => (ushort)(b[p] | b[p+1]<<8);
        private static uint U32(byte[] b,int p) => (uint)b[p] | (uint)b[p+1]<<8 | (uint)b[p+2]<<16 | (uint)b[p+3]<<24;
        private static bool Finite(double n) => !double.IsNaN(n) && !double.IsInfinity(n);
        private static bool Fresh(double at,double now) => Finite(at) && Finite(now) && now>=at && now-at<=MaxAge;
        private static bool Header(byte[] b, int length, byte version, byte id) =>
            b!=null && b.Length==length && b[0]==version && b[1]==id && (id==1 || id==2);
        public bool ObserveStatus(byte id,byte[] b,double callback,double now)
        {
            var f=Get(id);
            if(!f.Connected||!Header(b,20,2,id))return false;
            if(Finite(callback)&&callback<=now)f.statusRx=Math.Max(f.statusRx,callback);
            if(!Fresh(callback,now)){f.StatusRejected++;return Reject(f,"STATUS_CALLBACK_AGE",true);}
            uint ms=U32(b,6);
            if (f.hasStatus && unchecked((int)(ms-f.lastStatus))<0)
            {
                Reset(id); f=Get(id); f.Connected=true;f.statusRx=callback;f.LastReject="STATUS_CLOCK_REGRESSION";
                // A reboot requires a new CONFIG handshake before the gate opens.
            }
            if(f.hasStatus&&ms==f.lastStatus){f.StatusRejected++;f.OrderRejected++;return Reject(f,"STATUS_DUPLICATE");}
            f.hasStatus=true; f.lastStatus=ms; f.statusAt=callback; f.Flags=b[2]; f.StatusCount++;
            if (!f.CalibrationOk) f.axesAt=f.referenceAt=double.NegativeInfinity;
            clock.ObserveStatus(id,ms,callback);
            return true;
        }
        public bool ObserveTransport(byte id, byte[] b)
        {
            var f=Get(id);
            if(!f.Connected||b==null||b.Length!=20||b[1]!=id)return false;
            if(b[0]==1){f.FwNotifyMaxMs=U16(b,14);f.FwTransportGapMs=U16(b,16);f.FwNotifyErrors=U16(b,18);return true;}
            if(b[0]==2&&b[2]==3){f.Firmware=U16(b,18);return true;}
            if(b[0]==4&&f.Firmware==300&&f.Streaming&&Rate>20)
            {
                f.ReportedRate=b[2];f.ReportFlags=b[3];f.FwSelected=U16(b,8);f.FwAttempts=U16(b,10);
                f.FwSkipped=U16(b,12);f.FwMaxAgeMs=U16(b,14);f.ImuHz=U16(b,16);f.NearClip=U16(b,18);return true;
            }
            return false;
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
        private static bool Reject(FootState f,string reason,bool timing=false,bool clockError=false)
        {
            f.Rejected++;f.LastReject=reason;if(timing)f.TimingRejected++;if(clockError)f.ClockRejected++;return false;
        }
        private bool Map(byte id,uint ms,double callback,double now,out double aligned,int stream=0)
        {
            aligned=0;var f=Get(id);
            if(!Fresh(callback,now))return Reject(f,"CALLBACK_AGE",true);
            if(!clock.TryMapEvent(id,ms,callback,out aligned,out var reason))return Reject(f,reason,false,true);
            // Keep the estimate even when rejected. No clock offset or gate
            // correction is inferred from a slow packet.
            double age=(now-aligned)*1000;
            if(stream==1){f.AxesSensorAgeMs=age;f.AxesSensorAgeMaxMs=Math.Max(f.AxesSensorAgeMaxMs,age);if(now-aligned>MaxAge)f.AxesAgeRejected++;}
            if(stream==2){f.RefSensorAgeMs=age;f.RefSensorAgeMaxMs=Math.Max(f.RefSensorAgeMaxMs,age);if(now-aligned>MaxAge)f.RefAgeRejected++;}
            if(now-aligned>MaxAge)return Reject(f,"SENSOR_AGE",true);
            if(aligned>now+.05)return Reject(f,"SENSOR_FUTURE",false,true);
            return true;
        }
        public bool ObserveAxes(byte id,byte[] b,double callback,double now,out double aligned)
        {return ObserveStream(id,b,callback,now,false,out aligned);}
        public bool ObserveReference(byte id,byte[] b,double callback,double now,out double aligned)
        {return ObserveStream(id,b,callback,now,true,out aligned);}
        private bool ObserveStream(byte id,byte[] b,double callback,double now,bool reference,out double aligned)
        {
            aligned=0;var f=Get(id);
            if(!f.Connected||!Header(b,20,2,id)||
               !BiofitRunnerPacketDecoder.TryAxes(b,callback,out var sample,out var seq,out var ms))
                return Reject(f,"AX_HEADER");
            // RX health is independent of classification eligibility. Duplicates
            // cannot refresh valid age; their arrival still proves GATT is alive.
            if(Finite(callback)&&callback<=now){
                if(reference)f.refRx=Math.Max(f.refRx,callback);else f.axesRx=Math.Max(f.axesRx,callback);
            }
            if(!f.Streaming||(reference&&Rate==20))return Reject(f,"AX_STREAM_OFF");
            if(Finite(callback)&&Finite(now)&&callback<=now){if(reference)f.RefQueueMs=(now-callback)*1000;else f.AxesQueueMs=(now-callback)*1000;}
            if(!Fresh(callback,now))return Reject(f,"AX_CALLBACK_AGE",true);
            if(reference)
            {
                if((f.hasRefTime&&unchecked((int)(ms-f.lastRefMs))<=0)||!NewSequence(ref f.hasRefSeq,ref f.refSeq,seq)){f.OrderRejected++;return Reject(f,"REF_ORDER");}
                f.hasRefTime=true;f.lastRefMs=ms;f.ReferenceCount++;
            }
            else
            {
                int gap=f.hasAxesSeq?(ushort)(seq-f.axesSeq)-1:0;
                if((f.hasAxesTime&&unchecked((int)(ms-f.lastAxesMs))<=0)||!NewSequence(ref f.hasAxesSeq,ref f.axesSeq,seq)){f.OrderRejected++;return Reject(f,"AX_ORDER");}
                f.AxesGaps+=Math.Max(0,gap);f.hasAxesTime=true;f.lastAxesMs=ms;
                f.AxesCount++;f.LastAxes=sample;f.SampleRate(callback);
            }
            if(!f.StatusCurrent(now))return Reject(f,"STATUS_STALE");
            if(!f.CalibrationOk)return Reject(f,"CAL_XYZ");
            if(!Map(id,ms,callback,now,out aligned,reference?2:1))return false;
            if(reference){f.referenceAt=callback;f.RefAccepted++;}else{f.axesAt=callback;f.AxesAccepted++;}
            return true;
        }
        public bool ObserveUp(byte id,byte[] b,double callback,double now,out double aligned)
        {return ObserveEvent(id,b,callback,now,false,out aligned);}
        public bool ObserveLift(byte id,byte[] b,double callback,double now,out double aligned)
        {return ObserveEvent(id,b,callback,now,true,out aligned);}
        private bool ObserveEvent(byte id,byte[] b,double callback,double now,bool lift,out double aligned)
        {
            aligned=0;var f=Get(id);
            byte foot;uint ms;ushort seq;float g;
            if(!f.Connected||!Fresh(callback,now))return false;
            bool valid=lift?BiofitRunnerPacketDecoder.TryLift(b,out foot,out ms,out seq,out g):BiofitRunnerPacketDecoder.TryUp(b,out foot,out ms,out seq,out g);
            if(!valid||foot!=id)return false;
            if(!NewSequence(ref f.hasEventSeq,ref f.eventSeq,seq)){f.OrderRejected++;return Reject(f,"EVENT_ORDER");}
            if(lift)f.LiftCount++;else f.UpCount++;
            int firmwareQueue=(b[3]&0x80)!=0?U16(b,14):0;
            return firmwareQueue/1000d+now-callback<=MaxAge&&Map(id,ms,callback,now,out aligned);
        }
        public bool ConfigurationOk(byte id)
        {
            var f=Get(id);
            return f.Connected&&((f.Firmware==231&&Rate==20)||(f.Firmware==300&&(f.Revision==1||f.Revision==2)&&f.AppliedRate==Rate&&
                (Rate!=100||(f.Revision==2&&f.PairEnabled&&f.PeerMtu>=45))))&&
                f.Profile==RequiredMask&&f.Streaming&&(Rate==20||f.ReportedRate==0||
                (f.ReportedRate==Rate&&(f.ReportFlags&15)==((Filtered?7:5)|(Rate==100?8:0))));
        }
        private bool ReadyFoot(byte id,double now)
        {
            var f=Get(id);
            return ConfigurationOk(id)&&f.CalibrationOk&&f.StatusCurrent(now)&&f.AxesCurrent(now)&&(Rate!=100||f.PairCount>0)&&
                (Rate==20||(f.ReferenceCurrent(now)&&now-f.axesAt<=MaxAge&&now-f.referenceAt<=MaxAge));
        }
        public string BlockReason(double now)
        {
            for(byte id=1;id<=2;id++){
                var f=Get(id);string foot=id==1?"IZQ ":"DER ";
                if(!ConfigurationOk(id))return foot+"CONFIG";
                if(!f.StatusCurrent(now))return foot+"STATUS sin vigencia";
                if(!f.CalibrationOk)return foot+"CAL/XYZ";
                if(RecentClockSamples(id)<8)return foot+"RELOJ";
                if(Rate==100&&f.PairCount==0)return foot+"AXPAIR sin lote valido";
                if(!f.AxesCurrent(now)||(Rate>20&&now-f.axesAt>MaxAge))return foot+"AXES sin vigencia ("+f.LastReject+")";
                if(Rate>20&&(!f.ReferenceCurrent(now)||now-f.referenceAt>MaxAge))return foot+"AXREF sin vigencia ("+f.LastReject+")";
            }
            return feet[0].Firmware!=feet[1].Firmware?"FW diferentes":!clock.IsReady(now)?"RELOJ":"";
        }
        // Only sustained silence of expected notifications or confirmed lost
        // configuration merits a GATT reopen. Active RX with rejected data is
        // a timing/calibration diagnostic, not proof of radio disconnection.
        public string TransportFault(double now)
        {
            for(byte id=1;id<=2;id++){
                var f=Get(id);string foot=id==1?"IZQ ":"DER ";
                if(!f.Connected)return foot+"SESSION_LOST";
                if(f.StatusRxAge(now)>BiofitRunnerBleRecovery.SilenceSeconds)return foot+"STATUS_SILENT";
                if(!f.StatusCurrent(now)||!f.CalibrationOk)continue;
                if(!ConfigurationOk(id))return foot+"CONFIG_LOST";
                if(f.AxesRxAge(now)>BiofitRunnerBleRecovery.SilenceSeconds)return foot+"AXES_SILENT";
                if(Rate>20&&f.RefRxAge(now)>BiofitRunnerBleRecovery.SilenceSeconds)return foot+"AXREF_SILENT";
            }
            return "";
        }
        public bool Ready(double now) => feet[0].Firmware==feet[1].Firmware && ReadyFoot(1,now) && ReadyFoot(2,now) && clock.IsReady(now);
        public int RecentClockSamples(byte id) => id==1 ? clock.LeftRecentSamples : clock.RightRecentSamples;
    }
}

using System;

namespace Biofit.Runner.Motion
{
    /// <summary>
    /// Contrato binario del firmware existente FW231; NO abre BLE.
    /// UUID AXES = f9710000-6d68-4b7d-a742-6fae7b5f0006 (AXSTREAM,1)
    /// UUID EVENT = f9710000-6d68-4b7d-a742-6fae7b5f0002 (UP tipo 3)
    /// </summary>
    public static class BiofitRunnerPacketDecoder
    {
        public const string AxesUuid = "f9710000-6d68-4b7d-a742-6fae7b5f0006";
        public const string ReferenceUuid = "f9710000-6d68-4b7d-a742-6fae7b5f0008";
        public const string EventUuid = "f9710000-6d68-4b7d-a742-6fae7b5f0002";
        public const string ConfigUuid = "f9710000-6d68-4b7d-a742-6fae7b5f0004";
        public const string EnableAxes = "AXSTREAM,1";
        private static ushort U16(byte[] d, int i)
        {
            return (ushort)(d[i] | (d[i + 1] << 8));
        }
        private static short I16(byte[] d, int i) { return unchecked((short)U16(d, i)); }
        private static uint U32(byte[] d, int i)
        {
            return (uint)d[i] | ((uint)d[i + 1] << 8) |
                   ((uint)d[i + 2] << 16) | ((uint)d[i + 3] << 24);
        }
        // A2 02 + two complete AXES v2 records. Reject truncated/invalid pairs.
        public static bool TrySplitAxesPair(byte[] payload,byte expectedFoot,out byte[] first,out byte[] second)
        {
            first=second=null;
            if(payload==null||payload.Length!=42||payload[0]!=0xA2||payload[1]!=2||
                payload[2]!=2||payload[22]!=2||payload[3]!=expectedFoot||payload[23]!=expectedFoot||
                (expectedFoot!=1&&expectedFoot!=2))return false;
            int ds=(ushort)(U16(payload,24)-U16(payload,4));
            uint dt=unchecked(U32(payload,26)-U32(payload,6));
            if(ds==0||ds>=32768||dt==0||dt>30)return false;
            first=new byte[20];second=new byte[20];
            Buffer.BlockCopy(payload,2,first,0,20);Buffer.BlockCopy(payload,22,second,0,20);
            return true;
        }

        public static bool TryAxes(byte[] payload, double alignedSeconds,
            out AnkleAxes sample, out ushort sequence, out uint sensorMs)
        {
            sample = default(AnkleAxes);
            sequence = 0; sensorMs = 0;
            if (payload == null || payload.Length != 20 || payload[0] != 2 ||
                (payload[1] != 1 && payload[1] != 2) ||
                double.IsNaN(alignedSeconds) || double.IsInfinity(alignedSeconds))
                return false;

            sample.Foot = payload[1];
            sample.Time = alignedSeconds;
            sample.ForwardG = I16(payload, 8) / 1000f;
            sample.LeftG = I16(payload, 10) / 1000f;
            sample.UpG = I16(payload, 12) / 1000f;
            float gx = I16(payload, 14) / 10f;
            float gy = I16(payload, 16) / 10f;
            float gz = I16(payload, 18) / 10f;
            sample.GyroDps = (float)Math.Sqrt(gx * gx + gy * gy + gz * gz);
            sample.AxisReady = true; // firmware SOLO notifica AXES si AXIS_OK
            sequence = U16(payload, 2);
            sensorMs = U32(payload, 4);
            return true;
        }

        public static bool TryLift(byte[] payload,out byte foot,out uint sensorMs,out ushort sequence,out float verticalG)
        {
            foot=0;sensorMs=0;sequence=0;verticalG=0;
            if(payload==null||payload.Length!=16||payload[0]!=2||(payload[1]!=1&&payload[1]!=2)||payload[2]!=4||(payload[3]&32)==0)return false;
            foot=payload[1];sensorMs=U32(payload,6);sequence=U16(payload,4);verticalG=I16(payload,12)/1000f;return true;
        }

        public static bool TryUp(byte[] payload, out byte foot,
            out uint sensorMs, out ushort sequence, out float verticalG)
        {
            foot = 0; sensorMs = 0; sequence = 0; verticalG = 0f;
            if (payload == null || payload.Length != 16 ||
                payload[0] != 2 || (payload[1] != 1 && payload[1] != 2) ||
                payload[2] != 3)
                return false;
            // El payload EVENT del firmware contiene sequence u16@4,
            // sensorMs u32@6, vertical mg i16@12.
            foot = payload[1];
            sequence = U16(payload, 4);
            sensorMs = U32(payload, 6);
            verticalG = I16(payload, 12) / 1000f;
            return true;
        }
    }
}

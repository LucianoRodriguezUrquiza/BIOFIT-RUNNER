using System;
using System.Collections.Generic;
using UnityEngine;

namespace Biofit.Runner.Motion
{
    /// <summary>
    /// Entrada de señales normalizadas ya alineadas temporalmente. NO abre BLE
    /// ni altera la escena original de Trash Dash. El futuro receptor BLE debe
    /// comprobar identidades de ambos tobillos, perfil BMD confirmado = 7,
    /// configuración AXES y alineación de relojes ANTES de habilitar control.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class BiofitRunnerMotionRelay : MonoBehaviour
    {
        [SerializeField] private BiofitRunnerInputBridge inputBridge;
        [SerializeField] private bool verboseDiagnostic;
        private readonly object gate = new object();
        private readonly Queue<Packet> packets = new Queue<Packet>();
        private readonly BiofitRunnerMovementCoreR06 classifier = new BiofitRunnerMovementCoreR06();
        private bool validatedSession;

        private struct Packet
        {
            public byte[] Data;
            public double AlignedSeconds,ReceiptSeconds;
            public bool Axes;
        }

        public event Action<string,double,double,byte,byte[],string,string> Observation;
        public string ClassifierState=>classifier.StateSnapshot;
        public BiofitRunnerMovementCoreR06.FilterProfile Filter=>classifier.Profile;
        public void SelectFilter(BiofitRunnerMovementCoreR06.FilterProfile profile)
        {
            SetValidatedMotionSession(false);
            classifier.SetProfile(profile);
        }
        public bool ValidatedSession { get { return validatedSession; } }

        private void Awake()
        {
            if (inputBridge == null)
                inputBridge = GetComponent<BiofitRunnerInputBridge>();
            classifier.ActionEmitted += OnAction;
            classifier.Diagnostic += OnDiagnostic;
        }

        // Llamar exclusivamente desde el hilo principal cuando el receptor
        // BLE haya confirmado FW/perfil y ambas identidades izquierda/derecha.
        public void SetValidatedMotionSession(bool ready)
        {
            bool previous=validatedSession;
            validatedSession = ready && inputBridge != null;
            if(previous!=validatedSession)Observation?.Invoke("GATE",Time.realtimeSinceStartupAsDouble,double.NaN,0,null,validatedSession?"READY":"BLOCKED",classifier.StateSnapshot);
            if (!validatedSession)
            {
                lock (gate) packets.Clear();
                classifier.Reset();
                if (inputBridge != null) inputBridge.SetAdvancing(false);
            }
        }

        // El proveedor BLE puede encolar desde un callback NO-Unity.
        // No acceder a objetos Unity desde dicho callback.
        public bool EnqueueAxesPacket(byte[] data, double alignedUnitySeconds,double receiptSeconds=double.NaN)
        {
            return Enqueue(data, alignedUnitySeconds, true,receiptSeconds);
        }
        public bool EnqueueEventPacket(byte[] data, double alignedUnitySeconds,double receiptSeconds=double.NaN)
        {
            return Enqueue(data, alignedUnitySeconds, false,receiptSeconds);
        }
        private bool Enqueue(byte[] data, double time, bool axes,double receiptSeconds)
        {
            if (data == null || double.IsNaN(time) || double.IsInfinity(time))
                return false;
            byte[] copy = (byte[])data.Clone();
            lock (gate)
            {
                if (packets.Count >= 256) // fail closed; no movimiento antiguo
                {
                    packets.Clear();
                    return false;
                }
                packets.Enqueue(new Packet { Data = copy,
                    AlignedSeconds = time, Axes = axes,ReceiptSeconds=receiptSeconds });
            }
            return true;
        }

        private void Update()
        {
            if (!validatedSession) return;
            for (int n = 0; n < 100; n++)
            {
                Packet packet;
                lock (gate)
                {
                    if (packets.Count == 0) break;
                    packet = packets.Dequeue();
                }
                if (packet.Axes)
                {
                    AnkleAxes sample;
                    ushort sequence;
                    uint sensorMs;
                    if (BiofitRunnerPacketDecoder.TryAxes(packet.Data,
                        packet.AlignedSeconds, out sample, out sequence, out sensorMs))
                    {
                        bool ok=classifier.FeedAxes(sample);
                        Observation?.Invoke("AXES",packet.AlignedSeconds,packet.ReceiptSeconds,sample.Foot,packet.Data,ok?"FEED_OK":"FEED_REJECTED",classifier.StateSnapshot);
                    }
                }
                else
                {
                    byte foot; uint sensorMs; ushort sequence; float upG;
                    if (BiofitRunnerPacketDecoder.TryUp(packet.Data,
                        out foot, out sensorMs, out sequence, out upG))
                    {
                        bool ok=classifier.FeedUp(foot, packet.AlignedSeconds, upG);
                        Observation?.Invoke("EVENT",packet.AlignedSeconds,packet.ReceiptSeconds,foot,packet.Data,ok?"PAIR_ACCEPTED":classifier.LastUpReason,classifier.StateSnapshot);
                    }
                }
            }
            classifier.Tick(Time.realtimeSinceStartupAsDouble);
        }

        private void OnAction(MotionAction a)
        {
            if (!validatedSession || inputBridge == null) return;
            switch (a)
            {
                case MotionAction.Left: inputBridge.SendLeft(); break;
                case MotionAction.Right: inputBridge.SendRight(); break;
                case MotionAction.Jump: inputBridge.SendJump(); break;
                case MotionAction.Slide: inputBridge.SendSlide(); break;
                case MotionAction.AdvanceOn: inputBridge.SetAdvancing(true); break;
                case MotionAction.AdvanceOff: inputBridge.SetAdvancing(false); break;
            }
        }
        private void OnDiagnostic(string s)
        {
            Observation?.Invoke("DIAGNOSTIC",Time.realtimeSinceStartupAsDouble,double.NaN,0,null,s,classifier.StateSnapshot);
            if (verboseDiagnostic) Debug.Log("[BIOFIT RUNNER MOTION] "+s,this);
        }
        private void OnDisable()
        {
            SetValidatedMotionSession(false);
        }
    }
}

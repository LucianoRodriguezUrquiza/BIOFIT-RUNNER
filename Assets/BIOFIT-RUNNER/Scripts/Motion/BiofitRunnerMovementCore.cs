using System;
using System.Collections.Generic;

namespace Biofit.Runner.Motion
{
    // Z arriba, X adelante, Y izquierda: EJES DEL CUERPO, no del encapsulado.
    // Tiempos en segundos de un unico reloj monotónico ya alineado entre BLE.
    public enum MotionAction { Left, Right, Jump, Slide, AdvanceOn, AdvanceOff }

    public struct AnkleAxes
    {
        public byte Foot;             // 1 = izquierdo, 2 = derecho
        public double Time;           // reloj común del receptor, segundos
        public float ForwardG;       // X anatómico (adelante +)
        public float LeftG;          // Y anatómico (izquierda +)
        public float UpG;            // Z anatómico (arriba +)
        public float GyroDps;        // magnitud estimada, grados/segundo
        public bool AxisReady;
    }

    public sealed class BiofitRunnerMovementCore
    {
        // Defaults EXPLORATORIOS para replay, NO umbrales biomecánicos aprobados.
        // Solo se permite 0.12g como piso BMD ya definido por DASH.
        public const float BilateralUpFloorG = 0.12f;
        public const double PairWindowSeconds = 0.180;
        public const double PairCooldownSeconds = 0.900;
        public const double SameFootRefractorySeconds = 0.320;
        public const byte LeftFoot = 1, RightFoot = 2;

        public const int BmdAlignThreshold = 1;
        public const int BmdSupervisedRearm = 2;
        public const int BmdAdaptiveGravity = 4;
        public const int BmdRunnerRequestedMask = 7; // 1 | 2 | 4; sin Lift TX (=8)

        // Hipótesis a calibrar con CSV/TRACE de tobillos y video etiquetado.
        public float LateralLeaderG = 0.18f;
        public float LateralFollowerG = 0.10f;
        public float RearwardLungeG = 0.20f;
        public float StepVerticalG = 0.11f;
        public double QuietDwellSeconds = 0.20;
        public double FollowerTimeoutSeconds = 2.00;
        public double StepTimeoutSeconds = 1.55;
        public double MaxSampleAgeSeconds = 0.35;

        public event Action<MotionAction> ActionEmitted;
        public event Action<string> Diagnostic;

        private sealed class FootState
        {
            public double Time = double.NegativeInfinity;
            public float X, Y, Z, Gyro;
            public bool Quiet, StepHigh, SideHigh, BackHigh;
            public double LastStep = double.NegativeInfinity;
            public double LastUp = double.NegativeInfinity;
            public double PendingUp = double.NegativeInfinity;
            public bool ReturnForward;
        }
        private readonly FootState left = new FootState();
        private readonly FootState right = new FootState();

        private enum SidePhase { Armed, AwaitFollower, AwaitQuiet, Locked }
        private SidePhase side = SidePhase.Armed;
        private byte sideLeader;
        private double sideStarted, bothQuietSince = double.NaN;
        private bool slideLocked;
        private byte slideFoot;
        private double slideQuietSince = double.NaN;

        private byte lastStepFoot;
        private double lastStepTime = double.NegativeInfinity;
        private int alternatingCount;
        private double lastGaitEvidence = double.NegativeInfinity;
        private double lastJump = double.NegativeInfinity;
        private bool advancing;

        public bool Advancing { get { return advancing; } }
        public bool WaitingForLateralFollower { get { return side == SidePhase.AwaitFollower; } }
        public int AlternatingCount { get { return alternatingCount; } }

        private static bool Finite(double x) { return !double.IsNaN(x) && !double.IsInfinity(x); }
        private static bool Finite(float x) { return !float.IsNaN(x) && !float.IsInfinity(x); }
        private void Fire(MotionAction action)
        {
            Action<MotionAction> callback = ActionEmitted;
            if (callback != null) callback(action);
        }
        private void Note(string message)
        {
            Action<string> callback = Diagnostic;
            if (callback != null) callback(message);
        }
        private FootState Foot(byte id) { return id == LeftFoot ? left : right; }
        private FootState Other(byte id) { return id == LeftFoot ? right : left; }

        public void Reset()
        {
            // En desconexión/reinicio nunca conservar un movimiento "avance ON".
            SetAdvancing(false);
            ResetFoot(left);
            ResetFoot(right);
            side = SidePhase.Armed;
            slideLocked = false;
            sideLeader = slideFoot = 0;
            bothQuietSince = slideQuietSince = double.NaN;
            lastStepFoot = 0;
            lastStepTime = lastGaitEvidence = lastJump = double.NegativeInfinity;
            alternatingCount = 0;
        }
        private static void ResetFoot(FootState f)
        {
            f.Time = f.LastStep = f.LastUp = f.PendingUp = double.NegativeInfinity;
            f.X = f.Y = f.Z = f.Gyro = 0f;
            f.Quiet = f.StepHigh = f.SideHigh = f.BackHigh = f.ReturnForward = false;
        }
        private void SetAdvancing(bool value)
        {
            if (advancing == value) return;
            advancing = value;
            Fire(value ? MotionAction.AdvanceOn : MotionAction.AdvanceOff);
        }
        private void CancelGait()
        {
            SetAdvancing(false);
            alternatingCount = 0;
            lastStepFoot = 0;
            lastStepTime = lastGaitEvidence = double.NegativeInfinity;
        }
        private bool Fresh(FootState f, double now)
        {
            return Finite(f.Time) && now >= f.Time && now - f.Time <= MaxSampleAgeSeconds;
        }
        private bool BothQuiet(double now)
        {
            return Fresh(left, now) && Fresh(right, now) && left.Quiet && right.Quiet;
        }
        private static bool Quiet(AnkleAxes a)
        {
            return Math.Abs(a.ForwardG) < 0.055f &&
                   Math.Abs(a.LeftG) < 0.055f &&
                   Math.Abs(a.UpG) < 0.070f && a.GyroDps < 14f;
        }
        private static bool SideDominant(AnkleAxes a, float threshold, int sign)
        {
            float magnitude = sign * a.LeftG;
            return magnitude >= threshold &&
                   magnitude >= Math.Abs(a.ForwardG) * 1.25f &&
                   magnitude >= Math.Abs(a.UpG) * 0.70f;
        }
        private static bool BackDominant(AnkleAxes a, float threshold)
        {
            return -a.ForwardG >= threshold &&
                   -a.ForwardG >= Math.Abs(a.LeftG) * 1.35f &&
                   -a.ForwardG >= Math.Abs(a.UpG) * 0.80f;
        }

        public bool FeedAxes(AnkleAxes a)
        {
            if ((a.Foot != LeftFoot && a.Foot != RightFoot) || !Finite(a.Time) ||
                !Finite(a.ForwardG) || !Finite(a.LeftG) || !Finite(a.UpG) ||
                !Finite(a.GyroDps) || a.GyroDps < 0f)
                return false;
            FootState f = Foot(a.Foot);
            if (a.Time <= f.Time) return false; // duplicado / inversión de orden por pie
            if (!a.AxisReady)
            {
                Reset();
                Note("AXIS_NO_CALIBRADO: locomoción y gestos bloqueados");
                return false;
            }
            f.Time = a.Time;
            f.X = a.ForwardG; f.Y = a.LeftG; f.Z = a.UpG; f.Gyro = a.GyroDps;
            f.Quiet = Quiet(a);

            // Iniciar cambio lateral: comando INMEDIATO con el pie líder.
            // 1 = izquierdo hacia +Y, 2 = derecho hacia -Y.
            int leaderSign = a.Foot == LeftFoot ? 1 : -1;
            bool leaderPulse = SideDominant(a, LateralLeaderG, leaderSign);
            if (side == SidePhase.Armed && !slideLocked &&
                leaderPulse && !f.SideHigh && a.Time - lastJump > 0.70)
            {
                side = SidePhase.AwaitFollower;
                sideLeader = a.Foot;
                sideStarted = a.Time;
                bothQuietSince = double.NaN;
                CancelGait();
                Fire(a.Foot == LeftFoot ? MotionAction.Left : MotionAction.Right);
                Note("LATERAL_DISPARADO_PIE_LIDER; pendiente pie acompañante");
            }
            f.SideHigh = leaderPulse;

            // El segundo pie NO produce otro comando lateral; SOLO rearma.
            if (side == SidePhase.AwaitFollower)
            {
                int sign = sideLeader == LeftFoot ? 1 : -1;
                if (a.Foot != sideLeader && SideDominant(a, LateralFollowerG, sign))
                {
                    side = SidePhase.AwaitQuiet;
                    bothQuietSince = double.NaN;
                    Note("LATERAL_ACOMPANANTE_DETECTADO");
                }
                else if (a.Time - sideStarted > FollowerTimeoutSeconds)
                {
                    side = SidePhase.Locked; // no inventar pies juntos por timeout
                    Note("LATERAL_SIN_ACOMPANANTE: bloqueo hasta Reset/calibración");
                }
            }
            if (side == SidePhase.AwaitQuiet)
            {
                if (BothQuiet(a.Time))
                {
                    if (double.IsNaN(bothQuietSince)) bothQuietSince = a.Time;
                    else if (a.Time - bothQuietSince >= QuietDwellSeconds)
                    {
                        side = SidePhase.Armed;
                        sideLeader = 0;
                        bothQuietSince = double.NaN;
                        Note("LATERAL_REARMADO_POR_AMBOS_QUIETOS");
                    }
                }
                else bothQuietSince = double.NaN;
            }

            // Estocada atrás: disparo con -X de UN pie; el otro quieto.
            bool backPulse = BackDominant(a, RearwardLungeG);
            if (!slideLocked && side == SidePhase.Armed && !f.BackHigh &&
                backPulse && Fresh(Other(a.Foot), a.Time) && Other(a.Foot).Quiet &&
                a.Time - lastJump > 0.70)
            {
                slideLocked = true;
                slideFoot = a.Foot;
                f.ReturnForward = false;
                slideQuietSince = double.NaN;
                CancelGait();
                Fire(MotionAction.Slide);
                Note("SLIDE_ESTOCADA_ATRAS_PIE_" + a.Foot);
            }
            f.BackHigh = backPulse;
            if (slideLocked)
            {
                // Para permitir nueva estocada, exigir retorno opuesto y
                // quietud bilateral. No inferir posición/centímetros.
                if (a.Foot == slideFoot && a.ForwardG >= 0.08f)
                    f.ReturnForward = true;
                if (Foot(slideFoot).ReturnForward && BothQuiet(a.Time))
                {
                    if (double.IsNaN(slideQuietSince)) slideQuietSince = a.Time;
                    else if (a.Time - slideQuietSince >= QuietDwellSeconds)
                    {
                        slideLocked = false;
                        slideFoot = 0;
                        slideQuietSince = double.NaN;
                        Note("SLIDE_REARMADO");
                    }
                }
                else slideQuietSince = double.NaN;
            }

            // Paso vertical: evento individual con histéresis; alternativa
            // entre tobillos y ventana temporal. No convierte la cadencia
            // en velocidad, ni pretende distinguir caminar de correr.
            bool high = a.UpG >= StepVerticalG;
            if (f.StepHigh && a.UpG < StepVerticalG * 0.35f)
                f.StepHigh = false;
            bool step = high && !f.StepHigh &&
                        a.Time - f.LastStep >= 0.22;
            if (step)
            {
                f.StepHigh = true;
                f.LastStep = a.Time;
                if (side == SidePhase.Armed && !slideLocked &&
                    a.Time - lastJump > 0.70)
                    AcceptStep(a.Foot, a.Time);
            }
            return true;
        }

        private void AcceptStep(byte foot, double now)
        {
            double gap = now - lastStepTime;
            if (foot != lastStepFoot && lastStepFoot != 0 &&
                gap >= 0.18 && gap <= StepTimeoutSeconds)
                alternatingCount++;
            else
                alternatingCount = 1;

            lastStepFoot = foot;
            lastStepTime = now;
            if (alternatingCount >= 4)
            {
                lastGaitEvidence = now;
                SetAdvancing(true);
            }
        }

        // Firmware evento tipo3: UP_IMPULSE. Un UP no es un salto por sí solo.
        public bool FeedUp(byte foot, double alignedSeconds, float verticalG)
        {
            if ((foot != LeftFoot && foot != RightFoot) ||
                !Finite(alignedSeconds) || !Finite(verticalG) ||
                verticalG < BilateralUpFloorG)
                return false;
            if (side != SidePhase.Armed || slideLocked) return false;
            FootState f = Foot(foot);
            FootState other = Other(foot);
            if (alignedSeconds - f.LastUp < SameFootRefractorySeconds)
                return false;
            f.LastUp = alignedSeconds;

            // Se permite cada par solo si ambas señales superan el piso,
            // y sus relojes ya están alineados ANTES de llegar a esta capa.
            if (Finite(other.PendingUp) &&
                Math.Abs(alignedSeconds - other.PendingUp) <= PairWindowSeconds)
            {
                double pairTime = Math.Max(alignedSeconds, other.PendingUp);
                f.PendingUp = other.PendingUp = double.NegativeInfinity;
                if (pairTime - lastJump < PairCooldownSeconds)
                    return false;
                lastJump = pairTime;
                CancelGait();
                Fire(MotionAction.Jump);
                return true;
            }
            f.PendingUp = alignedSeconds;
            return false;
        }

        public void Tick(double now)
        {
            if (!Finite(now)) return;
            // Sin datos frescos o sin alternancia válida, FRENAR.
            if (advancing &&
                (now - lastGaitEvidence > StepTimeoutSeconds ||
                 !Fresh(left, now) || !Fresh(right, now) ||
                 side != SidePhase.Armed || slideLocked))
                CancelGait();
        }
    }
}

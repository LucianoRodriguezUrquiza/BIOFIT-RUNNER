import pathlib
import unittest
ROOT=pathlib.Path(__file__).resolve().parents[1]
D=ROOT/"Assets/BIOFIT-RUNNER/Scripts/Motion"
NATIVE=(ROOT/"tools/native/BiofitRunnerNativeMotion.cs.txt").read_text(encoding="utf-8")
PATCH=(ROOT/"tools/Aplicar-ControlCorporalR04.ps1").read_text(encoding="utf-8")
BLE=(D/"BiofitRunnerBleDiagnostic.cs").read_text(encoding="utf-8")
UI=(D/"BiofitRunnerBleSettingsUi.cs").read_text(encoding="utf-8")
CORE=(D/"BiofitRunnerMovementCore.cs").read_text(encoding="utf-8")
BUILD=(ROOT/"Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs").read_text(encoding="utf-8")
class R04Contracts(unittest.TestCase):
    def test_default_body_and_fail_closed(self):
        self.assertIn("body=true",NATIVE)
        self.assertIn("Playing(owner)&&session&&advance",NATIVE)
        self.assertIn("if(!session)advance=false",NATIVE)
        self.assertIn("native?.SetSession(false)",BLE)
    def test_real_dispatch(self):
        self.assertIn("native.Dispatch(action,nativeEpoch)",BLE)
        self.assertIn("BiofitDispatchGesture(command)",NATIVE)
        for s in ("ChangeLane(action","Jump(); return m_Jumping","Slide(); return m_Sliding"):
            self.assertIn(s,PATCH)
    def test_fixed_speed_and_stationary_actions(self):
        self.assertIn("BIOFIT_R04 WORLD_GATE",PATCH)
        self.assertIn("m_Speed = minSpeed",PATCH)
        self.assertIn("!m_IsTutorial && !BiofitRunnerNativeMotion.BodyMode",PATCH)
        self.assertIn("Time.time-start",NATIVE)
    def test_run_and_classic(self):
        for s in ("BeginRun(this)","StartRun(this)","StopRun(this)","EndRun(this)"):
            self.assertIn(s,PATCH)
        self.assertIn("commandEpoch!=epoch",NATIVE)
        self.assertIn("if(!body)return true",NATIVE)
        self.assertIn("CONTROL: BIOFIT",UI)
    def test_local_installation_safety(self):
        self.assertIn("HashText",PATCH)
        self.assertIn("Copy-Item -LiteralPath $track -Destination $bt",PATCH)
        self.assertIn("BIOFIT_R04 WORLD_GATE",BUILD)
        self.assertIn("BIOFIT_R04 GESTURE_API",BUILD)
    def test_lateral_and_lunge(self):
        self.assertIn("SidePhase.AwaitFollower || side == SidePhase.Locked",CORE)
        self.assertIn("backPulse && Fresh(Other(a.Foot), a.Time)",CORE)
        self.assertNotIn("&& Other(a.Foot).Quiet",CORE)
if __name__=="__main__": unittest.main()

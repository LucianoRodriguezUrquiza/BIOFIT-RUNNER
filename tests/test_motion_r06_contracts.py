import pathlib
import unittest
ROOT=pathlib.Path(__file__).resolve().parents[1]
D=ROOT/"Assets/BIOFIT-RUNNER/Scripts/Motion"
CORE=(D/"BiofitRunnerMovementCoreR06.cs").read_text(encoding="utf-8")
RELAY=(D/"BiofitRunnerMotionRelay.cs").read_text(encoding="utf-8")
BLE=(D/"BiofitRunnerBleDiagnostic.cs").read_text(encoding="utf-8")
UI=(D/"BiofitRunnerBleSettingsUi.cs").read_text(encoding="utf-8")
class R06Contracts(unittest.TestCase):
    def test_real_runtime_replaced(self):
        self.assertIn("new BiofitRunnerMovementCoreR09(BiofitRunnerMovementCoreR09.Variant.KH",RELAY)
        self.assertNotIn("new BiofitRunnerMovementCore()",RELAY)
        self.assertIn("native.Dispatch(action,nativeEpoch)",BLE)
    def test_no_indefinite_latch(self):
        self.assertNotIn("slideLocked",CORE)
        self.assertNotIn("UP_BLOCKED_BY_GESTURE",CORE)
        self.assertIn("SideFallback=1.05",CORE)
        self.assertIn("SlideFallback=1.55",CORE)
        self.assertIn("R06_LATERAL_RECUPERACION_ACOTADA",CORE)
    def test_phase_and_gait(self):
        for s in ("Close(left.Weak,right.Weak,.075)","Close(left.ZNeg,right.ZNeg,.13)","steps>=3","GaitTimeout=1.15","FreshLimit=.50","StopGait()"):
            self.assertIn(s,CORE)
        self.assertNotIn("movement_label",CORE)
    def test_profiles_and_capture(self):
        self.assertIn("CanChangeMode&&!LabBusy&&!busy",BLE)
        self.assertIn("BiofitRunner.FilterR06",BLE)
        self.assertIn("R0.9.2 MOTOR=",BLE)
        self.assertIn('NativeButton("FILTROS"',UI)
        self.assertIn("owner.FilterName",UI)
    def test_no_label_reset_and_private_replay(self):
        self.assertIn("internal void LabelLab(string label){if(protocol==null)Lab.Select",BLE)
        self.assertNotIn("CAMINAR",CORE)
        self.assertIn("private static int ReplayR06Csv", (ROOT/"tests/MovementReplay/Program.cs").read_text(encoding="utf-8"))
if __name__=="__main__":unittest.main()

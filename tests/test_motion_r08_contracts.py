import pathlib
import unittest
ROOT=pathlib.Path(__file__).resolve().parents[1]
D=ROOT/"Assets/BIOFIT-RUNNER/Scripts/Motion"
CORE=(D/"BiofitRunnerMovementCoreR08.cs").read_text()
RELAY=(D/"BiofitRunnerMotionRelay.cs").read_text()
BLE=(D/"BiofitRunnerBleDiagnostic.cs").read_text()
NATIVE=(ROOT/"tools/native/BiofitRunnerNativeMotionR08.cs.txt").read_text()
MENU=(ROOT/"tools/native/BiofitRunnerPracticeNativeR081.cs.txt").read_text()
PATCH=(ROOT/"tools/Aplicar-ControlR08.ps1").read_text()
class R08(unittest.TestCase):
    def test_runtime_and_speed(self):
        self.assertIn("new BiofitRunnerMovementCoreR08()",RELAY)
        self.assertIn("GaitTimeout=2.5",CORE)
        self.assertIn("MotionAction.Run",CORE)
        self.assertIn("MotionAction.Walk",CORE)
        self.assertIn("owner.minSpeed*1.35f",NATIVE)
        self.assertIn("automatic||advance",NATIVE)
        self.assertIn("if(!automatic)fast",NATIVE)
    def test_choice(self):
        self.assertIn("menuRequest=1",MENU)
        self.assertIn("menuRequest=2",MENU)
        self.assertIn("extra.interactable=visible&&original.interactable",MENU)
        self.assertIn("extra.transform.SetSiblingIndex(run.transform.GetSiblingIndex())",MENU)
        self.assertIn("SyncPracticeVisibility()",MENU)
        self.assertIn("native.StartSelected",BLE)
        self.assertIn("CAPTURE_MODE",BLE)
        self.assertIn("LABORATORY",BLE)
    def test_safe_install(self):
        for x in ("record07","HashText","UniqueFile","Copy-Item","BIOFIT_R08 SPEED","No se aplicaron cambios"):
            self.assertIn(x,PATCH)
    def test_gesture_evidence(self):
        for x in ("JUMP_STRONG_PAIR","SIDE_BILATERAL_LEADER","SLIDE_UNILATERAL","VETO_RHYTHM","FreshLimit=.50"):
            self.assertIn(x,CORE)
        self.assertNotIn("CAMINAR",CORE)
if __name__=="__main__":unittest.main()

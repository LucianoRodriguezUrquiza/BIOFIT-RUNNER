import pathlib
import unittest

ROOT=pathlib.Path(__file__).resolve().parents[1]
CORE=(ROOT/"Assets/BIOFIT-RUNNER/Scripts/Motion/BiofitRunnerMovementCore.cs").read_text(encoding="utf-8")
DEC=(ROOT/"Assets/BIOFIT-RUNNER/Scripts/Motion/BiofitRunnerPacketDecoder.cs").read_text(encoding="utf-8")

class MotionFirstStageContracts(unittest.TestCase):
    def test_expected_foot_identity_and_axes(self):
        for s in ("LeftFoot = 1, RightFoot = 2","ForwardG","LeftG","UpG",
                  "LeftG = I16(payload, 10) / 1000f",
                  "ForwardG = I16(payload, 8) / 1000f"):
            self.assertIn(s,CORE+DEC)
    def test_bmd_mask_without_lift_fx(self):
        self.assertIn("BmdRunnerRequestedMask = 7",CORE)
        self.assertIn("BmdAlignThreshold = 1",CORE)
        self.assertIn("BmdSupervisedRearm = 2",CORE)
        self.assertIn("BmdAdaptiveGravity = 4",CORE)
    def test_lateral_not_wait_for_follow_to_fire(self):
        self.assertLess(CORE.index("Fire(a.Foot == LeftFoot ? MotionAction.Left : MotionAction.Right)"),
                        CORE.index("LATERAL_ACOMPANANTE_DETECTADO"))
        self.assertIn("SidePhase.Locked",CORE)
        self.assertIn("BothQuiet",CORE)
    def test_no_false_claim_of_integrated_ble(self):
        self.assertNotIn("using UniBLE",CORE+DEC)
        self.assertIn("TryAxes",DEC)
        self.assertIn("TryUp",DEC)

if __name__=="__main__":
    unittest.main()

import pathlib,unittest
ROOT=pathlib.Path(__file__).resolve().parents[1]
D=ROOT/"Assets/BIOFIT-RUNNER/Scripts/Motion"
class R091(unittest.TestCase):
    def test_kh_isolated(self):
        c=(D/"BiofitRunnerMovementCoreR09.cs").read_text()
        self.assertIn("KH=4",c)
        self.assertIn("Motor==Variant.KH&&slideReady&&!ownUp&&!otherUp",c)
        self.assertIn('context(wall)!="SLIDE"',c)
        self.assertIn("KH_SIDE_DEFERRED",c)
        self.assertIn("KhDeadlineAccept",c)
        self.assertIn("if(wall<deadline-1e-8)return;",c)
        self.assertIn('CancelDeferred("JUMP")',c)
        self.assertIn('CancelDeferred("STALE")',c)
    def test_five_motor_menu(self):
        u=(D/"BiofitRunnerBleSettingsUi.cs").read_text()
        r=(D/"BiofitRunnerMotionRelay.cs").read_text()
        self.assertIn('"KH ADAPTATIVO"',u)
        self.assertIn("Variant.KH,c86.Context",r)
        self.assertIn("value>4",r)
        self.assertIn('if(motor==i+1)OnAction(a)',r)
if __name__=="__main__":unittest.main()

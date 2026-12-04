import base64, hashlib, pathlib, re, unittest
ROOT=pathlib.Path(__file__).resolve().parents[1]
D=ROOT/"Assets/BIOFIT-RUNNER/Scripts/Motion"
C=(D/"BiofitRunnerC86.cs").read_text()
R=(D/"BiofitRunnerMotionRelay.cs").read_text()
M=(D/"BiofitRunnerMovementCoreR09.cs").read_text()
B=(D/"BiofitRunnerBleDiagnostic.cs").read_text()
U=(D/"BiofitRunnerBleSettingsUi.cs").read_text()
class R09(unittest.TestCase):
    def test_model_exact(self):
        b=base64.b64decode(re.search(r'PackedModel="([^"]+)"',C).group(1),validate=True)
        self.assertEqual(len(b),5552)
        self.assertEqual(hashlib.sha256(b).hexdigest(),"6a6440959043eebe0d0600e4a86a51d5c089cbbac5cbcc31ca4839ce9153524a")
    def test_variants(self):
        self.assertIn("Motor==Variant.K08",M)
        self.assertIn("deadline=wall+.120",M)
        self.assertIn("ev.Ratio>=1.05",M)
        self.assertIn("pending.RemoveAll",M)
        self.assertIn("if(motor==i)OnAction(a)",R)
        self.assertIn("historical.ActionEmitted+=a=>ActionFrom(0,a)",R)
        self.assertIn("ACTIVE_PROPOSAL",R)
        self.assertIn("NOT_DISPATCHED",R)
        self.assertIn("relay.SetParallel(true,false)",B)
        self.assertIn("NativeButton(\"ALGORITMOS\"",U)
        self.assertIn("if(!CanChangeFilter||index<0||index>4)return",B)
        self.assertIn("R0.9.2 MOTOR=",B)
if __name__=="__main__":unittest.main()

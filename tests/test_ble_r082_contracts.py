import pathlib
import unittest
ROOT=pathlib.Path(__file__).resolve().parents[1]
D=ROOT/"Assets/BIOFIT-RUNNER/Scripts/Motion"
BLE=(D/"BiofitRunnerBleDiagnostic.cs").read_text()
SESSION=(D/"BiofitRunnerBleSession.cs").read_text()
class R082(unittest.TestCase):
    def test_dash_stream_normalization(self):
        self.assertIn('Query(link,"STREAM,0","OK,STREAM,0"',BLE)
        self.assertIn('Query(link,"AXSTREAM,0","OK,AXSTREAM,0"',BLE)
    def test_independent_profile_then_axes(self):
        part=BLE.split("private async Task ConfigureOne",1)[1].split("private async Task ConfigureProfiles",1)[0]
        self.assertLess(part.index("BasicCalibrationOk"),part.index("EnsureAsync"))
        self.assertLess(part.index("EnsureAsync"),part.index("NeedsAxisRestore"))
        self.assertLess(part.index("NeedsAxisRestore"),part.index("EnableAxes"))
        self.assertNotIn("f=>f.CalibrationOk",part)
        self.assertIn('Query(link,"CAL","OK,CAL"',part)
        for cmd in ('"AXIS,RESET"','"AXIS,APPLY"','"SAVE"'):
            self.assertNotIn(cmd,part)
    def test_bilateral_loop_and_gate(self):
        self.assertIn("try{await ConfigureOne(link,token);}",BLE)
        self.assertIn("failures.Add",BLE)
        self.assertIn("BasicCalibrationOk && AnatomicalAxesOk",SESSION)
        self.assertIn("f.Profile==RequiredMask&&f.Streaming",SESSION)
        self.assertIn("ConfigurationOk(id)&&f.CalibrationOk",SESSION)
        self.assertIn("&&reconnect.Armed&&profilesConfirmed&&!AxisRestorePending(now)",BLE)
    def test_diagnostic(self):
        self.assertIn("CalibrationStatus",BLE)
        self.assertIn("XYZ NO",BLE)
        self.assertIn('f.Flags.ToString("X2")',BLE)
if __name__=="__main__":unittest.main()

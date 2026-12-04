import pathlib
import unittest

ROOT=pathlib.Path(__file__).resolve().parents[1]
D=ROOT/"Assets/BIOFIT-RUNNER/Scripts/Motion"
UI=(D/"BiofitRunnerBleSettingsUi.cs").read_text(encoding="utf-8")
BLE=(D/"BiofitRunnerBleDiagnostic.cs").read_text(encoding="utf-8")
BMD=(D/"BiofitRunnerBmdNegotiation.cs").read_text(encoding="utf-8")

class R03Contracts(unittest.TestCase):
    def test_no_floating_imgui(self):
        self.assertNotIn("OnGUI(", BLE+UI)
        self.assertNotIn("GUI.Button", BLE+UI)
    def test_native_about_replaced_not_appended(self):
        self.assertIn('FindLabel(b,"ABOUT")',UI)
        self.assertIn('FindLabel(rect,"SETTINGS")',UI)
        self.assertIn('FindLabel(rect,"DELETE DATA")',UI)
        self.assertIn('candidates.Count!=1',UI)
        self.assertIn('about.onClick=new Button.ButtonClickedEvent()',UI)
        self.assertIn('aboutLabel.text="BLE"',UI)
        self.assertIn('Instantiate(about,page.transform,false)',UI)
    def test_manual_initial_connection(self):
        self.assertNotIn('if(!Application.isEditor) Connect()',BLE)
        self.assertIn('ConnectAttempt(false)',BLE)
        self.assertIn('BUSCAR Y CONECTAR',UI)
        self.assertLess(BLE.index('RequestPermissionAsync'),BLE.index('IsAvailableAsync'))
    def test_profile_readback_and_gate(self):
        self.assertIn('D,P,7,',BMD)
        self.assertIn('p.Token==id',BMD)
        self.assertIn('p.Applied(Mask)',BMD)
        self.assertIn('connected&&!busy&&!paused&&profilesConfirmed&&session.Ready(now)',BLE)
        self.assertIn("recovery.Observe(now,valid)",BLE)
        self.assertNotIn('"SAVE"',BLE+BMD)
    def test_original_ui_restored(self):
        self.assertIn('hidden[i].SetActive(previous[i])',UI)
        self.assertIn('scene.path!=MainPath',UI)
        self.assertIn('about.onClick=originalClick',UI)

if __name__=="__main__":
    unittest.main()

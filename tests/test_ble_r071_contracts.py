import pathlib
import unittest
ROOT=pathlib.Path(__file__).resolve().parents[1]
D=ROOT/"Assets/BIOFIT-RUNNER/Scripts/Motion"
BLE=(D/"BiofitRunnerBleDiagnostic.cs").read_text()
POL=(D/"BiofitRunnerPracticeProtocol.cs").read_text()
UI=(D/"BiofitRunnerBleSettingsUi.cs").read_text()
class R071(unittest.TestCase):
    def test_no_startup_connect(self):
        self.assertNotIn("private void Start()",BLE)
        self.assertEqual(BLE.count("ConnectAttempt(false)"),2)
        self.assertIn("if(reopen&&reconnect.Wanted&&!paused&&!destroying)ConnectAttempt(false)",BLE)
        self.assertIn("bool reopen=connected&&reconnect.Wanted&&!Application.isEditor",BLE)
        self.assertEqual(BLE.count("reconnect.Request()"),1)
        self.assertIn("owner.Connect",UI)
    def test_auto_requires_manual_bilateral_ready(self):
        self.assertIn("Armed=>Wanted&&EverReady",POL)
        self.assertIn("if(!Wanted)return;EverReady=true",POL)
        self.assertIn("automatic&&!reconnect.Armed",BLE)
        self.assertIn("connected&&!busy&&!paused&&reconnect.Armed",BLE)
        self.assertNotIn("WATCHDOG_GATE_STALE",BLE)
        self.assertIn("session.TransportFault(now)",BLE)
        self.assertIn("reconnect.Take(now)",BLE)
    def test_initial_config_failure_keeps_gatt(self):
        self.assertIn("if(automatic&&!profilesConfirmed)throw",BLE)
        self.assertIn('if(!profilesConfirmed){status+=" | APLICAR BMD7"',BLE)
        self.assertIn('if(!connected||!reconnect.Wanted){status="Primero BUSCAR Y CONECTAR";return;}',BLE)
    def test_permissions_and_diagnostics(self):
        self.assertIn("if(!automatic&&!await adapter.RequestPermissionAsync",BLE)
        self.assertIn("while(paused)await Task.Delay(100,permission.Token)",BLE)
        for stage in ("PERMISOS","ESPERA_RESUME","BLUETOOTH","GATT_IZQ","GATT_DER","CAL_BMD","ESPERA_AXES_RELOJ"):
            self.assertIn(stage,BLE)
        self.assertIn("AUTO OFF",BLE)
    def test_manual_disconnect_and_mac_change_revoke(self):
        self.assertIn("Cancel(){Wanted=false;EverReady=false",POL)
        self.assertIn("Request(){Wanted=true;EverReady=false",POL)
        self.assertIn("reconnect.Cancel(); // a changed identity",BLE)
if __name__=="__main__":unittest.main()

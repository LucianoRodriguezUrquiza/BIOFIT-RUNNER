import pathlib
import unittest

ROOT=pathlib.Path(__file__).resolve().parents[1]
D=ROOT/"Assets/BIOFIT-RUNNER/Scripts/Motion"
LAB=(D/"BiofitRunnerLabCapture.cs").read_text(encoding="utf-8")
BLE=(D/"BiofitRunnerBleDiagnostic.cs").read_text(encoding="utf-8")
UI=(D/"BiofitRunnerBleSettingsUi.cs").read_text(encoding="utf-8")
CORE=(D/"BiofitRunnerMovementCore.cs").read_text(encoding="utf-8")
JAVA=(ROOT/"Assets/BIOFIT-RUNNER/AndroidPlugins/BiofitRunnerExportBridge.java").read_text(encoding="utf-8")

class LabR05Contracts(unittest.TestCase):
    def test_label_set(self):
        for x in ("CAMINAR","TROTAR","LATERAL_IZQUIERDO","LATERAL_DERECHO","ESTOCADA_IZQUIERDA","ESTOCADA_DERECHA","SALTO","REPOSO"):
            self.assertIn('"'+x+'"',LAB)
        self.assertNotIn('"CORRER"',LAB)
        self.assertIn('label==value?"SIN_ETIQUETA":value',LAB)
    def test_ui_native_and_continuous(self):
        self.assertIn('Instantiate(about,source.parent,false)',UI)
        self.assertIn('OpenPage(true)',UI)
        self.assertIn('owner.LabelLab(value)',UI)
        self.assertIn('labStop.interactable=rec',UI)
        self.assertIn('owner.Lab.Label',UI)
    def test_raw_before_queue_drop(self):
        self.assertLess(BLE.index('Lab.Packet("RAW_"+PacketKind(kind)'),BLE.index('Interlocked.Increment(ref queued)>512'))
        self.assertIn('BLE_QUEUE_OVERFLOW',BLE)
        self.assertIn('RELAY_QUEUE_OVERFLOW',BLE)
    def test_no_gameplay_outside_native_run_and_capture_continues(self):
        self.assertIn('if(native!=null&&native.Available&&native.RunExists&&!paused)',BLE)
        self.assertIn('LabCanStart=>!LabBusy&&!busy&&(Ready||TransportCaptureEligible)&&CanChangeMode',BLE)
        self.assertIn('TransportCaptureEligible=>selectedRate==100&&connected&&profilesConfirmed&&!paused&&session.ConfigurationOk(1)&&session.ConfigurationOk(2)',BLE)
        self.assertIn('Lab.Recording&&Ready',BLE)
        self.assertIn('if(eligible && ready && p.Kind>=3',BLE)
        self.assertIn('Ready?"LABORATORY":"TRANSPORT_START_BLOCKED"',BLE)
        self.assertNotIn('_=FinishLabTask("GAME_STARTED")',BLE)
    def test_no_label_reset(self):
        self.assertIn('internal void LabelLab(string label){if(protocol==null)Lab.Select',BLE)
        self.assertIn('UP_BLOCKED_BY_GESTURE',CORE)
        self.assertIn('StateSnapshot',CORE)
    def test_private_archive_and_android_verification(self):
        self.assertIn('FileMode.CreateNew',LAB)
        self.assertIn('f.Flush(true)',LAB)
        self.assertIn('if(!Verify(Partial))',LAB)
        self.assertIn('REC_RECOVERED',LAB)
        self.assertIn('MediaStore.MediaColumns.IS_PENDING',JAVA)
        self.assertIn('Arrays.equals(sourceHash.digest(), targetHash.digest())',JAVA)
        self.assertIn('Intent.ACTION_CREATE_DOCUMENT',JAVA)
        self.assertIn('OnBiofitRunnerExportResult',JAVA+BLE)

if __name__=="__main__": unittest.main()

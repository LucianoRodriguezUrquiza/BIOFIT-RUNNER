import pathlib
import unittest
ROOT=pathlib.Path(__file__).resolve().parents[1]
D=ROOT/"Assets/BIOFIT-RUNNER/Scripts/Motion"
BLE=(D/"BiofitRunnerBleDiagnostic.cs").read_text()
UI=(D/"BiofitRunnerBleSettingsUi.cs").read_text()
RELAY=(D/"BiofitRunnerMotionRelay.cs").read_text()
CORE=(D/"BiofitRunnerMovementCoreR06.cs").read_text()
PROTOCOL=(D/"BiofitRunnerPracticeProtocol.cs").read_text()
LAB=(D/"BiofitRunnerLabCapture.cs").read_text()
NATIVE=(ROOT/"tools/native/BiofitRunnerPracticeNative.cs.txt").read_text()
PATCH=(ROOT/"tools/Aplicar-PracticeR07.ps1").read_text()
class R07(unittest.TestCase):
    def test_practice_native_not_fake_character(self):
        self.assertIn("owner.StartGame()",NATIVE)
        self.assertIn("game.QuitToLoadout()",NATIVE)
        self.assertIn("BIOFIT_R07 NO_OBSTACLES",PATCH)
        self.assertIn("!BiofitRunnerPracticeNative.Practice && !PlayerData.instance.tutorialDone",PATCH)
        self.assertIn("BiofitR07Snapshot",PATCH)
        self.assertIn('originalText.text="PLAY"',NATIVE)
    def test_recording_survives_menu_and_loss(self):
        self.assertNotIn('if(labPage&&owner.Lab.Recording)owner.FinishLab()',UI)
        self.assertNotIn('FinishLabTask("LINK_LOST")',BLE)
        self.assertNotIn('FinishLabTask("GAME_STARTED")',BLE)
        self.assertIn("Lab.Instruction(p.Label,at,detail)",BLE)
        self.assertIn("PRACTICE_COMPLETE",BLE)
    def test_profiles_are_shadow_only(self):
        self.assertIn('shadows[i].ActionEmitted+=a=>ShadowNote',RELAY)
        self.assertIn("if(i!=(int)profile)",RELAY)
        self.assertIn('historical.ActionEmitted+=a=>ActionFrom(0,a)',RELAY)
        self.assertIn("DetailSnapshot",CORE)
        self.assertIn('if(legacyParallel)for(int i=0;i<shadows.Length;i++)',RELAY)
        self.assertIn('shadows[i].FeedAxes(sample)',RELAY)
        self.assertIn('if(motor==i)OnAction(a)',RELAY)
    def test_reconnect_gate(self):
        for token in ("reconnect.Take(now)","reconnect.Cancel()","reconnect.ConfirmHealthy(now)","WATCHDOG_TRANSPORT","BILATERAL_READY","if(automatic&&!profilesConfirmed)throw"):
            self.assertIn(token,BLE)
        self.assertIn("native?.SetSession(false)",BLE)
        self.assertIn("Interlocked.Increment(ref generation)",BLE)
        self.assertIn("session.Reset(1); session.Reset(2)",BLE)
        self.assertIn("!paused&&profilesConfirmed&&session.Ready(now)",BLE)
        self.assertIn("double packetNow=BleNow()",BLE)
        self.assertIn("session.ObserveAxes(p.Id,p.Bytes,cb,packetNow",BLE)
        self.assertNotIn("WATCHDOG_GATE_STALE",BLE)
    def test_storage_and_automatic_markers(self):
        self.assertIn("256L*1024*1024",BLE)
        self.assertIn("16L*1024*1024",BLE)
        self.assertIn("PROMPT_START",LAB)
        self.assertIn("PROMPT_END",BLE)
        self.assertIn("GAME_STATE",BLE)
        self.assertIn("Duration=300",PROTOCOL)
        self.assertIn("while(now>=Boundary)",PROTOCOL)
    def test_migration_protects_existing_files(self):
        for token in ("record04","HashText","UniqueFile","Copy-Item","No se aplicaron cambios","installed.json"):
            self.assertIn(token,PATCH)
if __name__=="__main__":unittest.main()

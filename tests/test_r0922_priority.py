import pathlib, unittest
ROOT=pathlib.Path(__file__).resolve().parents[1]
D=ROOT/"Assets/BIOFIT-RUNNER"
BLE=(D/"Scripts/Motion/BiofitRunnerBleDiagnostic.cs").read_text()
SESSION=(D/"Scripts/Motion/BiofitRunnerBleSession.cs").read_text()
JAVA=(D/"AndroidPlugins/BiofitRunnerBlePriority.java").read_text()
class R0922(unittest.TestCase):
    def test_only_100_and_existing_links(self):
        self.assertIn("if (rate != 100) return",JAVA)
        self.assertIn('getDeclaredField("connectedGatts")',JAVA)
        self.assertIn("requestConnectionPriority(BluetoothGatt.CONNECTION_PRIORITY_HIGH)",JAVA)
        self.assertNotIn("connectGatt(",JAVA)
        self.assertNotIn(".put(",JAVA)
        self.assertIn("deviceId.equalsIgnoreCase(gatt.getDevice().getAddress())",JAVA)
        self.assertIn("if(selectedRate==100)",BLE)
        self.assertIn('link.Device.Id,selectedRate',BLE)
        self.assertLess(BLE.index('RequestHighPriority(link);'),BLE.index('connectStage="CAL_BMD";await ConfigureProfiles(token)'))
    def test_preserve_freshness_and_reference(self):
        self.assertIn("MaxAge = 0.25d",SESSION)
        self.assertIn('if(now-aligned>MaxAge)return Reject(f,"SENSOR_AGE",true)',SESSION)
        self.assertIn('string filter=axesFiltered?"1":"0",reference=selectedRate>20?"1":"0";',BLE)
        self.assertIn("session.Ready(packetNow)",BLE)
        self.assertIn("session.ConfigurationOk(1)&&session.ConfigurationOk(2)",BLE)
        self.assertIn('Ready?"LABORATORY":"TRANSPORT_START_BLOCKED"',BLE)
        self.assertIn("if(eligible && ready && p.Kind>=3",BLE)
    def test_measure_not_claim_negotiation(self):
        self.assertIn("HIGH_SOLICITADO",JAVA)
        self.assertIn("HIGH_RECHAZADO",JAVA)
        self.assertIn("AxesAgeRejected",SESSION)
        self.assertIn("RefAgeRejected",SESSION)
        self.assertIn("FwNotifyMaxMs",SESSION)
        self.assertIn("AxesQueueMs",SESSION)
if __name__=="__main__":unittest.main()

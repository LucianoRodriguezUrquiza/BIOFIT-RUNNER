import pathlib, unittest, tempfile, subprocess, shutil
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
    @unittest.skipUnless(shutil.which("javac") and shutil.which("java"), "JDK unavailable")
    def test_real_bridge_with_mock_android_and_unible(self):
        # Compile the actual Java bridge against synthetic GATT/UniBLE;
        # separately CI compiles the same source against the real Android SDK.
        sources={
          "android/bluetooth/BluetoothDevice.java":"""package android.bluetooth;
              public class BluetoothDevice {
                private final String address;
                public BluetoothDevice(String address){this.address=address;}
                public String getAddress(){return address;}
              }""",
          "android/bluetooth/BluetoothGatt.java":"""package android.bluetooth;
              public class BluetoothGatt {
                public static final int CONNECTION_PRIORITY_HIGH=1;
                public int calls=0; public int priority=-1; public boolean accept=true,deny=false,fail=false;
                private final BluetoothDevice device;
                public BluetoothGatt(String address){device=new BluetoothDevice(address);}
                public BluetoothDevice getDevice(){return device;}
                public boolean requestMtu(int value){if(value!=64)throw new AssertionError();if(deny)throw new SecurityException();return accept;}
                public boolean requestConnectionPriority(int value){
                  calls++;priority=value;
                  if(deny)throw new SecurityException();
                  if(fail)throw new IllegalStateException();
                  return accept;
                }
              }""",
          "com/unible/UniBlePlugin.java":"""package com.unible;
              import java.util.HashMap; import java.util.Map; import android.bluetooth.BluetoothGatt;
              public class UniBlePlugin {
                private static final UniBlePlugin INSTANCE=new UniBlePlugin();
                private final Map<String,BluetoothGatt> connectedGatts=new HashMap<>();
                public static int gets=0;
                public static UniBlePlugin getInstance(){gets++;return INSTANCE;}
                public void add(String id,BluetoothGatt gatt){connectedGatts.put(id,gatt);}
              }""",
          "TestPriority.java":"""import com.biofit.runner.ble.BiofitRunnerBlePriority;
              import com.unible.UniBlePlugin;
              import android.bluetooth.BluetoothGatt;
              public class TestPriority {
                static void eq(Object actual,Object expected){if(!actual.equals(expected))throw new AssertionError(actual+" != "+expected);}
                public static void main(String[] args){
                  eq(BiofitRunnerBlePriority.request("left",20),"NORMAL");
                  eq(BiofitRunnerBlePriority.request("right",50),"NORMAL");
                  eq(UniBlePlugin.gets,0);
                  eq(BiofitRunnerBlePriority.request("",100),"NO_ID");
                  UniBlePlugin p=UniBlePlugin.getInstance();
                  BluetoothGatt l=new BluetoothGatt("left"),r=new BluetoothGatt("right");
                  p.add("left",l);p.add("right",r);
                  eq(BiofitRunnerBlePriority.request("left",100),"HIGH_SOLICITADO");
                  eq(l.calls,1);eq(r.calls,0);eq(l.priority,1);
                  eq(BiofitRunnerBlePriority.request("right",100),"HIGH_SOLICITADO");
                  eq(r.calls,1);
                  eq(BiofitRunnerBlePriority.requestMtu("left",100),"MTU_SOLICITADO");
                  eq(BiofitRunnerBlePriority.requestMtu("right",50),"NORMAL");
                  eq(BiofitRunnerBlePriority.request("absent",100),"GATT_NO");
                  p.add("wrong",l);
                  eq(BiofitRunnerBlePriority.request("wrong",100),"ID_NO");eq(l.calls,1);
                  l.accept=false;eq(BiofitRunnerBlePriority.request("left",100),"HIGH_RECHAZADO");
                  l.deny=true;eq(BiofitRunnerBlePriority.request("left",100),"PERMISO_NO");
                  r.fail=true;eq(BiofitRunnerBlePriority.request("right",100),"NO_DISPONIBLE_IllegalStateException");
                  System.out.println("PASS: actual bridge, mocked GATT and pinned field contract");
                }
              }"""
        }
        with tempfile.TemporaryDirectory() as work:
            root=pathlib.Path(work)
            paths=[]
            for name,source in sources.items():
                path=root/name
                path.parent.mkdir(parents=True,exist_ok=True)
                path.write_text(source,encoding="utf-8")
                paths.append(str(path))
            subprocess.run(["javac","-encoding","UTF-8","-d",work,*paths,str(D/"AndroidPlugins/BiofitRunnerBlePriority.java")],check=True,capture_output=True,text=True)
            subprocess.run(["java","-cp",work,"TestPriority"],check=True,capture_output=True,text=True)
if __name__=="__main__":unittest.main()


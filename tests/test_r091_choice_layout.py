import pathlib,re,unittest
ROOT=pathlib.Path(__file__).resolve().parents[1]
UI=(ROOT/"Assets/BIOFIT-RUNNER/Scripts/Motion/BiofitRunnerBleSettingsUi.cs").read_text(encoding="utf-8")
class ChoiceLayout(unittest.TestCase):
    def test_independent_titles(self):
        helper=UI.split("private void ChoiceButton(")[1].split("private void RefreshChoices(")[0]
        self.assertIn("inherited.enabled=false",helper)
        self.assertIn("var title=Label(name,",helper)
        self.assertIn("title.alignment=TextAnchor.MiddleCenter",helper)
        self.assertIn("title.raycastTarget=false",helper)
        self.assertIn("title.resizeTextMinSize=8",helper)
        self.assertIn("choiceTitles.Add(title)",helper)
        self.assertIn("filterButtons.Clear();choiceTitles.Clear()",UI)
        self.assertIn("RefreshChoices(owner.MotorIndex)",UI)
        self.assertIn("RefreshChoices(owner.FilterIndex,rate)",UI)
        self.assertIn("choiceTitles[i].color=active?Color.white",UI)
    def test_five_rows_nonoverlap(self):
        m=UI.split("private void BuildMotors()")[1].split("private void RefreshMotors()")[0]
        self.assertIn('{"KH ORIGINAL","KH-1 S_GUARD","KH-2 L_PASO","KH-3 AX_DIR","KH-4 LIFT_C"}',m)
        self.assertIn("0,-.20f,1,1.20f",m)
        top,step=map(float,re.search(r"float top=([.0-9]+)f-i\*([.0-9]+)f",m).groups())
        button=float(re.search(r"ChoiceButton\(names\[i\],.06f,top-([.0-9]+)f",m)[1])
        desc_bottom,desc_top=map(float,re.search(r"Label\(descriptions\[i\],.08f,top-([.0-9]+)f,.92f,top-([.0-9]+)f",m).groups())
        self.assertGreater(desc_top,button)
        self.assertGreater(desc_bottom,desc_top)
        self.assertGreater(step,desc_bottom)
        self.assertGreater(top-4*step-desc_bottom,.105)
        self.assertLess(top,.79)
if __name__=="__main__":unittest.main()

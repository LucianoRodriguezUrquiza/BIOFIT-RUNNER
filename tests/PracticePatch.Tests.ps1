$ErrorActionPreference='Stop'
$root=Join-Path ([IO.Path]::GetTempPath()) ('biofit-r07-fixture-'+[guid]::NewGuid().ToString('N'))
$script=Join-Path (Split-Path $PSScriptRoot -Parent) 'tools\Aplicar-PracticeR07.ps1'
$enc=New-Object System.Text.UTF8Encoding($false)
function Assert($ok,[string]$why){if(!$ok){throw $why}}
function Hash([string]$s){
    $sha=[Security.Cryptography.SHA256]::Create()
    try{([BitConverter]::ToString($sha.ComputeHash($enc.GetBytes($s)))).Replace('-','').ToLowerInvariant()}
    finally{$sha.Dispose()}
}
$track=@'
public class TrackManager : MonoBehaviour {
 public bool isLoaded,isTutorial,m_IsTutorial;
 public float timeToStart,worldDistance,speed;
 public CharacterInputController characterController;
 public void SpawnObstacle(TrackSegment segment) { Spawn(); }
 public void PowerupSpawnUpdate() { Spawn(); }
 public void Begin() {
  characterController.CheatInvincible(invincible);
  PlayerData.instance.StartRunMissions(this);
 }
 void Update() {
  // BIOFIT_R04 WORLD_GATE
  m_Speed = minSpeed;
  if (!BiofitRunnerNativeMotion.GateTrack(this)) return;
  if (!m_IsTutorial)
  {
   //check for next rank achieved
   int currentTarget = (PlayerData.instance.rank + 1) * 300;
   PlayerData.instance.UpdateMissions(this);
  }
 }
}
'@
$char=@'
public class CharacterInputController : MonoBehaviour {
 // BIOFIT_R04 GESTURE_API
 public bool BiofitDispatchGesture(string action)
 {
  if (!m_IsRunning || currentLife <= 0 || character == null) return false;
  switch (action) {
   case "LEFT":
   case "RIGHT":
    if (!TutorialMoveCheck(0)) return false;
    int before = m_CurrentLane;
    ChangeLane(action == "LEFT" ? -1 : 1);
    return m_CurrentLane != before;
   case "JUMP":
    if (m_Jumping || !TutorialMoveCheck(1)) return false;
    Jump(); return m_Jumping;
   case "SLIDE":
    if (m_Sliding || !TutorialMoveCheck(2)) return false;
    Slide(); return m_Sliding;
   default: return false;
  }
 }
}
'@
$load=@'
public class LoadoutState {
 public override void Tick() {
  themeSelect.gameObject.SetActive(PlayerData.instance.themes.Count > 1);
 }
 public void StartGame() { manager.SwitchState("Game"); }
 public override void Exit(AState to) {
  gs.currentModifier = m_CurrentModifier;
  if (m_PowerupToUse != Consumable.ConsumableType.NONE) {
   PlayerData.instance.Consume(m_PowerupToUse);
  }
 }
}
'@
$game=@'
public class GameState {
 public void StartGame() {
  m_IsTutorial = !PlayerData.instance.tutorialDone;
  trackManager.isTutorial = m_IsTutorial;
 }
 public override void Exit(AState to) { }
}
'@
function MakeFixture([string]$folder,[bool]$broken){
    $runtime=Join-Path $folder 'Assets\UnityTechnologies\Endless Runner\Runtime'
    $tDir=Join-Path $runtime 'Tracks';$cDir=Join-Path $runtime 'Characters';$gDir=Join-Path $runtime 'GameManager'
    $recordDir=Join-Path $folder 'Backups\BIOFIT-RUNNER\MotionR04'
    New-Item -ItemType Directory -Path $tDir,$cDir,$gDir,$recordDir -Force|Out-Null
    $t=if($broken){$track.Replace('public void SpawnObstacle(TrackSegment segment)','public void OtherSpawn(TrackSegment segment)')}else{$track}
    [IO.File]::WriteAllText((Join-Path $tDir 'TrackManager.cs'),$t,$enc)
    [IO.File]::WriteAllText((Join-Path $cDir 'CharacterInputController.cs'),$char,$enc)
    [IO.File]::WriteAllText((Join-Path $gDir 'LoadoutState.cs'),$load,$enc)
    [IO.File]::WriteAllText((Join-Path $gDir 'GameState.cs'),$game,$enc)
    [IO.File]::WriteAllText((Join-Path $tDir 'BiofitRunnerNativeMotion.cs'),'// fixture R04',$enc)
    $record=[ordered]@{Version=4;Track=(Hash $t);Character=(Hash $char);Native=(Hash '// fixture R04')}
    [IO.File]::WriteAllText((Join-Path $recordDir 'installed.json'),($record|ConvertTo-Json),$enc)
    $runtime
}
try{
    $good=Join-Path $root 'good';$r=MakeFixture $good $false
    & $script -ProjectRoot $good -Fixture
    $t=Join-Path $r 'Tracks\TrackManager.cs';$c=Join-Path $r 'Characters\CharacterInputController.cs'
    $g=Join-Path $r 'GameManager\GameState.cs';$l=Join-Path $r 'GameManager\LoadoutState.cs'
    $tt=[IO.File]::ReadAllText($t);$cc=[IO.File]::ReadAllText($c);$gg=[IO.File]::ReadAllText($g);$ll=[IO.File]::ReadAllText($l)
    Assert ($tt.Contains('BIOFIT_R07 NO_OBSTACLES') -and $tt.Contains('BIOFIT_R07 NO_POWERUPS') -and $tt.Contains('BIOFIT_R04 WORLD_GATE')) 'Track guards'
    Assert ($cc.Contains('BIOFIT_R07 SNAPSHOT') -and $cc.Contains('TUTORIAL_JUMP') -and $cc.Contains('LANE_LIMIT')) 'Character telemetry'
    Assert ($gg.Contains('BiofitRunnerPracticeNative.BeginGame(this)') -and $gg.Contains('BiofitRunnerPracticeNative.EndGame(this)')) 'Lifecycle'
    Assert ($ll.Contains('BIOFIT_R07 MENU') -and $ll.Contains('!BiofitRunnerPracticeNative.Requested')) 'Menu and inventory'
    $meta=([IO.File]::ReadAllText((Join-Path $good 'Backups\BIOFIT-RUNNER\PracticeR07\installed.json')))|ConvertFrom-Json
    Assert (([IO.File]::ReadAllText((Join-Path $meta.Backup 'Track.cs'))) -ceq $track) 'R04 backup retained'
    & $script -ProjectRoot $good -Fixture
    Assert (([IO.File]::ReadAllText($t)) -ceq $tt) 'Idempotence'
    [IO.File]::AppendAllText($l,'// edit')
    $failed=$false;try{& $script -ProjectRoot $good -Fixture}catch{$failed=$true}
    Assert $failed 'Reject changed R07 installation'
    Assert (([IO.File]::ReadAllText($l)).EndsWith('// edit')) 'Local edit not overwritten'
    $bad=Join-Path $root 'bad';$r=MakeFixture $bad $true
    $t=Join-Path $r 'Tracks\TrackManager.cs';$before=[IO.File]::ReadAllText($t)
    $failed=$false;try{& $script -ProjectRoot $bad -Fixture}catch{$failed=$true}
    Assert $failed 'Reject missing anchor'
    Assert (([IO.File]::ReadAllText($t)) -ceq $before) 'No writes on anchor failure'
    Assert (!(Test-Path (Join-Path $r 'Tracks\BiofitRunnerPracticeNative.cs'))) 'No companion on rejected patch'
    $upgrade=Join-Path (Split-Path $PSScriptRoot -Parent) 'tools\Aplicar-ControlR08.ps1'
    $new=Join-Path $root 'upgrade';$nr=MakeFixture $new $false
    & $script -ProjectRoot $new -Fixture
    & $upgrade -ProjectRoot $new -Fixture
    $nt=Join-Path $nr 'Tracks\TrackManager.cs'
    $ng=Join-Path $nr 'GameManager\GameState.cs'
    $nm=Join-Path $nr 'Tracks\BiofitRunnerNativeMotion.cs'
    Assert (([IO.File]::ReadAllText($nt)).Contains('BIOFIT_R08 SPEED')) 'R08 speed hook'
    Assert (([IO.File]::ReadAllText($ng)).Contains('BIOFIT_R08 BODY_NO_FTUE')) 'R08 bypass restrictive tutorial'
    Assert (([IO.File]::ReadAllText($nm)).Contains('BodySpeed')) 'R08 companion'
    & $upgrade -ProjectRoot $new -Fixture
    $menu=Join-Path (Split-Path $PSScriptRoot -Parent) 'tools\Aplicar-MenuR081.ps1'
    & $menu -ProjectRoot $new -Fixture
    $np=Join-Path $nr 'Tracks\BiofitRunnerPracticeNative.cs'
    Assert (([IO.File]::ReadAllText($np)).Contains('MENU_LAYER')) 'R081 menu fix'
    & $menu -ProjectRoot $new -Fixture
    & $upgrade -ProjectRoot $new -Fixture
    [IO.File]::AppendAllText($ng,'// local edit')
    $failed=$false;try{& $upgrade -ProjectRoot $new -Fixture}catch{$failed=$true}
    Assert $failed 'R08 refuses local edits'
    Write-Host 'R0.7/R0.8 practice migration synthetic tests OK'
}finally{if(Test-Path $root){Remove-Item -LiteralPath $root -Recurse -Force}}

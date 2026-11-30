# R0.7: local upgrade of a verified R0.4 installation. No vendor code in Git.
param([string]$ProjectRoot=(Split-Path $PSScriptRoot -Parent),[switch]$Fixture)
$ErrorActionPreference='Stop'
$root=[IO.Path]::GetFullPath($ProjectRoot)
if(!$Fixture){
    if((git -C $root branch --show-current) -ne 'biofit-runner-movimiento'){throw 'Rama incorrecta.'}
    if(Get-Process Unity -ErrorAction SilentlyContinue){throw 'Cerra Unity antes de aplicar R0.7.'}
}
$runtime=Join-Path $root 'Assets\UnityTechnologies\Endless Runner\Runtime'
$record04=Join-Path $root 'Backups\BIOFIT-RUNNER\MotionR04\installed.json'
$record=Join-Path $root 'Backups\BIOFIT-RUNNER\PracticeR07\installed.json'
$encoding=New-Object System.Text.UTF8Encoding($false)
$nl=[Environment]::NewLine
function ReadText([string]$p){[IO.File]::ReadAllText($p)}
function HashText([string]$s){
    $sha=[Security.Cryptography.SHA256]::Create()
    try{([BitConverter]::ToString($sha.ComputeHash($encoding.GetBytes($s)))).Replace('-','').ToLowerInvariant()}
    finally{$sha.Dispose()}
}
function UniqueFile([string]$name){
    $found=@(Get-ChildItem -LiteralPath $runtime -Recurse -File -Filter $name)
    if($found.Count -ne 1){throw "R0.7: archivo no unico: $name"}
    $found[0].FullName
}
function Once([string]$s,[string]$pattern,[string]$replacement,[string]$label){
    $rx=[regex]::new($pattern)
    if($rx.Matches($s).Count -ne 1){throw "R0.7: ancla incompatible o no unica: $label. No se aplicaron cambios."}
    $rx.Replace($s,$replacement,1)
}
function Insert([string]$s,[string]$header,[string]$code,[string]$label){
    Once $s "($header\s*\{)" ('$1'+$nl+'        '+$code+$nl) $label
}
$track=UniqueFile 'TrackManager.cs'
$character=UniqueFile 'CharacterInputController.cs'
$loadout=UniqueFile 'LoadoutState.cs'
$game=UniqueFile 'GameState.cs'
$native04=UniqueFile 'BiofitRunnerNativeMotion.cs'
$native=Join-Path (Split-Path $track -Parent) 'BiofitRunnerPracticeNative.cs'
$template=Join-Path $PSScriptRoot 'native\BiofitRunnerPracticeNative.cs.txt'
$paths=[ordered]@{Track=$track;Character=$character;Loadout=$loadout;Game=$game;Native=$native}
$n=ReadText $template
if(Test-Path -LiteralPath $record){
    $old=(ReadText $record)|ConvertFrom-Json
    foreach($key in $paths.Keys){
        $path=$paths[$key]
        if(!(Test-Path -LiteralPath $path) -or $old.$key -ne (HashText (ReadText $path))){
            throw "R0.7: instalacion modificada ($key). No se sobrescribe."
        }
    }
    if($old.Template -ne (HashText $n) -or $old.Native04 -ne (HashText (ReadText $native04))){throw 'R0.7: plantilla/hook anterior diferente.'}
    Write-Host 'R0.7 ya instalada y verificada; no se modifico nada.'
    return
}
if(!(Test-Path -LiteralPath $record04)){throw 'Falta registro R0.4. No reinstalar ni sobrescribir; consultar.'}
$old=(ReadText $record04)|ConvertFrom-Json
$t=ReadText $track;$c=ReadText $character;$l=ReadText $loadout;$g=ReadText $game
if($old.Track -ne (HashText $t) -or $old.Character -ne (HashText $c) -or $old.Native -ne (HashText (ReadText $native04))){
    throw 'R0.4 local no coincide con su registro. Conservar archivos y consultar.'
}
if((Test-Path -LiteralPath $native) -or ($t+$c+$l+$g).Contains('BIOFIT_R07')){throw 'R0.7 no registrada: no sobrescribir.'}
# Every anchor is validated BEFORE any write.
$tt=Insert $t 'public\s+void\s+SpawnObstacle\s*\(\s*TrackSegment\s+\w+\s*\)' 'if (BiofitRunnerPracticeNative.Practice) return; // BIOFIT_R07 NO_OBSTACLES' 'Track.SpawnObstacle'
$tt=Insert $tt 'public\s+void\s+PowerupSpawnUpdate\s*\(\s*\)' 'if (BiofitRunnerPracticeNative.Practice) return; // BIOFIT_R07 NO_POWERUPS' 'Track.PowerupSpawnUpdate'
$tt=Once $tt 'PlayerData\.instance\.StartRunMissions\s*\(\s*this\s*\)\s*;' 'if (!BiofitRunnerPracticeNative.Practice) PlayerData.instance.StartRunMissions(this); // BIOFIT_R07' 'Track.mission start'
$tt=Once $tt '(?s)if\s*\(\s*!m_IsTutorial\s*\)(\s*\{\s*(?://[^\r\n]*[\r\n]+\s*)?int\s+currentTarget\s*=\s*\(PlayerData\.instance\.rank)' 'if (!m_IsTutorial && !BiofitRunnerPracticeNative.Practice)$1' 'Track.rank and missions'
$tt=Once $tt 'characterController\.CheatInvincible\s*\(\s*invincible\s*\)\s*;' 'characterController.CheatInvincible(invincible || BiofitRunnerPracticeNative.Practice); // BIOFIT_R07' 'Track.practice invincibility'
$cc=Once $c '(?m)(^[ \t]*public\s+bool\s+BiofitDispatchGesture\s*\(\s*string\s+action\s*\))' ('    // BIOFIT_R07 SNAPSHOT'+$nl+'    private string biofitR07Reason = "NONE";'+$nl+'    public string BiofitR07Snapshot() => "lane="+m_CurrentLane+"|jump="+m_Jumping+"|slide="+m_Sliding+"|running="+m_IsRunning+"|life="+currentLife+"|reason="+biofitR07Reason;'+$nl+'$1') 'Character snapshot'
$cc=Once $cc 'if\s*\(\s*!m_IsRunning\s*\|\|\s*currentLife\s*<=\s*0\s*\|\|\s*character\s*==\s*null\s*\)\s*return false;' 'biofitR07Reason = "UNKNOWN"; if (!m_IsRunning || currentLife <= 0 || character == null) { biofitR07Reason = "NOT_RUNNING_OR_LIFE"; return false; }' 'Character readiness reason'
$cc=Once $cc 'if\s*\(\s*!TutorialMoveCheck\(0\)\s*\)\s*return false;' 'if (!TutorialMoveCheck(0)) { biofitR07Reason = "TUTORIAL_LATERAL"; return false; }' 'Character lateral tutorial'
$cc=Once $cc 'return m_CurrentLane != before;' 'biofitR07Reason = m_CurrentLane != before ? "ACCEPTED" : "LANE_LIMIT"; return m_CurrentLane != before;' 'Character lane reason'
$cc=Once $cc 'if\s*\(\s*m_Jumping\s*\|\|\s*!TutorialMoveCheck\(1\)\s*\)\s*return false;' 'if (m_Jumping) { biofitR07Reason = "ALREADY_JUMPING"; return false; } if (!TutorialMoveCheck(1)) { biofitR07Reason = "TUTORIAL_JUMP"; return false; }' 'Character jump reason'
$cc=Once $cc 'Jump\(\); return m_Jumping;' 'Jump(); biofitR07Reason = m_Jumping ? "ACCEPTED" : "NATIVE_JUMP_REJECTED"; return m_Jumping;' 'Character jump result'
$cc=Once $cc 'if\s*\(\s*m_Sliding\s*\|\|\s*!TutorialMoveCheck\(2\)\s*\)\s*return false;' 'if (m_Sliding) { biofitR07Reason = "ALREADY_SLIDING"; return false; } if (!TutorialMoveCheck(2)) { biofitR07Reason = "TUTORIAL_SLIDE"; return false; }' 'Character slide reason'
$cc=Once $cc 'Slide\(\); return m_Sliding;' 'Slide(); biofitR07Reason = m_Sliding ? "ACCEPTED" : "NATIVE_SLIDE_REJECTED"; return m_Sliding;' 'Character slide result'
$ll=Once $l '(themeSelect\.gameObject\.SetActive\s*\(\s*PlayerData\.instance\.themes\.Count\s*>\s*1\s*\)\s*;)' ('$1'+$nl+'        BiofitRunnerPracticeNative.BindMenu(this, runButton, tutorialBlocker, tutorialPrompt); // BIOFIT_R07 MENU') 'Loadout.Tick'
$ll=Insert $ll 'public\s+void\s+StartGame\s*\(\s*\)' 'if (BiofitRunnerPracticeNative.Requested) { manager.SwitchState("Game"); return; } // BIOFIT_R07 no FTUE advancement' 'Loadout.StartGame'
$ll=Once $ll 'gs\.currentModifier\s*=\s*m_CurrentModifier\s*;' 'gs.currentModifier = BiofitRunnerPracticeNative.Requested ? new Modifier() : m_CurrentModifier; // BIOFIT_R07' 'Loadout.modifier'
$ll=Once $ll '(?s)if\s*\(\s*m_PowerupToUse\s*!=\s*Consumable\.ConsumableType\.NONE\s*\)(\s*\{\s*PlayerData\.instance\.Consume)' 'if (!BiofitRunnerPracticeNative.Requested && m_PowerupToUse != Consumable.ConsumableType.NONE)$1' 'Loadout.consume'
$gg=Insert $g 'public\s+void\s+StartGame\s*\(\s*\)' 'BiofitRunnerPracticeNative.BeginGame(this); // BIOFIT_R07 BEGIN' 'Game.StartGame'
$gg=Once $gg 'm_IsTutorial\s*=\s*!PlayerData\.instance\.tutorialDone\s*;' 'm_IsTutorial = !BiofitRunnerPracticeNative.Practice && !PlayerData.instance.tutorialDone; // BIOFIT_R07' 'Game.tutorial'
$gg=Once $gg 'trackManager\.isTutorial\s*=\s*m_IsTutorial\s*;' ('trackManager.isTutorial = m_IsTutorial;'+$nl+'        if (BiofitRunnerPracticeNative.Practice) { pauseButton.gameObject.SetActive(true); trackManager.newSegmentCreated = null; trackManager.currentSegementChanged = null; } // BIOFIT_R07') 'Game.tutorial reset'
$gg=Insert $gg 'public\s+override\s+void\s+Exit\s*\(\s*AState\s+\w+\s*\)' 'BiofitRunnerPracticeNative.EndGame(this); // BIOFIT_R07 END' 'Game.Exit'
# Require local declarations used by companion. Exact compile is still Unity's responsibility.
foreach($needle in @('speed','worldDistance','isTutorial','timeToStart','isLoaded','characterController')){
    if($tt -notmatch ('\b'+$needle+'\b')){throw "TrackManager no contiene $needle"}
}
$values=[ordered]@{Track=$tt;Character=$cc;Loadout=$ll;Game=$gg;Native=$n}
$folder=Join-Path (Split-Path $record -Parent) ('backup_'+(Get-Date -Format 'yyyyMMdd_HHmmss_fff'))
New-Item -ItemType Directory -Path $folder -Force|Out-Null
foreach($key in @('Track','Character','Loadout','Game')){Copy-Item -LiteralPath $paths[$key] -Destination (Join-Path $folder ($key+'.cs'))}
try{
    foreach($key in $paths.Keys){[IO.File]::WriteAllText($paths[$key],$values[$key],$encoding)}
    $meta=[ordered]@{Version=7;Template=(HashText $n);Native04=(HashText (ReadText $native04));Backup=$folder}
    foreach($key in $paths.Keys){
        $meta[$key]=HashText $values[$key]
        if($meta[$key] -ne (HashText (ReadText $paths[$key]))){throw "Verificacion posterior: $key"}
    }
    [IO.File]::WriteAllText($record,($meta|ConvertTo-Json),$encoding)
}catch{
    foreach($key in @('Track','Character','Loadout','Game')){Copy-Item -LiteralPath (Join-Path $folder ($key+'.cs')) -Destination $paths[$key] -Force}
    if(Test-Path -LiteralPath $native){Remove-Item -LiteralPath $native}
    if(Test-Path -LiteralPath $record){Remove-Item -LiteralPath $record}
    throw
}
Write-Host 'R0.7: PRACTICE INSTALADA Y VERIFICADA.'
Write-Host "Backup de R0.4: $folder"

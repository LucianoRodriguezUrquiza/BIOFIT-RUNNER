# R0.8: safe upgrade over the locally verified R0.7 integration.
param([string]$ProjectRoot=(Split-Path $PSScriptRoot -Parent),[switch]$Fixture)
$ErrorActionPreference='Stop'
$root=[IO.Path]::GetFullPath($ProjectRoot)
if(!$Fixture){
    if((git -C $root branch --show-current) -ne 'biofit-runner-movimiento'){throw 'Rama incorrecta.'}
    if(Get-Process Unity -ErrorAction SilentlyContinue){throw 'Cerra Unity antes de aplicar R0.8.'}
}
$runtime=Join-Path $root 'Assets\UnityTechnologies\Endless Runner\Runtime'
$record07=Join-Path $root 'Backups\BIOFIT-RUNNER\PracticeR07\installed.json'
$record=Join-Path $root 'Backups\BIOFIT-RUNNER\ControlR08\installed.json'
$enc=New-Object System.Text.UTF8Encoding($false)
function ReadText([string]$p){[IO.File]::ReadAllText($p)}
function HashText([string]$s){
    $sha=[Security.Cryptography.SHA256]::Create()
    try{([BitConverter]::ToString($sha.ComputeHash($enc.GetBytes($s)))).Replace('-','').ToLowerInvariant()}
    finally{$sha.Dispose()}
}
function UniqueFile([string]$name){
    $found=@(Get-ChildItem -LiteralPath $runtime -Recurse -File -Filter $name)
    if($found.Count -ne 1){throw "R0.8: archivo no unico: $name"}
    $found[0].FullName
}
function Once([string]$s,[string]$pattern,[string]$replacement,[string]$label){
    $rx=[regex]::new($pattern)
    if($rx.Matches($s).Count -ne 1){throw "R0.8: ancla incompatible: $label. No se aplicaron cambios."}
    $rx.Replace($s,$replacement,1)
}
$paths=[ordered]@{
    Track=(UniqueFile 'TrackManager.cs');Character=(UniqueFile 'CharacterInputController.cs');
    Loadout=(UniqueFile 'LoadoutState.cs');Game=(UniqueFile 'GameState.cs');
    Native=(UniqueFile 'BiofitRunnerPracticeNative.cs');Native04=(UniqueFile 'BiofitRunnerNativeMotion.cs')
}
if(Test-Path -LiteralPath $record){
    $old=(ReadText $record)|ConvertFrom-Json
    foreach($key in $paths.Keys){if($old.$key -ne (HashText (ReadText $paths[$key]))){throw "R0.8 modificada: $key. No se sobrescribe."}}
    Write-Host 'R0.8 ya instalada y verificada.'
    return
}
if(!(Test-Path -LiteralPath $record07)){throw 'Falta registro R0.7 local. No reinstalar ni forzar.'}
$old=(ReadText $record07)|ConvertFrom-Json
foreach($key in $paths.Keys){
    if($old.$key -ne (HashText (ReadText $paths[$key]))){throw "R0.7 no coincide: $key. No se sobrescribe."}
}
$t=ReadText $paths.Track;$g=ReadText $paths.Game
$tt=Once $t 'm_Speed\s*=\s*minSpeed\s*;\s*(?=if\s*\(\s*!BiofitRunnerNativeMotion\.GateTrack\(this\)\s*\))' ('m_Speed = BiofitRunnerNativeMotion.BodySpeed(this); // BIOFIT_R08 SPEED'+[Environment]::NewLine+'            ') 'Track world speed'
$gg=Once $g 'm_IsTutorial\s*=\s*!BiofitRunnerPracticeNative\.Practice\s*&&\s*!PlayerData\.instance\.tutorialDone\s*;' 'm_IsTutorial = !BiofitRunnerNativeMotion.BodyMode && !BiofitRunnerPracticeNative.Practice && !PlayerData.instance.tutorialDone; // BIOFIT_R08 BODY_NO_FTUE' 'Game body tutorial'
# The initial pause button visibility was set from the previous tutorial state.
# Keep the practice and body PLAY controls available once the new state is known.
$gg=Once $gg '(trackManager\.isTutorial\s*=\s*m_IsTutorial\s*;)' ('$1'+[Environment]::NewLine+'        if (BiofitRunnerNativeMotion.BodyMode) pauseButton.gameObject.SetActive(true); // BIOFIT_R08 PAUSE') 'Game body pause'
$values=[ordered]@{
    Track=$tt;Character=(ReadText $paths.Character);Loadout=(ReadText $paths.Loadout);Game=$gg;
    Native=(ReadText (Join-Path $PSScriptRoot 'native\BiofitRunnerPracticeNativeR08.cs.txt'));
    Native04=(ReadText (Join-Path $PSScriptRoot 'native\BiofitRunnerNativeMotionR08.cs.txt'))
}
$folder=Join-Path (Split-Path $record -Parent) ('backup_'+(Get-Date -Format 'yyyyMMdd_HHmmss_fff'))
New-Item -ItemType Directory -Path $folder -Force|Out-Null
foreach($key in $paths.Keys){Copy-Item -LiteralPath $paths[$key] -Destination (Join-Path $folder ($key+'.cs'))}
try{
    foreach($key in @('Track','Game','Native','Native04')){[IO.File]::WriteAllText($paths[$key],$values[$key],$enc)}
    $meta=[ordered]@{Version=8;Backup=$folder}
    foreach($key in $paths.Keys){
        $meta[$key]=HashText $values[$key]
        if($meta[$key] -ne (HashText (ReadText $paths[$key]))){throw "Verificacion posterior: $key"}
    }
    [IO.File]::WriteAllText($record,($meta|ConvertTo-Json),$enc)
}catch{
    foreach($key in $paths.Keys){Copy-Item -LiteralPath (Join-Path $folder ($key+'.cs')) -Destination $paths[$key] -Force}
    if(Test-Path -LiteralPath $record){Remove-Item -LiteralPath $record}
    throw
}
Write-Host 'R0.8: CONTROL Y PRACTICE INSTALADOS Y VERIFICADOS.'
Write-Host "Backup R0.7: $folder"

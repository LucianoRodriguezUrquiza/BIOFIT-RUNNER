# R0.4: install authored hooks into LOCAL Trash Dash 2.0.0 source.
# No originals or modified vendor files are committed. Stop on ambiguous anchors.
param([string]$ProjectRoot=(Split-Path $PSScriptRoot -Parent),[switch]$Fixture)
$ErrorActionPreference='Stop'
$root=[IO.Path]::GetFullPath($ProjectRoot)
if(!$Fixture){
    if((git -C $root branch --show-current) -ne 'biofit-runner-movimiento'){throw 'Rama incorrecta.'}
    if(Get-Process Unity -ErrorAction SilentlyContinue){throw 'Cierra Unity antes de aplicar R0.4.'}
}
$runtime=Join-Path $root 'Assets\UnityTechnologies\Endless Runner\Runtime'
$track=Join-Path $runtime 'Tracks\TrackManager.cs'
$character=Join-Path $runtime 'Characters\CharacterInputController.cs'
$native=Join-Path $runtime 'Tracks\BiofitRunnerNativeMotion.cs'
$template=Join-Path $PSScriptRoot 'native\BiofitRunnerNativeMotion.cs.txt'
$record=Join-Path $root 'Backups\BIOFIT-RUNNER\MotionR04\installed.json'
$encoding=New-Object System.Text.UTF8Encoding($false)
$nl=[Environment]::NewLine
function HashText([string]$s){
    $sha=[Security.Cryptography.SHA256]::Create()
    try{ return ([BitConverter]::ToString($sha.ComputeHash($encoding.GetBytes($s)))).Replace('-','').ToLowerInvariant() }
    finally{$sha.Dispose()}
}
function ReadText([string]$path){return [IO.File]::ReadAllText($path)}
function Once([string]$s,[string]$pattern,[string]$replacement,[string]$label){
    $rx=[regex]::new($pattern)
    if($rx.Matches($s).Count -ne 1){throw "R0.4: ancla no unica o incompatible: $label. No se aplicaron cambios."}
    return $rx.Replace($s,$replacement,1)
}
function AfterHeader([string]$s,[string]$header,[string]$code,[string]$label){
    return Once $s "($header\s*\{)" ('$1'+$nl+'        '+$code+$nl) $label
}
foreach($p in @($track,$character,$template)){if(!(Test-Path -LiteralPath $p -PathType Leaf)){throw "No se encontro: $p"}}
$t=ReadText $track;$c=ReadText $character;$n=ReadText $template
if(Test-Path -LiteralPath $record){
    $old=(ReadText $record)|ConvertFrom-Json
    if(!(Test-Path -LiteralPath $native) -or $old.Track -ne (HashText $t) -or $old.Character -ne (HashText $c) -or
       $old.Native -ne (HashText (ReadText $native)) -or $old.Template -ne (HashText $n)){
        throw 'R0.4 previamente instalada pero archivos cambiados. No se sobrescribe; conservar backup y consultar.'
    }
    Write-Host 'R0.4 ya instalada y verificada; no se modifico nada.'
    return
}
if((Test-Path -LiteralPath $native) -or $t.Contains('BIOFIT_R04') -or $c.Contains('BIOFIT_R04')){
    throw 'Hay una instalacion R0.4 no registrada. No se sobrescribe.'
}
if($t -notmatch '(?m)^\s*public\s+class\s+TrackManager\s*:\s*MonoBehaviour\b' -or $t -match '(?m)^\s*namespace\s+\w'){throw 'Clase TrackManager local incompatible.'}
if($c -notmatch '(?m)^\s*public\s+class\s+CharacterInputController\s*:\s*MonoBehaviour\b' -or $c -match '(?m)^\s*namespace\s+\w'){throw 'Clase CharacterInputController local incompatible.'}
foreach($needle in @('characterController','m_IsMoving','m_Speed','minSpeed','maxSpeed','isLoaded','timeToStart','worldDistance')){
    if($t -notmatch ('\b'+$needle+'\b')){throw "TrackManager sin $needle"}
}
foreach($needle in @('m_IsRunning','m_CurrentLane','m_Jumping','m_Sliding','s_MovingHash','TutorialMoveCheck','Jump','Slide','ChangeLane','currentLife')){
    if($c -notmatch ('\b'+$needle+'\b')){throw "CharacterInputController sin $needle"}
}
$tt=AfterHeader $t 'public\s+(?:System\.Collections\.)?IEnumerator\s+Begin\s*\(\s*\)' 'BiofitRunnerNativeMotion.BeginRun(this); // BIOFIT_R04 BEGIN' 'Track.Begin'
$tt=AfterHeader $tt 'public\s+void\s+End\s*\(\s*\)' 'BiofitRunnerNativeMotion.EndRun(this); // BIOFIT_R04 END' 'Track.End'
$tt=AfterHeader $tt 'public\s+void\s+StopMove\s*\(\s*\)' 'BiofitRunnerNativeMotion.StopRun(this); // BIOFIT_R04 STOP' 'Track.StopMove'
$tt=Once $tt '(?s)(public\s+void\s+StartMove\s*\(\s*bool\s+isRestart\s*=\s*true\s*\)\s*\{\s*characterController\.StartMoving\s*\(\s*\)\s*;\s*m_IsMoving\s*=\s*true\s*;\s*if\s*\(\s*isRestart\s*\)\s*(?:\{\s*)?m_Speed\s*=\s*minSpeed\s*;\s*(?:\}\s*)?)(?=\})' ('$1'+$nl+'        if (BiofitRunnerNativeMotion.BodyMode) m_Speed = minSpeed;'+$nl+'        BiofitRunnerNativeMotion.StartRun(this); // BIOFIT_R04 START'+$nl+'    ') 'Track.StartMove exact semantics'
$tt=Once $tt '(?m)(^[ \t]*if\s*\(\s*!m_IsMoving\s*\)\s*\r?\n[ \t]*return\s*;\s*)(?=float\s+scaledSpeed\s*=\s*m_Speed\s*\*\s*Time\.deltaTime\s*;)' ('$1'+$nl+'        // BIOFIT_R04 WORLD_GATE'+$nl+'        if (BiofitRunnerNativeMotion.BodyMode)'+$nl+'        {'+$nl+'            m_Speed = minSpeed;'+$nl+'            if (!BiofitRunnerNativeMotion.GateTrack(this)) return;'+$nl+'        }'+$nl+'        ') 'Track.Update distance gate'
$tt=Once $tt '(?s)if\s*\(\s*!m_IsTutorial\s*\)(\s*\{\s*if\s*\(\s*m_Speed\s*<\s*maxSpeed\s*\))' ('if (!m_IsTutorial && !BiofitRunnerNativeMotion.BodyMode)$1') 'Track.Update acceleration'
$inputPattern='(?ms)(protected\s+void\s+Update\s*\(\s*\)\s*\{\s*)(#if[^\r\n]*\r?\n.*?)(?=^[ \t]*Vector3\s+verticalTargetPosition\s*=\s*m_TargetPosition\s*;)'
$found=[regex]::Matches($c,$inputPattern)
if($found.Count -ne 1){throw 'R0.4: bloque de input original incompatible.'}
$inputBlock=$found[0].Groups[2].Value
foreach($needle in @('ChangeLane','Jump','Slide','TutorialMoveCheck','#endif')){
    if(!$inputBlock.Contains($needle)){throw "R0.4: input original sin $needle"}
}
if($inputBlock.TrimEnd() -notmatch '#endif\s*$'){throw 'R0.4: limite de input no reconocido.'}
$cc=Once $c $inputPattern ('$1'+$nl+'        // BIOFIT_R04 INPUT_GATE'+$nl+'        if (!BiofitRunnerNativeMotion.BodyMode)'+$nl+'        {'+$nl+'$2'+$nl+'        }'+$nl+'        ') 'Character.Update input gate'
foreach($name in @('Jump','Slide')){
    $cc=Once $cc ("m_"+$name+"Start\s*=\s*trackManager\.worldDistance\s*;") ("m_"+$name+"Start = BiofitRunnerNativeMotion.GestureStart(trackManager); // BIOFIT_R04") "$name start"
    $cc=Once $cc ("\(\s*trackManager\.worldDistance\s*-\s*m_"+$name+"Start\s*\)") ("BiofitRunnerNativeMotion.GestureDistance(trackManager, m_"+$name+"Start)") "$name progress"
}
$gesture=@'
    // BIOFIT_R04 GESTURE_API: calls original game methods and tutorial guard.
    public void BiofitSetMovingVisual(bool value)
    {
        if (character != null && character.animator)
            character.animator.SetBool(s_MovingHash, value);
    }
    public bool BiofitDispatchGesture(string action)
    {
        if (!m_IsRunning || currentLife <= 0 || character == null) return false;
        switch (action)
        {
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

'@
$cc=Once $cc '(?m)(^[ \t]*public\s+void\s+Jump\s*\(\s*\)\s*\{)' ($gesture+$nl+'$1') 'Character gesture API'
# All anchors matched. Back up original bytes before writing either file.
$folder=Join-Path (Split-Path $record -Parent) ('backup_'+(Get-Date -Format 'yyyyMMdd_HHmmss_fff'))
New-Item -ItemType Directory -Path $folder -Force | Out-Null
$bt=Join-Path $folder 'TrackManager.cs';$bc=Join-Path $folder 'CharacterInputController.cs'
Copy-Item -LiteralPath $track -Destination $bt
Copy-Item -LiteralPath $character -Destination $bc
try{
    [IO.File]::WriteAllText($track,$tt,$encoding)
    [IO.File]::WriteAllText($character,$cc,$encoding)
    [IO.File]::WriteAllText($native,$n,$encoding)
    $meta=[ordered]@{Version=4;Track=(HashText $tt);Character=(HashText $cc);Native=(HashText $n);Template=(HashText $n);Backup=$folder}
    if((HashText (ReadText $track)) -ne $meta.Track -or (HashText (ReadText $character)) -ne $meta.Character -or
       (HashText (ReadText $native)) -ne $meta.Native){throw 'Verificacion posterior fallo.'}
    [IO.File]::WriteAllText($record,($meta|ConvertTo-Json),$encoding)
}catch{
    Copy-Item -LiteralPath $bt -Destination $track -Force
    Copy-Item -LiteralPath $bc -Destination $character -Force
    if(Test-Path -LiteralPath $native){Remove-Item -LiteralPath $native}
    if(Test-Path -LiteralPath $record){Remove-Item -LiteralPath $record}
    throw
}
Write-Host 'R0.4: CONTROL CORPORAL INSTALADO.'
Write-Host "Backup de originales: $folder"
Write-Host 'Unity: modo BIOFIT por defecto; W mantenida avanza, 1/2/3/4 prueban izquierda/derecha/salto/estocada (solo Editor).'

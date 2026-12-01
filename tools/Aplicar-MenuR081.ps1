# R0.8.1: UI-only migration on an installed, verified R0.8.
param([string]$ProjectRoot=(Split-Path $PSScriptRoot -Parent),[switch]$Fixture)
$ErrorActionPreference='Stop'
$root=[IO.Path]::GetFullPath($ProjectRoot)
if(!$Fixture){
    if((git -C $root branch --show-current) -ne 'biofit-runner-movimiento'){throw 'Rama incorrecta.'}
    if(Get-Process Unity -ErrorAction SilentlyContinue){throw 'Cerra Unity antes de aplicar R0.8.1.'}
}
$runtime=Join-Path $root 'Assets\UnityTechnologies\Endless Runner\Runtime'
$record=Join-Path $root 'Backups\BIOFIT-RUNNER\ControlR08\installed.json'
$enc=New-Object System.Text.UTF8Encoding($false)
function HashText([string]$s){
    $sha=[Security.Cryptography.SHA256]::Create()
    try{([BitConverter]::ToString($sha.ComputeHash($enc.GetBytes($s)))).Replace('-','').ToLowerInvariant()}
    finally{$sha.Dispose()}
}
if(!(Test-Path -LiteralPath $record)){throw 'Falta instalacion R0.8 verificada.'}
$oldJson=[IO.File]::ReadAllText($record);$old=$oldJson|ConvertFrom-Json
$paths=[ordered]@{Track='TrackManager.cs';Character='CharacterInputController.cs';Loadout='LoadoutState.cs';Game='GameState.cs';Native='BiofitRunnerPracticeNative.cs';Native04='BiofitRunnerNativeMotion.cs'}
foreach($key in @($paths.Keys)){
    $found=@(Get-ChildItem -LiteralPath $runtime -Recurse -File -Filter $paths[$key])
    if($found.Count -ne 1){throw "Archivo no unico: $key"}
    $paths[$key]=$found[0].FullName
    if($old.$key -ne (HashText ([IO.File]::ReadAllText($paths[$key])))){throw "Instalacion local modificada: $key. No se sobrescribe."}
}
$new=[IO.File]::ReadAllText((Join-Path $PSScriptRoot 'native\BiofitRunnerPracticeNativeR081.cs.txt'))
$prev=[IO.File]::ReadAllText($paths.Native)
if($prev -ceq $new){Write-Host 'R0.8.1 MENU ya instalado y verificado.';return}
$original=[IO.File]::ReadAllText((Join-Path $PSScriptRoot 'native\BiofitRunnerPracticeNativeR08.cs.txt'))
if((HashText $prev) -ne (HashText $original)){throw 'Plantilla local no corresponde a R0.8. No se sobrescribe.'}
$folder=Join-Path $root ('Backups\BIOFIT-RUNNER\MenuR081\backup_'+(Get-Date -Format 'yyyyMMdd_HHmmss_fff'))
New-Item -ItemType Directory -Path $folder -Force|Out-Null
Copy-Item -LiteralPath $paths.Native -Destination (Join-Path $folder 'Native.cs')
Copy-Item -LiteralPath $record -Destination (Join-Path $folder 'installed.json')
try{
    [IO.File]::WriteAllText($paths.Native,$new,$enc)
    if((HashText ([IO.File]::ReadAllText($paths.Native))) -ne (HashText $new)){throw 'Verificacion posterior fallo.'}
    $old.Native=HashText $new
    $old|Add-Member -NotePropertyName MenuVersion -NotePropertyValue '0.8.1' -Force
    [IO.File]::WriteAllText($record,($old|ConvertTo-Json),$enc)
}catch{
    Copy-Item -LiteralPath (Join-Path $folder 'Native.cs') -Destination $paths.Native -Force
    Copy-Item -LiteralPath (Join-Path $folder 'installed.json') -Destination $record -Force
    throw
}
Write-Host 'R0.8.1: MENU PRACTICE CORREGIDO Y VERIFICADO.'

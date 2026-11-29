# Install the exact UniBLE dependency used by DASH; do not overwrite other packages.
# Run with Unity closed, from the one existing repository.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$manifest = Join-Path $root 'Packages\manifest.json'
if (!(Test-Path -LiteralPath $manifest -PathType Leaf)) { throw 'No existe Packages/manifest.json local.' }
if ((git -C $root branch --show-current) -ne 'biofit-runner-movimiento') { throw 'Rama incorrecta.' }
if (Get-Process Unity -ErrorAction SilentlyContinue) { throw 'Cierra Unity antes de continuar.' }
$name = 'com.github.yoshidan.unible'
$version = 'https://github.com/yoshidan/UniBLE.git?path=Assets/UniBLE#v0.1.1'
$original = [IO.File]::ReadAllText($manifest)
$json = $original | ConvertFrom-Json
if ($null -eq $json.dependencies) { throw 'Manifest sin dependencies.' }
$existing = $json.dependencies.PSObject.Properties[$name]
if ($null -ne $existing -and $existing.Value -ne $version) { throw 'Hay una version distinta de UniBLE; no se reemplaza.' }
if ($null -eq $existing) {
    $backup = Join-Path $root ('Backups\BIOFIT-RUNNER\BLE\manifest_' + (Get-Date -Format 'yyyyMMdd_HHmmss_fff') + '.json')
    New-Item -ItemType Directory -Path (Split-Path $backup) -Force | Out-Null
    Copy-Item -LiteralPath $manifest -Destination $backup
    $json.dependencies | Add-Member -MemberType NoteProperty -Name $name -Value $version
    $updated = $json | ConvertTo-Json -Depth 100
    $checked = $updated | ConvertFrom-Json
    if ($checked.dependencies.PSObject.Properties[$name].Value -ne $version) { throw 'Verificacion JSON fallida.' }
    $temp = $manifest + '.biofit.tmp'
    [IO.File]::WriteAllText($temp,$updated + [Environment]::NewLine,(New-Object System.Text.UTF8Encoding($false)))
    [IO.File]::Replace($temp,$manifest,($backup + '.replace.bak'))
    Write-Host "UniBLE agregado. Backup: $backup"
} else { Write-Host 'UniBLE ya configurado; sin cambios.' }
# Read-only inspection of the local original controller. Never upload its source to Git.
$asset = Join-Path $root 'Assets\UnityTechnologies\Endless Runner'
Write-Host '=== API LOCAL TRASH DASH (solo lectura) ==='
if (Test-Path -LiteralPath $asset) {
    $files = Get-ChildItem -LiteralPath $asset -Recurse -File -Filter '*.cs' |
      Where-Object { $_.Name -in @('TrackManager.cs','CharacterInputController.cs','CharacterController.cs','GameState.cs') }
    foreach ($file in $files) {
        Write-Host ('--- ' + $file.FullName.Substring($root.Length+1) + ' ---')
        Select-String -LiteralPath $file.FullName -Pattern '^\s*(?:(?:public|private|protected|internal|static|virtual|override|async|readonly)\s+)*(?:[\w.<>,\[\]?]+\s+)+\w*(speed|lane|jump|slide|start|stop|move|input|run|pause|distance|update|track|character)\w*\s*(?:\(|[=;{])' |
          ForEach-Object { Write-Host ("{0}: {1}" -f $_.LineNumber,$_.Line.Trim()) }
    }
} else { Write-Host 'No se encontro la ruta de assets original; sin modificaciones.' }
Write-Host '=== FIN API LOCAL ==='
Write-Host 'Preparacion terminada. Abre Unity Hub y espera la resolucion de paquetes.'

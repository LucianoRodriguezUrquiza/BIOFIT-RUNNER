#Requires -Version 5.1
<#
.SYNOPSIS
    Actualiza SOLO archivos propios de BIOFIT-RUNNER en el proyecto Unity local.
.DESCRIPTION
    Obtiene archivos de un commit INMUTABLE de GitHub, valida todas las rutas,
    compara hashes con el ultimo estado sincronizado y crea backups.
    Si detecta cambios locales desconocidos, ABORTA sin sobrescribirlos.
    No instala assets de Trash Dash ni ejecuta Unity.
.EXAMPLE
    & ".\tools\Actualizar-BiofitRunner.ps1" -Commit "<SHA40>" -Preview
.EXAMPLE
    & ".\tools\Actualizar-BiofitRunner.ps1" -Commit "<SHA40>"
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)]
    [ValidatePattern('^[0-9a-fA-F]{40}$')]
    [string] $Commit,

    [string] $ProjectRoot = 'C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY',

    [string[]] $Files = @(
        'Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs',
        'Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs.meta',
        'Assets/BIOFIT-RUNNER/Editor/BiofitRunnerTutorialUiPatch.cs',
        'Assets/BIOFIT-RUNNER/Editor/BiofitRunnerTutorialUiPatch.cs.meta'
    ),

    [switch] $Preview
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Stop-Sync([string] $why) {
    throw "[BIOFIT RUNNER] $why"
}
function Get-Hash([string] $path) {
    return (Get-FileHash -Algorithm SHA256 -LiteralPath $path).Hash.ToLowerInvariant()
}

$root = [System.IO.Path]::GetFullPath($ProjectRoot)
if (!(Test-Path -LiteralPath (Join-Path $root 'Assets') -PathType Container) -or
    !(Test-Path -LiteralPath (Join-Path $root 'ProjectSettings') -PathType Container)) {
    Stop-Sync "No es un proyecto Unity reconocido: $root"
}
$main = Join-Path $root 'Assets\UnityTechnologies\Endless Runner\Scenes\Main.unity'
if (!(Test-Path -LiteralPath $main -PathType Leaf)) {
    Stop-Sync "No se encontro la escena Main de Trash Dash en $root. No se cambia nada."
}
if (Get-Process -Name Unity -ErrorAction SilentlyContinue) {
    Stop-Sync 'Cerra primero el Editor Unity. No se modifica nada.'
}
if ($Files.Count -eq 0) { Stop-Sync 'Lista de archivos vacia.' }

$allowed = '^Assets/BIOFIT-RUNNER/(?:Editor|Scripts)/[A-Za-z0-9_-]+\.cs(?:\.meta)?$'
foreach ($file in $Files) {
    if ($file -cnotmatch $allowed) {
        Stop-Sync "Ruta fuera del codigo propio autorizado: $file"
    }
}
if (($Files | Select-Object -Unique).Count -ne $Files.Count) {
    Stop-Sync 'La lista contiene archivos repetidos.'
}

$stateDir = Join-Path $root 'Backups\BIOFIT-RUNNER\Updater'
$stateFile = Join-Path $stateDir 'sync-state.json'
$recorded = @{}
if (Test-Path -LiteralPath $stateFile -PathType Leaf) {
    $state = Get-Content -LiteralPath $stateFile -Raw | ConvertFrom-Json
    if ($null -ne $state.files) {
        foreach ($p in $state.files.PSObject.Properties) {
            $recorded[$p.Name] = [string]$p.Value
        }
    }
}

$stage = Join-Path ([System.IO.Path]::GetTempPath()) ('BiofitRunnerSync-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $stage -ErrorAction Stop | Out-Null
$changes = @()
try {
    foreach ($file in $Files) {
        $uri = 'https://raw.githubusercontent.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/' +
               $Commit + '/' + $file
        $incoming = Join-Path $stage ($file -replace '/', [System.IO.Path]::DirectorySeparatorChar)
        New-Item -ItemType Directory -Path (Split-Path $incoming -Parent) -Force | Out-Null
        Invoke-WebRequest -UseBasicParsing -Uri $uri -OutFile $incoming -ErrorAction Stop
        if ((Get-Item -LiteralPath $incoming).Length -lt 20) {
            Stop-Sync "Archivo descargado invalido o vacio: $file"
        }
        $newHash = Get-Hash $incoming
        $destination = Join-Path $root ($file -replace '/', [System.IO.Path]::DirectorySeparatorChar)
        $before = if (Test-Path -LiteralPath $destination -PathType Leaf) {
            Get-Hash $destination
        } else { $null }

        if ($null -ne $before -and $before -eq $newHash) {
            $action = 'igual (sin copiar)'
        } elseif ($null -eq $before) {
            $action = 'nuevo'
        } elseif ($recorded.ContainsKey($file) -and $recorded[$file] -eq $before) {
            $action = 'actualizar con backup'
        } else {
            Stop-Sync "CONFLICTO: $file tiene cambios locales sin registrar. " +
                      'No se sobreescribio ningun archivo. Contactar a ChatGPT.'
        }
        $changes += [pscustomobject]@{
            Path=$file; From=$before; To=$newHash; Action=$action
            Staged=$incoming; Destination=$destination
        }
    }

    Write-Host "[BIOFIT RUNNER] Commit fijado: $Commit"
    $changes | Select-Object Path,Action | Format-Table -AutoSize
    if ($Preview) {
        Write-Host '[BIOFIT RUNNER] Vista previa: no se copio ningun archivo.'
        return
    }

    $backupRoot = Join-Path $stateDir ('backup_' + (Get-Date -Format 'yyyyMMdd_HHmmss_fff'))
    New-Item -ItemType Directory -Path $backupRoot -Force | Out-Null
    # Preparar las copias existentes antes de modificar cualquier destino.
    foreach ($change in $changes) {
        if ($change.Action -eq 'actualizar con backup') {
            $copy = Join-Path $backupRoot ($change.Path -replace '/', [System.IO.Path]::DirectorySeparatorChar)
            New-Item -ItemType Directory -Path (Split-Path $copy -Parent) -Force | Out-Null
            Copy-Item -LiteralPath $change.Destination -Destination $copy -ErrorAction Stop
        }
    }

    foreach ($change in $changes) {
        if ($change.Action -ne 'igual (sin copiar)') {
            New-Item -ItemType Directory -Path (Split-Path $change.Destination -Parent) -Force | Out-Null
            Copy-Item -LiteralPath $change.Staged -Destination $change.Destination -ErrorAction Stop
            if ((Get-Hash $change.Destination) -ne $change.To) {
                Stop-Sync "Fallo verificacion del archivo copiado: $($change.Path)"
            }
        }
        $recorded[$change.Path] = $change.To
    }

    # Registro local con hash para proteger cambios manuales en futuras actualizaciones.
    $obj = [ordered]@{ commit=$Commit; updated=(Get-Date).ToString('o'); files=$recorded }
    $tmpState = $stateFile + '.tmp'
    ($obj | ConvertTo-Json -Depth 6) | Set-Content -LiteralPath $tmpState -Encoding UTF8
    Move-Item -LiteralPath $tmpState -Destination $stateFile -Force
    Write-Host '[BIOFIT RUNNER] Archivos propios actualizados o reconocidos.'
    Write-Host "[BIOFIT RUNNER] Copias: $backupRoot"
    Write-Host '[BIOFIT RUNNER] Abrir Unity y revisar Console. No se ha compilado APK.'
}
finally {
    if (Test-Path -LiteralPath $stage) {
        Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction SilentlyContinue
    }
}

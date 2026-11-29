#Requires -Version 5.1
<#
.SYNOPSIS
  Vincula el proyecto Unity LOCAL ya existente con BIOFIT-RUNNER PUBLICO.
.DESCRIPTION
  Descarga TEMPORALMENTE solo el repositorio Git ligero (sin submodulos),
  compara todos los archivos rastreados con los locales, y solo si ninguno
  difiere, copia los archivos faltantes y traslada metadata .git.
  NUNCA edita escenas ni recursos originales de Trash Dash.
  Preserva los .meta de carpetas y solo actualiza el compilador Android
  cuando verifica que es exactamente la version anterior sin Addressables,
  previa copia de seguridad. No hace commit, push, reset, clean ni git add.
.NOTES
  Si existe una discrepancia, aborta ANTES de realizar cambios.
#>
[CmdletBinding()]
param(
    [string] $ProjectRoot = "C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY",
    [ValidatePattern('^[a-fA-F0-9]{40}$')]
    [Parameter(Mandatory=$true)]
    [string] $ExpectedCommit
)
Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Stop-Bootstrap([string] $reason) {
    throw "[BIOFIT RUNNER] $reason"
}
function Hash([string] $path) {
    return (Get-FileHash -Algorithm SHA256 -LiteralPath $path).Hash
}
function Check-GitExit([string] $step) {
    if ($LASTEXITCODE -ne 0) { Stop-Bootstrap "$step fallo. No se modifican archivos locales." }
}
function Normalize-Text([string] $value) {
    $s = $value.Replace("`r`n", "`n").Replace("`r", "`n")
    return $s.TrimStart([char]0xFEFF).TrimEnd([char[]]@(13,10))
}
function Is-KnownAndroidBuildVersion([string] $localFile, [string] $remoteFile) {
    $remoteText = Normalize-Text ([System.IO.File]::ReadAllText($remoteFile))
    $localText = Normalize-Text ([System.IO.File]::ReadAllText($localFile))
    if ($remoteText -ceq $localText) { return $true }
    # Comparar solo contra el script anterior, que necesitaba reconstruir
    # Addressables a mano antes de compilar Android.
    $imports = "using UnityEditor.AddressableAssets.Build;`nusing UnityEditor.AddressableAssets.Settings;`n"
    if (!$remoteText.Contains($imports)) { return $false }
    $expectedOld = $remoteText.Replace($imports, "")
    $startMarker = "                // Importante: en Editor los Addressables pueden cargarse desde el"
    $endMarker = "                BuildReport report = BuildPipeline.BuildPlayer(options);"
    $start = $expectedOld.IndexOf($startMarker, [System.StringComparison]::Ordinal)
    if ($start -lt 0) { return $false }
    $end = $expectedOld.IndexOf($endMarker, $start, [System.StringComparison]::Ordinal)
    if ($end -lt 0) { return $false }
    $expectedOld = $expectedOld.Substring(0, $start) + $expectedOld.Substring($end)
    return ($expectedOld -ceq $localText)
}

$repoUrl = "https://github.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER.git"
$branch = "feat/trash-dash-bootstrap"
$root = [System.IO.Path]::GetFullPath($ProjectRoot)
$main = Join-Path $root "Assets\UnityTechnologies\Endless Runner\Scenes\Main.unity"
if (!(Test-Path -LiteralPath $main -PathType Leaf) -or
    !(Test-Path -LiteralPath (Join-Path $root "Packages\manifest.json") -PathType Leaf) -or
    !(Test-Path -LiteralPath (Join-Path $root "ProjectSettings\ProjectVersion.txt") -PathType Leaf)) {
    Stop-Bootstrap "No se reconoce la carpeta Unity de Trash Dash. Verifica ProjectRoot."
}
if (Get-Process -Name Unity -ErrorAction SilentlyContinue) {
    Stop-Bootstrap "Unity esta abierto. Guarda la escena y cierra el Editor."
}
if (!(Get-Command git -ErrorAction SilentlyContinue)) {
    Stop-Bootstrap "Git for Windows no esta instalado o no se encuentra en PATH."
}

# No conectar una carpeta que ya tiene un repositorio ni una subcarpeta Git.
$walk = Get-Item -LiteralPath $root
while ($null -ne $walk) {
    if (Test-Path -LiteralPath (Join-Path $walk.FullName ".git")) {
        Stop-Bootstrap "Ya existe .git en $($walk.FullName). No se modifico nada."
    }
    $walk = $walk.Parent
}
if (Test-Path -LiteralPath (Join-Path $root ".gitignore")) {
    Stop-Bootstrap "Existe .gitignore local. No se reemplaza automaticamente."
}
if (Test-Path -LiteralPath (Join-Path $root ".gitmodules")) {
    Stop-Bootstrap "Existe .gitmodules local. Revisar antes de vincular."
}

$staging = Join-Path $env:TEMP ("BiofitRunnerLink-" + [guid]::NewGuid().ToString("N"))
$metadataMoved = $false
try {
    Write-Host "=== BIOFIT RUNNER / VINCULAR PROYECTO LOCAL ===" -ForegroundColor Cyan
    Write-Host "Clon temporal de metadata/codigo propio (no se toca Trash Dash)..."
    & git -c core.autocrlf=false clone --single-branch --branch $branch --no-recurse-submodules $repoUrl $staging
    Check-GitExit "Clon temporal"

    $sha = (& git -C $staging rev-parse HEAD).Trim()
    Check-GitExit "Comprobacion de commit"
    if ($sha.ToLowerInvariant() -ne $ExpectedCommit.ToLowerInvariant()) {
        Stop-Bootstrap "El HEAD remoto ($sha) es distinto del esperado ($ExpectedCommit). No se copio nada. Pedir revision nueva."
    }

    # Comprobacion por SHA256 de TODAS las colisiones ANTES de copiar.
    $tracked = @(& git -C $staging -c core.quotepath=false ls-files)
    Check-GitExit "Listado de archivos"
    $copyPlan = New-Object 'System.Collections.Generic.List[Object]'
    $collisions = New-Object 'System.Collections.Generic.List[string]'
    $androidUpgrade = $null
    $androidPath = "Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs"
    foreach ($p in $tracked) {
        if ([string]::IsNullOrWhiteSpace($p)) { continue }
        $relative = $p.Replace("/", [string][System.IO.Path]::DirectorySeparatorChar)
        $source = Join-Path $staging $relative
        $target = Join-Path $root $relative
        $fullTarget = [System.IO.Path]::GetFullPath($target)

        if (!$fullTarget.StartsWith($root.TrimEnd('\') + '\',
            [System.StringComparison]::OrdinalIgnoreCase)) {
            Stop-Bootstrap "Ruta inesperada detectada: $p"
        }

        # Los gitlinks/submodulos son carpetas, no se descargan sus recursos.
        if ((Test-Path -LiteralPath $source -PathType Container) -or
            $p -eq "ThirdParty/TrashDash-Upstream") {
            continue
        }
        if (!(Test-Path -LiteralPath $source -PathType Leaf)) {
            Stop-Bootstrap "Falta un archivo del repositorio temporal: $p"
        }
        if (Test-Path -LiteralPath $target -PathType Container) {
            $collisions.Add("Ruta ya es una carpeta: $p")
        }
        elseif (Test-Path -LiteralPath $target -PathType Leaf) {
            if ((Hash $source) -ne (Hash $target)) {
                if ($p -eq $androidPath -and (Is-KnownAndroidBuildVersion $target $source)) {
                    $androidUpgrade = [pscustomobject]@{
                        From = $source
                        To = $target
                    }
                }
                else {
                    $collisions.Add("Contenido distinto (no autorizado): $p")
                }
            }
        }
        else {
            $copyPlan.Add([pscustomobject]@{From=$source; To=$target; Rel=$p})
        }
    }

    if ($collisions.Count -gt 0) {
        Write-Host "Hay conflictos locales. NO se sobrescribio nada:" -ForegroundColor Yellow
        foreach($line in $collisions) { Write-Host " - $line" }
        Stop-Bootstrap "Comparacion detenida. Envia la lista y preparamos conciliacion."
    }

    Write-Host ("Commit remoto verificado: " + $sha)
    Write-Host ("Archivos de codigo/docs faltantes para copiar: " + $copyPlan.Count)
    Write-Host "GUID locales en los .meta de carpetas: se conservaran, sin cambios."
    $backupAndroid = $null
    if ($null -ne $androidUpgrade) {
        $backupDir = Join-Path $root "Backups\BIOFIT-RUNNER\Scripts"
        [void](New-Item -ItemType Directory -Force -Path $backupDir)
        $backupAndroid = Join-Path $backupDir (
          "BiofitRunnerAndroidBuild_before_git_" + (Get-Date -Format "yyyyMMdd_HHmmss_fff") + ".cs")
        if (Test-Path -LiteralPath $backupAndroid) {
            Stop-Bootstrap "Ya existe la copia de seguridad del compilador."
        }
        Copy-Item -LiteralPath $androidUpgrade.To -Destination $backupAndroid -ErrorAction Stop
        if ((Hash $androidUpgrade.To) -ne (Hash $backupAndroid)) {
            Stop-Bootstrap "No pudo verificarse el respaldo del compilador."
        }
        Copy-Item -LiteralPath $androidUpgrade.From -Destination $androidUpgrade.To -ErrorAction Stop
        if ((Hash $androidUpgrade.From) -ne (Hash $androidUpgrade.To)) {
            Copy-Item -LiteralPath $backupAndroid -Destination $androidUpgrade.To -ErrorAction Stop
            Stop-Bootstrap "No se verifico la actualizacion Android. Se restauro el respaldo."
        }
        Write-Host "Compilador Android actualizado con reconstruccion de Addressables."
        Write-Host ("Respaldo del compilador anterior: " + $backupAndroid)
    }
    # Copiar solo archivos antes inexistentes; la actualizacion Android,
    # verificada previamente, fue respaldada con copia fisica.
    # Nunca se incluyen recursos de Unity Asset Store.
    foreach($item in $copyPlan) {
        $parent = Split-Path -Parent $item.To
        if (!(Test-Path -LiteralPath $parent -PathType Container)) {
            New-Item -ItemType Directory -Force -Path $parent | Out-Null
        }
        Copy-Item -LiteralPath $item.From -Destination $item.To -ErrorAction Stop
        if ((Hash $item.From) -ne (Hash $item.To)) {
            Stop-Bootstrap "Verificacion SHA256 fallo en $($item.Rel). No se movio metadata Git."
        }
    }

    # El submodulo es SOLO referencia historica sin archivos descargados.
    $subdir = Join-Path $root "ThirdParty\TrashDash-Upstream"
    if (!(Test-Path -LiteralPath $subdir)) {
        New-Item -ItemType Directory -Force -Path $subdir | Out-Null
    }

    # Transferimos la identidad Git ya clonada: origin, branch e historial
    # correctos. No hace checkout ni modifica escenas.
    Move-Item -LiteralPath (Join-Path $staging ".git") -Destination (Join-Path $root ".git") -ErrorAction Stop
    $metadataMoved = $true
    # Mantener LF en el codigo propio y evitar diferencias falsas de Windows.
    & git -C $root config core.autocrlf false
    Check-GitExit "Configurar finales de linea de Git"

    $installed = (& git -C $root rev-parse HEAD).Trim()
    Check-GitExit "Verificacion final de HEAD"
    if ($installed.ToLowerInvariant() -ne $ExpectedCommit.ToLowerInvariant()) {
        Stop-Bootstrap "El HEAD local no coincide. Revisar antes de usar git pull."
    }
    $remote = (& git -C $root remote get-url origin).Trim()
    Check-GitExit "Verificacion de origin"
    if ($remote -ne $repoUrl) {
        Stop-Bootstrap "El remoto origin es inesperado: $remote"
    }

    Write-Host ""
    Write-Host "VINCULACION COMPLETADA" -ForegroundColor Green
    Write-Host ("Repositorio: " + $remote)
    Write-Host ("Rama: " + $branch)
    Write-Host ("HEAD: " + $installed)
    Write-Host "Tus escenas y recursos de Trash Dash no se modificaron."
    Write-Host "GUID originales de Unity conservados. No se subio ningun archivo."
    Write-Host ""
    & git -C $root status --short
    Write-Host "Si aparecen M, D o ??, NO ejecutar pull antes de revisar."
}
finally {
    # Esta carpeta temporal contiene solo una copia ligera del repositorio
    # publico, NUNCA la carpeta Unity del usuario.
    if (Test-Path -LiteralPath $staging) {
        Remove-Item -LiteralPath $staging -Recurse -Force -ErrorAction SilentlyContinue
    }
}

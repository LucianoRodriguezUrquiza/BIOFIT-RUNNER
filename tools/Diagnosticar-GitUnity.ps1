#Requires -Version 5.1
<#
.SYNOPSIS
  Diagnostico de solo lectura para migrar BIOFIT-RUNNER-UNITY a GitHub privado.
.DESCRIPTION
  NO ejecuta git init, add, commit, push ni borra ni modifica archivos.
  Muestra estado Git, archivos fundamentales, volumen, archivos grandes y LFS.
#>
[CmdletBinding()]
param(
  [string] $ProjectRoot = "C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY"
)

$ErrorActionPreference = "Stop"
$root = [System.IO.Path]::GetFullPath($ProjectRoot)

Write-Host ""
Write-Host "=== BIOFIT RUNNER | DIAGNOSTICO DE GIT (SOLO LECTURA) ===" -ForegroundColor Cyan
Write-Host "Proyecto: $root"

$required = @(
  "Assets",
  "Packages\manifest.json",
  "ProjectSettings\ProjectVersion.txt",
  "Assets\UnityTechnologies\Endless Runner\Scenes\Main.unity",
  "Assets\BIOFIT-RUNNER\Editor\BiofitRunnerTutorialUiPatch.cs"
)

foreach ($item in $required) {
  $exists = Test-Path -LiteralPath (Join-Path $root $item)
  Write-Host ("Archivo/carpeta: " + $item + " = " + $(if($exists) {"OK"}else{"NO ENCONTRADO"}))
}
if (!(Test-Path -LiteralPath (Join-Path $root "Packages\manifest.json"))) {
  throw "No se encontro el proyecto Unity en esta carpeta. No se modifico nada."
}
if (!(Get-Command git -ErrorAction SilentlyContinue)) {
  Write-Host "Git no esta disponible en PATH. Se necesita instalar Git for Windows."
} else {
  Write-Host ("Git instalado: " + ((& git --version) -join " "))
}

$folder = Get-Item -LiteralPath $root
$gitLocated = $null
while ($folder -ne $null) {
  if (Test-Path -LiteralPath (Join-Path $folder.FullName ".git")) {
    $gitLocated = $folder.FullName
    break
  }
  $folder = $folder.Parent
}
if ($null -eq $gitLocated) {
  Write-Host "Estado Git: NO se encontro .git en el proyecto ni en sus padres."
} elseif ($gitLocated -eq $root) {
  Write-Host "Estado Git: YA EXISTE .git en la raiz exacta del proyecto."
  if (Get-Command git -ErrorAction SilentlyContinue) {
    Push-Location $root
    try {
      $branch = (& git branch --show-current 2>$null)
      Write-Host ("Rama actual: " + $(if($branch){$branch}else{"(sin rama definida)"}))
      $remotes = (& git remote 2>$null)
      Write-Host ("Remotos configurados (solo nombres): " +
        $(if($remotes){$remotes -join ", "}else{"ninguno"}))
      $tracked = (& git ls-files 2>$null | Measure-Object -Line).Lines
      Write-Host "Archivos versionados: $tracked"
      $dirty = (& git status --porcelain=v1 --untracked-files=no 2>$null | Measure-Object -Line).Lines
      Write-Host "Cambios en archivos versionados: $dirty"
      Write-Host "NO se ha ejecutado git pull ni git init."
    } finally { Pop-Location }
  }
} else {
  Write-Host "Estado Git: la carpeta está DENTRO de otro repositorio: $gitLocated"
  Write-Host "No debe ejecutarse git init hasta revisar la estructura."
}

Write-Host ("Archivo .gitignore local: " + $(if(Test-Path -LiteralPath (Join-Path $root ".gitignore")){"EXISTE"}else{"NO EXISTE"}))
Write-Host ("Archivo .gitattributes local: " + $(if(Test-Path -LiteralPath (Join-Path $root ".gitattributes")){"EXISTE"}else{"NO EXISTE"}))
Write-Host ("Proceso Unity abierto: " + $(if(Get-Process -Name Unity -ErrorAction SilentlyContinue){"SI"}else{"NO"}))

if ((Get-Command git -ErrorAction SilentlyContinue)) {
  try {
    $lfs = & git lfs version 2>$null
    if ($LASTEXITCODE -eq 0) {
      Write-Host ("Git LFS: " + ($lfs -join " "))
    } else {
      Write-Host "Git LFS: no disponible."
    }
  } catch {
    Write-Host "Git LFS: no disponible."
  }
}

$assets = Join-Path $root "Assets"
if (Test-Path -LiteralPath $assets) {
  $count = 0
  $sum = [long]0
  $large = New-Object System.Collections.Generic.List[Object]
  Get-ChildItem -LiteralPath $assets -File -Recurse -ErrorAction SilentlyContinue |
    ForEach-Object {
      $count++
      $sum += $_.Length
      if ($_.Length -ge 90MB) {
        $large.Add([pscustomobject]@{
          Name = $_.FullName.Substring($root.Length+1)
          MB = [Math]::Round($_.Length/1MB,1)
        })
      }
    }
  Write-Host "Assets: $count archivos, $([Math]::Round($sum/1MB,1)) MB."
  Write-Host ("Archivos >= 90 MB: " + $large.Count)
  foreach ($item in $large) { Write-Host ("  " + $item.MB + " MB | " + $item.Name) }
}

Write-Host ""
Write-Host "DIAGNOSTICO TERMINADO. No se modifico ningun archivo." -ForegroundColor Green

#Requires -Version 5.1
<#
.SYNOPSIS
 Diagnostica SOLO las tres diferencias detectadas al vincular BIOFIT-RUNNER.
.DESCRIPTION
 SOLO LECTURA de proyecto Unity. Descarga al TEMP los 3 archivos que el repositorio
 versiona para comparar sin modificar, borrar ni sobrescribir los archivos locales.
 Salida: GUID locales/remotos, diferencia de metadatos excluyendo GUID, y diff C#.
#>
[CmdletBinding()]
param(
  [string] $ProjectRoot = "C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY",
  [ValidatePattern('^[a-fA-F0-9]{40}$')]
  [Parameter(Mandatory=$true)]
  [string] $ExpectedCommit
)
$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

$root=[System.IO.Path]::GetFullPath($ProjectRoot)
$base="https://raw.githubusercontent.com/LucianoRodriguezUrquiza/BIOFIT-RUNNER/$ExpectedCommit"
$paths=@(
  "Assets/BIOFIT-RUNNER.meta",
  "Assets/BIOFIT-RUNNER/Editor.meta",
  "Assets/BIOFIT-RUNNER/Editor/BiofitRunnerAndroidBuild.cs"
)

if (!(Test-Path -LiteralPath (Join-Path $root "Assets\UnityTechnologies\Endless Runner\Scenes\Main.unity"))) {
  throw "No se encontro Main.unity; comprobá la carpeta del proyecto."
}
$dir=Join-Path $env:TEMP ("BiofitDiff-"+[guid]::NewGuid().ToString("N"))
[void](New-Item -ItemType Directory -Path $dir)
try {
  Write-Host "=== BIOFIT RUNNER - DIAGNOSTICO DE COLISIONES ===" -ForegroundColor Cyan
  Write-Host "SOLO LECTURA: no se altera el proyecto, no se sube ningun archivo."
  foreach($p in $paths) {
    $local=Join-Path $root ($p.Replace("/", "\"))
    $remote=Join-Path $dir (Split-Path $p -Leaf)
    if (!(Test-Path -LiteralPath $local -PathType Leaf)) {
      Write-Host ("NO ENCONTRADO: "+$p) -ForegroundColor Yellow
      continue
    }
    Invoke-WebRequest -UseBasicParsing -Uri "$base/$p" -OutFile $remote -ErrorAction Stop
    Write-Host ""
    Write-Host ("ARCHIVO: "+$p) -ForegroundColor Cyan
    $lh=(Get-FileHash -LiteralPath $local -Algorithm SHA256).Hash
    $rh=(Get-FileHash -LiteralPath $remote -Algorithm SHA256).Hash
    Write-Host ("Coinciden bytes: "+$(if($lh -eq $rh){"SI"}else{"NO"}))
    if ($p.EndsWith(".meta")) {
      $localText=[System.IO.File]::ReadAllText($local)
      $remoteText=[System.IO.File]::ReadAllText($remote)
      $lg=[regex]::Match($localText,'(?m)^guid:\s*([0-9a-fA-F]{32})\s*$')
      $rg=[regex]::Match($remoteText,'(?m)^guid:\s*([0-9a-fA-F]{32})\s*$')
      $lval=if($lg.Success){$lg.Groups[1].Value}else{"NO DETECTADO"}
      $rval=if($rg.Success){$rg.Groups[1].Value}else{"NO DETECTADO"}
      Write-Host ("GUID local:  "+$lval)
      Write-Host ("GUID GitHub: "+$rval)
      $normLocal=($localText -replace '(?m)^guid:\s*[0-9a-fA-F]{32}\s*$','guid: GUID') -replace "\r\n","\n"
      $normRemote=($remoteText -replace '(?m)^guid:\s*[0-9a-fA-F]{32}\s*$','guid: GUID') -replace "\r\n","\n"
      Write-Host ("Resto identico excluyendo GUID y CRLF: " + $(if($normLocal -eq $normRemote){"SI"}else{"NO"}))
    } else {
      # Git diff exitcode 1 significa que hay diferencias, no es un fallo.
      # Print hasta 150 lineas; no mostrar ni subir otro archivo del proyecto.
      $diff=@(& git diff --no-index --no-ext-diff --ignore-space-at-eol -U3 -- "$remote" "$local" 2>&1)
      $code=$LASTEXITCODE
      if ($code -gt 1) {
        Write-Host "No se pudo calcular diff Git (codigo $code)." -ForegroundColor Yellow
      } elseif ($code -eq 0) {
        Write-Host "El C# coincide ignorando CRLF/espacios de fin de linea."
      } else {
        Write-Host "DIFERENCIAS DE CODIGO (primeras 150 lineas):"
        $diff | Select-Object -First 150 | ForEach-Object { Write-Host $_ }
        if($diff.Count -gt 150) { Write-Host "DIFF TRUNCADO; hay mas de 150 lineas." }
      }
    }
  }
  Write-Host ""
  Write-Host "DIAGNOSTICO FINALIZADO. No se modifico el proyecto." -ForegroundColor Green
}
finally {
  if (Test-Path -LiteralPath $dir) {
    Remove-Item -LiteralPath $dir -Recurse -Force -ErrorAction SilentlyContinue
  }
}

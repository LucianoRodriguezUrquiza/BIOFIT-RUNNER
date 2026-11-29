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
      # Sustituir SOLO el GUID; normalizar CRLF/LF y salto final.
      $normLocal=([regex]::Replace($localText,'(?m)^guid:[ \t]*[0-9a-fA-F]{32}[ \t]*
    } else {
      # Evita la trampa de PowerShell 5.1: un warning de Git en stderr
      # no debe transformarse en NativeCommandError / excepcion.
      # core.autocrlf=false evita advertencias por finales de linea.
      $gitExe = (Get-Command git -ErrorAction Stop).Source
      $info = New-Object System.Diagnostics.ProcessStartInfo
      $info.FileName = $gitExe
      $info.Arguments = '-c core.autocrlf=false -c core.safecrlf=false --no-pager diff --no-index --no-ext-diff --ignore-space-at-eol -U3 -- "' + $remote + '" "' + $local + '"'
      $info.UseShellExecute = $false
      $info.CreateNoWindow = $true
      $info.RedirectStandardOutput = $true
      $info.RedirectStandardError = $true
      $proc = [System.Diagnostics.Process]::Start($info)
      if ($null -eq $proc) { throw "No se pudo iniciar git diff." }
      try {
        $diffText = $proc.StandardOutput.ReadToEnd()
        $gitWarnings = $proc.StandardError.ReadToEnd()
        $proc.WaitForExit()
        $code = $proc.ExitCode
      }
      finally { $proc.Dispose() }
      if ($code -gt 1) {
        Write-Host "No se pudo calcular diff Git (codigo $code): $gitWarnings" -ForegroundColor Yellow
      } elseif ($code -eq 0) {
        Write-Host "El C# coincide ignorando CRLF/espacios de fin de linea."
      } else {
        $diff = @($diffText -split '\r?\n')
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
,'guid: GUID') -replace '\r\n|\r',[string][char]10).TrimEnd([char[]]@(13,10))
      $normRemote=([regex]::Replace($remoteText,'(?m)^guid:[ \t]*[0-9a-fA-F]{32}[ \t]*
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
,'guid: GUID') -replace '\r\n|\r',[string][char]10).TrimEnd([char[]]@(13,10))
      $sameRest = $normLocal -ceq $normRemote
      Write-Host ("Resto identico excluyendo GUID, CRLF y saltos finales: " + $(if($sameRest){"SI"}else{"NO"}))
      if (!$sameRest) {
        Write-Host "Diferencias adicionales en metadatos (lineas, sin GUID):"
        $linesL=@($normLocal -split [string][char]10)
        $linesR=@($normRemote -split [string][char]10)
        $extra = @(Compare-Object -ReferenceObject $linesR -DifferenceObject $linesL)
        $extra | Select-Object -First 30 | ForEach-Object { Write-Host ("  " + $_.SideIndicator + " " + $_.InputObject) }
        Write-Host "  <= solo GitHub, => solo local"
        if ($extra.Count -gt 30) { Write-Host "  Comparacion truncada." }
      }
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

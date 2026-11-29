#Requires -Version 5.1
# OBSOLETO para el flujo definido: este script creaba un historial Git separado.
# Utilizar tools/Vincular-Runner-Existente.ps1 en su lugar.
throw "OBSOLETO: usa Vincular-Runner-Existente.ps1 para el repositorio publico unico."
<#
.SYNOPSIS
  Prepara la carpeta Unity existente para Git SIN crear commits ni subir archivos.
.DESCRIPTION
  Protege el proyecto local. Comprueba rutas, no pisa .gitignore/.gitattributes,
  ignora cachés y credenciales, crea Git local y deja SOLO Assets/Packages/ProjectSettings
  en el index. No crea repositorios remotos ni hace git push.
#>
[CmdletBinding()]
param(
  [string] $ProjectRoot = "C:\Users\Capo\Documents\BIOFIT-RUNNER-UNITY"
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

function Fail([string]$message) { throw "[BIOFIT RUNNER] $message" }
$root = [System.IO.Path]::GetFullPath($ProjectRoot)
$assets = Join-Path $root "Assets"
$packages = Join-Path $root "Packages\manifest.json"
$settings = Join-Path $root "ProjectSettings\ProjectVersion.txt"
$scene = Join-Path $root "Assets\UnityTechnologies\Endless Runner\Scenes\Main.unity"
if (!(Test-Path -LiteralPath $assets -PathType Container) -or
    !(Test-Path -LiteralPath $packages -PathType Leaf) -or
    !(Test-Path -LiteralPath $settings -PathType Leaf) -or
    !(Test-Path -LiteralPath $scene -PathType Leaf)) {
  Fail "Proyecto Unity o escena Main no encontrados. No se hizo ningun cambio."
}
if (Get-Process -Name Unity -ErrorAction SilentlyContinue) {
  Fail "Unity esta abierto. Guardalo y cerralo antes de preparar Git."
}
if (!(Get-Command git -ErrorAction SilentlyContinue)) {
  Fail "Git for Windows no esta instalado o no esta en PATH."
}

# No ejecutar git init dentro de un repositorio ya existente o de otro proyecto padre.
$directory = Get-Item -LiteralPath $root
while ($null -ne $directory) {
  if (Test-Path -LiteralPath (Join-Path $directory.FullName ".git")) {
    Fail "Git ya existe en $($directory.FullName). Detener y revisar antes de continuar."
  }
  $directory = $directory.Parent
}
$ignorePath = Join-Path $root ".gitignore"
$attrsPath = Join-Path $root ".gitattributes"
if ((Test-Path -LiteralPath $ignorePath) -or
    (Test-Path -LiteralPath $attrsPath)) {
  Fail "Ya existe .gitignore o .gitattributes. No se reemplaza; revisar su contenido."
}

# GitHub recomienda excluir Library, Temp, Obj, Logs, Builds y UserSettings.
# El repositorio DESTINO sera privado: estos archivos fuente NO van al repo publico.
$ignore = @'
# Unity - cache y archivos generados
/[Ll]ibrary/
/[Tt]emp/
/[Oo]bj/
/[Bb]uild/
/[Bb]uilds/
/[Ll]ogs/
/[Uu]ser[Ss]ettings/
/[Mm]emory[Cc]aptures/
/[Rr]ecordings/
/Backups/
/.vs/
/.gradle/
/ExportedObj/
/ServerData/
*.csproj
*.sln
*.slnx
*.suo
*.user
*.userprefs
*.tmp
*.log
*.pdb
*.mdb
*.apk
*.aab
*.obb
*.unitypackage
*.unitypackage.meta
*.app
*.blend1
*.blend1.meta
/Assets/_Recovery/
/Assets/_Recovery.meta
/Assets/Addressables_Temp/
/Assets/Addressables_Temp.meta
/Assets/AddressableAssetsData/*/addressables_content_state.bin
/Assets/AddressableAssetsData/*/addressables_content_state.bin.meta
/Assets/AddressableAssetsData/link.xml
/Assets/AddressableAssetsData/link.xml.meta
/Assets/StreamingAssets/aa/
/Assets/StreamingAssets/aa.meta
/Assets/GeneratedLocalRepo/
/Assets/GeneratedLocalRepo.meta
/Assets/Plugins/Android/**/local.properties

# No versionar firmas ni secretos
*.keystore
*.jks
*.p12
*.pfx
*.pem
*.env
.env
.env.*
*service-account*.json
*service_account*.json
'@
$attributes = @'
# Unity serializa estas estructuras como YAML/texto; preservar diffs Git.
*.unity text eol=lf
*.prefab text eol=lf
*.meta text eol=lf
*.asset text eol=lf
*.mat text eol=lf
*.controller text eol=lf
*.anim text eol=lf
*.json text eol=lf
*.cs text eol=lf
# Recursos binarios se mantienen como binarios.
*.fbx binary
*.png binary
*.jpg binary
*.jpeg binary
*.ogg binary
*.mp3 binary
*.wav binary
'@

# Preflight: detectar archivos potencialmente no admitidos por GitHub.
$large = @(Get-ChildItem -LiteralPath $assets -Recurse -File -Force -ErrorAction Stop |
  Where-Object { $_.Length -ge 90MB })
if ($large.Count -gt 0) {
  foreach($item in $large) {
    Write-Host ("Archivo grande: " + $item.FullName + " / " +
      [math]::Round($item.Length/1MB,1) + " MB")
  }
  Fail "Existen archivos >= 90 MB. Revisar Git LFS antes de preparar el repositorio."
}

Write-Host "=== Preparando Git local en el proyecto Unity original ===" -ForegroundColor Cyan
Write-Host "Carpeta: $root"
Push-Location $root
try {
  # Crear archivos nuevos; WriteAllText evita modificar otros existentes.
  [System.IO.File]::WriteAllText($ignorePath, $ignore,
      (New-Object System.Text.UTF8Encoding($false)))
  [System.IO.File]::WriteAllText($attrsPath, $attributes,
      (New-Object System.Text.UTF8Encoding($false)))
  & git init -b main
  if ($LASTEXITCODE -ne 0) { Fail "git init no pudo completarse." }

  # Añadir unicamente las tres raices propias de Unity y nuestras dos reglas.
  # Git ignore evitara subir Library, Builds, temporales y claves.
  & git add -- .gitignore .gitattributes Assets Packages ProjectSettings
  if ($LASTEXITCODE -ne 0) { Fail "git add reporto un error. Revisar sin borrar archivos." }

  $files = @(& git diff --cached --name-only)
  Write-Host ("Archivos preparados en staging: " + $files.Count)
  $scenes = @($files | Where-Object { $_ -like "*.unity" })
  Write-Host ("Escenas versionables: " + $scenes.Count)
  if ($files -notcontains "Assets/UnityTechnologies/Endless Runner/Scenes/Main.unity") {
    Fail "Main.unity NO quedo preparado. No crear commit ni hacer push."
  }
  $bad = @($files | Where-Object {
    $_ -match '(?i)\.(keystore|jks|p12|pfx|pem|env|apk|aab)$' -or
    $_ -match '(^|/)(Library|Temp|Logs|Builds|UserSettings|Backups)/'
  })
  if ($bad.Count -gt 0) {
    Write-Host ("Archivos inesperados: " + ($bad -join ', '))
    Fail "Se detectaron archivos que debian estar ignorados."
  }
  Write-Host ""
  Write-Host "RESUMEN: Git local configurado; Main.unity incluida." -ForegroundColor Green
  Write-Host "NO se creo commit, NO se conecto remoto y NO se subieron archivos."
  Write-Host "No ejecutes git push todavia. Compartí este resumen para revisar staging."
}
finally { Pop-Location }

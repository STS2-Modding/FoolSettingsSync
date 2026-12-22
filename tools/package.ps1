# Builds the MOD and puts the DLL and manifest into dist\FoolSettingsSync-<version>.zip. Nothing is installed.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
dotnet build (Join-Path $root 'src') -c Release -nologo -v q
if ($LASTEXITCODE) { exit 1 }
$manifest = Join-Path $root 'src\FoolSettingsSync.json'
$version = (Get-Content $manifest -Raw -Encoding UTF8 | ConvertFrom-Json).version
$folder = Join-Path $root 'dist\FoolSettingsSync'
New-Item -ItemType Directory -Force $folder | Out-Null
Copy-Item (Join-Path $root 'src\bin\Release\net9.0\FoolSettingsSync.dll'), $manifest, (Join-Path $root 'LICENSE') $folder
$zip = Join-Path $root "dist\FoolSettingsSync-$version.zip"
Compress-Archive -Path $folder -DestinationPath $zip -Force
"$zip"

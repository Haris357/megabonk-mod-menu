# Builds the plugin in Release and packs it as a zip players can extract into the Megabonk folder.
# Usage:  .\tools\package.ps1 [-GameDir "D:\...\Megabonk"]
param([string]$GameDir)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$proj = Join-Path $root 'src\MegabonkModMenu\MegabonkModMenu.csproj'

$buildArgs = @('build', $proj, '-c', 'Release', '-p:SkipCopy=true')
if ($GameDir) { $buildArgs += "-p:GameDir=$GameDir" }
& dotnet @buildArgs
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }

$version = ([xml](Get-Content $proj)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
$dll = Join-Path $root 'src\MegabonkModMenu\bin\Release\net6.0\MegabonkModMenu.dll'

$stage = Join-Path $root 'dist\stage'
$target = Join-Path $stage 'BepInEx\plugins\MegabonkModMenu'
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Force $target | Out-Null
Copy-Item $dll $target
Copy-Item (Join-Path $root 'README.md'), (Join-Path $root 'LICENSE') $target

$zip = Join-Path $root "dist\MegabonkModMenu-$version.zip"
if (Test-Path $zip) { Remove-Item $zip -Force }
Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $zip
Remove-Item $stage -Recurse -Force
Write-Host "Created $zip"

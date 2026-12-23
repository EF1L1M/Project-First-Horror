<#
.SYNOPSIS
  Packages an already-built Unity Windows 64-bit folder into a clean upload-ready ZIP for itch.io / GitHub Releases.
.EXAMPLE
  .\Distribution\package_release_zip.ps1 -Version "1.0.0"
#>
param(
    [string]$Version = "1.0.0"
)

$ErrorActionPreference = "Stop"
$projRoot = Split-Path -Parent $PSScriptRoot
$buildDir = Join-Path $projRoot "Builds\Windows_v$Version"
$zipPath  = Join-Path $projRoot "Builds\RumahTanpaDinding_v${Version}_Windows64.zip"

if (-not (Test-Path $buildDir)) {
    Write-Error "Build folder not found: $buildDir. Run 'Tools > Horror Game > Build Final Public Release (.exe + .zip) — v1.0.0 Gold' in Unity 6 first."
}

Copy-Item (Join-Path $projRoot "Distribution\.itch.toml") -Destination (Join-Path $buildDir ".itch.toml") -Force
Copy-Item (Join-Path $projRoot "Distribution\RELEASE_NOTES_v1.0.0.md") -Destination (Join-Path $buildDir "RELEASE_NOTES.md") -Force

if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
Compress-Archive -Path "$buildDir\*" -DestinationPath $zipPath -CompressionLevel Optimal
$mb = [math]::Round((Get-Item $zipPath).Length / 1MB, 2)
Write-Host "SUCCESS: Created public release archive -> $zipPath ($mb MB)" -ForegroundColor Green

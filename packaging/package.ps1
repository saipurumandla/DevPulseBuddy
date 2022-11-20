# package.ps1 — build and package DevPulse Buddy as MSIX
# Run from repo root: .\packaging\package.ps1

param(
    [string]$Configuration = "Release",
    [string]$Version = "1.0.0"
)

$ErrorActionPreference = "Stop"

$ProjectPath = "src\DevPulseBuddy.App\DevPulseBuddy.App.csproj"
$OutputDir   = "artifacts\publish"
$PackageDir  = "artifacts\package"

Write-Host "Building $Configuration v$Version..."

dotnet publish $ProjectPath `
    --configuration $Configuration `
    --framework net6.0-windows `
    --self-contained false `
    --output $OutputDir `
    /p:Version=$Version

if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed" }

Write-Host "Publish succeeded. Output: $OutputDir"
Write-Host "Note: MSIX signing requires a valid certificate."
Write-Host "For local install, use: Add-AppxPackage -Path .\DevPulseBuddy.msix"

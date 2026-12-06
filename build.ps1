#!/bin/bash
# Microsoft Thuum - Build and Package Script for PowerShell

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Microsoft Thuum - Build & Package Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if dotnet is installed
$dotnetVersion = dotnet --version 2>$null
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: .NET SDK is not installed or not in PATH" -ForegroundColor Red
    Write-Host "Please install .NET 8.0 SDK from https://dotnet.microsoft.com/download" -ForegroundColor Yellow
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host "[1/3] Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to restore packages" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}
Write-Host ""

Write-Host "[2/3] Building project (Release Configuration)..." -ForegroundColor Yellow
dotnet build --configuration Release --runtime win-x64
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to build project" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}
Write-Host ""

Write-Host "[3/3] Publishing application..." -ForegroundColor Yellow
dotnet publish -c Release -r win-x64 --self-contained
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to publish application" -ForegroundColor Red
    Read-Host "Press Enter to exit"
    exit 1
}
Write-Host ""

Write-Host "========================================" -ForegroundColor Green
Write-Host "Build Successful!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "1. Build the MSIX package using Visual Studio:" -ForegroundColor White
Write-Host "   - Open project in Visual Studio 2022" -ForegroundColor Gray
Write-Host "   - Right-click project menu" -ForegroundColor Gray
Write-Host "   - Select 'Publish' or 'Create App Packages'" -ForegroundColor Gray
Write-Host ""
Write-Host "2. Or use Windows SDK MakeAppx tool:" -ForegroundColor White
Write-Host "   - Open Windows SDK Command Prompt" -ForegroundColor Gray
Write-Host "   - Run: MakeAppx pack /d 'bin\Release\net8.0-windows10.0.22621.0\win-x64\publish' /p ThuumLauncher.msix" -ForegroundColor Gray
Write-Host ""
Write-Host "3. Test installation:" -ForegroundColor White
Write-Host "   - Run: Add-AppxPackage -Path ThuumLauncher.msix (in PowerShell as Admin)" -ForegroundColor Gray
Write-Host ""
Write-Host "4. Submit to Microsoft Store:" -ForegroundColor White
Write-Host "   - Visit: https://partner.microsoft.com" -ForegroundColor Gray
Write-Host "   - Create new app reservation" -ForegroundColor Gray
Write-Host "   - Upload MSIX package" -ForegroundColor Gray
Write-Host ""
Read-Host "Press Enter to exit"

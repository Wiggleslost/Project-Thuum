#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Microsoft Thuum - Game Launcher
    Quick launch script for running the Thuum game launcher application

.DESCRIPTION
    Launches the Microsoft Thuum game launcher. Performs basic checks for:
    - Application executable existence
    - .NET 8.0 runtime availability
    - Debug mode configuration (if THUUM_DEBUG environment variable is set)

.EXAMPLE
    # Launch normally
    .\Launch-Thuum.ps1

    # Launch with debug mode (skip login screen)
    $env:THUUM_DEBUG = "true"
    .\Launch-Thuum.ps1

.NOTES
    Author: Microsoft Thuum Team
    Version: 1.0
    Requires: PowerShell 5.0+, .NET 8.0 Runtime
#>

param()

# Configuration
$AppPath = "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\ThuumLauncher.exe"
$DebugMode = $env:THUUM_DEBUG -eq "true"

# Colors for output
$ColorSuccess = "Green"
$ColorError = "Red"
$ColorInfo = "Cyan"
$ColorWarning = "Yellow"

Write-Host ""
Write-Host "════════════════════════════════════════════════" -ForegroundColor $ColorInfo
Write-Host "  🐉 Microsoft Thuum - Game Launcher 🐉" -ForegroundColor $ColorInfo
Write-Host "════════════════════════════════════════════════" -ForegroundColor $ColorInfo
Write-Host ""

# Check if executable exists
if (-not (Test-Path $AppPath)) {
    Write-Host "❌ ERROR: Application executable not found!" -ForegroundColor $ColorError
    Write-Host ""
    Write-Host "Expected location:" -ForegroundColor $ColorWarning
    Write-Host "  $AppPath" -ForegroundColor $ColorWarning
    Write-Host ""
    Write-Host "Solution: Build the project first by running:" -ForegroundColor $ColorInfo
    Write-Host "  .\build.bat" -ForegroundColor $ColorInfo
    Write-Host ""
    Read-Host "Press Enter to exit"
    exit 1
}

# Check if .NET 8.0 is installed
try {
    $DotNetVersion = dotnet --version 2>$null
    Write-Host "✓ .NET Runtime: $DotNetVersion" -ForegroundColor $ColorSuccess
} catch {
    Write-Host "❌ ERROR: .NET 8.0 Runtime not found!" -ForegroundColor $ColorError
    Write-Host ""
    Write-Host "Please download and install .NET 8.0 from:" -ForegroundColor $ColorInfo
    Write-Host "  https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor $ColorInfo
    Write-Host ""
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host "✓ Application found: $AppPath" -ForegroundColor $ColorSuccess
Write-Host ""

# Launch with debug mode if enabled
if ($DebugMode) {
    Write-Host "⚙️  Debug mode enabled" -ForegroundColor $ColorWarning
    Write-Host "• Login screen will be skipped" -ForegroundColor $ColorWarning
    Write-Host "• Test account will be created automatically" -ForegroundColor $ColorWarning
    Write-Host ""
    Write-Host "🚀 Launching with debug mode..." -ForegroundColor $ColorInfo
    & $AppPath --debug
} else {
    Write-Host "🚀 Launching Microsoft Thuum..." -ForegroundColor $ColorInfo
    & $AppPath
}

Write-Host ""
Write-Host "════════════════════════════════════════════════" -ForegroundColor $ColorInfo
Write-Host "  Application launched successfully!" -ForegroundColor $ColorSuccess
Write-Host "════════════════════════════════════════════════" -ForegroundColor $ColorInfo
Write-Host ""

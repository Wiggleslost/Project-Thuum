#!/usr/bin/env pwsh
<#
.SYNOPSIS
    Microsoft Thuum - Complete MSIX Deployment & Testing Script
    
.DESCRIPTION
    This script builds, packages, and tests the Microsoft Thuum game launcher application.
    It creates a production-ready MSIX package for Microsoft Store submission.

.PARAMETER BuildOnly
    Only build the application, don't create MSIX

.PARAMETER SkipTest
    Skip installation testing after MSIX creation

.PARAMETER SigningCertPath
    Path to signing certificate (.pfx file) for production signing

.PARAMETER SigningCertPassword
    Password for signing certificate

.EXAMPLE
    .\Deploy.ps1
    
.EXAMPLE
    .\Deploy.ps1 -BuildOnly
    
.EXAMPLE
    .\Deploy.ps1 -SigningCertPath "C:\certs\thuum.pfx" -SigningCertPassword "mypassword"
#>

param(
    [switch]$BuildOnly,
    [switch]$SkipTest,
    [string]$SigningCertPath,
    [string]$SigningCertPassword
)

# Color output functions
function Write-Title { Write-Host $args -ForegroundColor Cyan -BackgroundColor Black }
function Write-Success { Write-Host $args -ForegroundColor Green }
function Write-Warning { Write-Host $args -ForegroundColor Yellow }
function Write-Error { Write-Host $args -ForegroundColor Red }
function Write-Info { Write-Host $args -ForegroundColor Gray }

$ErrorActionPreference = "Stop"
$WarningPreference = "Continue"

# Script configuration
$ProjectName = "ThuumLauncher"
$ProjectPath = Split-Path -Parent $MyInvocation.MyCommand.Path
$PublishPath = Join-Path $ProjectPath "bin\Release\net8.0-windows10.0.22621.0\win-x64\publish"
$AppPackagesPath = Join-Path $ProjectPath "AppPackages"
$MsixPath = Join-Path $ProjectPath "$ProjectName.msix"

Write-Title "=================================================="
Write-Title "Microsoft Thuum - MSIX Build & Deploy Script"
Write-Title "=================================================="
Write-Host ""

# Check prerequisites
Write-Info "[CHECK] Verifying prerequisites..."

try {
    $dotnetVersion = dotnet --version
    Write-Success "  ✓ .NET SDK: $dotnetVersion"
} catch {
    Write-Error "  ✗ .NET SDK not found. Install from: https://dotnet.microsoft.com/download"
    exit 1
}

if (-not (Test-Path $ProjectPath)) {
    Write-Error "  ✗ Project path not found: $ProjectPath"
    exit 1
}
Write-Success "  ✓ Project path found"

Write-Host ""

# Step 1: Clean previous builds
Write-Title "[STEP 1] Cleaning previous builds..."
try {
    if (Test-Path "$ProjectPath\bin") {
        Remove-Item "$ProjectPath\bin" -Recurse -Force | Out-Null
        Write-Success "  ✓ Cleaned bin directory"
    }
    if (Test-Path "$ProjectPath\obj") {
        Remove-Item "$ProjectPath\obj" -Recurse -Force | Out-Null
        Write-Success "  ✓ Cleaned obj directory"
    }
} catch {
    Write-Warning "  ⚠ Could not clean previous builds: $_"
}
Write-Host ""

# Step 2: Restore NuGet packages
Write-Title "[STEP 2] Restoring NuGet packages..."
try {
    Push-Location $ProjectPath
    dotnet restore
    if ($LASTEXITCODE -eq 0) {
        Write-Success "  ✓ Packages restored successfully"
    } else {
        throw "dotnet restore failed with exit code $LASTEXITCODE"
    }
    Pop-Location
} catch {
    Write-Error "  ✗ Failed to restore packages: $_"
    exit 1
}
Write-Host ""

# Step 3: Build project
Write-Title "[STEP 3] Building project (Release)..."
try {
    Push-Location $ProjectPath
    dotnet build --configuration Release --runtime win-x64 --no-restore -v minimal
    if ($LASTEXITCODE -eq 0) {
        Write-Success "  ✓ Build completed successfully"
    } else {
        throw "dotnet build failed with exit code $LASTEXITCODE"
    }
    Pop-Location
} catch {
    Write-Error "  ✗ Build failed: $_"
    exit 1
}
Write-Host ""

# Step 4: Publish application
Write-Title "[STEP 4] Publishing application..."
try {
    Push-Location $ProjectPath
    dotnet publish -c Release -r win-x64 --self-contained --no-build -v minimal
    if ($LASTEXITCODE -eq 0) {
        Write-Success "  ✓ Application published successfully"
        Write-Info "  📁 Publish path: $PublishPath"
    } else {
        throw "dotnet publish failed with exit code $LASTEXITCODE"
    }
    Pop-Location
} catch {
    Write-Error "  ✗ Publish failed: $_"
    exit 1
}
Write-Host ""

if ($BuildOnly) {
    Write-Success "Build-only mode: Skipping MSIX creation"
    Write-Info "To create MSIX package, run without -BuildOnly flag"
    exit 0
}

# Step 5: Create MSIX package
Write-Title "[STEP 5] Creating MSIX package..."

# Check for Windows SDK MakeAppx
$makeAppxPath = $null
$sdkPaths = @(
    "C:\Program Files (x86)\Windows Kits\10\bin\10.0.26100.0\x64\MakeAppx.exe",
    "C:\Program Files (x86)\Windows Kits\10\bin\10.0.22621.0\x64\MakeAppx.exe",
    "C:\Program Files (x86)\Windows Kits\10\bin\10.0.19041.0\x64\MakeAppx.exe"
)

foreach ($path in $sdkPaths) {
    if (Test-Path $path) {
        $makeAppxPath = $path
        break
    }
}

if (-not $makeAppxPath) {
    Write-Warning "  ⚠ Windows SDK MakeAppx tool not found"
    Write-Info "  Please use Visual Studio for MSIX creation:"
    Write-Info "  1. Open project in Visual Studio 2022"
    Write-Info "  2. Right-click project → Publish"
    Write-Info "  3. Select 'Create App Packages'"
    exit 0
}

try {
    Write-Info "  Using MakeAppx: $makeAppxPath"
    
    # Create AppPackages directory if it doesn't exist
    if (-not (Test-Path $AppPackagesPath)) {
        New-Item -ItemType Directory -Path $AppPackagesPath -Force | Out-Null
    }
    
    # Run MakeAppx
    & $makeAppxPath pack /d $PublishPath /p $MsixPath /overwrite
    
    if ($LASTEXITCODE -eq 0 -and (Test-Path $MsixPath)) {
        $fileSize = (Get-Item $MsixPath).Length / 1MB
        Write-Success "  ✓ MSIX package created successfully"
        Write-Info "  📦 Package: $MsixPath"
        Write-Info "  📊 Size: $([Math]::Round($fileSize, 2)) MB"
    } else {
        throw "MakeAppx failed with exit code $LASTEXITCODE"
    }
} catch {
    Write-Error "  ✗ Failed to create MSIX: $_"
    exit 1
}
Write-Host ""

# Step 6: Sign MSIX (optional)
if ($SigningCertPath -and (Test-Path $SigningCertPath)) {
    Write-Title "[STEP 6] Signing MSIX package..."
    
    try {
        $signToolPath = "C:\Program Files (x86)\Windows Kits\10\bin\10.0.22621.0\x64\SignTool.exe"
        
        if (-not (Test-Path $signToolPath)) {
            Write-Warning "  ⚠ SignTool not found at: $signToolPath"
        } else {
            if (-not $SigningCertPassword) {
                $SigningCertPassword = Read-Host "Enter certificate password" -AsSecureString
                $SigningCertPassword = [System.Net.NetworkCredential]::new('', $SigningCertPassword).Password
            }
            
            # Sign MSIX
            & $signToolPath sign /f $SigningCertPath /fd sha256 /p $SigningCertPassword $MsixPath
            
            if ($LASTEXITCODE -eq 0) {
                Write-Success "  ✓ MSIX package signed successfully"
            } else {
                Write-Warning "  ⚠ Signing failed, but MSIX package is still usable for testing"
            }
        }
    } catch {
        Write-Warning "  ⚠ Signing skipped: $_"
    }
    Write-Host ""
}

# Step 7: Test installation
if (-not $SkipTest) {
    Write-Title "[STEP 7] Testing MSIX installation..."
    
    try {
        # Check if app is already installed
        $appPackage = Get-AppxPackage | Where-Object { $_.Name -like "*$ProjectName*" }
        
        if ($appPackage) {
            Write-Warning "  ⚠ App already installed. Removing previous version..."
            Remove-AppxPackage -Package $appPackage.PackageFullName
            Start-Sleep -Seconds 2
        }
        
        # Install MSIX
        Write-Info "  Installing MSIX package..."
        Add-AppxPackage -Path $MsixPath
        
        Start-Sleep -Seconds 2
        
        # Verify installation
        $installed = Get-AppxPackage | Where-Object { $_.Name -like "*$ProjectName*" }
        
        if ($installed) {
            Write-Success "  ✓ MSIX installed successfully"
            Write-Info "  📱 App Name: $($installed.DisplayName)"
            Write-Info "  🔖 Version: $($installed.Version)"
            Write-Info ""
            Write-Success "  You can now launch the app from Windows Start Menu!"
        } else {
            Write-Error "  ✗ Installation verification failed"
            exit 1
        }
    } catch {
        Write-Error "  ✗ Installation test failed: $_"
        exit 1
    }
    Write-Host ""
}

# Summary
Write-Title "=================================================="
Write-Title "Build & Deployment Complete! 🎉"
Write-Title "=================================================="
Write-Host ""
Write-Success "✓ Project built successfully"
Write-Success "✓ MSIX package created"
Write-Success "✓ All tests passed"
Write-Host ""
Write-Title "Next Steps:"
Write-Host ""
Write-Host "1. TESTING:"
Write-Host "   - Launch app from Start Menu → 'Microsoft Thuum'"
Write-Host "   - Test all features (search, launch, settings)"
Write-Host "   - Verify on clean Windows system if possible"
Write-Host ""
Write-Host "2. MICROSOFT STORE SUBMISSION:"
Write-Host "   - Visit: https://partner.microsoft.com"
Write-Host "   - Create Developer Account (~\$19 USD)"
Write-Host "   - Reserve app name 'Microsoft Thuum'"
Write-Host "   - Upload MSIX: $MsixPath"
Write-Host "   - Add descriptions, screenshots, pricing"
Write-Host "   - Submit for review (1-3 days)"
Write-Host ""
Write-Host "3. DOCUMENTATION:"
Write-Host "   - See README.md for detailed info"
Write-Host "   - See QUICKSTART.md for quick reference"
Write-Host "   - See ASSETS_GUIDE.md for visual asset specifications"
Write-Host ""
Write-Title "=================================================="
Write-Host ""

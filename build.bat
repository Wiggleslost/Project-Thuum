@echo off
REM Microsoft Thuum - Build and Package Script
REM This script builds the application and creates an MSIX package

setlocal enabledelayedexpansion

echo.
echo ========================================
echo Microsoft Thuum - Build & Package Script
echo ========================================
echo.

REM Check if dotnet is installed
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo ERROR: .NET SDK is not installed or not in PATH
    echo Please install .NET 8.0 SDK from https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

echo [1/3] Restoring NuGet packages...
dotnet restore
if errorlevel 1 (
    echo ERROR: Failed to restore packages
    pause
    exit /b 1
)
echo.

echo [2/3] Building project (Release Configuration)...
dotnet build --configuration Release --runtime win-x64
if errorlevel 1 (
    echo ERROR: Failed to build project
    pause
    exit /b 1
)
echo.

echo [3/3] Publishing application...
dotnet publish -c Release -r win-x64 --self-contained
if errorlevel 1 (
    echo ERROR: Failed to publish application
    pause
    exit /b 1
)
echo.

echo ========================================
echo Build Successful!
echo ========================================
echo.
echo Next steps:
echo 1. Build the MSIX package using Visual Studio:
echo    - Open project in Visual Studio 2022
echo    - Right-click project menu
echo    - Select "Publish" or "Create App Packages"
echo.
echo 2. Or use Windows SDK MakeAppx tool:
echo    - Open Windows SDK Command Prompt
echo    - Run: MakeAppx pack /d "bin\Release\net8.0-windows10.0.22621.0\win-x64\publish" /p ThuumLauncher.msix
echo.
echo 3. Test installation:
echo    - Run: Add-AppxPackage -Path ThuumLauncher.msix (in PowerShell as Admin)
echo.
echo 4. Submit to Microsoft Store:
echo    - Visit: https://partner.microsoft.com
echo    - Create new app reservation
echo    - Upload MSIX package
echo.
pause

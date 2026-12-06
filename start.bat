@echo off
REM Microsoft Thuum - Getting Started Script
REM This script guides you through the initial setup

setlocal enabledelayedexpansion

color 0A
cls

echo.
echo ========================================
echo Microsoft Thuum - Getting Started
echo ========================================
echo.

REM Check Windows version
for /f "tokens=2 delims==" %%A in ('wmic os get version /value') do set "WINDOWS_VERSION=%%A"
echo Windows Version: %WINDOWS_VERSION%
echo.

echo Please choose an option:
echo.
echo [1] Quick Start (5 minutes)
echo [2] Full Build ^& Package (15 minutes)
echo [3] View Documentation
echo [4] Open Project Directory
echo [5] Install Dependencies
echo [6] Exit
echo.

set /p CHOICE="Enter your choice (1-6): "

if "%CHOICE%"=="1" (
    call :quickstart
) else if "%CHOICE%"=="2" (
    call :fullbuild
) else if "%CHOICE%"=="3" (
    call :viewdocs
) else if "%CHOICE%"=="4" (
    call :opendir
) else if "%CHOICE%"=="5" (
    call :installdeps
) else if "%CHOICE%"=="6" (
    exit /b 0
) else (
    echo Invalid choice. Please try again.
    timeout /t 2 >nul
    goto start
)

pause
exit /b 0

REM ============================================
:quickstart
echo.
echo [Quick Start Guide]
echo.
echo Step 1: Navigate to project directory
echo cd %~dp0
echo.
echo Step 2: Restore packages
echo dotnet restore
echo.
echo Step 3: Build application
echo dotnet build --configuration Release --runtime win-x64
echo.
echo Step 4: Run the app
echo dotnet run --configuration Release
echo.
echo That's it! The app should launch.
echo.
goto :eof

REM ============================================
:fullbuild
echo.
echo [Full Build ^& Package]
echo.
echo This will:
echo   1. Clean previous builds
echo   2. Restore NuGet packages
echo   3. Build in Release mode
echo   4. Publish self-contained app
echo   5. Create MSIX package
echo.
echo This may take 5-10 minutes...
echo.

cd /d "%~dp0"

echo [1/5] Cleaning...
rmdir /s /q bin 2>nul
rmdir /s /q obj 2>nul

echo [2/5] Restoring packages...
dotnet restore
if errorlevel 1 (
    echo ERROR: Failed to restore packages
    goto :eof
)

echo [3/5] Building...
dotnet build --configuration Release --runtime win-x64
if errorlevel 1 (
    echo ERROR: Failed to build
    goto :eof
)

echo [4/5] Publishing...
dotnet publish -c Release -r win-x64 --self-contained
if errorlevel 1 (
    echo ERROR: Failed to publish
    goto :eof
)

echo [5/5] Creating MSIX...
echo Now you need to:
echo   1. Open Visual Studio 2022
echo   2. Open this project
echo   3. Right-click project menu
echo   4. Select "Publish" or "Create App Packages"
echo   5. Configure and generate MSIX
echo.
echo The MSIX file will be created in AppPackages\ folder
echo.
goto :eof

REM ============================================
:viewdocs
echo.
echo [Documentation Files]
echo.
echo Available documentation:
echo.
echo 1. QUICKSTART.md - Get running in 5 minutes
echo 2. README.md - Full technical documentation
echo 3. ASSETS_GUIDE.md - Visual asset specifications
echo 4. PROJECT_SUMMARY.md - Project overview
echo 5. STORE_SUBMISSION_CHECKLIST.md - Store submission guide
echo.
echo Opening README.md...
start "" "%~dp0README.md"
goto :eof

REM ============================================
:opendir
echo.
echo Opening project directory...
start "" "%~dp0"
goto :eof

REM ============================================
:installdeps
echo.
echo [Installing Dependencies]
echo.
echo This script will help you install required tools.
echo.

REM Check if winget is available
winget --version >nul 2>&1
if errorlevel 1 (
    echo winget not found. Using manual method...
    echo.
    echo Please install manually:
    echo 1. .NET 8.0 SDK: https://dotnet.microsoft.com/download
    echo 2. Visual Studio 2022: https://visualstudio.microsoft.com/
    echo.
    goto :eof
)

echo Installing .NET 8.0 SDK...
winget install Microsoft.DotNet.SDK.8

echo.
echo Installation complete!
echo You can now run a full build using option [2]
echo.
goto :eof

REM ============================================
:error
echo.
echo ERROR: %1
echo.
goto :eof

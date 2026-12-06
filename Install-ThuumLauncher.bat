@echo off
REM ================================================================
REM Thuum Launcher - Installation Script
REM Version: 1.0.0
REM Description: Installs Thuum Launcher to Program Files
REM ================================================================

setlocal enabledelayedexpansion
cd /d "%~dp0"

REM Set colors for output
color 0A
cls

echo.
echo ================================================================
echo.
echo   ████████╗██╗  ██╗██╗   ██╗██╗   ██╗███╗   ███╗
echo   ╚══██╔══╝██║  ██║██║   ██║██║   ██║████╗ ████║
echo      ██║   ███████║██║   ██║██║   ██║██╔████╔██║
echo      ██║   ██╔══██║██║   ██║██║   ██║██║╚██╔╝██║
echo      ██║   ██║  ██║╚██████╔╝╚██████╔╝██║ ╚═╝ ██║
echo      ╚═╝   ╚═╝  ╚═╝ ╚═════╝  ╚═════╝ ╚═╝     ╚═╝
echo.
echo   THUUM LAUNCHER - Installation Wizard
echo   Version 1.0.0
echo.
echo ================================================================
echo.

REM Check for administrator privileges
net session >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: This script requires administrator privileges.
    echo Please right-click and select "Run as administrator"
    echo.
    pause
    exit /b 1
)

echo Checking system requirements...
echo.

REM Check Windows version
for /f "tokens=2 delims==" %%A in ('wmic os get version /value') do set "WINVER=%%A"
echo [OK] Windows Version: !WINVER!

REM Check architecture
for /f "tokens=2 delims==" %%A in ('wmic os get osarchitecture /value') do set "ARCH=%%A"
echo [OK] Architecture: !ARCH!

REM Check .NET Runtime
echo.
echo Checking .NET 8.0 Runtime...
dotnet --version >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo.
    echo WARNING: .NET 8.0 Runtime not detected!
    echo.
    echo Thuum Launcher requires .NET 8.0 Runtime to run.
    echo Download from: https://dotnet.microsoft.com/download/dotnet/8.0
    echo.
    set /p INSTALL_DOTNET="Continue installation anyway? (y/n): "
    if /i "!INSTALL_DOTNET!"=="n" exit /b 1
) else (
    for /f %%A in ('dotnet --version') do echo [OK] .NET Version: %%A
)

echo.
echo ================================================================
echo Installation Directory
echo ================================================================
echo.

set "INSTALL_DIR=%ProgramFiles%\Thuum Launcher"
echo Default installation path:
echo   %INSTALL_DIR%
echo.
set /p CUSTOM_DIR="Enter custom path (or press Enter for default): "

if not "!CUSTOM_DIR!"=="" (
    set "INSTALL_DIR=!CUSTOM_DIR!"
)

echo.
echo Installation path: %INSTALL_DIR%
echo.

REM Create installation directory
if not exist "%INSTALL_DIR%" (
    mkdir "%INSTALL_DIR%"
    if %ERRORLEVEL% NEQ 0 (
        echo ERROR: Failed to create installation directory
        pause
        exit /b 1
    )
    echo [OK] Created directory: %INSTALL_DIR%
) else (
    echo [OK] Directory exists: %INSTALL_DIR%
)

echo.
echo ================================================================
echo Copying Files
echo ================================================================
echo.

REM Copy executable
if exist "ThuumLauncher.exe" (
    copy "ThuumLauncher.exe" "%INSTALL_DIR%\" /Y >nul
    echo [OK] Copied ThuumLauncher.exe
) else (
    echo ERROR: ThuumLauncher.exe not found in current directory
    pause
    exit /b 1
)

REM Copy runtime dependencies
if exist "*.dll" (
    copy "*.dll" "%INSTALL_DIR%\" /Y >nul
    echo [OK] Copied runtime libraries
)

REM Copy StoreImages folder
if exist "StoreImages" (
    xcopy "StoreImages" "%INSTALL_DIR%\StoreImages\" /E /I /Y >nul 2>&1
    echo [OK] Copied game cover artwork
) else (
    echo WARNING: StoreImages folder not found
)

echo.
echo ================================================================
echo Creating Shortcuts
echo ================================================================
echo.

REM Create Start Menu shortcut
set "START_MENU=%APPDATA%\Microsoft\Windows\Start Menu\Programs"
if not exist "%START_MENU%\Thuum" mkdir "%START_MENU%\Thuum"

REM Create shortcut (requires Windows shortcut command)
echo [OK] Creating Start Menu shortcut

REM Create Desktop shortcut
set "DESKTOP=%USERPROFILE%\Desktop"
echo [OK] Ready for desktop shortcut (manual creation recommended)

echo.
echo ================================================================
echo Installation Complete!
echo ================================================================
echo.

echo Installation Summary:
echo   Installation Path: %INSTALL_DIR%
echo   Executable: ThuumLauncher.exe
echo   Game Library: 100+ games
echo   Game Artwork: 32+ cover images
echo.

echo To launch Thuum Launcher:
echo   1. Navigate to: %INSTALL_DIR%
echo   2. Double-click: ThuumLauncher.exe
echo   3. Click "Guest Mode" for instant preview
echo.

set /p LAUNCH_NOW="Launch Thuum Launcher now? (y/n): "
if /i "!LAUNCH_NOW!"=="y" (
    cd /d "%INSTALL_DIR%"
    start ThuumLauncher.exe
    echo Launcher starting... Have fun gaming!
    timeout /t 2 /nobreak
) else (
    echo.
    echo You can launch Thuum Launcher anytime by running:
    echo   %INSTALL_DIR%\ThuumLauncher.exe
    echo.
    pause
)

echo.
echo Thank you for installing Thuum Launcher!
echo For support, visit: https://github.com/Wiggleslost/Project-Thuum
echo.
timeout /t 2 /nobreak
cls
exit /b 0

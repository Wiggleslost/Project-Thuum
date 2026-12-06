@echo off
REM Microsoft Thuum - Quick Launcher Script
REM Double-click this file to launch the application
REM Or run from command prompt: Launch-Thuum.bat

setlocal enabledelayedexpansion

set "APP_PATH=C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\ThuumLauncher.exe"
set "DEBUG_MODE=%THUUM_DEBUG%"

cls
echo.
echo ====================================
echo   🐉 Microsoft Thuum Launcher 🐉
echo ====================================
echo.

REM Check if executable exists
if not exist "!APP_PATH!" (
    echo ERROR: Application executable not found!
    echo.
    echo Expected location:
    echo   !APP_PATH!
    echo.
    echo Please ensure the project has been built. Run:
    echo   build.bat
    echo.
    pause
    exit /b 1
)

REM Check if .NET is installed
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo ERROR: .NET 8.0 Runtime is not installed or not in PATH
    echo.
    echo Please download and install .NET 8.0 from:
    echo   https://dotnet.microsoft.com/download/dotnet/8.0
    echo.
    pause
    exit /b 1
)

echo Launching Microsoft Thuum...
echo.

REM Launch with optional debug mode
if defined THUUM_DEBUG (
    echo Debug mode enabled - skipping login screen
    echo.
    start "" "!APP_PATH!" --debug
) else (
    start "" "!APP_PATH!"
)

echo.
echo ====================================
echo Application launched successfully!
echo ====================================
echo.

endlocal
exit /b 0

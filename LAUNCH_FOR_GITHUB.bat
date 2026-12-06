@echo off
REM Microsoft Thuum - Game Launcher
REM Launch script for GitHub testing
REM Copy and paste this command to run the app:
REM START "" "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish\ThuumLauncher.exe"

echo.
echo ============================================
echo   Microsoft Thuum - Game Launcher v1.0.0
echo ============================================
echo.
echo Launching Microsoft Thuum...
echo.

cd /d "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish"

START "" "ThuumLauncher.exe"

echo.
echo Thuum Launcher is starting...
echo.
pause

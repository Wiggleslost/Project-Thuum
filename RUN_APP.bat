@echo off
set THUUM_DEBUG=true
cd /d "%~dp0bin\Release\net8.0-windows\win-x64"
ThuumLauncher.exe --debug
pause

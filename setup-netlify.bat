@echo off
setlocal enabledelayedexpansion

REM Set paths
set "NODE_PATH=C:\Program Files\nodejs"
set "PROJECT_PATH=C:\Users\blueg\ThuumLauncher\netlify-preview"

REM Change to project directory
cd /d "!PROJECT_PATH!"

REM Remove old node_modules completely
echo Cleaning up old installation...
if exist node_modules (
    rmdir /s /q node_modules 2>nul
    timeout /t 1
)

echo Installing netlify-cli...
"!NODE_PATH!\npm.cmd" install -g netlify-cli --no-audit --no-fund

echo.
echo Checking installation...
"!NODE_PATH!\npm.cmd" list -g netlify-cli

echo.
echo Installation complete. Ready to authenticate and deploy.

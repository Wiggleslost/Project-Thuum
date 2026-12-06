@echo off
REM Microsoft Thuum - MSIX Package Build Script
REM This script creates a proper MSIX package for Microsoft Store submission

setlocal enabledelayedexpansion

echo.
echo ========================================
echo Thuum Launcher - MSIX Build Script
echo ========================================
echo.

REM Define paths
set "PROJECT_DIR=C:\Users\blueg\ThuumLauncher"
set "PUBLISH_DIR=%PROJECT_DIR%\bin\Release\net8.0-windows\win-x64\publish"
set "PACKAGE_DIR=%PROJECT_DIR%\msix-build"
set "MAKEAPPX=C:\Program Files (x86)\Windows Kits\10\bin\10.0.22621.0\x64\makeappx.exe"
set "SIGNTOOL=C:\Program Files (x86)\Windows Kits\10\bin\10.0.22621.0\x64\signtool.exe"

echo [1/5] Checking requirements...
if not exist "%MAKEAPPX%" (
    echo ERROR: MakeAppx.exe not found at %MAKEAPPX%
    echo Please install Windows SDK 10.
    pause
    exit /b 1
)

if not exist "%PUBLISH_DIR%\ThuumLauncher.exe" (
    echo ERROR: Published executable not found at %PUBLISH_DIR%\ThuumLauncher.exe
    echo Please run 'dotnet publish -c Release -r win-x64 --self-contained' first.
    pause
    exit /b 1
)

echo [OK] MakeAppx found
echo [OK] Published application found

echo.
echo [2/5] Preparing package directory...
if exist "%PACKAGE_DIR%" (
    echo Removing old package directory...
    rmdir /s /q "%PACKAGE_DIR%" >nul 2>&1
)

mkdir "%PACKAGE_DIR%"
mkdir "%PACKAGE_DIR%\Assets"

REM Copy the published application to the package directory
echo Copying application files...
xcopy "%PUBLISH_DIR%\*" "%PACKAGE_DIR%\" /E /I /Y >nul 2>&1

echo.
echo [3/5] Copying manifest and assets...
REM Copy the manifest
copy "%PROJECT_DIR%\Package.appxmanifest" "%PACKAGE_DIR%\" /Y >nul 2>&1

REM Copy assets
if exist "%PROJECT_DIR%\Assets" (
    xcopy "%PROJECT_DIR%\Assets\*" "%PACKAGE_DIR%\Assets\" /E /I /Y >nul 2>&1
)

REM If main assets folder has images, copy from there
if exist "%PROJECT_DIR%\Thuum_app_cover.png" (
    copy "%PROJECT_DIR%\Thuum_app_cover.png" "%PACKAGE_DIR%\Assets\" /Y >nul 2>&1
)

echo [OK] Package structure prepared

echo.
echo [4/5] Building MSIX package...
echo Command: "%MAKEAPPX%" pack /d "%PACKAGE_DIR%" /p "%PROJECT_DIR%\ThuumLauncher_Release.msix"
"%MAKEAPPX%" pack /d "%PACKAGE_DIR%" /p "%PROJECT_DIR%\ThuumLauncher_Release.msix"

if errorlevel 1 (
    echo ERROR: Failed to create MSIX package
    pause
    exit /b 1
)

echo [OK] MSIX package created: ThuumLauncher_Release.msix

REM Also create without compression for compatibility
echo.
echo [5/5] Creating additional package formats...
echo Creating MSIX with low compression...
"%MAKEAPPX%" pack /d "%PACKAGE_DIR%" /p "%PROJECT_DIR%\ThuumLauncher.msix" /compress none
if errorlevel 1 (
    echo WARNING: Failed to create uncompressed MSIX, using default
)

echo.
echo ========================================
echo BUILD SUCCESSFUL!
echo ========================================
echo.
echo Created packages:
echo   - ThuumLauncher_Release.msix (compressed)
echo   - ThuumLauncher.msix (uncompressed)
echo.
echo Package Information:
echo   Location: %PROJECT_DIR%
echo   Size: (see file properties)
echo   Version: 1.0.0.0
echo.
echo Next steps:
echo 1. Upload to Microsoft Partner Center
echo 2. Navigate to: https://partner.microsoft.com/dashboard/products/9N4L5R87RZ1T/submissions/1152921505702600854/packages
echo 3. Drag and drop the MSIX file into the upload area
echo 4. Select "Windows 10/11 Desktop" and save
echo 5. Store listing will become available after package upload
echo.
pause

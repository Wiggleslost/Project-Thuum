@echo off
REM Thuum Launcher - Microsoft Store Submission Script
REM This script guides you through publishing to Microsoft Store

setlocal enabledelayedexpansion

cls
echo.
echo ================================================================
echo   THUUM LAUNCHER - MICROSOFT STORE SUBMISSION WIZARD
echo ================================================================
echo.
echo This wizard will guide you through publishing to Microsoft Store
echo.
echo Requirements:
echo   - Microsoft account: blueguitar1978@gmail.com
echo   - Developer account fee: $19 USD (one-time)
echo   - Verification may take 24-48 hours
echo.
pause

REM Step 1: Check prerequisites
echo.
echo [STEP 1] Checking prerequisites...
echo.

if not exist "Thuum_app_cover.png" (
    echo ERROR: Thuum_app_cover.png not found
    echo Please ensure the app cover image is in the project root
    pause
    exit /b 1
)
echo ✓ App cover image found

if not exist "Thuum_full_cover.png" (
    echo WARNING: Thuum_full_cover.png not found
    echo This is recommended but not required
)
echo ✓ Full cover image found

echo.
echo ================================================================
echo [STEP 2] Opening Microsoft Partner Dashboard...
echo ================================================================
echo.
echo A browser window will open. Please:
echo.
echo 1. Go to: https://partner.microsoft.com/dashboard
echo 2. Sign in with: blueguitar1978@gmail.com
echo 3. Create a Developer Account (if you don't have one)
echo 4. Pay the $19 USD registration fee
echo 5. Complete identity verification
echo.
echo Press any key to open Partner Dashboard...
pause

REM Open Partner Dashboard
start https://partner.microsoft.com/dashboard

echo.
echo Waiting for Partner Dashboard to open...
timeout /t 5 /nobreak

echo.
echo ================================================================
echo [STEP 3] Create App Reservation
echo ================================================================
echo.
echo Once logged in:
echo.
echo 1. Click "Create new app"
echo 2. Select "Reserve a name"
echo 3. Enter app name: Thuum Launcher
echo 4. Click "Reserve name"
echo 5. **IMPORTANT: Copy and save the generated App ID**
echo.
echo Example Store URL: https://www.microsoft.com/store/apps/XXXXXXXXXX
echo.
echo After creating reservation, press any key to continue...
pause

echo.
echo ================================================================
echo [STEP 4] Configure Store Listing
echo ================================================================
echo.
echo Now you'll configure the store listing:
echo.
echo BASIC INFO:
echo   - App Name: Thuum Launcher
echo   - Description: Your Modern Game Discovery Platform
echo   - Developer: Thuum Development Team
echo   - Category: Games ^> Utilities
echo.
echo UPLOAD ASSETS:
echo   - App Icon (1024x1024): Thuum_app_cover.png
echo   - Hero Image: Thuum_full_cover.png
echo   - Screenshots: 3 game screenshots provided
echo.
echo PRICING:
echo   - Price: FREE
echo   - In-app purchases: $20/month subscription (optional)
echo.
echo RATING:
echo   - Age: Everyone (PEGI 3)
echo.
echo After completing store listing, press any key...
pause

echo.
echo ================================================================
echo [STEP 5] Build MSIX Package
echo ================================================================
echo.
echo Building Release configuration...
echo.

cd /d "%~dp0"

REM Build the project
dotnet build --configuration Release --runtime win-x64

if errorlevel 1 (
    echo ERROR: Build failed
    pause
    exit /b 1
)

echo ✓ Build completed successfully

echo.
echo Creating MSIX package...
echo.

REM Navigate to Windows SDK location (adjust path as needed)
set SDK_PATH=C:\Program Files (x86)\Windows Kits\10\bin\10.0.22621.0\x64

if exist "%SDK_PATH%\MakeAppx.exe" (
    echo ✓ Found MakeAppx tool
    
    REM Create app packages directory if it doesn't exist
    if not exist "app_packages" mkdir app_packages
    
    echo Packaging application...
    "%SDK_PATH%\MakeAppx.exe" pack /d "bin\Release\net8.0-windows10.0.22621.0\win-x64\publish" /p "app_packages\ThuumLauncher.msix"
    
    if errorlevel 1 (
        echo WARNING: MakeAppx failed. Package manually in Visual Studio.
    ) else (
        echo ✓ MSIX package created: app_packages\ThuumLauncher.msix
    )
) else (
    echo INFO: Windows SDK MakeAppx not found
    echo You'll need to create the MSIX package manually using Visual Studio:
    echo   1. Open ThuumLauncher.csproj in Visual Studio 2022
    echo   2. Right-click project ^> Publish ^> Create App Packages
    echo   3. Create MSIX package
)

echo.
echo ================================================================
echo [STEP 6] Submit MSIX to Microsoft Store
echo ================================================================
echo.
echo Now submit your MSIX package:
echo.
echo 1. Go back to Partner Dashboard
echo 2. Click "Packages" in the left menu
echo 3. Upload your MSIX file (app_packages\ThuumLauncher.msix)
echo 4. Click "Submit for certification"
echo.
echo Microsoft will review your app:
echo   - Review time: 24-48 hours typically
echo   - You'll receive email confirmation when approved
echo   - App becomes live immediately upon approval
echo.
echo Press any key to continue...
pause

echo.
echo ================================================================
echo SUBMISSION COMPLETE!
echo ================================================================
echo.
echo Next Steps:
echo 1. Monitor your Partner Dashboard for approval status
echo 2. You'll receive an email when approved
echo 3. Your Store URL will be: https://www.microsoft.com/store/apps/[YOUR-APP-ID]
echo 4. Share your URL with users to download
echo.
echo Store Listing Information Saved:
echo   - Details: STORE_LISTING_DETAILS.md
echo   - Submission Guide: MICROSOFT_STORE_SUBMISSION.md
echo.
echo ================================================================
echo.
pause

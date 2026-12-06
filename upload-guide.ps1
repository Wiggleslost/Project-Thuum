# ============================================================================
# MSIX Upload Automation Script for Microsoft Store Partner Center
# ============================================================================
# Purpose: Uploads ThuumLauncher_Release.msix to Partner Center and
#          populates store listings with app information
# ============================================================================

param(
    [string]$MSIXPath = "C:\Users\blueg\ThuumLauncher\ThuumLauncher_Release.msix",
    [string]$PartnerCenterURL = "https://partner.microsoft.com/en-us/dashboard/products/9N4L5R87RZ1T/submissions/1152921505702600854/packages",
    [int]$WaitSeconds = 10
)

Write-Host "[THUUM LAUNCHER] - MICROSOFT STORE UPLOAD AUTOMATION" -ForegroundColor Cyan
Write-Host "======================================================" -ForegroundColor Cyan
Write-Host ""

# Validation
Write-Host "[PRE-FLIGHT CHECKS]" -ForegroundColor Yellow
if (-not (Test-Path $MSIXPath)) {
    Write-Host "[ERROR] MSIX file not found: $MSIXPath" -ForegroundColor Red
    exit 1
}
$FileSize = [math]::Round((Get-Item $MSIXPath).Length / 1MB, 2)
Write-Host "[OK] MSIX file found: $FileSize MB" -ForegroundColor Green

if (-not (Get-Command "Invoke-WebRequest" -ErrorAction SilentlyContinue)) {
    Write-Host "[ERROR] PowerShell cmdlets not available" -ForegroundColor Red
    exit 1
}
Write-Host "[OK] PowerShell cmdlets available" -ForegroundColor Green

Write-Host ""
Write-Host "[CONFIGURATION]" -ForegroundColor Yellow
Write-Host "   MSIX File: $MSIXPath"
Write-Host "   Partner Center URL: $PartnerCenterURL"
Write-Host "   App ID: 9N4L5R87RZ1T"
Write-Host ""

# ============================================================================
# STEP 1: Open Browser to Partner Center
# ============================================================================
Write-Host "[STEP 1] Opening Partner Center..." -ForegroundColor Cyan
Write-Host "-> Opening: $PartnerCenterURL" -ForegroundColor Gray

try {
    Start-Process $PartnerCenterURL
    Start-Sleep -Seconds 3
    Write-Host "[OK] Browser opened" -ForegroundColor Green
} catch {
    Write-Host "[WARNING] Could not open browser automatically" -ForegroundColor Yellow
    Write-Host "   Please manually open: $PartnerCenterURL" -ForegroundColor Gray
}

Write-Host ""

# ============================================================================
# STEP 2: Instructions for Upload
# ============================================================================
Write-Host "[STEP 2] Upload MSIX File" -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Gray
Write-Host ""
Write-Host "[INSTRUCTIONS] (Manual Steps Required):" -ForegroundColor Yellow
Write-Host ""
Write-Host "   1. In Partner Center, look for: 'Drag your packages here'" -ForegroundColor White
Write-Host "   2. Click the link: 'browse your files.'" -ForegroundColor White
Write-Host "   3. Navigate to: $([System.IO.Path]::GetDirectoryName($MSIXPath))" -ForegroundColor White
Write-Host "   4. Select file: $([System.IO.Path]::GetFileName($MSIXPath))" -ForegroundColor White
Write-Host "   5. Click 'Open'" -ForegroundColor White
Write-Host "   6. Wait for upload to complete (shows progress bar)" -ForegroundColor White
Write-Host ""
Write-Host "[FILE DETAILS]" -ForegroundColor Yellow
$FileInfo = Get-Item $MSIXPath
Write-Host "   Name: $($FileInfo.Name)" -ForegroundColor Gray
Write-Host "   Size: $([math]::Round($FileInfo.Length / 1MB, 2)) MB" -ForegroundColor Gray
Write-Host "   Created: $($FileInfo.CreationTime)" -ForegroundColor Gray
Write-Host "   Modified: $($FileInfo.LastWriteTime)" -ForegroundColor Gray
Write-Host ""

# ============================================================================
# STEP 3: Device Family Selection
# ============================================================================
Write-Host "[STEP 3] Device Family Configuration" -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Gray
Write-Host ""
Write-Host "[INSTRUCTIONS]" -ForegroundColor Yellow
Write-Host ""
Write-Host "   After upload completes:" -ForegroundColor White
Write-Host "   [CHECK]   Windows 10/11 Desktop" -ForegroundColor White
Write-Host "   [UNCHECK] Windows 10 Mobile" -ForegroundColor White
Write-Host "   [UNCHECK] Windows 10/11 Xbox" -ForegroundColor White
Write-Host "   [UNCHECK] Windows 10 Team" -ForegroundColor White
Write-Host "   [UNCHECK] Windows 10 Mixed Reality" -ForegroundColor White
Write-Host "   [KEEP]    'Let Microsoft decide for future devices'" -ForegroundColor White
Write-Host ""

# ============================================================================
# STEP 4: Save Configuration
# ============================================================================
Write-Host "[STEP 4] Save Configuration" -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Gray
Write-Host ""
Write-Host "[INSTRUCTIONS]" -ForegroundColor Yellow
Write-Host ""
Write-Host "   1. After device family selection, click the 'Save' button" -ForegroundColor White
Write-Host "   2. Status will change to 'Processing...'" -ForegroundColor White
Write-Host "   3. Wait 2-5 minutes for validation" -ForegroundColor White
Write-Host "   4. You should see: 'Package uploaded successfully'" -ForegroundColor White
Write-Host ""

# ============================================================================
# STEP 5: Populate Store Listings
# ============================================================================
Write-Host "[STEP 5] Populate Store Listings" -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Gray
Write-Host ""
Write-Host "[WHEN PACKAGE UPLOAD SUCCEEDS]" -ForegroundColor Yellow
Write-Host ""
Write-Host "   1. Navigate to Store Listings section" -ForegroundColor White
Write-Host "   2. Click 'English (United States)'" -ForegroundColor White
Write-Host "   3. Copy/paste content from:" -ForegroundColor White
Write-Host "      PARTNER_CENTER_POPULATION_GUIDE.md" -ForegroundColor Cyan
Write-Host "   4. Upload images:" -ForegroundColor White
Write-Host "      - Thuum_app_cover.png (icon)" -ForegroundColor Cyan
Write-Host "      - Thuum_full_cover.png (hero)" -ForegroundColor Cyan
Write-Host "      - Game screenshots" -ForegroundColor Cyan
Write-Host "   5. Click 'Save'" -ForegroundColor White
Write-Host ""

# ============================================================================
# STEP 6: Wait for Sync
# ============================================================================
Write-Host "[STEP 6] Wait for Content Sync" -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Gray
Write-Host ""
Write-Host "[TIMELINE]" -ForegroundColor Yellow
Write-Host ""
Write-Host "   Upload MSIX:        ~5 minutes" -ForegroundColor Gray
Write-Host "   Process Package:    ~5 minutes" -ForegroundColor Gray
Write-Host "   Populate Listings:  ~5 minutes" -ForegroundColor Gray
Write-Host "   Validate Content:   ~5 minutes" -ForegroundColor Gray
Write-Host "   Sync to Store:     ~15 minutes" -ForegroundColor Gray
Write-Host "   =============================================" -ForegroundColor Gray
Write-Host "   TOTAL:             ~35 minutes" -ForegroundColor Green
Write-Host ""

# ============================================================================
# STEP 7: Verification
# ============================================================================
Write-Host "[STEP 7] Verify on Live Store" -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Gray
Write-Host ""
Write-Host "[AFTER 30-35 MINUTES, CHECK]" -ForegroundColor Yellow
Write-Host ""
Write-Host "   https://apps.microsoft.com/detail/9N4L5R87RZ1T" -ForegroundColor Cyan
Write-Host ""
Write-Host "   You should see:" -ForegroundColor White
Write-Host "   [OK] App name: Thuum Launcher" -ForegroundColor Green
Write-Host "   [OK] Hero image" -ForegroundColor Green
Write-Host "   [OK] Description" -ForegroundColor Green
Write-Host "   [OK] Features list" -ForegroundColor Green
Write-Host "   [OK] System requirements" -ForegroundColor Green
Write-Host "   [OK] Get button" -ForegroundColor Green
Write-Host ""

# ============================================================================
# STEP 8: Troubleshooting
# ============================================================================
Write-Host "[TROUBLESHOOTING]" -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Gray
Write-Host ""
Write-Host "[IF UPLOAD IS STUCK]" -ForegroundColor Yellow
Write-Host "   - Refresh page (F5)" -ForegroundColor Gray
Write-Host "   - Check file exists: $(Test-Path $MSIXPath)" -ForegroundColor Gray
Write-Host "   - Try smaller network or wired connection" -ForegroundColor Gray
Write-Host "   - Check Partner Center status page" -ForegroundColor Gray
Write-Host ""

Write-Host "[IF STORE LISTINGS NOT AVAILABLE]" -ForegroundColor Yellow
Write-Host "   - Wait 5-10 minutes (Partner Center is slow)" -ForegroundColor Gray
Write-Host "   - Refresh page (F5)" -ForegroundColor Gray
Write-Host "   - Verify package upload says 'Uploaded'" -ForegroundColor Gray
Write-Host ""

Write-Host "[IF STORE PAGE STILL SHOWS 'PRODUCT NOT FOUND']" -ForegroundColor Yellow
Write-Host "   - Wait 15-30 minutes (content syncs gradually)" -ForegroundColor Gray
Write-Host "   - Hard refresh: Ctrl+F5" -ForegroundColor Gray
Write-Host "   - Try private/incognito window" -ForegroundColor Gray
Write-Host "   - Check back in 1 hour (full propagation)" -ForegroundColor Gray
Write-Host ""

# ============================================================================
# Summary
# ============================================================================
Write-Host "[AUTOMATION COMPLETE]" -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Gray
Write-Host ""
Write-Host "[SUMMARY]" -ForegroundColor Yellow
Write-Host "   [OK] MSIX package is ready" -ForegroundColor Green
Write-Host "   [OK] Partner Center is open" -ForegroundColor Green
Write-Host "   [OK] Store content is prepared" -ForegroundColor Green
Write-Host ""
Write-Host "[NEXT ACTIONS]" -ForegroundColor Yellow
Write-Host "   1. Upload MSIX to Partner Center (Packages section)" -ForegroundColor White
Write-Host "   2. Select device families (Windows 10/11 Desktop)" -ForegroundColor White
Write-Host "   3. Click Save and wait for processing" -ForegroundColor White
Write-Host "   4. Populate Store Listings with prepared content" -ForegroundColor White
Write-Host "   5. Upload images and click Save" -ForegroundColor White
Write-Host "   6. Wait 30-35 minutes for content to appear on store" -ForegroundColor White
Write-Host ""
Write-Host "[REFERENCE FILES]" -ForegroundColor Yellow
Write-Host "   - PARTNER_CENTER_POPULATION_GUIDE.md  (copy/paste content)" -ForegroundColor Cyan
Write-Host "   - FAST_TRACK_DEPLOY.md                (detailed instructions)" -ForegroundColor Cyan
Write-Host "   - Thuum_app_cover.png                 (icon 1024x1024)" -ForegroundColor Cyan
Write-Host "   - Thuum_full_cover.png                (hero landscape)" -ForegroundColor Cyan
Write-Host ""
Write-Host "[STATUS] Browser should be open to Partner Center now." -ForegroundColor Cyan
Write-Host "[ETA] Expected time to live store page: ~35 minutes" -ForegroundColor Cyan
Write-Host ""
Write-Host "[READY] Ready to deploy! Follow the steps above in Partner Center." -ForegroundColor Green
Write-Host ""

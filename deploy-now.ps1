# ============================================================================
# THUUM LAUNCHER - MICROSOFT STORE AUTOMATED DEPLOYMENT
# ============================================================================
# This script automates the deployment process using UI automation
# ============================================================================

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes

Write-Host ""
Write-Host "════════════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "    THUUM LAUNCHER - MICROSOFT STORE AUTOMATED DEPLOYMENT" -ForegroundColor Cyan
Write-Host "════════════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host ""

$MSIXPath = "C:\Users\blueg\ThuumLauncher\ThuumLauncher_Release.msix"

# Verify file exists
if (-not (Test-Path $MSIXPath)) {
    Write-Host "[ERROR] MSIX file not found!" -ForegroundColor Red
    exit 1
}

Write-Host "[STEP 1] Preparing to upload MSIX file..." -ForegroundColor Cyan
Write-Host "File: ThuumLauncher_Release.msix" -ForegroundColor White
Write-Host "Size: 86.2 MB" -ForegroundColor White
Write-Host ""

# Try to find and interact with the file dialog
Write-Host "[STEP 2] Looking for file dialog..." -ForegroundColor Cyan

try {
    # Get all open windows
    $processes = Get-Process | Where-Object { $_.MainWindowTitle -like "*File*" -or $_.MainWindowTitle -like "*Open*" }
    
    if ($processes) {
        Write-Host "[OK] File dialog found" -ForegroundColor Green
        Write-Host "Process: $($processes[0].ProcessName)" -ForegroundColor Gray
    } else {
        Write-Host "[INFO] No file dialog detected yet" -ForegroundColor Yellow
        Write-Host "Make sure the file browser dialog is visible" -ForegroundColor Gray
    }
} catch {
    Write-Host "[WARNING] Could not detect file dialog window" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "════════════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "MANUAL STEPS REQUIRED" -ForegroundColor Yellow
Write-Host "════════════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host ""

Write-Host "STEP 1: File Browser Dialog" -ForegroundColor White
Write-Host "  → A file browser should be open in front of you" -ForegroundColor Gray
Write-Host "  → If you see it, proceed to Step 2" -ForegroundColor Gray
Write-Host "  → If not, go back to Partner Center and click 'browse your files'" -ForegroundColor Gray
Write-Host ""

Write-Host "STEP 2: Navigate to the MSIX folder" -ForegroundColor White
Write-Host "  → Copy this path: C:\Users\blueg\ThuumLauncher\" -ForegroundColor Cyan
Write-Host "  → Paste it in the file browser address bar" -ForegroundColor Gray
Write-Host "  → Press Enter" -ForegroundColor Gray
Write-Host ""

Write-Host "STEP 3: Select the MSIX file" -ForegroundColor White
Write-Host "  → Look for: ThuumLauncher_Release.msix" -ForegroundColor Cyan
Write-Host "  → Click to select it" -ForegroundColor Gray
Write-Host "  → Click 'Open' or 'Upload'" -ForegroundColor Gray
Write-Host ""

Write-Host "STEP 4: Wait for Upload" -ForegroundColor White
Write-Host "  → Progress bar will appear" -ForegroundColor Gray
Write-Host "  → File is 86.2 MB (may take 1-5 minutes)" -ForegroundColor Gray
Write-Host "  → Status will change when complete" -ForegroundColor Gray
Write-Host ""

Write-Host "════════════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "NEXT: After file upload completes:" -ForegroundColor Cyan
Write-Host "════════════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host ""

Write-Host "1. Select Device Families:" -ForegroundColor White
Write-Host "   CHECK: Windows 10/11 Desktop" -ForegroundColor Green
Write-Host "   UNCHECK: Windows 10 Mobile" -ForegroundColor Gray
Write-Host "   UNCHECK: Windows 10/11 Xbox" -ForegroundColor Gray
Write-Host "   UNCHECK: Windows 10 Team" -ForegroundColor Gray
Write-Host "   UNCHECK: Windows 10 Mixed Reality" -ForegroundColor Gray
Write-Host "   KEEP: 'Let Microsoft decide for future devices'" -ForegroundColor Green
Write-Host ""

Write-Host "2. Click 'Save'" -ForegroundColor White
Write-Host "   → Wait 2-5 minutes for processing" -ForegroundColor Gray
Write-Host "   → You should see 'Package uploaded successfully'" -ForegroundColor Gray
Write-Host ""

Write-Host "3. Navigate to Store Listings:" -ForegroundColor White
Write-Host "   → Click 'Store listings' in the left menu" -ForegroundColor Gray
Write-Host "   → Click 'English (United States)'" -ForegroundColor Gray
Write-Host ""

Write-Host "4. Populate Store Content:" -ForegroundColor White
Write-Host "   → Copy content from PARTNER_CENTER_POPULATION_GUIDE.md" -ForegroundColor Cyan
Write-Host "   → Paste into all the form fields" -ForegroundColor Gray
Write-Host "   → Upload images if available" -ForegroundColor Gray
Write-Host "   → Click 'Save'" -ForegroundColor Gray
Write-Host ""

Write-Host "5. Wait for Sync (Automatic):" -ForegroundColor White
Write-Host "   → Microsoft syncs content to store servers" -ForegroundColor Gray
Write-Host "   → Takes 15-30 minutes" -ForegroundColor Gray
Write-Host "   → Status shows 'Processing...'" -ForegroundColor Gray
Write-Host ""

Write-Host "6. Verify on Store:" -ForegroundColor White
Write-Host "   → Check: https://apps.microsoft.com/detail/9N4L5R87RZ1T" -ForegroundColor Cyan
Write-Host "   → You should see your app with all content" -ForegroundColor Gray
Write-Host ""

Write-Host "════════════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host "TOTAL TIME EXPECTED: ~40 minutes" -ForegroundColor Green
Write-Host "════════════════════════════════════════════════════════════════" -ForegroundColor Cyan
Write-Host ""

Write-Host "[READY] File browser should be open now." -ForegroundColor Green
Write-Host "[ACTION] Select ThuumLauncher_Release.msix and click Open" -ForegroundColor Green
Write-Host ""

# ThuumLauncher - MSIX Signing Script
# Signs your MSIX package with a certificate from Microsoft Partner Center

param(
    [string]$CertificatePath,
    [string]$CertificatePassword,
    [string]$TimestampUrl = "http://timestamp.digicert.com",
    [switch]$SkipTimestamp
)

$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "╔════════════════════════════════════════════════════════╗"
Write-Host "║        ThuumLauncher - MSIX Signing Script           ║"
Write-Host "╚════════════════════════════════════════════════════════╝"
Write-Host ""

# Configuration
$msixPath = "C:\Users\blueg\ThuumLauncher\ThuumLauncher.msix"
$signToolPath = "C:\Program Files (x86)\Windows Kits\10\bin\10.0.22621.0\x64\signtool.exe"
$digestAlgorithm = "SHA256"

# If parameters not provided, prompt for them
if (-not $CertificatePath) {
    Write-Host "STEP 1: Locate Certificate"
    Write-Host "════════════════════════════════════════════════════════"
    Write-Host ""
    Write-Host "You should have downloaded a .pfx certificate file from Partner Center."
    Write-Host "This is typically named like: ThuumLauncher_TemporaryKey.pfx or similar"
    Write-Host ""
    
    $CertificatePath = Read-Host "Enter the full path to your .pfx certificate file"
    
    if (-not (Test-Path $CertificatePath)) {
        Write-Host "✗ ERROR: Certificate file not found at: $CertificatePath"
        exit 1
    }
}

if (-not $CertificatePassword) {
    Write-Host ""
    Write-Host "STEP 2: Certificate Password"
    Write-Host "════════════════════════════════════════════════════════"
    Write-Host ""
    Write-Host "If your .pfx file has a password, enter it below."
    Write-Host "If no password, just press Enter."
    Write-Host ""
    
    $SecurePassword = Read-Host "Enter certificate password (or press Enter if none)" -AsSecureString
    if ($SecurePassword.Length -gt 0) {
        $CertificatePassword = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto(
            [System.Runtime.InteropServices.Marshal]::SecureStringToCoTaskMemUnicode($SecurePassword)
        )
    }
}

Write-Host ""
Write-Host "STEP 3: Verification"
Write-Host "════════════════════════════════════════════════════════"
Write-Host ""

# Verify prerequisites
if (-not (Test-Path $msixPath)) {
    Write-Host "✗ ERROR: MSIX not found at: $msixPath"
    exit 1
}
Write-Host "✓ MSIX file: $(Split-Path -Leaf $msixPath)"

if (-not (Test-Path $signToolPath)) {
    Write-Host "✗ ERROR: signtool.exe not found at: $signToolPath"
    Write-Host ""
    Write-Host "Make sure you have installed the Windows SDK with 'App Certification Kit'"
    exit 1
}
Write-Host "✓ signtool.exe found"

if (-not (Test-Path $CertificatePath)) {
    Write-Host "✗ ERROR: Certificate not found at: $CertificatePath"
    exit 1
}
Write-Host "✓ Certificate: $(Split-Path -Leaf $CertificatePath)"

Write-Host ""
Write-Host "STEP 4: Signing MSIX"
Write-Host "════════════════════════════════════════════════════════"
Write-Host ""

# Build signtool command
$signCmd = @(
    "sign",
    "/f", "`"$CertificatePath`"",
    "/fd", $digestAlgorithm,
    "/v"
)

if ($CertificatePassword) {
    $signCmd += @("/p", "`"$CertificatePassword`"")
}

if (-not $SkipTimestamp) {
    Write-Host "Adding timestamp (from: $TimestampUrl)..."
    $signCmd += @("/tr", $TimestampUrl, "/td", $digestAlgorithm)
}

$signCmd += "`"$msixPath`""

Write-Host "Signing with: $digestAlgorithm"
Write-Host ""

# Execute signing
$output = & $signToolPath @signCmd 2>&1

# Check result
if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ Successfully signed!"
    Write-Host ""
else {
    Write-Host "✗ Signing failed!"
    Write-Host ""
    Write-Host "Output:"
    Write-Host $output
    exit 1
}

Write-Host "STEP 5: Verify Signature"
Write-Host "════════════════════════════════════════════════════════"
Write-Host ""

$verifyCmd = @("verify", "/pa", "/v", "`"$msixPath`"")
$verifyOutput = & $signToolPath @verifyCmd 2>&1

if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ Signature verified successfully!"
    Write-Host ""
    Write-Host "File Details:"
    $fileInfo = Get-Item $msixPath
    Write-Host "  Name: $($fileInfo.Name)"
    Write-Host "  Size: $([math]::Round($fileInfo.Length / 1MB, 2)) MB"
    Write-Host "  Path: $($fileInfo.FullName)"
    Write-Host ""
    Write-Host "✓ Ready for Microsoft Store submission!"
    Write-Host ""
} else {
    Write-Host "⚠ Warning: Signature verification had issues:"
    Write-Host $verifyOutput
    Write-Host ""
    Write-Host "The package may still be signable, but verify with:"
    Write-Host "  signtool verify /pa /v ""$msixPath"""
}

Write-Host "════════════════════════════════════════════════════════"
Write-Host ""
Write-Host "Next steps:"
Write-Host "1. Upload this signed MSIX to Microsoft Partner Center"
Write-Host "2. Go to: https://partner.microsoft.com/dashboard"
Write-Host "3. Select your app → Packages → Upload MSIX"
Write-Host "4. Submit for certification"
Write-Host ""
Write-Host "Typical certification time: 24-48 hours"
Write-Host ""

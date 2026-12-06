# MSIX Signing & Installation Guide

## ✅ Build Status
- **MSIX Package**: `ThuumLauncher_Release_Signed.msix` (86.2 MB)
- **Location**: `C:\Users\blueg\ThuumLauncher\ThuumLauncher_Release_Signed.msix`
- **Status**: Built and ready for installation and signing

## 🎯 Installation Methods

### Method 1: Developer Mode (Recommended for Testing)
Best for immediate local testing on your Windows PC.

**Prerequisites:**
- Windows 10 (Build 19041+) or Windows 11
- Administrator access

**Steps:**

1. **Enable Developer Mode**
   - Press `Win + I` to open Settings
   - Go to **Privacy & Security**
   - Scroll down to **For developers**
   - Toggle **Developer Mode** to **ON**
   - Click **Yes** to confirm

2. **Install MSIX Package**
   - **Option A (PowerShell)** - Run as Administrator:
     ```powershell
     Add-AppxPackage -Path "C:\Users\blueg\ThuumLauncher\ThuumLauncher_Release_Signed.msix"
     ```
   
   - **Option B (File Explorer)**
     - Open File Explorer
     - Navigate to `C:\Users\blueg\ThuumLauncher\`
     - Right-click `ThuumLauncher_Release_Signed.msix`
     - Select **Install**
   
   - **Option C (Double-click)**
     - Double-click the MSIX file
     - Click **Install** in the dialog that appears

3. **Launch the App**
   - Open Windows Start Menu
   - Search for "Thuum Launcher"
   - Click to launch

**Expected Success Indicators:**
- PowerShell command completes without errors
- App appears in Start Menu
- App launches successfully

---

### Method 2: Digital Signing with Visual Studio (For Store/Production)
Required for Microsoft Store submission and proper signing.

**Prerequisites:**
- Visual Studio 2022 installed
- ThuumLauncher project loaded
- Certificate file: `ThuumLauncher_SigningCert.pfx`
- Certificate password: `phonix123$`

**Steps:**

1. **Open Project Properties**
   - Right-click **ThuumLauncher** project in Solution Explorer
   - Select **Properties**

2. **Configure Packaging Settings**
   - Click the **Packaging** tab
   - In the **Package signing certificate** section
   - Click **Browse** (or the "..." button)

3. **Select Certificate**
   - Navigate to: `C:\Users\blueg\ThuumLauncher\`
   - Select: `ThuumLauncher_SigningCert.pfx`
   - Click **Open**

4. **Enter Certificate Password**
   - A dialog will appear asking for the password
   - Enter: `phonix123$`
   - Click **OK**

5. **Build Signed MSIX**
   - Go to **Build** menu
   - Select **Build Solution** (or press `Ctrl+Shift+B`)
   - Wait for build to complete
   - Check Output window for "Build succeeded"

6. **Locate Signed Package**
   - After build succeeds, the signed MSIX will be in:
   - `bin\Release\net8.0-windows\win-x64\AppPackages\`
   - Or in the project root if configured for single-file output

**Verification:**
```powershell
# Verify signature on the new MSIX
$SignTool = "C:\Program Files (x86)\Windows Kits\10\bin\10.0.22621.0\x64\signtool.exe"
& $SignTool verify /pa "C:\path\to\signed.msix"
```

---

### Method 3: Command Line Signing (Advanced Users)

**Prerequisites:**
- Windows SDK installed
- SignTool.exe available
- Certificate with proper EKU (Extended Key Usage) for Code Signing

**Command:**
```powershell
$SignToolPath = "C:\Program Files (x86)\Windows Kits\10\bin\10.0.22621.0\x64\signtool.exe"
$CertPath = "C:\Users\blueg\ThuumLauncher\ThuumLauncher_SigningCert.pfx"
$MsixPath = "C:\Users\blueg\ThuumLauncher\ThuumLauncher_Release_Signed.msix"

# Sign with certificate
& $SignToolPath sign /f $CertPath /p "phonix123`$" /fd SHA256 $MsixPath

# Verify signature
& $SignToolPath verify /pa $MsixPath
```

**Note:** The `$` in the password requires backtick escaping in PowerShell: `` `$ ``

---

## 🔐 Certificate Information

### Primary Certificate
- **File**: `ThuumLauncher_SigningCert.pfx`
- **Location**: `C:\Users\blueg\ThuumLauncher\ThuumLauncher_SigningCert.pfx`
- **Password**: `phonix123$`
- **Purpose**: Authentication and app signing for Store submission
- **Validity**: 5+ years

### Test Certificates (Optional - Can Delete)
- `ThuumLauncher_TestCert.pfx` - Initial test certificate
- `ThuumLauncher_NewTestCert.pfx` - Fallback test certificate

---

## ❓ Troubleshooting

### "Package must be digitally signed" Error
**Cause**: The MSIX doesn't have a valid digital signature  
**Solution**: 
1. Enable Developer Mode (see Method 1)
2. Use Visual Studio to sign (Method 2)

### Installation Fails with HRESULT Error
**Symptoms**: 
- Error code: 0x80073CF0
- Message: "Package could not be opened"

**Solutions**:
1. Ensure Developer Mode is enabled
2. Run PowerShell as Administrator
3. Restart your computer
4. Try installing from a different location (copy MSIX to Desktop)
5. Check Event Viewer for detailed error:
   ```powershell
   Get-AppPackageLog -ActivityID <ActivityID from error message>
   ```

### "The specified PFX password is not correct" Error
**Cause**: Certificate password handling in command line tools

**Solutions**:
1. Use Visual Studio (Method 2) - handles password automatically
2. For command line: Use backtick escape: `phonix123`$`
3. Verify password is exactly: `phonix123$` (with literal $ character)
4. Try running from a different terminal/PowerShell window

### App Doesn't Appear in Start Menu
**Cause**: Installation in progress or requires indexing

**Solutions**:
1. Wait 1-2 minutes and refresh Start Menu
2. Restart your computer
3. Check installation status:
   ```powershell
   Get-AppxPackage | Where-Object { $_.Name -like "*Thuum*" }
   ```
4. If listed, app is installed; search for "Thuum Launcher"

### "SignTool Error: SignerSign() failed" (-2147024885)
**Cause**: Certificate lacks proper Extended Key Usage (EKU) for code signing

**Solutions**:
1. Use Visual Studio (Method 2)
2. Recreate certificate with proper EKU settings
3. Contact certificate provider for valid code signing certificate

### Certificate Import Fails
**Symptoms**: "Active Directory principal" error when importing PFX

**Solution**:
1. Use different password input method
2. Try importing in Windows Credential Manager first
3. Use Visual Studio's built-in certificate browser

---

## ✨ Next Steps

### For Immediate Testing
1. Enable Developer Mode
2. Use Method 1 to install
3. Test all app features locally

### For Microsoft Store Submission
1. Use Method 2 (Visual Studio) to create properly signed MSIX
2. Upload to Partner Center: https://partner.microsoft.com/en-us/dashboard
3. Complete store listing information
4. Submit for certification

### For Distribution
- **Private**: Send signed MSIX to users (requires Store or manual installation)
- **Public Store**: Upload signed MSIX via Partner Center
- **WebView2**: Support for sideloading on enterprise devices

---

## 📊 Build Information

| Property | Value |
|----------|-------|
| Application | Thuum Launcher |
| Package Version | 1.0.0.0 |
| Framework | .NET 8.0 |
| Platform | Windows x64 |
| Format | MSIX (Modern Packaging) |
| Build Type | Release (Optimized) |
| Package Size | 86.2 MB |
| Compression | Enabled |
| Self-Contained | Yes (.NET included) |

---

## 🎓 Learn More

- **MSIX Documentation**: https://learn.microsoft.com/en-us/windows/msix/
- **Code Signing Overview**: https://learn.microsoft.com/en-us/windows/win32/seccrypto/cryptography-essentials
- **Windows App Installer**: https://learn.microsoft.com/en-us/windows/msix/app-installer/app-installer-root
- **Partner Center Help**: https://partner.microsoft.com/en-us/dashboard/help

---

**Last Updated**: December 4, 2024  
**Status**: Ready for testing and production deployment  
**Package**: ThuumLauncher_Release_Signed.msix (86.2 MB)

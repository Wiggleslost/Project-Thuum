# Microsoft Thuum - Quick Command Reference

## 🚀 Essential Commands

### Getting Started
```powershell
# Navigate to project
cd C:\Users\blueg\ThuumLauncher

# Launch interactive menu (EASIEST)
.\start.bat

# Or run full automated build
.\Deploy.ps1
```

### Manual Build Steps
```powershell
# 1. Restore NuGet packages
dotnet restore

# 2. Build in Release mode
dotnet build --configuration Release --runtime win-x64

# 3. Publish self-contained
dotnet publish -c Release -r win-x64 --self-contained

# 4. Run app (Debug mode)
dotnet run
```

### MSIX Packaging
```powershell
# Using Visual Studio:
# 1. Right-click project
# 2. Select "Publish" or "Create App Packages"
# 3. Configure and generate

# Using Command Line (requires Windows SDK):
# MakeAppx pack /d "bin\Release\net8.0-windows10.0.22621.0\win-x64\publish" /p ThuumLauncher.msix
```

### Installation & Testing
```powershell
# Install MSIX package (run as Admin)
Add-AppxPackage -Path "C:\Users\blueg\ThuumLauncher\ThuumLauncher.msix"

# List installed apps
Get-AppxPackage | Where-Object {$_.Name -like "*Thuum*"}

# Uninstall app
Get-AppxPackage | Where-Object {$_.Name -like "*Thuum*"} | Remove-AppxPackage
```

### Cleanup
```powershell
# Clean build artifacts
dotnet clean

# Remove build outputs
Remove-Item bin -Recurse -Force
Remove-Item obj -Recurse -Force

# Remove published files
Remove-Item bin\Release -Recurse -Force
```

---

## 📚 Documentation Commands

### View Documentation
```powershell
# View README (full documentation)
notepad README.md

# View quick start
notepad QUICKSTART.md

# View asset specifications
notepad ASSETS_GUIDE.md

# View project summary
notepad PROJECT_SUMMARY.md

# View store checklist
notepad STORE_SUBMISSION_CHECKLIST.md

# View resources
notepad RESOURCES.md

# View file listing
notepad FILE_LISTING.md
```

---

## 🔧 Troubleshooting Commands

### Check .NET Installation
```powershell
# Check .NET version
dotnet --version

# List installed SDKs
dotnet --list-sdks

# List installed runtimes
dotnet --list-runtimes
```

### Project Information
```powershell
# Check project structure
tree /F /L 2

# Get file count
Get-ChildItem -Recurse -File | Measure-Object | Select-Object Count

# Get total size
Get-ChildItem -Recurse -File | Measure-Object -Property Length -Sum

# List all files
Get-ChildItem -Recurse -File | Select-Object FullName
```

### Visual Studio Related
```powershell
# Open project in Visual Studio
start . ThuumLauncher.csproj

# Clean solution
dotnet clean

# Restore and build
dotnet build --restore

# Build and test
dotnet build --configuration Release --no-restore
```

---

## 🎯 Development Workflow

### Quick Development Loop
```powershell
# 1. Make code changes

# 2. Build and run
dotnet run

# 3. Test changes

# 4. When ready to package
dotnet publish -c Release -r win-x64 --self-contained

# 5. Create MSIX (use Visual Studio for easiest way)
```

### Pre-Submission Checklist
```powershell
# 1. Full clean build
dotnet clean
dotnet build --configuration Release --runtime win-x64 --no-restore

# 2. Run tests (if any)
dotnet test

# 3. Verify no warnings
# Check output for warnings and fix

# 4. Create MSIX and test
.\Deploy.ps1 -SkipTest  # Create MSIX without testing
# Or: .\Deploy.ps1      # Full deployment with testing
```

---

## 📊 Build Configuration Options

### Common Build Configurations
```powershell
# Debug (development)
dotnet build -c Debug

# Release (production)
dotnet build -c Release

# Release with optimizations
dotnet build -c Release --self-contained -r win-x64

# Publish for distribution
dotnet publish -c Release -r win-x64 --self-contained
```

### Runtime Identifiers
```
win-x64              # Windows 64-bit (primary)
win-arm64            # Windows ARM64
win-x86              # Windows 32-bit (legacy)
```

---

## 🔐 Certificate & Signing

### Create Self-Signed Certificate (Testing)
```powershell
# Create certificate
$cert = New-SelfSignedCertificate `
  -Type Custom `
  -Subject "CN=ThuumDev" `
  -KeyUsage DigitalSignature `
  -FriendlyName "Thuum Dev Certificate" `
  -CertStoreLocation "Cert:\CurrentUser\My"

# Export certificate
Export-PfxCertificate -Cert $cert -FilePath "ThuumCert.pfx" `
  -Password (ConvertTo-SecureString "password" -AsPlainText -Force)
```

### Sign MSIX (Production)
```powershell
# Using SignTool (requires Windows SDK)
signtool sign /f ThuumCert.pfx /fd sha256 /v ThuumLauncher.msix
```

---

## 📦 Microsoft Store Deployment

### Pre-Submission
```powershell
# Verify MSIX is properly formatted
MakeAppx validate /p ThuumLauncher.msix

# Check package contents
MakeAppx list /p ThuumLauncher.msix
```

### Submission Steps
1. Visit https://partner.microsoft.com
2. Create Developer Account (~$19)
3. Register app name "Microsoft Thuum"
4. Upload MSIX package
5. Add descriptions and screenshots
6. Submit for review

---

## 🐛 Common Errors & Fixes

### Error: .NET SDK not found
```powershell
# Install .NET 8.0
winget install Microsoft.DotNet.SDK.8

# Or download from https://dotnet.microsoft.com/download
```

### Error: NuGet package restore fails
```powershell
# Clear NuGet cache
dotnet nuget locals all --clear

# Restore packages
dotnet restore --no-cache
```

### Error: MSIX installation fails
```powershell
# Trust developer certificate
$cert = Get-ChildItem Cert:\CurrentUser\My | Where-Object {$_.Subject -like "*ThuumDev*"}
Export-Certificate -Cert $cert -FilePath ThuumCert.cer
Import-Certificate -FilePath ThuumCert.cer -CertStoreLocation Cert:\CurrentUser\TrustedPeople
```

### Error: App crashes
```powershell
# Check Event Viewer logs
Get-WinEvent -FilterHashtable @{LogName='Application'; ProviderName='ThuumLauncher'} -MaxEvents 10

# Run in Debug mode
dotnet run --configuration Debug
```

---

## ⚡ Performance Commands

### Monitor App Performance
```powershell
# Check memory usage of running app
Get-Process | Where-Object {$_.Name -like "*Thuum*"} | Select-Object Name, WorkingSet

# Check CPU usage
Get-Process | Where-Object {$_.Name -like "*Thuum*"} | Select-Object Name, CPU

# Monitor in real-time
while($true) { 
  Get-Process | Where-Object {$_.Name -like "*Thuum*"} 
  Start-Sleep -Seconds 1 
}
```

---

## 📋 Batch Operations

### Backup Project
```powershell
# Create backup
Compress-Archive -Path "C:\Users\blueg\ThuumLauncher" `
  -DestinationPath "C:\Users\blueg\ThuumLauncher_backup.zip"
```

### Reset Project (Remove all build artifacts)
```powershell
# Clean everything except source
Remove-Item bin -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item obj -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item ".vs" -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item "*.msix" -Force -ErrorAction SilentlyContinue

# Restore from scratch
dotnet clean
dotnet restore
```

---

## 🔄 Git Commands (If Using Version Control)

### Initialize Git Repository
```powershell
cd C:\Users\blueg\ThuumLauncher
git init
git add .
git commit -m "Initial commit: Microsoft Thuum game launcher"
```

### Regular Git Workflow
```powershell
# Check status
git status

# Add changes
git add .

# Commit
git commit -m "Description of changes"

# Push to remote
git push origin main
```

---

## 📞 Quick Reference Table

| Task | Command |
|------|---------|
| **Start** | `.\start.bat` |
| **Build** | `dotnet build -c Release --runtime win-x64` |
| **Publish** | `dotnet publish -c Release -r win-x64 --self-contained` |
| **Run** | `dotnet run` |
| **Clean** | `dotnet clean` |
| **Restore** | `dotnet restore` |
| **Install MSIX** | `Add-AppxPackage -Path "ThuumLauncher.msix"` |
| **Uninstall** | `Get-AppxPackage \| Where-Object {$_.Name -like "*Thuum*"} \| Remove-AppxPackage` |
| **Full Deploy** | `.\Deploy.ps1` |
| **View README** | `notepad README.md` |
| **View Docs** | `.\start.bat` then choose option 3 |

---

## 💾 File Locations

| Item | Path |
|------|------|
| **Project Root** | `C:\Users\blueg\ThuumLauncher` |
| **Source Code** | `C:\Users\blueg\ThuumLauncher\*.xaml.cs` |
| **Build Output** | `C:\Users\blueg\ThuumLauncher\bin\Release` |
| **Published App** | `C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows10.0.22621.0\win-x64\publish` |
| **MSIX Package** | `C:\Users\blueg\ThuumLauncher\ThuumLauncher.msix` |
| **Documentation** | `C:\Users\blueg\ThuumLauncher\*.md` |

---

## 🎓 Learning Resources

| Resource | URL |
|----------|-----|
| **.NET CLI Reference** | https://learn.microsoft.com/en-us/dotnet/core/tools/ |
| **PowerShell Docs** | https://learn.microsoft.com/en-us/powershell/ |
| **MSIX Docs** | https://learn.microsoft.com/en-us/windows/msix/ |
| **WinUI 3** | https://learn.microsoft.com/en-us/windows/apps/winui/ |

---

**Save this file for quick command reference during development!**

Generated: November 28, 2026

# Microsoft Thuum - Quick Start Guide

## 🚀 Getting Started (5 Minutes)

### Prerequisites
- ✅ Windows 10 (Build 19041+) or Windows 11
- ✅ .NET 8.0 SDK ([Download](https://dotnet.microsoft.com/download))
- ✅ Visual Studio 2022 (Optional, but recommended)

---

## 📋 Step 1: Initial Setup

```powershell
# Navigate to project
cd C:\Users\blueg\ThuumLauncher

# Restore dependencies
dotnet restore
```

---

## 🔨 Step 2: Build the Application

### Option A: Using Batch Script (Windows)
```batch
cd C:\Users\blueg\ThuumLauncher
build.bat
```

### Option B: Using PowerShell Script
```powershell
cd C:\Users\blueg\ThuumLauncher
.\build.ps1
```

### Option C: Manual Build
```powershell
dotnet build --configuration Release --runtime win-x64
```

---

## 📦 Step 3: Create MSIX Package

### Method 1: Visual Studio (Easiest)

1. Open Visual Studio 2022
2. File → Open → Select `ThuumLauncher.csproj`
3. Right-click project → **Publish**
4. Select **Create App Packages** (or **Package Application**)
5. Configure:
   - Version: `1.0.0.0`
   - Target: `x64` or `ARM64`
   - Certificate: Create self-signed (for testing)
6. Click **Create**
7. Find MSIX in `AppPackages/` folder

### Method 2: Windows SDK (Advanced)

```powershell
# 1. Publish the app first
dotnet publish -c Release -r win-x64 --self-contained

# 2. Create self-signed certificate (testing only)
New-SelfSignedCertificate `
  -Type Custom `
  -Subject "CN=ThuumDev" `
  -KeyUsage DigitalSignature `
  -FriendlyName "Thuum Dev" `
  -CertStoreLocation "Cert:\CurrentUser\My"

# 3. Find certificate thumbprint
Get-ChildItem Cert:\CurrentUser\My | Where-Object {$_.Subject -like "*ThuumDev*"}

# 4. Use MakeAppx (from Windows SDK)
MakeAppx pack /d "bin\Release\net8.0-windows10.0.22621.0\win-x64\publish" /p ThuumLauncher.msix
```

---

## 📲 Step 4: Install & Test

### Install MSIX Package

```powershell
# PowerShell (Run as Administrator)
Add-AppxPackage -Path "C:\Users\blueg\ThuumLauncher\AppPackages\ThuumLauncher.msix"

# Or double-click the .msix file in File Explorer
```

### Launch Application
- Search for "Microsoft Thuum" in Windows Start Menu
- Or find in Apps & features → Microsoft Thuum → Launch

### Uninstall
```powershell
# Remove the app
Get-AppxPackage | Where-Object {$_.Name -like "*Thuum*"} | Remove-AppxPackage
```

---

## 🎮 Testing Features

After installation, test these features:

- ✅ **View Game Library** - Displays sample games
- ✅ **Search Games** - Type in search box to filter
- ✅ **Game Details** - Click a game to view details
- ✅ **Settings Panel** - Click Settings button (bottom left)
- ✅ **Dark Theme** - Built-in dark mode support
- ✅ **Launch Game** - Try launching a game (if path valid)

---

## 🛠️ Troubleshooting

### "Cannot find .NET 8.0 SDK"
```powershell
# Install .NET 8.0
winget install Microsoft.DotNet.SDK.8
# Or download from https://dotnet.microsoft.com/download
```

### "App won't install - Certificate error"
```powershell
# Trust the developer certificate
# PowerShell (Admin):
$cert = Get-ChildItem Cert:\CurrentUser\My | Where-Object {$_.Subject -like "*ThuumDev*"}
Export-Certificate -Cert $cert -FilePath ThuumCert.cer
Import-Certificate -FilePath ThuumCert.cer -CertStoreLocation Cert:\CurrentUser\TrustedPeople
```

### "App crashes on launch"
1. Check Event Viewer for error details
   - Event Viewer → Windows Logs → Application
   - Look for "ThuumLauncher" errors
2. Rebuild in Debug mode: `dotnet build -c Debug`
3. Run with logging enabled

### "Missing visual assets"
- Create PNG files in `Assets/` folder
- Sizes: 44x44, 150x150, 50x50, 620x300 pixels
- See [ASSETS_GUIDE.md](ASSETS_GUIDE.md) for details

---

## 📤 Prepare for Microsoft Store

### Pre-Submission Checklist
- ✅ App fully functional and tested
- ✅ Create visual assets (icons, screenshots)
- ✅ Write app description and privacy policy
- ✅ Test MSIX on clean Windows installation
- ✅ Prepare screenshots (3-9, 1920x1080 each)

### Next Steps
1. Create [Microsoft Developer Account](https://partner.microsoft.com) (~$19 USD)
2. Register "Microsoft Thuum" app name
3. Upload MSIX package
4. Add descriptions, screenshots, and metadata
5. Submit for certification (~1-3 days)
6. App published to Microsoft Store! 🎉

---

## 📚 Additional Resources

| Resource | Link |
|----------|------|
| **Full README** | [README.md](README.md) |
| **Assets Guide** | [ASSETS_GUIDE.md](ASSETS_GUIDE.md) |
| **Microsoft Store Docs** | https://docs.microsoft.com/en-us/windows/msix/ |
| **.NET 8 Documentation** | https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-8 |
| **WinUI 3 Guide** | https://learn.microsoft.com/en-us/windows/apps/winui/ |
| **MSIX Packaging** | https://learn.microsoft.com/en-us/windows/msix/ |

---

## 🎯 Project Structure

```
ThuumLauncher/
├── 📄 ThuumLauncher.csproj      # Main project file
├── 📄 App.xaml / App.xaml.cs     # Application root
├── 📄 MainWindow.xaml/.cs        # Main UI window
├── 📦 Package.appxmanifest       # MSIX manifest
├── 🎨 Assets/                    # Visual assets (icons, etc.)
├── 📂 Models/
│   └── Game.cs                   # Game data model
├── 📂 Properties/
│   └── Default.rd.xml            # Runtime directives
├── 🔨 build.bat / build.ps1      # Build scripts
├── 📖 README.md                  # Full documentation
└── 📖 ASSETS_GUIDE.md            # Asset specifications
```

---

## 🔄 Development Workflow

```
1. Make code changes in Visual Studio / Code editor
2. Run: dotnet build
3. Run: dotnet run
4. When ready to package: dotnet publish
5. Create MSIX via Visual Studio or MakeAppx
6. Test MSIX installation: Add-AppxPackage
7. Ready for Store submission!
```

---

## 💡 Tips for Success

1. **Test Early**: Install and test MSIX before submitting
2. **Quality Assets**: Good icons/screenshots boost store visibility
3. **Clear Description**: Write clear, compelling app description
4. **Privacy Policy**: Create and link privacy policy
5. **Support Email**: Include email for user support
6. **Regular Updates**: Plan update schedule for improvements

---

## 📞 Support

- **Issues**: Check [troubleshooting section](README.md#troubleshooting)
- **Microsoft Docs**: https://docs.microsoft.com/en-us/windows/msix/
- **Community**: Stack Overflow, Microsoft Learn, GitHub

---

**🎉 You're all set! Start building your game launcher empire!**

Generated: November 28, 2026
Version: 1.0.0

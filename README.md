# Microsoft Thuum - Game Launcher
## MSIX Packaging Guide for Microsoft Store

### Project Overview
**Microsoft Thuum** is a modern game launcher application for Windows PCs. It provides:
- Game library browsing and management
- Game launching capability
- Settings management
- Search and filtering
- Modern WinUI 3 interface

### Project Structure
```
ThuumLauncher/
├── App.xaml                    # Application root
├── App.xaml.cs
├── MainWindow.xaml             # Main UI
├── MainWindow.xaml.cs
├── ThuumLauncher.csproj        # Project file
├── Package.appxmanifest        # MSIX manifest
├── app.manifest                # Windows manifest
├── Models/
│   └── Game.cs                 # Game data model
├── Properties/
│   └── Default.rd.xml          # Runtime directives
├── Assets/                     # App icons and images
│   ├── Square44x44Logo.png
│   ├── Square150x150Logo.png
│   ├── StoreLogo.png
│   └── SplashScreen.png
└── README.md                   # This file
```

### Prerequisites
1. **Visual Studio 2022** (Community or higher)
   - Desktop development with C++ workload
   - Windows App SDK extension

2. **.NET 8.0 SDK**
   - Download from https://dotnet.microsoft.com/download

3. **Windows 10/11** (Build 22621 or higher)

4. **MSIX Signing Certificate** (for production)
   - Self-signed certificate for testing
   - Code signing certificate for Store publication

### Installation Steps

#### Step 1: Clone/Setup Project
```powershell
cd C:\Users\blueg\ThuumLauncher
```

#### Step 2: Restore NuGet Packages
```powershell
dotnet restore
```

#### Step 3: Build the Project
```powershell
dotnet build --configuration Release --runtime win-x64
```

#### Step 4: Create App Icons (Optional but Recommended)
You need to create the following image assets:
- **Square44x44Logo.png** (44x44 pixels)
- **Square150x150Logo.png** (150x150 pixels)
- **StoreLogo.png** (50x50 pixels)
- **SplashScreen.png** (620x300 pixels)

Place these in the `Assets/` directory.

### Packaging as MSIX

#### Option A: Using Visual Studio (Recommended)

1. Open the project in Visual Studio 2022
2. Right-click the project → **Publish** → **Create App Packages**
3. Select **Sideload** (for testing) or **Microsoft Store** (for production)
4. Configure:
   - Version: 1.0.0.0
   - Architecture: x64 (or ARM64 for compatibility)
   - Use default or existing certificate
5. Click **Create**
6. The MSIX file will be in `AppPackages/` folder

#### Option B: Using Command Line (Advanced)

```powershell
# 1. Create a self-signed certificate (testing only)
New-SelfSignedCertificate `
  -Type Custom `
  -Subject "CN=ThuumDev" `
  -KeyUsage DigitalSignature `
  -FriendlyName "Thuum Dev Certificate" `
  -CertStoreLocation "Cert:\CurrentUser\My"

# 2. Publish the app
dotnet publish -c Release -r win-x64 --self-contained

# 3. Use MakeAppx to create MSIX (Windows SDK required)
# Note: Requires Windows SDK 10.0.26100 or higher
```

### Installation & Testing

#### Install MSIX Package
```powershell
# Using PowerShell
Add-AppxPackage -Path "C:\path\to\ThuumLauncher.msix"

# Or via File Explorer
# Double-click the .msix file and click "Install"
```

#### Uninstall
```powershell
Get-AppxPackage | Where-Object {$_.Name -like "*Thuum*"} | Remove-AppxPackage
```

### Microsoft Store Submission

#### Prerequisites
1. **Microsoft Developer Account** (~$19 USD one-time fee)
2. Partner Center account: https://partner.microsoft.com

#### Submission Steps

1. **Register App Name**
   - Go to Partner Center → Apps and games → Create a new app
   - Reserve the name "Microsoft Thuum"

2. **Prepare App Details**
   - Description
   - Category: Games or Utilities
   - Screenshots (3-9 images, 1920x1080 minimum)
   - Logo (300x300 PNG)
   - Feature image (1920x1080)

3. **Pricing & Availability**
   - Set as Free or Paid
   - Select markets
   - Configure pricing

4. **Upload MSIX Package**
   - Submission → Packages
   - Upload your .msix file
   - Verify package details

5. **Content Ratings**
   - Complete IARC questionnaire
   - Get automated content rating

6. **Certification Notes**
   - Add notes for Microsoft reviewers
   - Explain app functionality and testing instructions

7. **Submit for Review**
   - Review all information
   - Click "Submit to the Store"
   - Microsoft typically reviews within 1-3 business days

### Code Signing for Production

#### Create a Code Signing Certificate
```powershell
# Create certificate
$cert = New-SelfSignedCertificate `
  -Type Custom `
  -Subject "CN=Thuum Launcher" `
  -KeyUsage DigitalSignature `
  -FriendlyName "Thuum Code Signing" `
  -CertStoreLocation "Cert:\CurrentUser\My"

# Export certificate
Export-PfxCertificate -Cert $cert -FilePath "ThuumCert.pfx" -Password (ConvertTo-SecureString "password" -AsPlainText -Force)
```

#### Sign MSIX Package
```powershell
# Using SignTool (from Windows SDK)
signtool sign /f ThuumCert.pfx /fd sha256 /v ThuumLauncher.msix
```

### Features

#### Current Implementation
- ✅ Modern WinUI 3 UI
- ✅ Game library display
- ✅ Search functionality
- ✅ Game details panel
- ✅ Launch game capability
- ✅ Settings panel
- ✅ Dark theme support

#### Future Enhancements
- Cloud game library sync
- Game installation detection
- Performance monitoring
- Achievement tracking
- Social features
- Mod management

### System Requirements
- **OS**: Windows 10 (Build 19041) or Windows 11
- **Architecture**: x64, ARM64
- **RAM**: 2GB minimum
- **Disk**: 100MB
- **Display**: 1024x768 minimum

### Troubleshooting

#### "No Suitable App to handle protocol" Error
- Ensure Windows App SDK is properly installed
- Reinstall: `dotnet workload restore`

#### MSIX Won't Install
- Run PowerShell as Administrator
- Check if certificate is trusted
- Verify Windows version compatibility

#### App Crashes on Launch
- Check Event Viewer for detailed error logs
- Rebuild in Debug mode
- Run with WinDbg for debugging

### Support & Contact
- Repository: GitHub (add your repo)
- Issues: GitHub Issues
- Email: support@thuumlauncher.dev

### License
MIT License - See LICENSE file for details

---

**Last Updated**: November 28, 2026
**Version**: 1.0.0

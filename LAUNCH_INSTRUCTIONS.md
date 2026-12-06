# 🐉 Microsoft Thuum - Launch Instructions

## Quick Launch Options

### Option 1: Run the Executable (Easiest - Recommended for Testing)

```bash
# PowerShell (Recommended)
& "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\ThuumLauncher.exe"
```

**OR** using Command Prompt:
```cmd
C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\ThuumLauncher.exe
```

**OR** Double-click the executable in File Explorer:
```
C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\ThuumLauncher.exe
```

---

### Option 2: Build & Run from Source (For Developers)

**Prerequisites:**
- .NET 8.0 SDK or later ([Download](https://dotnet.microsoft.com/download))
- Git
- Visual Studio 2022 (optional, but recommended)

**Step-by-step:**

```bash
# Clone the repository
git clone https://github.com/YourUsername/ProjectThuum.git
cd ThuumLauncher

# Restore dependencies
dotnet restore

# Build the project (Release configuration)
dotnet build --configuration Release --runtime win-x64

# Run the application
dotnet run --configuration Release
```

**OR** using the build script:
```bash
# PowerShell - Run from project root
.\build.bat
```

Then run the executable from the output directory.

---

### Option 3: Run from MSIX Package

If you have the signed MSIX package (for Microsoft Store submission):

```powershell
# PowerShell (Run as Administrator)
Add-AppxPackage -Path "C:\Users\blueg\ThuumLauncher\Build\Output\ThuumLauncher_x.x.x.0_x64.msix"
```

After installation, the app will appear in:
- Start Menu → "Microsoft Thuum"
- Windows Apps search

To launch from PowerShell:
```powershell
explorer shell:appsFolder\<PackageFamilyName>!<ApplicationName>
```

---

### Option 4: Create a Windows Shortcut

**Create a shortcut on your desktop:**

1. Right-click on desktop → New → Shortcut
2. Enter location:
   ```
   C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\ThuumLauncher.exe
   ```
3. Name it: `Microsoft Thuum`
4. Click Finish

**OR** create with PowerShell:
```powershell
$DesktopPath = [System.IO.Path]::Combine([Environment]::GetFolderPath("Desktop"))
$ShortcutPath = "$DesktopPath\Microsoft Thuum.lnk"
$TargetPath = "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\ThuumLauncher.exe"
$WshShell = New-Object -ComObject WScript.Shell
$Shortcut = $WshShell.CreateShortcut($ShortcutPath)
$Shortcut.TargetPath = $TargetPath
$Shortcut.Save()
```

---

### Option 5: Launch with Debug Mode (Developers)

If you want to skip the login screen for testing:

```bash
# PowerShell
$env:THUUM_DEBUG = "true"
& "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\ThuumLauncher.exe" --debug
```

This will:
- Create a test account automatically
- Skip the Microsoft login dialog
- Load the game launcher directly
- Useful for UI testing and development

---

## GitHub README.md Badge & Launch Instructions

Here's what to add to your GitHub README:

```markdown
# 🐉 Microsoft Thuum - Game Launcher

[![.NET](https://img.shields.io/badge/.NET-8.0-blueviolet)](https://dotnet.microsoft.com/download)
[![License](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
[![Status](https://img.shields.io/badge/status-In%20Development-yellow)](https://github.com/YourUsername/ProjectThuum)

A sleek, modern game launcher for Windows PC with Xbox Game Pass integration and Microsoft authentication.

## Quick Start

### For End Users (Download & Run)

**Prerequisites:**
- Windows 10/11 (x64)
- .NET 8.0 Runtime ([Download](https://dotnet.microsoft.com/download/dotnet/8.0))

**Launch the app:**

```powershell
# Using PowerShell
& "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\ThuumLauncher.exe"
```

Or simply **double-click** the executable in File Explorer.

### For Developers (Build from Source)

```bash
# Clone repository
git clone https://github.com/YourUsername/ProjectThuum.git
cd ThuumLauncher

# Build and run
dotnet restore
dotnet build --configuration Release --runtime win-x64
dotnet run --configuration Release
```

**OR** run the build script:
```bash
.\build.bat
```

## Features

- 🎮 **Game Pass Integration** - Access 100+ games from Xbox Game Pass
- 🔐 **Microsoft Authentication** - Secure OAuth2 sign-in
- 🎨 **Modern Dark UI** - Sleek interface with dragon branding
- ⚡ **Fast Launch** - Lightweight and responsive
- 🌙 **Game Library** - Organize and search your games

## System Requirements

- **OS:** Windows 10 (22H2) or Windows 11
- **Architecture:** x64 (Intel/AMD)
- **.NET Runtime:** 8.0 or later
- **RAM:** 2GB minimum (4GB recommended)
- **Storage:** 500MB for installation

## Development

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (recommended)
- [Windows SDK](https://developer.microsoft.com/windows/downloads/windows-sdk/) (for packaging)

### Project Structure

```
ThuumLauncher/
├── App.xaml.cs              # Application startup logic
├── MainWindow.xaml          # Main launcher UI
├── LoginWindowNew.xaml      # Microsoft login form
├── GameDetailWindow.xaml    # Game details view
├── Auth/                    # OAuth2 authentication
├── Models/                  # Data models
└── Assets/                  # Game covers & branding
```

### Build Commands

```bash
# Restore NuGet packages
dotnet restore

# Build (Debug)
dotnet build

# Build (Release)
dotnet build --configuration Release --runtime win-x64

# Publish
dotnet publish -c Release -r win-x64 --self-contained

# Run
dotnet run

# Run with debug mode (skip login)
$env:THUUM_DEBUG = "true"
dotnet run -- --debug
```

## Microsoft Store

The app is currently **under review** for Microsoft Store publication. Expected launch: **December 2026**

[Partner Center Submission Status](https://partner.microsoft.com) → Microsoft Thuum

## Contributing

Contributions welcome! Areas for enhancement:

- [ ] Additional game covers and metadata
- [ ] Game search and filtering UI improvements
- [ ] Dark/Light theme toggle
- [ ] Game configuration profiles
- [ ] Performance optimization

## License

MIT License - See [LICENSE](LICENSE) file for details

## Support

Having issues? Check these resources:

- 📚 [Documentation](./docs/README.md)
- 🐛 [Issue Tracker](https://github.com/YourUsername/ProjectThuum/issues)
- 💬 [Discussions](https://github.com/YourUsername/ProjectThuum/discussions)

## Authors

- **YourName** - Initial development

## Acknowledgments

- 🎮 Xbox Game Pass catalog
- 🔐 Microsoft Authentication Library (MSAL)
- 🎨 Modern WPF UI inspiration
- 🐉 Thuum = "Shout" in Dragon language (The Elder Scrolls reference)

---

**Status:** ✅ Fully Developed | 📦 Packaging Complete | ⏳ Awaiting Store Approval

```

---

## Command-Line Launcher Scripts

### PowerShell Launcher (Save as `Launch-Thuum.ps1`)

```powershell
#!/usr/bin/env pwsh
# Microsoft Thuum - Quick Launcher
# Usage: .\Launch-Thuum.ps1

$AppPath = "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\ThuumLauncher.exe"

if (Test-Path $AppPath) {
    Write-Host "🐉 Launching Microsoft Thuum..." -ForegroundColor Cyan
    & $AppPath
} else {
    Write-Host "❌ Error: Application not found at $AppPath" -ForegroundColor Red
    Write-Host "Please run 'build.bat' first to compile the application."
    exit 1
}
```

Usage:
```bash
.\Launch-Thuum.ps1
```

---

### Batch Launcher (Save as `Launch-Thuum.bat`)

```batch
@echo off
REM Microsoft Thuum - Quick Launcher
REM Usage: Launch-Thuum.bat

setlocal enabledelayedexpansion

set "APP_PATH=C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\ThuumLauncher.exe"

if exist "!APP_PATH!" (
    echo.
    echo ====================================
    echo Launching Microsoft Thuum...
    echo ====================================
    echo.
    start "" "!APP_PATH!"
) else (
    echo.
    echo ERROR: Application not found at:
    echo !APP_PATH!
    echo.
    echo Please run 'build.bat' first to compile the application.
    echo.
    pause
    exit /b 1
)
```

Usage:
```bash
Launch-Thuum.bat
```

---

## GitHub Actions CI/CD

For automatic builds, add this to `.github/workflows/build.yml`:

```yaml
name: Build & Test

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main ]

jobs:
  build:
    runs-on: windows-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '8.0.x'
    
    - name: Restore dependencies
      run: dotnet restore
    
    - name: Build
      run: dotnet build --configuration Release --runtime win-x64
    
    - name: Publish
      run: dotnet publish -c Release -r win-x64 --self-contained
    
    - name: Upload artifacts
      uses: actions/upload-artifact@v3
      with:
        name: ThuumLauncher-Build
        path: bin/Release/net8.0-windows/win-x64/publish/
```

---

## Troubleshooting

### "Application not found"
- Ensure you've run `build.bat` or built the project
- Check the path is correct
- Verify .NET 8.0 runtime is installed

### "Failed to authenticate"
- Ensure you have internet connection
- Check Microsoft account credentials
- Try the debug mode: set `THUUM_DEBUG=true`

### "Windows Defender warning"
- This is normal for new unsigned apps
- The app is safe and can be whitelisted in Windows Defender

### ".NET Runtime not found"
- Download .NET 8.0 from [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/8.0)
- Choose "Runtime" for end users

---

## Next Steps

1. **For Players:** Download & Run (Option 1)
2. **For Developers:** Build from Source (Option 2)
3. **For Contributors:** Fork & Submit PR

**Happy gaming! 🎮🐉**

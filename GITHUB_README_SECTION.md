# GitHub README - Quick Copy/Paste Section

## For Your Project Thuum GitHub Repository README.md

---

## 🚀 Quick Start

### For End Users (Just Want to Play)

**Download and run the app:**

```powershell
# PowerShell (Recommended)
& "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\ThuumLauncher.exe"
```

Or simply **double-click** the `.exe` file in Windows File Explorer.

**Requirements:**
- Windows 10/11 (x64)
- [.NET 8.0 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)

---

### For Developers (Want to Build from Source)

**Clone and build:**

```bash
# Clone the repo
git clone https://github.com/YourUsername/ProjectThuum.git
cd ThuumLauncher

# Build and run
dotnet restore
dotnet build --configuration Release --runtime win-x64
dotnet run --configuration Release
```

**OR** run our build script:
```bash
.\build.bat
```

**Requirements:**
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 (optional but recommended)

---

### For Testing with Debug Mode (Skip Login)

```powershell
# Set debug flag
$env:THUUM_DEBUG = "true"

# Run with debug mode enabled
& "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\ThuumLauncher.exe" --debug
```

This skips the login screen and loads a test account for rapid UI testing.

---

## 📊 Project Status

| Component | Status |
|-----------|--------|
| App Development | ✅ 100% Complete |
| Core Features | ✅ Game Pass Integration, Auth |
| UI/UX | ✅ Dark Theme, Modern Design |
| Testing | ✅ Fully Tested |
| MSIX Package | ✅ Built & Signed |
| Microsoft Store | ⏳ Under Review (ETA: Dec 2026) |

---

## 🎮 Features

- 🔐 **Microsoft Authentication** - Secure OAuth2 sign-in
- 🎮 **Game Pass Integration** - 100+ games at your fingertips
- 🎨 **Modern Dark UI** - Sleek interface with dragon branding
- ⚡ **Fast Launch** - Lightweight and responsive
- 📱 **Game Library** - Browse and launch games

---

## 📁 Project Structure

```
ThuumLauncher/
├── App.xaml.cs                 # Startup logic
├── MainWindow.xaml             # Main launcher UI
├── LoginWindowNew.xaml         # Microsoft login
├── GameDetailWindow.xaml       # Game details view
├── Auth/                       # OAuth2 authentication
├── Models/                     # Data models
├── Assets/                     # Game covers & logos
├── build.bat                   # Build script
└── ThuumLauncher.csproj       # Project file
```

---

## 🛠️ Development Commands

```bash
# Restore dependencies
dotnet restore

# Build (Debug)
dotnet build

# Build (Release)
dotnet build --configuration Release --runtime win-x64

# Run
dotnet run

# Publish self-contained
dotnet publish -c Release -r win-x64 --self-contained

# Clean build artifacts
dotnet clean
```

---

## 🐛 Troubleshooting

**Q: "Application not found"**  
A: Run `build.bat` first to compile the project.

**Q: ".NET not installed"**  
A: Download from [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/8.0)

**Q: "Windows Defender warning"**  
A: Normal for new apps. It's safe, can be whitelisted.

**Q: "Failed to authenticate"**  
A: Try debug mode with `$env:THUUM_DEBUG = "true"`

---

## 📞 Support

- 📚 [Full Documentation](./LAUNCH_INSTRUCTIONS.md)
- 🐛 [Report Issues](../../issues)
- 💬 [Discussions](../../discussions)

---

## 📦 Microsoft Store

**Coming Soon!** Expected December 2026

The app is currently under review by Microsoft. Track status at [Partner Center](https://partner.microsoft.com).

---

## 📄 License

MIT License - [See LICENSE file](./LICENSE)

---

**Last Updated:** December 2026  
**Status:** ✅ Ready for Use | ⏳ Awaiting Store Approval

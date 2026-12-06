# Microsoft Thuum - Game Launcher

## Overview

**Microsoft Thuum** is a modern game launcher application built for PC, designed to manage and launch games from multiple sources including the Microsoft Game Pass, Steam, and other gaming platforms.

**Current Status:** Beta Testing Phase  
**Platform:** Windows 10/11 (64-bit)  
**Version:** 1.0.0  

---

## 🚀 Quick Start for GitHub Testing

### Option 1: Run the Published Executable (Recommended)

Copy and paste this command into PowerShell or Command Prompt:

```powershell
Start-Process "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish\ThuumLauncher.exe"
```

**Or use the batch script:**

```cmd
C:\Users\blueg\ThuumLauncher\LAUNCH_FOR_GITHUB.bat
```

### Option 2: Run from Source (Development)

```powershell
cd C:\Users\blueg\ThuumLauncher
dotnet run --configuration Release
```

### Option 3: Build and Run

```powershell
cd C:\Users\blueg\ThuumLauncher
dotnet build -c Release
dotnet bin\Release\net8.0-windows\ThuumLauncher.dll
```

---

## 📋 System Requirements

- **OS:** Windows 10 (22H2) or Windows 11
- **Architecture:** 64-bit (x64)
- **.NET Runtime:** .NET 8.0 or later
- **RAM:** Minimum 4GB (8GB recommended)
- **Storage:** 500MB free space
- **Display:** 1366x768 minimum resolution

### Download Dependencies

If you don't have .NET 8.0 Runtime installed:

```powershell
# Using Chocolatey
choco install dotnet-8.0-runtime

# Or download from Microsoft
# https://dotnet.microsoft.com/download/dotnet/8.0
```

---

## ✨ Features (Beta)

- 🎮 **Game Launcher** - Browse and launch games from various sources
- 🔐 **Microsoft OAuth2 Authentication** - Secure login with Microsoft accounts
- 🎮 **Gamepad Support** - Full Xbox controller compatibility
- 📚 **Game Catalog** - Microsoft Game Pass integration
- 🎨 **Modern UI** - Clean, intuitive Windows desktop application
- ⚙️ **Settings Management** - Customizable preferences and options

---

## 🧪 Testing Instructions

### Basic Functionality Test

1. **Launch the Application**
   - Run the executable or use one of the launch commands above
   - Verify the main window appears with the game launcher interface

2. **Login Test**
   - Click on "Login" or "Sign In" button
   - Use your Microsoft account credentials
   - Verify authentication succeeds
   - Check that your profile information displays correctly

3. **Game Catalog Test**
   - Browse the available games list
   - Verify game thumbnails and information load correctly
   - Test search and filter functionality (if available)

4. **Gamepad Test (if you have an Xbox controller)**
   - Connect an Xbox controller to your PC
   - Launch the app
   - Test navigation using the D-pad
   - Verify button inputs work correctly

5. **Settings Test**
   - Access the Settings menu
   - Test enabling/disabling features
   - Verify settings persist after restart

### Known Issues & Limitations (Beta)

- Initial catalog loading may take 10-15 seconds
- Some older graphics cards may require updated drivers
- Kinect voice commands not yet implemented in this beta
- Xbox integration limited to Game Pass titles

---

## 📁 Project Structure

```
ThuumLauncher/
├── ThuumLauncher/              # Main application project
│   ├── App.xaml                # Application entry point
│   ├── MainWindow.xaml         # Main UI window
│   ├── Services/               # Service layer
│   │   ├── AuthService.cs      # Microsoft OAuth authentication
│   │   ├── GameService.cs      # Game catalog management
│   │   └── GamepadService.cs   # Xbox controller support
│   ├── ViewModels/             # MVVM ViewModels
│   └── Models/                 # Data models
├── bin/Release/net8.0-windows/win-x64/publish/  # Published executable
└── ThuumLauncher.sln           # Solution file
```

---

## 🔧 Development

### Prerequisites

- Visual Studio 2022 or later (or VS Code with C# extension)
- .NET 8.0 SDK
- Git

### Clone and Build

```powershell
git clone https://github.com/YourUsername/ProjectThuum.git
cd ProjectThuum/ThuumLauncher
dotnet build -c Release
```

### Run Tests

```powershell
dotnet test
```

---

## 🔐 Authentication

The application uses **Microsoft OAuth2** for secure authentication:

- No passwords are stored locally
- Authentication tokens are securely managed
- Logout clears all session data
- Support for multiple Microsoft accounts

**First Time Setup:**
1. Launch the app
2. Click "Login with Microsoft"
3. Complete the Microsoft account authentication flow
4. Grant permissions when prompted
5. Return to the app - you're ready to go!

---

## 🎮 Gamepad Support

Full Xbox controller support is included:

| Input | Action |
|-------|--------|
| D-Pad Up/Down | Navigate menu |
| D-Pad Left/Right | Browse categories |
| A Button | Select/Launch |
| B Button | Back/Cancel |
| X Button | Favorites toggle |
| Y Button | Settings menu |
| LB/RB | Quick filters |
| Start | Main menu |

---

## 📊 Telemetry & Privacy

- Application collects minimal telemetry data
- No personal data beyond your Microsoft account profile
- Game launch metrics only (for optimization)
- Full privacy controls in Settings
- No data sold to third parties

---

## 🐛 Reporting Issues

Found a bug? Help us improve:

1. **Document the Issue:**
   - App version: 1.0.0
   - Windows version: (e.g., Windows 11 22H2)
   - Steps to reproduce
   - Expected vs. actual behavior
   - Screenshots if applicable

2. **Submit on GitHub:**
   - Open an Issue in the repository
   - Use the bug report template
   - Include system information from Settings → About

---

## 📄 License & Credits

**Microsoft Thuum** © 2024

Built with:
- .NET 8.0
- Windows Presentation Foundation (WPF)
- Microsoft Graph API
- Xbox Services API

Credit to Microsoft for platforms, APIs, and services used.

---

## 🤝 Contributing

We welcome contributions! Please:

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/YourFeature`
3. Commit changes: `git commit -m "Add YourFeature"`
4. Push to branch: `git push origin feature/YourFeature`
5. Submit a Pull Request

---

## 📞 Support

- **Issues:** Use the GitHub Issues tab
- **Discussions:** Share ideas in GitHub Discussions
- **Email:** [Support contact if applicable]

---

## 🗺️ Roadmap

**v1.0.0 (Current - Beta)**
- Core launcher functionality
- Microsoft OAuth authentication
- Gamepad support
- Game Pass integration

**v1.1.0 (Planned)**
- Steam integration
- Epic Games integration
- Cloud save management
- Game installation management

**v2.0.0 (Planned)**
- Voice commands
- Advanced statistics
- Community features
- Cross-platform support

---

## 📝 Change Log

### Version 1.0.0 (Beta)
- Initial release
- Core launcher functionality
- Microsoft authentication
- Gamepad support
- Game catalog browser

---

**Last Updated:** January 2025  
**Status:** Active Development (Beta)

---

### Quick Links

- 🌐 [Microsoft Official Site](https://www.microsoft.com)
- 🎮 [Xbox Services](https://www.xbox.com)
- 📚 [.NET Documentation](https://docs.microsoft.com/dotnet)
- 🔧 [GitHub Repository](https://github.com)

---

**Happy Gaming! 🎮**

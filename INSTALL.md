# Thuum Launcher - Installation Guide

Welcome to **Thuum Launcher** - Your ultimate game launcher for Windows!

## 🎮 Features
- Browse and launch 100+ games
- Beautiful UI with game cover artwork
- Game Pass integration
- Gamepad controller support
- Email/PIN authentication
- Quick game search and filtering

## 📋 System Requirements
- **OS**: Windows 10/11 (64-bit)
- **Framework**: .NET 8.0 Runtime
- **Memory**: 4GB RAM minimum
- **Storage**: 500MB free space

## 💾 Installation Methods

### Method 1: Direct Executable Installation (Recommended for Preview)

1. **Download the latest release**
   - Go to the [Releases](https://github.com/Wiggleslost/Project-Thuum/releases) page
   - Download `ThuumLauncher_Release.zip`

2. **Extract the archive**
   - Right-click the ZIP file and select "Extract All..."
   - Choose your preferred location (e.g., `C:\Program Files\Thuum Launcher\`)

3. **Launch the application**
   - Open the extracted folder
   - Double-click `ThuumLauncher.exe`
   - The splash screen will appear during startup

### Method 2: Microsoft Store Installation

```powershell
# Coming Soon - Microsoft Store submission in progress
```

### Method 3: Manual Build Installation

1. **Prerequisites**
   - Visual Studio 2022 or later
   - .NET 8.0 SDK

2. **Build from source**
   ```bash
   cd C:\Users\blueg\ThuumLauncher
   .\build.bat
   ```

3. **Run the application**
   ```bash
   .\bin\Release\net8.0-windows\win-x64\ThuumLauncher.exe
   ```

## 🔐 Test Login Credentials

### For Testing/Preview:
- **Email**: test@thuumlauncher.dev
- **PIN**: Available via email PIN authentication flow
- **Or**: Use Guest Mode to bypass login

### Features in Guest Mode:
- Browse all available games
- View game details and descriptions
- Preview game covers and information
- Full game catalog access

## 🎮 First Launch Experience

1. **Splash Screen**
   - Thuum Launcher logo with loading animation
   - Expected duration: 2-3 seconds

2. **Login Screen Options**
   - **Sign in with Microsoft Account** - Full authentication
   - **Email/PIN Login** - Secure email verification
   - **Guest Mode** - Preview without login (recommended for testing)

3. **Main Game Launcher**
   - View your game library
   - Browse 100+ available games
   - See game details, descriptions, and cover art
   - Search and filter games

## 🎮 Gamepad Support

Connect a gamepad for full controller navigation:
- **D-Pad Up/Down** - Scroll through games
- **A Button** - Launch selected game
- **B Button** - Open settings
- **X Button** - Play (if installed)
- **Y Button** - Account menu
- **LB/RB** - Page up/down

## ⚙️ Settings

Access settings via the **⚙️ Settings** button to:
- Enable/disable gamepad support
- Toggle controller vibration
- Configure display preferences
- Manage account settings

## 🎮 Game Library Features

### Available Games Include:
- **Elder Scrolls Series** (Arena, Daggerfall, Morrowind, Oblivion, Skyrim, Online)
- **Fallout Series** (Original, Fallout 2, Fallout 3, New Vegas, Fallout 4, Fallout 76)
- **Halo Series** (Combat Evolved, Halo 2-5, Infinite, Master Chief Collection)
- **Forza Series** (Motorsport & Horizon titles)
- **Gears of War Series**
- **Game Pass Titles** (100+ games)
- **Recent 2024 Releases** (Mythical Realms, Avowed, and more)

## 🔄 Updates

### Automatic Updates
- Launcher will check for updates on startup
- Download and apply updates automatically

### Manual Update Check
- Click **Settings** → Look for update option

## 📸 Screenshots

### Splash Screen
![Thuum Launcher splash](docs/splash-screen.png)

### Login Screen
![Login options](docs/login-screen.png)

### Game Library
![Game browser](docs/game-library.png)

## 🐛 Troubleshooting

### "Application failed to start"
- Ensure .NET 8.0 Runtime is installed
- Download from: https://dotnet.microsoft.com/download/dotnet/8.0

### "Cannot load game covers"
- Verify internet connection
- Check firewall settings
- Try Guest Mode first

### "Gamepad not detected"
- Ensure gamepad is connected before launching
- Enable gamepad support in Settings
- Restart the application

### "Login failed"
- Check internet connection
- Try Guest Mode for preview
- Clear application cache and retry

## 📞 Support

For issues or feature requests:
- GitHub Issues: https://github.com/Wiggleslost/Project-Thuum/issues
- Email: support@thuumlauncher.dev

## 📄 License

Thuum Launcher is released under the MIT License. See LICENSE file for details.

## 🎉 Enjoy!

Thank you for trying Thuum Launcher! We hope you enjoy exploring your game library with our beautiful and intuitive launcher. 

**Happy Gaming! 🎮**

---

**Version**: 1.0.0  
**Last Updated**: December 6, 2026  
**Repository**: https://github.com/Wiggleslost/Project-Thuum

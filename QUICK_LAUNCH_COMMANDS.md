# 🚀 Microsoft Thuum - Quick Launch Commands

Copy and paste any of these commands to test the application:

---

## PowerShell Launch Commands

### Standard Launch (Recommended)
```powershell
Start-Process "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish\ThuumLauncher.exe"
```

### Launch with Arguments (Verbose Mode)
```powershell
Start-Process "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish\ThuumLauncher.exe" -ArgumentList "--verbose"
```

### Launch and Wait for Exit
```powershell
& "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish\ThuumLauncher.exe"
```

### Launch with Debug Output
```powershell
Start-Process "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish\ThuumLauncher.exe" -NoNewWindow
```

---

## Command Prompt (CMD) Launch Commands

### Standard Launch
```cmd
START "" "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish\ThuumLauncher.exe"
```

### Launch Batch Script
```cmd
call "C:\Users\blueg\ThuumLauncher\LAUNCH_FOR_GITHUB.bat"
```

### Launch and Keep Console Open
```cmd
cd "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish" && ThuumLauncher.exe & pause
```

---

## Development Launch Commands

### Run from Source (requires .NET 8.0 SDK)
```powershell
cd C:\Users\blueg\ThuumLauncher; dotnet run --configuration Release
```

### Build and Run
```powershell
cd C:\Users\blueg\ThuumLauncher; dotnet build -c Release; dotnet bin\Release\net8.0-windows\ThuumLauncher.dll
```

### Run with Logging
```powershell
cd C:\Users\blueg\ThuumLauncher; $env:THUUM_LOG_LEVEL='Debug'; dotnet run --configuration Release
```

---

## Direct File Path Launch

### Windows Explorer
1. Navigate to: `C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish`
2. Double-click `ThuumLauncher.exe`

### Quick Access (Create Shortcut)
```powershell
$SourceFilePath = "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish\ThuumLauncher.exe"
$ShortcutPath = "$env:USERPROFILE\Desktop\Microsoft Thuum.lnk"
$WshShell = New-Object -ComObject WScript.Shell
$Shortcut = $WshShell.CreateShortcut($ShortcutPath)
$Shortcut.TargetPath = $SourceFilePath
$Shortcut.Save()
Write-Host "Shortcut created: $ShortcutPath"
```

---

## Testing Checklist

After launching, test these features:

- [ ] Application window opens successfully
- [ ] Main menu displays correctly
- [ ] Login button is visible and clickable
- [ ] Game catalog loads
- [ ] Can log in with Microsoft account
- [ ] User profile displays after login
- [ ] Gamepad is recognized (if connected)
- [ ] Settings menu is accessible
- [ ] Application closes cleanly

---

## Troubleshooting Launch Issues

### Application won't start
```powershell
# Check if .NET Runtime is installed
dotnet --info

# Check if executable exists
Test-Path "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish\ThuumLauncher.exe"
```

### Missing .NET Runtime
```powershell
# Install .NET 8.0 Runtime
choco install dotnet-8.0-runtime
# Or download from: https://dotnet.microsoft.com/download/dotnet/8.0
```

### Application crashes immediately
```powershell
# Run from source for better error messages
cd C:\Users\blueg\ThuumLauncher
dotnet run --configuration Release
```

### Check Application Logs
```powershell
# Logs are typically saved to:
$env:APPDATA\ThuumLauncher\logs\
# or
$env:LOCALAPPDATA\ThuumLauncher\logs\
```

---

## Environment Variables

### Enable Debug Logging
```powershell
$env:THUUM_LOG_LEVEL = 'Debug'
Start-Process "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish\ThuumLauncher.exe"
```

### Force Offline Mode
```powershell
$env:THUUM_OFFLINE = '1'
Start-Process "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish\ThuumLauncher.exe"
```

### Use Custom Config
```powershell
$env:THUUM_CONFIG = "C:\Custom\Config\thuum.config"
Start-Process "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish\ThuumLauncher.exe"
```

---

## GitHub Testing Guide

**For GitHub collaborators and testers:**

1. **Clone the Repository**
   ```powershell
   git clone https://github.com/YourUsername/ProjectThuum.git
   cd ProjectThuum
   ```

2. **Choose Your Launch Method** (see commands above)

3. **Report Issues**
   - Include the launch command you used
   - Note your Windows version (`winver`)
   - Provide error messages or screenshots
   - List your system specs (RAM, GPU, etc.)

4. **Share Feedback**
   - What works well?
   - What needs improvement?
   - Feature requests?
   - Performance observations?

---

## Performance Tips

- Close unnecessary applications before launching
- Ensure GPU drivers are up to date
- Disable fullscreen optimizations if experiencing stuttering
- Run as administrator if experiencing permission issues

---

## Support & Feedback

- 📧 Report issues on GitHub
- 💬 Join discussions for feature requests
- 🐛 Submit bug reports with reproduction steps

---

**Version:** 1.0.0 (Beta)  
**Last Updated:** January 2025  
**Status:** Ready for Testing 🎮

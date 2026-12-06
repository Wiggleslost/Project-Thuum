# Microsoft Partner Center - Live Store Listing Population Guide

## ✅ STATUS: Ready to Populate

Your app **Thuum Launcher** (Product ID: `9N4L5R87RZ1T`) is in the Partner Center and ready for content. This guide walks you through populating the store listing with all the app information from your Netlify preview.

---

## 🚀 QUICK START - 3 Steps to Live Test Page

### Step 1: Create a Test MSIX Package (5 minutes)
The Partner Center requires a package to be uploaded before you can fill in store listings. Create a minimal test MSIX:

**Option A - Using MakeAppx (Fastest for Test)**
```powershell
# 1. Create a minimal AppxManifest.xml
# 2. Create a folder structure for your app
# 3. Run this command in Windows SDK Command Prompt (as Administrator):

MakeAppx pack /d "C:\Users\blueg\ThuumLauncher\testpkg" /p "C:\Users\blueg\ThuumLauncher\ThuumLauncher_Test.msix"
```

**Option B - Using Visual Studio (Recommended)**
1. Open your project in Visual Studio 2022
2. Right-click project → **"Publish"** or **"Create App Packages"**
3. Select **"Create packages for sideloading"**
4. This creates an MSIX file you can upload

**Option C - Quick Test Package**
- Use a dummy MSIX from online Store samples (just for testing the form)
- Download: https://github.com/microsoft/Windows-universal-samples
- Use any existing .msix file as a placeholder

### Step 2: Upload Package to Partner Center (2 minutes)
1. Go to: https://partner.microsoft.com/dashboard/products/9N4L5R87RZ1T/submissions/1152921505702600854/packages
2. **Drag & drop your MSIX file** into the upload area
3. Select **"Windows 10/11 Desktop"** checkbox ✓
4. Click **"Save"**
5. Wait 1-2 minutes for processing

### Step 3: Populate Store Listings (10 minutes)
Once packages are uploaded:

1. Go to: https://partner.microsoft.com/dashboard/products/9N4L5R87RZ1T/submissions/1152921505702600854/managelanguages?producttype=app
2. Click **"English (United States)"** under "Languages supported in packages"
3. Fill in the form with the content below (copy/paste ready!)

---

## 📝 CONTENT TO POPULATE (Ready-to-Copy)

### **App Name**
```
🎮 Thuum Launcher
```

### **Short Description** (Max 65 chars)
```
Modern game discovery platform for PC gamers
```

### **Long Description**
```
Thuum Launcher is a sleek, modern game launcher designed for PC gamers who want a unified, efficient way to discover and play their favorite games.

With beautiful UI, powerful search, Microsoft account integration, and customizable settings, managing your game library has never been easier. Launch, manage, and discover games all in one place.

FEATURES:
✓ Game Library Management - Organize your collection
✓ Powerful Search - Find games instantly  
✓ Microsoft Account Integration - Secure sign-in
✓ Customizable Settings - Personalize your experience
✓ Modern UI Design - Beautiful and responsive interface
✓ Quick Launch - One-click game access

SUBSCRIPTION REQUIRED:
💳 $20/month subscription to access the game library (includes The Elder Scrolls Online, Starfield, Halo, and more)

SYSTEM REQUIREMENTS:
• Windows 10 (Build 19041) or Windows 11
• 2 GB RAM minimum
• 100 MB free disk space
• DirectX 12 compatible graphics
• Broadband internet connection required
```

### **What's New** (Latest version notes)
```
🎉 VERSION 1.0 - LAUNCH RELEASE
✨ Initial release of Thuum Launcher
🎮 Access to premium game catalog
🔐 Microsoft Account integration
⚙️ Customizable user preferences
🌙 Modern dark-mode UI
🚀 Lightning-fast game launch

Coming Soon: Wishlist system, achievement tracking, friend integration
```

### **Keywords** (Comma-separated)
```
game launcher, gaming platform, game discovery, Steam alternative, PC games, Windows games, game library, gaming utility
```

### **Privacy Policy URL**
```
https://frolicking-entremet-a55928.netlify.app/privacy
```

### **Support Contact Email**
```
support@thuumlauncher.dev
```

### **Developer Name**
```
Thuum Development Team
```

### **Publisher Name**
```
Thuum Development Team
```

---

## 🖼️ IMAGES TO UPLOAD

Upload these image files in this order:

### **Logo / App Icon** (Required)
- **File**: `Thuum_app_cover.png`
- **Size**: 1024×1024 pixels
- **Format**: PNG
- **Location**: `C:\Users\blueg\ThuumLauncher\Thuum_app_cover.png`

### **Featured Image / Hero** (Recommended)
- **File**: `Thuum_full_cover.png`
- **Size**: Landscape (minimum 1920×1080)
- **Format**: PNG
- **Location**: `C:\Users\blueg\ThuumLauncher\Thuum_full_cover.png`

### **Screenshots** (Optional but recommended)
Add 3-5 screenshots in this order:
1. The Elder Scrolls Online gameplay
2. Starfield gameplay
3. Halo gameplay
4. App UI/Settings screen
5. Library view

---

## 📋 FIELD-BY-FIELD POPULATION STEPS

### In Partner Center Store Listing Form:

| Field | Action | Content |
|-------|--------|---------|
| **App Name** | Enter | 🎮 Thuum Launcher |
| **Short Description** | Enter | Modern game discovery platform for PC gamers |
| **Long Description** | Paste entire block | (see "Long Description" section above) |
| **What's New (Release Notes)** | Paste | (see "What's New" section above) |
| **Logo** | Upload | Thuum_app_cover.png (1024×1024) |
| **Featured Artwork** | Upload | Thuum_full_cover.png (landscape) |
| **Keywords** | Enter | game launcher, gaming platform, game discovery... |
| **Privacy Policy** | Enter URL | https://frolicking-entremet-a55928.netlify.app/privacy |
| **Support Contact** | Enter email | support@thuumlauncher.dev |
| **Developer Name** | Enter | Thuum Development Team |
| **Publisher Name** | Enter | Thuum Development Team |
| **Category** | Select | Games > Utilities or Games > Launchers |
| **Pricing** | Select | Free |
| **Availability** | Select | Available to all customers |

---

## ⏱️ TIMELINE

| Step | Time | Action |
|------|------|--------|
| 1 | 5 min | Build/create test MSIX package |
| 2 | 2 min | Upload MSIX to Partner Center |
| 3 | 2 min | Wait for processing |
| 4 | 10 min | Fill in store listing fields (copy/paste ready) |
| 5 | 5 min | Upload images |
| 6 | 2 min | Review and Save |
| **Total** | **~26 minutes** | **Live test store page ready!** |

---

## 🔗 DIRECT LINKS

- **Apps & Games Dashboard**: https://partner.microsoft.com/en-us/dashboard/apps-and-games/overview
- **Thuum Launcher Product**: https://partner.microsoft.com/en-us/dashboard/products/9N4L5R87RZ1T/overview
- **Current Submission (Submission 1)**: https://partner.microsoft.com/en-us/dashboard/products/9N4L5R87RZ1T/submissions/1152921505702600854/overview
- **Packages Upload**: https://partner.microsoft.com/en-us/dashboard/products/9N4L5R87RZ1T/submissions/1152921505702600854/packages
- **Store Listings**: https://partner.microsoft.com/en-us/dashboard/products/9N4L5R87RZ1T/submissions/1152921505702600854/managelanguages?producttype=app
- **Your Store Page**: https://apps.microsoft.com/detail/9N4L5R87RZ1T

---

## 💡 TIPS FOR TESTING

1. **Don't worry about perfection** - This is a test page. You can edit any field anytime.
2. **Use the HTML preview** - Open `microsoft-store-test.html` to see how it will look
3. **Copy/paste ready** - All content above is formatted and ready to copy
4. **Image sizes matter** - Ensure images match the specs for best appearance
5. **Wait for refresh** - Store page takes 10-15 minutes to show your updates live

---

## 🎯 NEXT STEPS AFTER POPULATION

1. ✅ Verify content appears on store page (10-15 min wait)
2. ✅ Test all links (privacy policy, support email)
3. ✅ Check image display and formatting
4. ✅ Share URL with team: `https://apps.microsoft.com/detail/9N4L5R87RZ1T`
5. ✅ Make any adjustments needed
6. ✅ When ready: Build final MSIX and submit for certification

---

## 📞 SUPPORT

If you encounter issues:
- **Partner Center Help**: https://aka.ms/storedevsupport
- **Store Policy Docs**: https://go.microsoft.com/fwlink/?LinkID=512933
- **MSIX Documentation**: https://learn.microsoft.com/en-us/windows/msix/

---

**Created**: 2026-12-04  
**Store ID**: 9N4L5R87RZ1T  
**Store URL**: https://apps.microsoft.com/detail/9N4L5R87RZ1T  
**Status**: Ready for content population  

# 🚀 Thuum Launcher - Microsoft Store Submission Preparation Guide

**Status**: Ready for Submission Preparation  
**Date**: December 3, 2026  
**Target**: Microsoft Store (Individual Developer Account)

---

## 📋 Executive Summary

Your **Thuum Launcher** application is a modern game launcher for Windows PCs. This guide walks you through the complete preparation process before submitting to the Microsoft Store.

**What You Need:**
- ✅ Completed WPF/MSIX application
- ✅ Package.appxmanifest configured
- ✅ Game assets in place
- ⏳ Store-ready assets (screenshots, descriptions)
- ⏳ Privacy policy & legal documents
- ⏳ Build validation & testing

---

## 🔧 Phase 1: Pre-Submission Technical Setup (TODAY)

### Step 1.1: Verify MSIX Package Configuration

Your `Package.appxmanifest` currently has:
```xml
<Identity
  Name="TheElderScrollsOnlineKcro.MicrosoftThuum"
  Publisher="CN=0AD48506-5E8C-41E3-8017-D662CD3E93C6"
  Version="1.0.0.0" />
```

**✅ REQUIRED ACTIONS:**

**1. Update Publisher Name (IMPORTANT)**
Since you registered as an **Individual Developer**, the publisher format needs to be corrected.

**Before submitting**, Microsoft will require your Publisher ID. When you log into Partner Center for the first time, you'll see your Publisher ID. Update the manifest:

```xml
<!-- Replace CN=... with your actual Publisher ID from Partner Center -->
<Identity
  Name="[YourPublisherName].ThuumLauncher"
  Publisher="CN=[Your-Publisher-ID-From-Partner-Center]"
  Version="1.0.0.0" />
```

**To get your Publisher ID:**
1. Go to: https://partner.microsoft.com/dashboard
2. Click your account profile (top right)
3. Click "Account settings"
4. Find "Publisher ID" - copy this

---

**2. Update Display Names**
```xml
<Properties>
  <DisplayName>Thuum Launcher</DisplayName>  <!-- Change from "Microsoft Thuum" -->
  <PublisherDisplayName>Your Name or Company</PublisherDisplayName>  <!-- Your name -->
  <Logo>Assets\minecraft.png</Logo>  <!-- This is temporary, fine for now -->
</Properties>
```

---

**3. Verify Capabilities**
Your current capabilities are:
```xml
<Capabilities>
  <Capability Name="internetClient" />
  <Capability Name="internetClientServer" />
  <rescap:Capability Name="runFullTrust" />
</Capabilities>
```

✅ **These are correct** for a game launcher. The `runFullTrust` allows full desktop integration.

---

### Step 1.2: Prepare & Sign the MSIX Package

**Location**: `c:\Users\blueg\ThuumLauncher\ThuumLauncher.msix`

**Check Current State:**
```powershell
# PowerShell (as Admin)
Get-Item "C:\Users\blueg\ThuumLauncher\ThuumLauncher.msix" | Select-Object FullName, Length, LastWriteTime
```

**If MSIX doesn't exist or needs rebuilding:**

```powershell
# 1. Navigate to project
cd "C:\Users\blueg\ThuumLauncher"

# 2. Clean previous builds
dotnet clean

# 3. Build Release package
dotnet build -c Release

# 4. Create MSIX using provided script
.\sign-and-submit.ps1

# Or manually:
# Use Visual Studio: Build > Create App Packages > Release/net8.0-windows10.0.22621.0
```

---

### Step 1.3: Test Local Installation

**Before uploading to Store, test installation locally:**

```powershell
# PowerShell (as Admin)
Add-AppxPackage -Path "C:\Users\blueg\ThuumLauncher\ThuumLauncher.msix"
```

**Test Checklist:**
- ✅ App installs without errors
- ✅ App appears in Start Menu
- ✅ App launches successfully
- ✅ Splash screen displays
- ✅ Login screen appears
- ✅ No crashes or warnings
- ✅ UI is responsive
- ✅ All buttons work
- ✅ Settings accessible
- ✅ No errors in Event Viewer

---

### Step 1.4: Validate MSIX Package

**Use Windows SDK MakeAppx to validate:**

```powershell
# Check if Windows SDK is installed
"C:\Program Files (x86)\Windows Kits\10\bin\10.0.19041.0\x64\MakeAppx.exe" /?

# Validate MSIX
"C:\Program Files (x86)\Windows Kits\10\bin\10.0.19041.0\x64\MakeAppx.exe" validate `
  -p "C:\Users\blueg\ThuumLauncher\ThuumLauncher.msix" `
  -v full
```

**Expected Output**: "Validation succeeded"

---

## 📱 Phase 2: Prepare Store Assets (NEXT)

### Step 2.1: App Icons

You need high-quality icons in specific sizes:

**Current Asset**: `minecraft.png` (temporary placeholder)

**Create Proper Icons:**

| Icon Type | Size | File Name | Purpose |
|-----------|------|-----------|---------|
| **Square44x44Logo** | 44×44 px | `Square44x44Logo.png` | Taskbar icon |
| **Square150x150Logo** | 150×150 px | `Square150x150Logo.png` | Start menu tile |
| **StoreLogo** | 50×50 px | `StoreLogo.png` | Store badge |
| **SplashScreen** | 620×300 px | `SplashScreen.png` | Splash screen |

**📝 ACTION ITEMS:**

1. **Option A: Use Your Existing Dragons Asset**
   - Resize `Thuum_cover.png` or `ThuumDragonCover.png` to required sizes
   - Tools: Photoshop, GIMP, or online (resize.im, pixlr.com)

2. **Option B: Use Professional Icon Creator**
   - https://www.canva.com (free tier available)
   - Create a professional "Thuum Launcher" logo
   - Export at all required sizes

3. **Place Icons in Assets Folder:**
   ```
   c:\Users\blueg\ThuumLauncher\Assets\
   ├── Square44x44Logo.png
   ├── Square150x150Logo.png
   ├── StoreLogo.png
   └── SplashScreen.png
   ```

4. **Update Package.appxmanifest:**
   ```xml
   <uap:VisualElements
     DisplayName="Thuum Launcher"
     Square150x150Logo="Assets\Square150x150Logo.png"
     Square44x44Logo="Assets\Square44x44Logo.png"
     Description="A modern game launcher for PC gaming."
     BackgroundColor="#202020">
     <uap:DefaultTile />
     <uap:SplashScreen Image="Assets\SplashScreen.png" />
   </uap:VisualElements>
   ```

---

### Step 2.2: Store Screenshots

**Required for Store Listing:**

| Requirement | Specification |
|-------------|---------------|
| **Minimum** | 3 screenshots |
| **Maximum** | 9 screenshots |
| **Recommended** | 5-7 screenshots |
| **Dimensions** | 1920×1080 (16:9) |
| **Format** | PNG or JPG |
| **Language** | English with captions |

**What to Showcase:**

1. **Main Interface**
   - Game library view
   - Shows available games
   - Clean, professional appearance

2. **Game Details**
   - Game information display
   - Cover art
   - Game description

3. **Search Functionality**
   - Search bar in action
   - Results displayed

4. **Settings/Configuration**
   - Settings panel
   - Configuration options

5. **Login/Authentication**
   - Login interface
   - Microsoft account integration

**📝 ACTION ITEMS:**

1. **Capture Screenshots:**
   ```powershell
   # Launch app in Release mode
   cd "C:\Users\blueg\ThuumLauncher\bin\Release\net8.0-windows\win-x64\publish"
   .\ThuumLauncher.exe
   
   # Use Windows Snipping Tool (Win+Shift+S) to capture
   # Save as PNG at 1920×1080
   ```

2. **Create Store Screenshot Directory:**
   ```
   c:\Users\blueg\ThuumLauncher\Store_Screenshots\
   ├── 1-MainLibrary.png
   ├── 2-GameDetails.png
   ├── 3-Search.png
   ├── 4-Settings.png
   └── 5-Login.png
   ```

3. **Optional: Add Captions**
   - Use GIMP or Photoshop
   - Add: "Discover Your Games", "Modern Game Library", etc.
   - White text, top/bottom of image

---

## 📝 Phase 3: Create App Descriptions & Content

### Step 3.1: Short Description (Required)

**Limit**: 100-200 characters  
**Purpose**: Store listing header

```
Thuum Launcher - A modern game launcher for discovering and playing your 
favorite games on Windows PC.
```

---

### Step 3.2: Full Description (Required)

**Limit**: Up to 10,000 characters  
**Purpose**: Store product page

```
🎮 THUUM LAUNCHER - Your Modern Game Discovery Platform

Thuum Launcher is a sleek, modern game launcher designed for PC gamers 
who want a unified, efficient way to discover and play their favorite games.

✨ KEY FEATURES:

📚 Game Library Management
- Organize and manage your game collection
- Quick access to all your games
- Beautiful cover art display
- One-click game launch

🔍 Powerful Search
- Find games instantly
- Filter by category
- Sort by name, date added, or playtime

👤 Microsoft Account Integration
- Secure authentication via Microsoft account
- Cloud sync capabilities
- Game library backup

⚙️ Customizable Settings
- Personalize your gaming experience
- Adjust display preferences
- Configure game directories
- Dark mode support

🌙 Modern UI Design
- Responsive, intuitive interface
- Smooth animations
- Professional appearance
- Optimized for all screen sizes

🚀 QUICK START:
1. Launch Thuum Launcher
2. Sign in with your Microsoft account
3. Add your games
4. Start playing!

📋 SYSTEM REQUIREMENTS:
- Windows 10 (Build 19041) or Windows 11
- .NET 8.0 Runtime (included)
- 100 MB free disk space
- Intel or AMD processor with 2+ cores
- 2 GB RAM minimum

🤝 SUPPORT:
For issues or feature requests, contact us at: support@thuumlauncher.dev

Enjoy your gaming! 🎮
```

---

### Step 3.3: Keywords (Recommended)

**Limit**: Up to 7 keywords  
**Purpose**: Search optimization

```
1. game launcher
2. gaming platform
3. game library
4. game manager
5. PC games
6. game finder
7. game discovery
```

---

## 🔐 Phase 4: Privacy & Legal

### Step 4.1: Privacy Policy (REQUIRED)

**Requirement**: Public URL to privacy policy

**What to Include:**
```
PRIVACY POLICY FOR THUUM LAUNCHER

Effective Date: [Today's Date]

1. INFORMATION WE COLLECT
   - Microsoft Account information (provided by you)
   - Game library data (stored locally)
   - App usage analytics (optional)

2. HOW WE USE INFORMATION
   - Authentication and login
   - Saving your game preferences
   - Improving app functionality
   - Analytics and crash reporting

3. DATA STORAGE & SECURITY
   - Data stored locally on your PC
   - Encrypted Microsoft authentication
   - No data shared with third parties
   - Compliant with GDPR/CCPA

4. THIRD-PARTY SERVICES
   - Microsoft Authentication Library (OAuth)
   - SendGrid (email verification, optional)
   - Analytics (if enabled)

5. USER RIGHTS
   - You can delete your data anytime
   - You can opt-out of analytics
   - You have full control of your games

6. CONTACT US
   - Email: privacy@thuumlauncher.dev
   - For privacy concerns, contact immediately

[Full legal text should be comprehensive]
```

**Where to Host:**
- **Option 1**: GitHub (Free)
  - Create: `c:\Users\blueg\ThuumLauncher\PRIVACY_POLICY.md`
  - Upload to GitHub
  - Share public link

- **Option 2**: Simple Website
  - Use GitHub Pages, Vercel, or Netlify (free)
  - Create simple HTML page

**📝 ACTION ITEM:**
```
Create file: c:\Users\blueg\ThuumLauncher\PRIVACY_POLICY.md
Add comprehensive privacy policy (see template above)
When ready, upload to web and get public URL
```

---

### Step 4.2: Support Email

**Create Support Email Account:**

Option A: Use existing email
```
support@yourdomain.com
```

Option B: Create Gmail
```
thuumlauncher.support@gmail.com
```

**📝 ACTION ITEM:**
Add support email address to your Partner Center account

---

## 💰 Phase 5: Pricing & Availability

### Step 5.1: Select Pricing Model

**RECOMMENDATION: FREE (For Initial Launch)**

Why free?
- Higher adoption rate
- Faster approval
- Build user base
- Collect feedback
- Plan monetization later

**How to Set in Partner Center:**
1. Go to Pricing and Availability
2. Select: **Free**
3. Click Save

---

### Step 5.2: Select Markets/Regions

**RECOMMENDATION: English-Speaking Countries (Initial)**

Default selection:
- 🇺🇸 United States
- 🇬🇧 United Kingdom
- 🇨🇦 Canada
- 🇦🇺 Australia
- 🇮🇪 Ireland

**Can expand later** to: Germany, France, Japan, etc.

---

### Step 5.3: Age Rating (IARC)

**REQUIRED**: Complete IARC questionnaire

**Expected Rating**: PEGI 3 / ESRB E (Everyone)

**Questionnaire will ask about:**
- Violence
- Language
- Sexual content
- Gambling
- In-app purchases

**📝 ACTION ITEM:**
When in Partner Center, complete IARC questionnaire

---

## 🧪 Phase 6: Final Testing & Validation

### Step 6.1: Pre-Submission Testing Checklist

```powershell
# 1. INSTALL TEST
Add-AppxPackage -Path "C:\Users\blueg\ThuumLauncher\ThuumLauncher.msix"

# 2. LAUNCH TEST
# - App should start within 5 seconds
# - No splash screen delays
# - Login screen appears

# 3. AUTHENTICATION TEST
# - Sign in with Microsoft account
# - Verification code flow works
# - Email PIN authentication works

# 4. UI TEST
# - All buttons clickable
# - Window resizable
# - Responsive on 1024×768 to 2560×1440
# - Dark mode displays correctly

# 5. FUNCTIONALITY TEST
# - Game library loads
# - Search works
# - Settings save
# - Game launch works (if game paths configured)

# 6. PERFORMANCE TEST
# - Startup <5 seconds
# - Memory <200 MB idle
# - Smooth interactions
# - No crashes after 10 minutes

# 7. ERROR HANDLING TEST
# - Close app gracefully
# - No unhandled exceptions
# - Error messages clear
# - Crash reports capture properly
```

---

### Step 6.2: Compatibility Testing

Test on multiple Windows versions:

```
✅ Windows 10 (Build 19041+)
✅ Windows 11
✅ 1024×768 resolution (minimum)
✅ 1920×1080 resolution
✅ 2560×1440 resolution (if available)
✅ Touch input (if available)
✅ Keyboard input
```

---

## 📤 Phase 7: Ready for Submission Checklist

**Before clicking Submit in Partner Center, verify:**

```
✅ ACCOUNT REQUIREMENTS
  ☐ Individual Developer account created
  ☐ Logged in to Partner Center
  ☐ Identity verified
  ☐ All agreements accepted

✅ TECHNICAL REQUIREMENTS
  ☐ MSIX package built successfully
  ☐ MSIX validated without errors
  ☐ Package signed with valid certificate
  ☐ MSIX <500 MB in size
  ☐ All dependencies included
  ☐ App tested locally - all features working

✅ MANIFEST REQUIREMENTS
  ☐ Package.appxmanifest valid XML
  ☐ Publisher ID matches Partner Center
  ☐ Version number: 1.0.0.0
  ☐ All capabilities declared
  ☐ Logos/images correct size and format

✅ STORE CONTENT
  ☐ App name: "Thuum Launcher"
  ☐ Short description: 100-200 chars
  ☐ Full description: compelling & accurate
  ☐ Keywords: 5-7 relevant terms
  ☐ At least 3 screenshots uploaded
  ☐ All screenshots 1920×1080 PNG/JPG

✅ LEGAL & PRIVACY
  ☐ Privacy policy URL provided
  ☐ Privacy policy comprehensive
  ☐ Support email verified
  ☐ IARC rating completed
  ☐ No trademarked names used

✅ PRICING & AVAILABILITY
  ☐ Pricing set: Free
  ☐ Markets selected
  ☐ Device type: PC/Desktop
  ☐ Minimum Windows version: Build 19041

✅ SUBMISSION NOTES
  ☐ Clear submission notes written
  ☐ Testing instructions included
  ☐ Known limitations documented
  ☐ Support contact provided
```

---

## 🚀 Phase 8: Submission Steps (In Partner Center)

### Step 8.1: Create App Submission

1. Go to: https://partner.microsoft.com/dashboard
2. Click: "Create a new app"
3. Enter app name: **"Thuum Launcher"**
4. Click: "Create"

---

### Step 8.2: Fill in Product Information

1. **Pricing and Availability**
   - Set to: **Free**
   - Select markets
   - Save

2. **Properties**
   - Category: **Games** or **Utilities**
   - Subcategory: **Gaming**
   - Save

3. **Age Rating and Ratings**
   - Complete **IARC** questionnaire
   - Expected: **PEGI 3 / ESRB E**

---

### Step 8.3: Upload Content

1. **Packages**
   - Upload: `ThuumLauncher.msix`
   - Wait for validation (should be quick)
   - Verify "Validation passed"

2. **Store Listings**
   - Short description (100-200 chars)
   - Full description (up to 10,000 chars)
   - Keywords (5-7)
   - Add screenshots (3-9)
   - Save

3. **Store Logo**
   - Upload: `StoreLogo.png` (50×50)
   - Save

---

### Step 8.4: Submission Options

1. **Privacy Policy**
   - Enter URL to privacy policy

2. **Support Contact Information**
   - Email: `support@thuumlauncher.dev`
   - Website (optional): Your support site

3. **Submission Notes**
   - Write clear notes explaining app
   - Mention: "Modern game launcher for Windows PC"
   - Include: "Free tier with no ads or in-app purchases"

---

### Step 8.5: Final Review & Submit

1. Review all sections
2. Verify no warnings/errors
3. Click: **"Submit for certification"**
4. **Record Confirmation ID** for reference

---

## ⏱️ What Happens Next

### Certification Timeline

```
Timeline: 1-3 business days (typically 24-48 hours)

Day 0: Submit
├── App queued for certification
└── Initial validation checks

Day 1: Automated Testing
├── Malware/security scan
├── Performance verification
└── Functionality testing

Day 2: Manual Review
├── Compliance verification
├── Content policy review
├── Policy adherence check

Day 3: Decision
├── IF APPROVED: 🎉 App goes live
├── IF REJECTED: Review feedback & resubmit
└── IF NEEDS INFO: Answer certification questions
```

### During Certification

**Check Partner Center daily:**
- Status updates
- Certification notes
- Required actions
- Estimated completion

---

## 🎯 Success Indicators

Your app will likely be **approved** if:

✅ Code compiles without errors  
✅ MSIX package valid and signed  
✅ All permissions declared  
✅ No security vulnerabilities  
✅ Descriptive, honest content  
✅ Professional-looking screenshots  
✅ Clear privacy policy  
✅ Responsive support email  

---

## 🆘 If Rejected

**Common Rejection Reasons:**

| Issue | Solution |
|-------|----------|
| **Security/Malware** | Review code, re-sign MSIX |
| **Policy Violation** | Update descriptions, remove banned content |
| **Performance Issues** | Optimize startup, memory usage |
| **Crashes** | Test locally, fix bugs |
| **Missing Permissions** | Declare all used capabilities |
| **Legal Issues** | Add privacy policy, fix trademarked terms |

**Resubmission Process:**
1. Read rejection feedback carefully
2. Fix identified issues
3. Increment version: 1.0.0.1
4. Rebuild & sign MSIX
5. Resubmit with detailed notes explaining fixes

---

## 📞 Quick Reference Links

| Resource | URL |
|----------|-----|
| **Partner Center** | https://partner.microsoft.com/dashboard |
| **Store Policies** | https://learn.microsoft.com/en-us/windows/apps/publish/store-policies/ |
| **MSIX Docs** | https://learn.microsoft.com/en-us/windows/msix/ |
| **Certification FAQ** | https://learn.microsoft.com/en-us/windows/apps/publish/certification-faq |
| **Windows App SDK** | https://learn.microsoft.com/en-us/windows/windows-app-sdk/ |
| **Support** | https://partner.microsoft.com/support |

---

## 🎓 Next Steps (Action Plan)

### **TODAY (Phase 1-2):**
- [ ] Verify MSIX configuration
- [ ] Test local installation
- [ ] Create store icons (44×44, 150×150, 50×50, 620×300)
- [ ] Capture 5-7 screenshots at 1920×1080

### **TOMORROW (Phase 3-4):**
- [ ] Write app descriptions (short & full)
- [ ] Create privacy policy
- [ ] Set up support email
- [ ] Update Package.appxmanifest with final details

### **DAY 3 (Phase 5-6):**
- [ ] Run comprehensive testing
- [ ] Verify on multiple Windows versions
- [ ] Test all features
- [ ] Check performance & stability

### **DAY 4 (Phase 7-8):**
- [ ] Final checklist review
- [ ] Go to Partner Center
- [ ] Submit for certification
- [ ] Record confirmation ID

---

## ✨ Final Tips

✅ **Be Detailed** - More information = better reviews  
✅ **Be Honest** - Accurate descriptions are crucial  
✅ **Be Professional** - Quality matters!  
✅ **Be Responsive** - Answer certification questions quickly  
✅ **Be Patient** - Certification takes 1-3 days  

---

## 📊 Submission Tracking Template

```
Submission ID: _________________
Submit Date: _________________
Status: [ ] Submitted [ ] In Review [ ] Approved [ ] Rejected
Approval Date: _________________
Live on Store: [ ] No [ ] Yes

Rejection Reasons (if any):
_________________________________________
_________________________________________

Notes:
_________________________________________
_________________________________________
```

---

## 🎉 Congratulations!

You're ready to take your Thuum Launcher to the Microsoft Store! Follow this guide step-by-step, and you should have a smooth submission process.

**Questions?** Check the official documentation or Partner Center Help.

**Good luck! 🚀**

---

**Document**: Thuum Launcher - Microsoft Store Submission Preparation Guide  
**Version**: 1.0  
**Updated**: December 3, 2026

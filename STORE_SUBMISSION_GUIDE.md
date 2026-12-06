# ThuumLauncher - Microsoft Store Submission Guide

## Overview
This guide walks you through the complete process of submitting your ThuumLauncher MSIX package to the Microsoft Store.

---

## Phase 1: Prepare Your Microsoft Partner Center Account

### Step 1.1: Create a Partner Center Account
1. Visit **https://partner.microsoft.com**
2. Click **Register** in the top-right corner
3. Choose registration type:
   - **Individual**: If you're submitting as yourself
   - **Company**: If you're submitting for a company
4. Complete the registration and payment (if required)
   - Current fee: Typically $19 USD (verify at registration)
   - Some regions may have different rates

### Step 1.2: Verify Your Account
- Check your email for verification link
- Complete identity verification if required
- Wait for account activation (usually 24-48 hours)

---

## Phase 2: Create Your App Listing

### Step 2.1: Reserve Your App Name
1. Sign in to **Partner Center Dashboard**: https://partner.microsoft.com/dashboard
2. Click **Create a new app**
3. Enter your app name: **ThuumLauncher**
   - Choose a name that isn't already taken
   - You can reserve multiple names and choose one later
4. Click **Reserve app name**
5. Wait for confirmation (usually instant)

### Step 2.2: Note Your App Identity
After reservation, Partner Center will show:
- **Package Identity Name** - Use this in your manifest
- **Publisher Identity** - Format: CN=YourIdentity
- **Publisher Display Name** - Shows in Store listings

**Save these values** - you'll need them for your MSIX manifest!

---

## Phase 3: Update Your MSIX Manifest

### Step 3.1: Get Current Manifest
Your manifest is located at: `C:\Users\blueg\ThuumLauncher\Package.appxmanifest`

### Step 3.2: Update with Partner Center Details
Edit `Package.appxmanifest` and update:

```xml
<Package
  xmlns="http://schemas.microsoft.com/appx/manifest/foundation/windows10"
  xmlns:mp="http://schemas.microsoft.com/appx/2014/phone/manifest"
  xmlns:uap="http://schemas.microsoft.com/appx/manifest/uap/windows10"
  IgnorableNamespaces="uap mp">

  <!-- Update these with Partner Center values: -->
  <Identity
    Name="[PACKAGE_IDENTITY_NAME_FROM_PARTNER_CENTER]"
    Publisher="[PUBLISHER_ID_FROM_PARTNER_CENTER]"
    Version="1.0.0.0" />

  <Properties>
    <DisplayName>ThuumLauncher</DisplayName>
    <PublisherDisplayName>[PUBLISHER_DISPLAY_NAME_FROM_PARTNER_CENTER]</PublisherDisplayName>
    <Logo>Assets\StoreLogo.png</Logo>
  </Properties>

  <!-- Rest of manifest... -->
</Package>
```

### Step 3.3: Rebuild MSIX with Updated Manifest
Run the build script to create a new MSIX:
```powershell
cd C:\Users\blueg\ThuumLauncher
.\build.bat
```

---

## Phase 4: Obtain and Apply Signing Certificate

### Step 4.1: Download Certificate from Partner Center
1. Go to your app in Partner Center
2. Navigate to **App Identity** or **Certificates**
3. Download the signing certificate (usually a `.pfx` file)
4. Save it to: `C:\Users\blueg\ThuumLauncher\`

### Step 4.2: Sign Your MSIX
Run the signing script:
```powershell
cd C:\Users\blueg\ThuumLauncher
.\sign-msix.ps1 -CertificatePath "C:\Users\blueg\ThuumLauncher\YourCert.pfx"
```

The script will:
- Prompt for certificate password (if needed)
- Sign the MSIX with your Partner Center certificate
- Verify the signature
- Confirm it's ready for submission

### Step 4.3: Verify Signature (Manual Check)
```powershell
& "C:\Program Files (x86)\Windows Kits\10\bin\10.0.22621.0\x64\signtool.exe" verify /pa /v "C:\Users\blueg\ThuumLauncher\ThuumLauncher.msix"
```

---

## Phase 5: Prepare Store Listing Details

### Step 5.1: Description
Write a compelling description (3-10 sentences):
- What does ThuumLauncher do?
- How does it help users?
- What games does it support?
- Example: "ThuumLauncher is a unified game launcher for Elder Scrolls titles, providing easy access to your library with modern Microsoft integration."

### Step 5.2: Screenshot Requirements
- **Size**: 540x720 pixels (minimum), 1080x1440 recommended
- **Format**: PNG or JPG
- **Count**: 1-9 screenshots recommended
- **Content**: Show:
  1. Main window/dashboard
  2. Game list view
  3. Game details
  4. Settings/preferences
  5. Any unique features

### Step 5.3: Promotional Images
- **Logo/Icon**: 300x300 pixels (required)
- **Tile Images**: Various sizes (see Partner Center for exact requirements)
- **Screenshots**: 3-9 for different device sizes

### Step 5.4: Category
Select appropriate category:
- Games → Utilities (or similar)
- Or browse available categories

### Step 5.5: Privacy Policy
Create a simple privacy policy (required, even if minimal):

**Example Privacy Policy**:
```
Privacy Policy for ThuumLauncher

ThuumLauncher uses Microsoft authentication for user sign-in.
We do not collect, store, or share any personal data.
No game data is stored on our servers.
All data remains on your local device.
```

Host this policy on a simple webpage or include in your app/documentation.

### Step 5.6: Support Contact
Provide:
- Email address for support
- Support website (optional)
- Link to documentation (optional)

---

## Phase 6: Submission Checklist

Before submitting, verify:

- [ ] MSIX is signed with Partner Center certificate
- [ ] Package identity matches Partner Center values
- [ ] Version number is correct (follows semantic versioning)
- [ ] All required assets are included:
  - [ ] App icon (300x300)
  - [ ] Screenshots (540x720 or larger)
  - [ ] Store logo
- [ ] Description is accurate and compelling
- [ ] Privacy policy is published and URL ready
- [ ] Support contact information is correct
- [ ] Category is selected
- [ ] Age rating information is provided (default: Everyone/ESRB E)
- [ ] No hardcoded credentials or sensitive data in app
- [ ] App runs without errors on Windows 11
- [ ] All game links and functionality work

---

## Phase 7: Upload to Microsoft Store

### Step 7.1: Navigate to Packages
1. Go to **Partner Center Dashboard**
2. Select your app (ThuumLauncher)
3. Go to **Packages** in the left menu

### Step 7.2: Upload MSIX
1. Click **Upload** or **Add Package**
2. Select your signed MSIX file:
   `C:\Users\blueg\ThuumLauncher\ThuumLauncher.msix`
3. Click **Upload**
4. Partner Center will validate the package (usually 5-15 minutes)

### Step 7.3: Verify Upload
- Wait for validation to complete
- Check for any errors or warnings
- If errors occur, review the error message and fix
- Common issues:
  - Signature invalid → Re-sign with correct certificate
  - Identity mismatch → Update manifest and rebuild
  - Invalid version → Increment version number

---

## Phase 8: Complete Store Listing

### Step 8.1: Add Descriptions and Details
In Partner Center, fill in:
- **Description**: 2000 characters max
- **Release notes**: What's new in this version
- **Developer name**: Your name or company
- **Developer website**: Link to your website (optional)

### Step 8.2: Set Pricing and Availability
- **Price**: Free or paid (ThuumLauncher should be Free)
- **Markets**: Select which countries to publish in
- **Age rating**: Usually "Everyone" (ESRB E)

### Step 8.3: Add Marketing Materials
- Upload screenshots (540x720 minimum)
- Add promotional images if desired
- Preview how listing will appear

---

## Phase 9: Certification and Publishing

### Step 9.1: Submit for Certification
1. Review all information one final time
2. Click **Submit for Certification**
3. Accept terms and conditions

### Step 9.2: Certification Process Timeline
- **Submission**: Immediate
- **Initial validation**: 1-2 hours (automated checks)
- **Automated security scans**: 2-6 hours
- **Device testing**: 4-12 hours (on actual Windows 11 devices)
- **Content review**: 1-24 hours (human review)
- **Publishing**: 1-2 hours after approval

**Total typical time: 24-48 hours**

### Step 9.3: Monitor Certification Status
1. Go to your app in Partner Center
2. Check **Certification** status
3. Address any issues immediately if certification fails

### Step 9.4: Common Certification Issues and Fixes

| Issue | Solution |
|-------|----------|
| Signature invalid | Re-sign with Partner Center certificate |
| Identity mismatch | Update Package.appxmanifest with correct Package Name and Publisher |
| App crashes on startup | Test on Windows 11; debug and rebuild |
| Missing icon/image | Add all required assets in correct sizes |
| Privacy policy missing | Provide URL to privacy policy |
| Functionality doesn't work | Test all features; ensure game links are correct |
| Uses restricted APIs | Review code for banned functionality |

---

## Phase 10: Post-Publication

### Step 10.1: Celebrate! 🎉
Your app is now on the Microsoft Store!

### Step 10.2: Monitor
- Check store listing and ratings
- Monitor for user reviews and feedback
- Watch for crash reports in Partner Center

### Step 10.3: Updates
To publish updates:
1. Increment version in Package.appxmanifest
2. Rebuild MSIX
3. Re-sign with same certificate
4. Upload new package to Partner Center
5. Submit for certification again (usually 12-24 hours for updates)

---

## Useful Resources

- **Microsoft Partner Center**: https://partner.microsoft.com/dashboard
- **MSIX Documentation**: https://docs.microsoft.com/en-us/windows/msix/
- **App Certification Requirements**: https://docs.microsoft.com/en-us/windows/uwp/publish/app-policies
- **Windows App Store Policies**: https://docs.microsoft.com/en-us/windows/uwp/publish/store-policies
- **Signtool Reference**: https://docs.microsoft.com/en-us/windows/win32/seccrypto/signtool

---

## Support

If you encounter issues:

1. **Check Partner Center status page**: Issues are usually documented there
2. **Review certification notes**: Contains specific failure reasons
3. **Contact Microsoft Store Support**: Through Partner Center dashboard
4. **Check event viewer logs**: For app-specific errors

---

## Quick Reference Commands

```powershell
# View MSIX contents
& "C:\Program Files (x86)\Windows Kits\10\bin\10.0.22621.0\x64\makeappx.exe" list /v /p "ThuumLauncher.msix"

# Sign MSIX
.\sign-msix.ps1 -CertificatePath "path\to\cert.pfx"

# Verify signature
& "C:\Program Files (x86)\Windows Kits\10\bin\10.0.22621.0\x64\signtool.exe" verify /pa /v "ThuumLauncher.msix"

# Test install locally
Add-AppxPackage -Path "C:\Users\blueg\ThuumLauncher\ThuumLauncher.msix"

# View installed package info
Get-AppxPackage | Where-Object { $_.Name -like "*Thuum*" }
```

---

**Last Updated**: 2024
**Status**: Ready for Submission

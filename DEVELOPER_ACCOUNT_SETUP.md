# 🏗️ Microsoft Developer Account Setup - Step by Step

**Goal:** Create account and reserve app name to get Publisher GUID  
**Time:** 30-45 minutes  
**Cost:** $19 USD (usually waived for business accounts)

---

## ✅ STEP 1: Visit Partner Center

1. Go to: **https://partner.microsoft.com**
2. Look for the button: **"Sign up" or "Get started"**
3. Click to begin account creation

---

## ✅ STEP 2: Create Your Account

**Option A: If you have a Microsoft/Office 365 account**
- Use existing email (recommended)
- Enter password
- Verify email (check inbox)

**Option B: If creating new account**
- Create new Microsoft account first
- Use this for Partner Center
- Verify email

---

## ✅ STEP 3: Complete Registration

Fill in:
- [ ] First Name
- [ ] Last Name
- [ ] Email Address (will be your login)
- [ ] Phone Number (for verification)
- [ ] Country/Region
- [ ] Company Name (if applicable)

**Important:** Use your ACTUAL information - Microsoft verifies this!

---

## ✅ STEP 4: Account Type Selection

**Choose:** Developer (Individual or Company)

Recommended: **Company** (if you plan to submit multiple apps)

---

## ✅ STEP 5: Verify Identity

Microsoft will ask for:
- [ ] ID document upload (Driver's License, Passport)
- [ ] Phone verification
- [ ] Address verification

**Timeline:** Usually approved within 24 hours

---

## ✅ STEP 6: Payment Method

Add payment method (even if free):
- [ ] Credit or Debit Card
- [ ] PayPal (sometimes)

**Cost:** $19 USD registration (one-time)
- May be waived for business/verified accounts
- Shows as pending, often cancelled later

---

## ✅ STEP 7: Accept Terms & Agreements

Read and accept:
- [ ] Microsoft Store Policies
- [ ] Developer Agreement
- [ ] Code of Conduct
- [ ] Privacy Agreement

**Important:** Read the Store Policies! They're important.

---

## ✅ STEP 8: Dashboard Access

Once verified, you'll see:
- **Partner Center Dashboard**
- **Apps & Games section**
- **Account Settings**

---

## ✅ STEP 9: Create App Reservation

This is where you get your **Publisher GUID**!

### In Partner Center:

1. Click: **"Create a new app"** or **"+ New product"**
2. Select: **"App"** (not game, unless you want Games section)
3. Enter App Name:
   - **What to use?** One of these:
     - `ThuumLauncher`
     - `MicrosoftThuum`
     - `Thuum - Game Launcher`
     - Your preferred name

4. Click: **"Reserve name"**
5. Wait for confirmation

**Result:** App is now reserved!

---

## ✅ STEP 10: Get Publisher GUID

**Where to find it:**

1. Go to: **App Management** → **App Identity**
2. Look for: **Package Identity**
3. You'll see:
   ```
   Publisher ID: CN=XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX
   ```

4. **Copy this GUID** - you'll need it!

**Example what it looks like:**
```
Publisher: CN=0AD48506-5E8C-41E3-8017-D662CD3E93C6
```

---

## ✅ STEP 11: Save Your Information

**Create a text file and save:**

```
=== MICROSOFT PARTNER CENTER INFO ===
Created: December 4, 2026

Email: your.email@example.com
Password: [your password]

App Name: ThuumLauncher
Publisher GUID: CN=XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX

Partner Center URL: https://partner.microsoft.com/dashboard
=== END ===
```

**Save this file!** You'll need it for submission.

---

## 🔄 AFTER Getting Publisher GUID

Once you have the GUID, the next steps are:

### 1. Update Package.appxmanifest

```xml
<!-- OLD -->
<Identity
  Name="TheElderScrollsOnlineKcro.MicrosoftThuum"
  Publisher="CN=0AD48506-5E8C-41E3-8017-D662CD3E93C6"
/>

<!-- NEW -->
<Identity
  Name="YourReservedAppName"  <!-- Update with your reserved name -->
  Publisher="CN=YOUR_NEW_GUID_HERE"  <!-- Update with new GUID -->
  Version="1.0.0.0"
/>
```

### 2. Rebuild MSIX Package

```powershell
cd C:\Users\blueg\ThuumLauncher
.\build.bat
```

### 3. Test Installation

```powershell
Add-AppxPackage -Path "C:\Users\blueg\ThuumLauncher\ThuumLauncher.msix"
```

---

## ⚠️ IMPORTANT NOTES

### Identity Name Rules
- Must be **unique** in Microsoft Store
- No spaces allowed in some formats
- Avoid trademarked names
- Example valid names:
  - `ThuumLauncher`
  - `Thuum.GameLauncher`
  - `ThuumDev.GameLauncher`

### Publisher Name
- Different from app name
- Usually: **Company Name** or **Your Name**
- Shows in Store as: "By [Publisher Name]"
- Current placeholder: "The Elder Scrolls Online: Kcrolim LLC"
- Suggested: "Thuum Development Team"

---

## 🆘 Troubleshooting

### "Name already taken"
- Try a different name
- Add prefix: `Dev.ThuumLauncher`
- Add suffix: `ThuumLauncher.Official`

### "Account verification pending"
- Wait 24 hours
- Check email for verification link
- Contact support if longer

### "Can't add payment method"
- Try different card
- Use different browser
- Contact Microsoft support

### "GUID not visible"
- Go to: App Management > App Identity
- Scroll down to find Publisher ID
- Copy the entire GUID including "CN="

---

## ✅ Verification Checklist

Before moving forward, confirm you have:

- [ ] Developer account created
- [ ] Email verified
- [ ] Identity verified
- [ ] Payment method added
- [ ] App name reserved
- [ ] Publisher GUID obtained
- [ ] GUID written down or saved

---

## 📞 Support Contacts

If you get stuck:

**Microsoft Partner Support:**
- https://partner.microsoft.com/support
- Available during business hours
- Usually responds within 24 hours

**Store Policies:**
- https://learn.microsoft.com/en-us/windows/apps/publish/store-policies/

**Community Forums:**
- https://learn.microsoft.com/en-us/windows/apps/

---

## 🎯 Next Steps After Account Setup

Once you have Publisher GUID:

1. ✅ Message me with the GUID
2. ✅ I'll update your manifest
3. ✅ We'll rebuild the MSIX
4. ✅ Test locally
5. ✅ Upload to Store
6. ✅ Submit for certification
7. 🎉 Wait for approval (1-3 days)

---

## 📅 Timeline

- **Now:** Account creation (30 min active work)
- **Wait:** Microsoft verification (up to 24 hours, often same day)
- **Tomorrow:** Get GUID, update manifest, rebuild (30 min)
- **Tomorrow:** Upload and submit (30 min)
- **1-3 days:** Certification (automatic)
- **Day 4-5:** Live on Microsoft Store! 🎉

---

**Ready to create the account? Start at: https://partner.microsoft.com**

**Let me know when you have the Publisher GUID!**

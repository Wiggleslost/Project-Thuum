# 🚀 MICROSOFT STORE SETUP - MANUAL STEPS

## ⚠️ IMPORTANT: This requires manual sign-in for security

Since this involves your Microsoft account, you'll need to complete the Microsoft Store setup manually. However, I've prepared all the files and documentation you need.

---

## 📋 STEP-BY-STEP SETUP GUIDE

### **STEP 1: Sign In to Microsoft Partner Dashboard**

1. Open: **https://partner.microsoft.com/dashboard**
2. Click "Sign in"
3. Enter your email: **blueguitar1978@gmail.com**
4. Enter your password (you'll be prompted)
5. Complete any multi-factor authentication if required

**Expected**: You'll see the Partner Dashboard home page

---

### **STEP 2: Create Developer Account (First Time Only)**

If you don't have a developer account yet:

1. After signing in, look for **"Create a developer account"** or similar button
2. Select **"Create account"**
3. Choose **"Individual"** or **"Company"** (recommend Individual for personal apps)
4. Fill in personal/company details:
   - Full legal name
   - Address
   - Phone number
   - Tax ID or SSN
5. Accept the terms and conditions
6. **Pay the $19 USD registration fee** (one-time)
7. Wait for email confirmation (usually instant)

**Timeline**: 5-15 minutes

---

### **STEP 3: Create New App**

1. In Partner Dashboard, click **"Create new app"**
2. Select **"Reserve a name"**
3. Enter app name: **Thuum Launcher**
4. Click **"Reserve name"**

**Expected**: 
- You'll see a confirmation message
- You'll receive an **App ID** and **Product ID**
- Your **Store URL** will be generated

**⭐ SAVE THESE:**
```
App ID: [You'll see this]
Store URL: https://www.microsoft.com/store/apps/[YOUR-APP-ID]
Direct Link: ms-windows-store://pdp/?ProductId=[PRODUCT-ID]
```

**Timeline**: 2-5 minutes

---

### **STEP 4: Fill in App Details**

After reserving the name, you'll be on the **Store listing** page. Fill in:

#### **Basic Information**
- **App name**: Thuum Launcher
- **Short description**: Your Modern Game Discovery Platform
- **Full description**: (See below)

#### **Full Description Text**
```
Thuum Launcher is your modern game discovery platform. With a beautiful UI, 
powerful search capabilities, Microsoft account integration, and customizable 
settings, managing your game library has never been easier.

Key Features:
• 📚 Game Library Management - Organize your collection
• 🔍 Powerful Search - Find games instantly
• 👤 Microsoft Account Integration - Secure sign-in
• ⚙️ Customizable Settings - Personalize your experience
• 🌙 Modern UI Design - Beautiful and responsive
• 🚀 Quick Launch - One-click game access
• 💳 $20/month subscription to access games

System Requirements:
- OS: Windows 10 (Build 19041) or Windows 11
- Processor: Intel or AMD with 2+ cores
- RAM: 2 GB minimum
- Storage: 100 MB free disk space
- Graphics: DirectX 12 compatible
- Internet: Broadband required for online features
```

**Timeline**: 10 minutes

---

### **STEP 5: Upload Images**

You need to upload the following images:

#### **1. App Icon (Required)**
- **File**: Thuum_app_cover.png (in your project folder)
- **Location in Dashboard**: "App icon" section
- **Size**: Should be 1024x1024 pixels (it is)
- **Action**: Click "Upload" and select the file

#### **2. Hero Image (Recommended)**
- **File**: Thuum_full_cover.png (in your project folder)
- **Location in Dashboard**: "Featured image" or "Hero image"
- **Action**: Click "Upload" and select the file

#### **3. Screenshots (Minimum 1, up to 10)**
- **Files in your project folder:**
  - The Elder Scrolls Online Thuum.png
  - Starfield Thuum.png
  - Halo Thuum.png
- **Location in Dashboard**: "Screenshots" section
- **Action**: Click "Add screenshot" for each image

**Timeline**: 5-10 minutes

---

### **STEP 6: Set Category & Rating**

1. Find **"Category"** section:
   - Select: **Games**
   - Subcategory: **Utilities**

2. Find **"Age rating"** section:
   - Set: **PEGI 3** / **ESRB E**

3. Find **"Support contact"**:
   - Email: blueguitar1978@gmail.com

4. Find **"Privacy policy"**:
   - URL: https://privacy.microsoft.com/

**Timeline**: 5 minutes

---

### **STEP 7: Set Pricing & Availability**

1. Find **"Pricing and availability"**:
   - **Price**: Select **"Free"**
   - **Markets**: Select **"All markets"** or choose specific countries
   - **Release date**: December 4, 2026 (or today)

2. Leave other options as default

**Timeline**: 2 minutes

---

### **STEP 8: Build MSIX Package**

Before submitting, you need to build your MSIX package. Run this in PowerShell:

```powershell
cd C:\Users\blueg\ThuumLauncher
.\submit-to-store.bat
```

This will:
1. Build your application
2. Create the MSIX package
3. Guide you through final submission

**Expected Output**: 
- File: `app_packages\ThuumLauncher.msix`

**Timeline**: 10-20 minutes

---

### **STEP 9: Upload MSIX Package**

1. In Partner Dashboard, find **"Packages"** section
2. Click **"Upload"** or **"Add package"**
3. Select your MSIX file: `app_packages\ThuumLauncher.msix`
4. Wait for upload to complete

**Timeline**: 5 minutes

---

### **STEP 10: Submit for Certification**

1. Review all information on the page
2. Check the **"Certifications" checklist**:
   - ✅ App icon uploaded
   - ✅ Screenshots uploaded
   - ✅ Description filled in
   - ✅ MSIX package uploaded
   - ✅ Ratings set
   - ✅ Pricing set

3. Click **"Submit for certification"**

**Timeline**: 1 minute

---

### **STEP 11: Wait for Approval**

After submission:

1. **Check status**: Go to Partner Dashboard → Your App → Overview
2. **Status will show**: "Certification in progress"
3. **Email notification**: You'll receive email when approved
4. **Timeline**: Usually 24-48 hours
5. **Result**: App goes LIVE immediately upon approval

**Timeline**: 24-48 hours

---

## 📸 IMAGE SPECIFICATIONS

Make sure your images meet these requirements:

### App Icon
- **Path**: `C:\Users\blueg\ThuumLauncher\Thuum_app_cover.png`
- **Size**: 1024x1024 pixels ✅
- **Format**: PNG ✅
- **File size**: ~1 MB ✅

### Hero Image
- **Path**: `C:\Users\blueg\ThuumLauncher\Thuum_full_cover.png`
- **Size**: Wide format (3:2 or 16:9) ✅
- **Format**: PNG ✅
- **File size**: ~2 MB ✅

### Screenshots
- **Path**: `C:\Users\blueg\ThuumLauncher\` (search for `.png` files)
- **Recommended size**: 1920x1080 or similar
- **Format**: PNG
- **Files available**: 3+ game screenshots

---

## ✅ QUICK CHECKLIST

Before you start, verify you have:

- [ ] Microsoft account: **blueguitar1978@gmail.com**
- [ ] Payment method for $19 registration fee
- [ ] All image files in project folder:
  - [ ] Thuum_app_cover.png
  - [ ] Thuum_full_cover.png
  - [ ] Game screenshots (3+)
- [ ] Descriptions ready (provided above)
- [ ] Project folder: `C:\Users\blueg\ThuumLauncher\`

---

## 🔗 DIRECT LINKS

**Start Here**: 
1. Partner Dashboard: https://partner.microsoft.com/dashboard
2. Sign in with: blueguitar1978@gmail.com

**After Sign-in**:
1. Click "Create new app"
2. Select "Reserve a name"
3. Enter: "Thuum Launcher"

**Support**:
- Help: https://docs.microsoft.com/en-us/windows/apps/publish/
- Support: https://partner.microsoft.com/dashboard/support

---

## ⏱️ TOTAL TIME ESTIMATE

- Developer Account Setup: **15-30 minutes**
- App Reservation: **5 minutes**
- Store Listing: **30 minutes**
- Image Upload: **10 minutes**
- MSIX Build: **15 minutes**
- **Microsoft Review**: **24-48 hours**

**Total to Submission**: ~1.5 hours
**Total to Live**: ~24-48 hours

---

## 🎉 YOUR STORE URL

Once approved, your app will be at:

```
https://www.microsoft.com/store/apps/[YOUR-APP-ID]
```

**Share this URL with users to download Thuum Launcher!**

---

## 💡 TIPS

✅ **DO:**
- Save your App ID when created
- Use high-quality screenshots
- Write clear descriptions
- Monitor for approval emails
- Test your app before final submission

❌ **DON'T:**
- Use trademarked content
- Make false claims
- Include copyrighted material
- Change app name after reservation
- Share your account password

---

## 📞 NEED HELP?

If you encounter issues:

1. **Account problems**: https://account.microsoft.com/account/help
2. **Store submission**: https://docs.microsoft.com/en-us/windows/apps/publish/store/app-submissions
3. **Microsoft Partner support**: https://partner.microsoft.com/dashboard/support

---

## ✨ NEXT ACTION

**Go here now:**
👉 https://partner.microsoft.com/dashboard

**Sign in with:**
👉 blueguitar1978@gmail.com

**Follow the steps above to set up your app!**

Your Thuum Launcher will be on Microsoft Store soon! 🚀

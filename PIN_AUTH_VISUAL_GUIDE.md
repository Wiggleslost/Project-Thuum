# Email PIN Authentication - Visual Reference Guide

## 🎨 User Interface Flow

```
┌─────────────────────────────────────────┐
│   Microsoft Thuum - Email PIN Sign In   │
│                                         │
│         🔐 Microsoft Thuum              │
│    Secure Passwordless Sign In          │
│                                         │
│  Enter your Microsoft email address     │
│  ┌──────────────────────────────────┐  │
│  │ user@microsoft.com               │  │
│  └──────────────────────────────────┘  │
│                                         │
│  ┌──────────────────────────────────┐  │
│  │   📧 Send PIN Code               │  │
│  └──────────────────────────────────┘  │
│                                         │
│  We'll send a 6-digit code to email     │
│                                         │
│  [ Help ]  |  [ Cancel ]                │
└─────────────────────────────────────────┘

                    ↓ User clicks "Send PIN Code"
                    ↓ Email sent successfully

┌─────────────────────────────────────────┐
│   Microsoft Thuum - Email PIN Sign In   │
│                                         │
│         🔐 Microsoft Thuum              │
│    Secure Passwordless Sign In          │
│                                         │
│  PIN code sent to: user@microsoft.com   │
│  Enter the 6-digit PIN you received    │
│                                         │
│   ┌──┐ ┌──┐ ┌──┐ ┌──┐ ┌──┐ ┌──┐       │
│   │  │ │  │ │  │ │  │ │  │ │  │       │
│   └──┘ └──┘ └──┘ └──┘ └──┘ └──┘       │
│    1   2   3   4   5   6               │
│                                         │
│  ┌──────────────────────────────────┐  │
│  │   ✓ Verify PIN                   │  │
│  └──────────────────────────────────┘  │
│                                         │
│  ┌──────────────────────────────────┐  │
│  │   Resend PIN                     │  │
│  └──────────────────────────────────┘  │
│                                         │
│  Code expires in: 15:00                 │
│  Attempts remaining: 3                  │
│                                         │
│  [ Help ]  |  [ Cancel ]                │
└─────────────────────────────────────────┘

                    ↓ User enters PIN
                    ↓ Verifies successfully

┌─────────────────────────────────────────┐
│          ✅ Login Successful!            │
│                                         │
│    Welcome to Microsoft Thuum!          │
│                                         │
│    Loading your game library...         │
│                                         │
│          🔄 Processing...               │
└─────────────────────────────────────────┘

                    ↓ Redirects to main app

┌─────────────────────────────────────────┐
│          Microsoft Thuum                 │
│          Your Games                      │
│                                         │
│  User: John Smith (john@microsoft.com)  │
│                                         │
│  My Games                               │
│  ├─ Starfield                           │
│  ├─ Elder Scrolls Online                │
│  └─ More Games...                       │
│                                         │
│  [ Settings ]  [ Logout ]               │
└─────────────────────────────────────────┘
```

---

## 🔄 Authentication State Diagram

```
START
  │
  ├─→ Show Login Window
  │     ├─ Traditional Login
  │     └─ PIN Login ◄─────────────────┐
  │       │                            │
  │       ├─→ Enter Email ──────────────┤
  │       │   │                         │
  │       │   ├─→ Valid Email? ─No──┐  │
  │       │   │   │                │  │
  │       │   └─→ Yes               │  │
  │       │       │                 │  │
  │       │       ├─→ Generate PIN  │  │
  │       │       │   │             │  │
  │       │       ├─→ Send Email    │  │
  │       │       │   │             │  │
  │       │       ├─→ Show Error ◄──┘  │
  │       │       │   "Invalid Email" │
  │       │       │
  │       │       └─→ Success
  │       │           Display: "PIN sent"
  │       │           Start: 15-min timer
  │       │
  │       ├─→ Enter PIN ─────────────────┐
  │       │   │                           │
  │       │   ├─→ All 6 Digits? ─No──┐  │
  │       │   │   │                  │  │
  │       │   └─→ Yes                │  │
  │       │       │                  │  │
  │       │       ├─→ Check Expired? ─No──┐
  │       │   │   │   │                 │  │
  │       │   │   │   Yes               │  │
  │       │   │   │   │                 │  │
  │       │   │   │   └─→ Show Error ◄──┤─→ Reset to Email
  │       │   │   │       "PIN Expired" │
  │       │   │   │       Attempts = 0
  │       │   │   │
  │       │   │   ├─→ Check Match? ─No──┬─→ Show Error
  │       │   │   │   │                 │   "Wrong PIN"
  │       │   │   │   │                 │   Attempts + 1
  │       │   │   │   │                 │   
  │       │   │   │   │                 ├─→ Attempts = 3?
  │       │   │   │   │                 │   │
  │       │   │   │   │                 │   Yes
  │       │   │   │   │                 │   │
  │       │   │   │   │                 └─→ Reset to Email
  │       │   │   │   │
  │       │   │   │   └─→ Yes
  │       │   │   │       │
  │       │   │   ├─→ Clear PIN from memory
  │       │   │   │   │
  │       │   │   ├─→ Start OAuth2 Device Flow
  │       │   │   │   │
  │       │   │   ├─→ Fetch User Profile
  │       │   │   │   │
  │       │   │   ├─→ Cache Credentials
  │       │   │   │   │
  │       │   │   └─→ Success!
  │       │       │
  │       └───┴───→ Show: "Logging in..."
  │
  └─→ MAIN APP
      User Authenticated
      Profile Loaded
      Games Displayed
```

---

## 📧 Email Content Template

### HTML Email Sent to User:

```html
┌─────────────────────────────────────────────────────┐
│                                                     │
│                 🔐 Microsoft Thuum                  │
│            Your Sign-In Code                        │
│                                                     │
├─────────────────────────────────────────────────────┤
│                                                     │
│  Your 6-Digit PIN Code:                             │
│                                                     │
│  ┌────────────────────────────────────┐             │
│  │        1 2 3 4 5 6                 │             │
│  └────────────────────────────────────┘             │
│                                                     │
│  ⏰ Expires at: 2025-01-03 10:45:30 UTC             │
│                                                     │
├─────────────────────────────────────────────────────┤
│                                                     │
│  How to use:                                        │
│  1. Open Microsoft Thuum                            │
│  2. Click "Sign In with Email PIN"                  │
│  3. Enter your email: user@microsoft.com            │
│  4. Enter the 6-digit code shown above              │
│  5. Click "Verify PIN"                              │
│                                                     │
├─────────────────────────────────────────────────────┤
│                                                     │
│  ⚠️ Security Note:                                  │
│  Never share your PIN code with anyone.             │
│  Microsoft staff will never ask for your PIN.       │
│                                                     │
│  Questions? Contact support@thuumlauncher.com       │
│                                                     │
│  © 2025 Microsoft Corporation. All rights          │
│  reserved.                                          │
│                                                     │
└─────────────────────────────────────────────────────┘
```

---

## ⚡ Event Flow Diagram

```
USER ACTION          SYSTEM RESPONSE         UI UPDATE
─────────────────────────────────────────────────────

User enters email → Validate format → Email field highlighted
                 → Valid? No      → Show error message
                 → Valid? Yes     → Continue

User clicks      → Generate PIN   → Show "Sending..."
"Send PIN"       → Send email     → Show success message
                 → Success?       → Switch to PIN screen
                                 → Start 15-min timer
                                 → Display: "PIN sent to..."

User types PIN   → Validate digit → Auto-advance to next box
digit            → Box full?      → Focus next box
                 → All 6 filled?  → Highlight Verify button

User clicks      → Check expiry   → Show "Verifying..."
"Verify PIN"     → Check attempts → Disable button
                 → Check match    → Start OAuth flow
                 → Success?       → Close window
                                 → Return to login/main
                 → Fail?         → Show error
                                 → Decrement attempts
                                 → Clear PIN entry

Timer expires     → Expire PIN     → Show "PIN expired"
(15 minutes)      → Reset attempts → Switch to email screen
                 → Disable entry  → Clear PIN boxes

User clicks      → Cancel PIN     → Close window
"Cancel"         → Clear tokens   → Return to login
                 → Reset state
```

---

## 🔐 Security Architecture

```
                        USER'S MICROSOFT ACCOUNT
                               │
                               │ Owns Email Account
                               │
                        ┌──────▼──────┐
                        │  user@      │
                        │ microsoft.com
                        └──────┬──────┘
                               │
                 PIN Sent via Email Service
                               │
        ┌──────────────────────┼──────────────────────┐
        │                      │                      │
        │            Inbox: "[PIN CODE]"              │
        │                                             │
        │       User copies code from email           │
        │                                             │
        └──────────────────────┬──────────────────────┘
                               │
                        ┌──────▼──────────┐
                        │ Thuum Launcher  │
                        │   (Your App)    │
                        └──────┬──────────┘
                               │
            ┌──────────────────┼──────────────────┐
            │                  │                  │
      Step 1: Request PIN  Step 2: Verify PIN Step 3: OAuth2
            │                  │                  │
     ┌──────▼─────┐       ┌────▼─────┐    ┌─────▼──────┐
     │PIN Manager │       │PIN Manager│    │ MSAL       │
     │            │       │           │    │            │
     │1. Generate │       │1. Check   │    │1. Device   │
     │2. Encrypt  │       │  Match    │    │   Code     │
     │3. Send     │       │2. Check   │    │2. User     │
     │            │       │  Expiry   │    │   Auth     │
     └──────┬─────┘       │3. Check   │    │3. Get      │
            │             │  Attempts │    │   Token    │
            │             │4. Clear   │    │            │
            │             │  from RAM │    │            │
            │             └────┬─────┘    └─────┬──────┘
            │                  │                  │
            └──────────────────┼──────────────────┘
                               │
                        ┌──────▼──────────┐
                        │  MSAL Token     │
                        │  Cache          │
                        │ (Encrypted)     │
                        └──────┬──────────┘
                               │
                        ┌──────▼──────────┐
                        │  User Logged In │
                        │  Profile Loaded │
                        │  App Ready      │
                        └─────────────────┘
```

---

## 📊 Timing Diagram

```
Timeline (minutes:seconds)

00:00 ─→ User clicks "Send PIN Code"
         │ Generate 6-digit PIN
         │ Send email via SendGrid
         │ ✓ PIN sent to inbox (~30 seconds)

00:30 ─→ User receives email and reads PIN
         │ Enters 6 digits in app
         │ 6 boxes filled, auto-advancing
         │
         ├─ User speed: 10-30 seconds to enter

01:00 ─→ User clicks "Verify PIN"
         │ System checks:
         │ ├─ PIN not expired? YES (expires at 15:00)
         │ ├─ Attempts < 3? YES
         │ ├─ PIN matches? YES
         │ └─ Clear PIN from memory ✓
         │ System starts OAuth2 device code flow

02:00 ─→ User authenticates with Microsoft
         │ Fetches profile from Graph API
         │ Caches credentials locally

03:00 ─→ ✅ Login Complete!
         │ App opens to main window

...
14:00 ─→ Timer shows "00:60" (1 minute remaining)

14:30 ─→ Timer shows "00:30" 

15:00 ─→ ⏰ PIN EXPIRES!
         │ If user hasn't entered PIN by now:
         │ ├─ Show "PIN expired" error
         │ ├─ Reset attempts to 0
         │ ├─ Switch back to email screen
         │ └─ User must request new PIN
         │
         │ OR: User can click "Resend PIN" anytime
         │     to get new PIN and 15-minute timer
```

---

## 🎯 State Machine

```
                           ┌─────────────┐
                           │   START     │
                           └──────┬──────┘
                                  │
                        ┌─────────▼────────────┐
                        │ SHOW_EMAIL_ENTRY     │
                        │                      │
                        │ User can:            │
                        │ • Enter email        │
                        │ • Click Send PIN     │
                        │ • Click Cancel       │
                        └─────────┬────────────┘
                                  │
                    ┌─────────────┴──────────────┐
                    │                            │
                    ▼                            ▼
        ┌────────────────────┐    ┌──────────────────────┐
        │ SENDING_PIN_EMAIL  │    │   SHOW_EMAIL_ERROR   │
        │                    │    │                      │
        │ Show "Sending..."  │    │ Invalid email format │
        │ Disable button     │    │                      │
        │ Start email send   │    │ User can retry       │
        └────────┬───────────┘    └──────────┬───────────┘
                 │                           │
         ┌───────┴──────────┐                │
         │                  │                │
      Success            Fail               │
         │                  │                │
         │                  └────────────────┘
         │
         ▼
┌──────────────────────────┐
│ SHOW_PIN_ENTRY           │
│                          │
│ Show 6 digit boxes       │
│ Start 15-min timer       │
│ Disable verify button    │
│                          │
│ User can:               │
│ • Enter 6 digits        │
│ • Click Verify          │
│ • Click Resend          │
│ • Click Cancel          │
│ • Wait for expiration   │
└────────┬─────────────────┘
         │
    ┌────┼──────┬────────┐
    │    │      │        │
    │    │      │        ▼
    │    │      │   ┌──────────────────┐
    │    │      │   │ PIN_EXPIRED      │
    │    │      │   │                  │
    │    │      │   │ Show error       │
    │    │      │   │ Timer reached 0  │
    │    │      │   │                  │
    │    │      │   └────────┬─────────┘
    │    │      │            │
    │    │      │            │ Retry
    │    │      │            │
    │    │      └────────────┴──→ SHOW_EMAIL_ENTRY
    │    │
    │    ▼
    │ ┌──────────────────┐
    │ │ VERIFYING_PIN    │
    │ │                  │
    │ │ Show spinner     │
    │ │ Disable input    │
    │ │ Check:           │
    │ │ • Not expired?   │
    │ │ • Attempts < 3?  │
    │ │ • Matches?       │
    │ └────┬──────┬──────┘
    │      │      │
    │   Fail     Success
    │      │      │
    │      ▼      ▼
    │  ┌────────────────────┐
    │  │ PIN_VERIFY_FAILED  │
    │  │                    │
    │  │ Show error         │
    │  │ Increment attempts │
    │  │                    │
    │  │ If attempts < 3:   │
    │  │ Allow retry        │
    │  │                    │
    │  │ If attempts = 3:   │
    │  │ Show reset message │
    │  │ Disable input      │
    │  └────────┬───────────┘
    │           │
    │           ▼ Retry or new PIN
    └───────► SHOW_EMAIL_ENTRY
         │
         ▼
      ┌────────────────────┐
      │ AUTHENTICATING     │
      │                    │
      │ Show "Logging in..." │
      │ Start OAuth2 flow  │
      │ Fetch user profile │
      │ Cache credentials  │
      └────────┬───────────┘
               │
         ┌─────┴─────┐
         │           │
      Success     Fail
         │           │
         │           ▼
         │      ┌──────────────┐
         │      │ LOGIN_FAILED │
         │      │              │
         │      │ Show error   │
         │      │ Retry?       │
         │      └────────┬─────┘
         │             │
         │             └────► SHOW_EMAIL_ENTRY
         │
         ▼
    ┌────────────────┐
    │ LOGIN_SUCCESS  │
    │                │
    │ Close window   │
    │ Open main app  │
    └────────┬───────┘
             │
             ▼
        ┌────────────┐
        │   END      │
        └────────────┘
```

---

## 📋 Checklist for Implementation

```
SETUP (15 min)
─────────────────────────────────────────
☐ Copy EmailPinAuthManager.cs to Auth/ folder
☐ Copy EmailPinLoginWindow.xaml to project root
☐ Copy EmailPinLoginWindow.xaml.cs to project root
☐ Verify files are added to project

CONFIGURATION (10 min)
─────────────────────────────────────────
☐ Create SendGrid account (sendgrid.com)
☐ Copy SendGrid API key
☐ Set environment variable:
  $env:SENDGRID_API_KEY = "SG.xxx"
☐ Verify with: echo $env:SENDGRID_API_KEY

INTEGRATION (10 min)
─────────────────────────────────────────
☐ Add "Sign In with Email PIN" button to LoginWindow.xaml
☐ Add PinLoginButton_Click method to LoginWindow.xaml.cs
☐ Build solution: dotnet build
☐ Verify no errors

TESTING (20 min)
─────────────────────────────────────────
☐ Run app: dotnet run
☐ Click "Sign In with Email PIN"
☐ Enter test email
☐ Check Debug Output for PIN code
☐ Enter PIN in app
☐ Verify login succeeds
☐ Test with real email (SendGrid)
☐ Test wrong PIN
☐ Test expired PIN
☐ Test resend PIN

DEPLOYMENT (5 min)
─────────────────────────────────────────
☐ Build Release: dotnet build -c Release
☐ Create MSIX package
☐ Sign MSIX with certificate
☐ Test from signed MSIX
☐ Submit to Microsoft Store
☐ Release to users

MONITORING (ongoing)
─────────────────────────────────────────
☐ Watch PIN request logs
☐ Monitor failed attempts
☐ Check email delivery rates
☐ Review user feedback
☐ Update documentation
```

---

**Version:** 1.0.0  
**Last Updated:** January 2025  
**Status:** ✅ Production Ready

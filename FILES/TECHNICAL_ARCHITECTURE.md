# SendGrid Email Integration - Technical Architecture

## System Overview

```
┌─────────────────────────────────────────────────────────────┐
│                   ThuumLauncher App                         │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│  ┌────────────────────────────────────────────────────────┐ │
│  │            EmailPinLoginWindow.xaml.cs                │ │
│  │  - Handles user email input                           │ │
│  │  - Triggers PIN code request                          │ │
│  └────────────────────────────────────────────────────────┘ │
│                          ↓                                   │
│  ┌────────────────────────────────────────────────────────┐ │
│  │        EmailPinAuthManager.cs (Auth Service)          │ │
│  │  - Generates 6-digit PIN codes                        │ │
│  │  - Manages PIN expiration (15 min)                    │ │
│  │  - Calls SendPinEmailAsync()                          │ │
│  │  - Verifies PIN codes                                 │ │
│  │  - Authenticates with Microsoft                       │ │
│  └────────────────────────────────────────────────────────┘ │
│                          ↓                                   │
│  ┌────────────────────────────────────────────────────────┐ │
│  │        SendPinEmailAsync() Method                     │ │
│  │  - Gets API key from SendGridConfig                   │ │
│  │  - Builds email message                               │ │
│  │  - Sends via SendGrid.SendGridClient                  │ │
│  │  - Returns success/failure                            │ │
│  └────────────────────────────────────────────────────────┘ │
│                          ↓                                   │
│  ┌────────────────────────────────────────────────────────┐ │
│  │        SendGridConfig.cs (Config Manager)             │ │
│  │  - LoadsAPI key from multiple sources                 │ │
│  │  - Caches key in memory                               │ │
│  │  - Provides IsConfigured property                     │ │
│  └────────────────────────────────────────────────────────┘ │
│                          ↓                                   │
│  ┌────────────────────────────────────────────────────────┐ │
│  │          SendGrid API (v3 Mail Send)                  │ │
│  │  - Endpoint: https://api.sendgrid.com/v3/mail/send    │ │
│  │  - Method: POST                                        │ │
│  │  - Auth: Bearer Token (API Key)                       │ │
│  │  - Response: 202 Accepted                             │ │
│  └────────────────────────────────────────────────────────┘ │
│                          ↓                                   │
│  ┌────────────────────────────────────────────────────────┐ │
│  │        Email Delivery System                          │ │
│  │  - SendGrid queues email                              │ │
│  │  - Sends to recipient                                 │ │
│  │  - Tracking & analytics available                     │ │
│  └────────────────────────────────────────────────────────┘ │
│                          ↓                                   │
│  ┌────────────────────────────────────────────────────────┐ │
│  │        User Email Inbox                               │ │
│  │  - Receives HTML formatted email                      │ │
│  │  - Contains PIN code                                  │ │
│  │  - Displays expiration time                           │ │
│  └────────────────────────────────────────────────────────┘ │
│                                                             │
└─────────────────────────────────────────────────────────────┘
```

## Configuration System

```
┌──────────────────────────────────────────────────────────┐
│          SendGridConfig.GetApiKey()                     │
├──────────────────────────────────────────────────────────┤
│                                                          │
│  1️⃣  Return cached key (if available)                  │
│      └─ Fast, in-memory lookup                          │
│                                                          │
│  2️⃣  Check Environment Variable                        │
│      └─ SENDGRID_API_KEY=SG.xxx...                      │
│      └─ System-wide configuration                       │
│                                                          │
│  3️⃣  Load from Config File                             │
│      └─ %APPDATA%\ThuumLauncher\sendgrid_config.json   │
│      └─ User-specific, persistent storage               │
│                                                          │
│  4️⃣  Return null (not configured)                      │
│      └─ User will see configuration window              │
│                                                          │
└──────────────────────────────────────────────────────────┘
```

## API Key Priority Chain

| Priority | Source | Location | Type |
|----------|--------|----------|------|
| 1 | In-Memory Cache | RAM | Fastest |
| 2 | Environment Variable | System | Manual setup |
| 3 | Config File | %APPDATA%\ThuumLauncher | Persistent |
| 4 | User Input | Configuration Dialog | Manual entry |

## Email Request Flow

```json
Request to SendGrid API
├─ URL: POST https://api.sendgrid.com/v3/mail/send
├─ Headers:
│  ├─ Authorization: Bearer SG.xxx...
│  └─ Content-Type: application/json
└─ Body:
   ├─ personalizations: [
   │  └─ to: [{ email: "user@example.com" }]
   ├─ from:
   │  ├─ email: "blueguitar1978@gmail.com"
   │  └─ name: "Microsoft Thuum"
   ├─ subject: "Your Microsoft Thuum PIN Code"
   └─ content: [
      ├─ type: "text/html"
      ├─ value: "<html>...</html>"
      └─ type: "text/plain"
         └─ value: "Your PIN: 123456"
```

## Configuration File Structure

**Location:** `%APPDATA%\ThuumLauncher\sendgrid_config.json`

```json
{
  "ApiKey": "SG.REDACTED_API_KEY.h3vMbyQQMSDy2pdXRG7VrxZLOdQICNw6y0mJtscKKvA",
  "SavedAt": "2026-12-03T20:28:37.4811801Z"
}
```

## Class Diagram

```
┌─────────────────────────────────────┐
│      EmailPinAuthManager            │
├─────────────────────────────────────┤
│ - currentPinCode: string            │
│ - pendingEmail: string              │
│ - pinExpirationTime: DateTime       │
├─────────────────────────────────────┤
│ + RequestPinCodeAsync(email)        │
│ + VerifyPinCodeAsync(pin)           │
│ + AuthenticateWithEmailAsync(email) │
│ - SendPinEmailAsync(email,pin,exp)  │
│ - GeneratePinCode()                 │
│ - FetchUserProfileAsync()           │
└─────────────────────────────────────┘
         │
         │ Uses
         ↓
┌─────────────────────────────────────┐
│      SendGridConfig                 │
├─────────────────────────────────────┤
│ - _cachedApiKey: string             │
├─────────────────────────────────────┤
│ + GetApiKey(): string?              │
│ + SaveApiKey(key): bool             │
│ + IsConfigured: bool                │
│ + ClearCache(): void                │
│ - LoadFromConfigFile(): string?     │
└─────────────────────────────────────┘
```

## Sequence Diagram: PIN Authentication

```
User          App              SendGrid         User Email
  │             │                 │                │
  │─ Enter Email→│                 │                │
  │             │                 │                │
  │             │- GeneratePIN    │                │
  │             │                 │                │
  │             │─ BuildMessage──→│                │
  │             │                 │                │
  │             │                 │─ Send Email───→│
  │             │                 │                │
  │             │←─ 202 Accepted──│                │
  │             │                 │                │
  │            [PIN expires in 15 min]             │
  │             │                 │                │
  │             │                 │        [Email arrives]
  │             │                 │                │
  │  ┌─────────────────────────────────────────────┐
  │  │  User checks email and reads PIN code        │
  │  └─────────────────────────────────────────────┘
  │             │                 │                │
  │─ Enter PIN──→│                 │                │
  │             │                 │                │
  │             │- Verify PIN     │                │
  │             │                 │                │
  │             ├─ Authenticate──→[Microsoft Auth] │
  │             │                 │                │
  │            [Success]          │                │
  │             │                 │                │
  │←─ Login ✓───│                 │                │
```

## Error Handling Flow

```
SendPinEmailAsync()
│
├─ No API key
│  └─ Return false
│  └─ Show error: "SENDGRID_API_KEY not configured"
│
├─ Invalid email
│  └─ Return false
│  └─ Show error: "Invalid email format"
│
├─ SendGrid returns non-202
│  ├─ Read error response
│  ├─ Log details
│  └─ Return false
│
├─ Network error
│  ├─ Catch HttpRequestException
│  ├─ Log exception
│  └─ Return false
│
├─ Generic exception
│  ├─ Catch Exception
│  ├─ Log full stack trace
│  └─ Return false
│
└─ Success (202 Accepted)
   └─ Return true
   └─ Proceed to PIN entry
```

## Security Implementation

1. **API Key Management**
   - Stored in %APPDATA% (user-specific, OS-protected)
   - Loaded from config file (never hardcoded)
   - Cached in memory (cleared on logout)
   - Never logged or exposed in debug output

2. **PIN Security**
   - Random 6-digit codes (1,000,000 combinations)
   - Expires after 15 minutes
   - 3 attempt limit before reset
   - Stored in memory only (not persisted)

3. **Email Verification**
   - From address verified in SendGrid
   - Reply-To header not set (read-only email)
   - Unsubscribe links not included

4. **Authentication Flow**
   - Device Code flow (most secure for desktop)
   - User must authenticate with Microsoft
   - Additional security layer beyond PIN

## Performance Considerations

| Operation | Time | Notes |
|-----------|------|-------|
| Generate PIN | <1ms | Simple random number |
| Check API key (cached) | <1ms | In-memory lookup |
| Load API key from file | 5-10ms | File I/O |
| SendGrid API call | 500-2000ms | Network request |
| Microsoft authentication | 30-60s | Interactive user process |

## Deployment Checklist

- [x] SendGrid account created
- [x] API key generated
- [x] From email verified
- [x] Configuration system implemented
- [x] Error handling complete
- [x] Security implemented
- [x] User interface created
- [x] Testing completed
- [x] Documentation written
- [ ] Load testing (optional)
- [ ] Production deployment
- [ ] User monitoring

---

**Architecture Version:** 1.0  
**Date:** December 3, 2026  
**Status:** Production Ready


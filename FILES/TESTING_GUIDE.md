# Testing Guide - Email PIN Authentication

## 🚀 Quick Start Testing

### Prerequisites
- SendGrid API key saved ✅
- ThuumLauncher built ✅
- Test email address ready ✅

### Test Scenario 1: Successful PIN Delivery

**Steps:**
1. Launch ThuumLauncher
2. Enter your test email address
3. Click "Send PIN Code"
4. Check inbox for email with subject: "Your Microsoft Thuum PIN Code"
5. Note the PIN code displayed in email
6. Enter PIN in app
7. Verify authentication succeeds

**Expected Results:**
- ✅ Email arrives within 5 seconds
- ✅ Email contains 6-digit PIN code
- ✅ Email displays expiration time (15 minutes)
- ✅ PIN entry is accepted
- ✅ User is logged in

### Test Scenario 2: Expired PIN

**Steps:**
1. Send PIN code
2. Wait 15 minutes (or modify system time for testing)
3. Try to enter the PIN

**Expected Results:**
- ✅ PIN entry is rejected
- ✅ Error message: "PIN code has expired"
- ✅ User must request new PIN

### Test Scenario 3: Incorrect PIN

**Steps:**
1. Send PIN code
2. Enter wrong PIN code (attempt 1)
3. Enter wrong PIN code (attempt 2)
4. Enter wrong PIN code (attempt 3)
5. Try to enter correct PIN (attempt 4)

**Expected Results:**
- ✅ Attempts 1-2: Error message with remaining attempts
- ✅ Attempt 3: "Too many failed attempts"
- ✅ User must request new PIN

### Test Scenario 4: Invalid Email Format

**Steps:**
1. Enter invalid email (no @ symbol)
2. Click "Send PIN Code"

**Expected Results:**
- ✅ Error message: "Please enter a valid email"
- ✅ No API call is made
- ✅ User can retry

### Test Scenario 5: Empty Email

**Steps:**
1. Leave email field empty
2. Click "Send PIN Code"

**Expected Results:**
- ✅ Error message: "Please enter your email address"
- ✅ No API call is made

## 🔍 Verification Checklist

### Configuration
- [ ] `%APPDATA%\ThuumLauncher\sendgrid_config.json` exists
- [ ] File contains valid API key (starts with "SG.")
- [ ] File has valid JSON format
- [ ] SavedAt timestamp is recent

### Code Integration
- [ ] App starts without errors
- [ ] No compilation warnings related to SendGrid
- [ ] Debug output shows API key loading
- [ ] Configuration window appears if key not found

### Email Delivery
- [ ] Email arrives in inbox (not spam folder)
- [ ] Sender shows as "Microsoft Thuum <blueguitar1978@gmail.com>"
- [ ] Subject is "Your Microsoft Thuum PIN Code"
- [ ] Email has professional HTML formatting
- [ ] PIN code is prominently displayed
- [ ] Expiration time is shown

### PIN Verification
- [ ] PIN entered correctly is accepted
- [ ] PIN expires after 15 minutes
- [ ] Wrong PINs are rejected
- [ ] After 3 attempts, user must request new PIN
- [ ] User can request multiple PINs

### Authentication
- [ ] After PIN verification, Device Code flow starts
- [ ] User can complete Microsoft authentication
- [ ] User is logged in after successful auth
- [ ] User can see main app window

## 📊 SendGrid Monitoring

**Dashboard URL:** https://app.sendgrid.com/

### Check Delivery Status
1. Log in to SendGrid
2. Go to Activity → Mail Activity
3. Search for your test email address
4. Verify delivery status is "Delivered"
5. Check for bounces or rejections

### View Email Stats
1. Go to Home dashboard
2. Check "Email Activity" card
3. Verify sent/delivered counts
4. Look for any failed deliveries

## 🐛 Debugging

### Enable Debug Output
1. Run ThuumLauncher with Visual Studio attached
2. Open Debug → Windows → Output
3. Look for `[EMAIL SERVICE]` messages

### Sample Debug Output
```
[EmailPinAuthManager] RequestPinCodeAsync called with email: test@example.com
[EmailPinAuthManager] PIN generated: 123456
[EMAIL SERVICE] Sending PIN to test@example.com
[EMAIL SERVICE] PIN Code: 123456
[EMAIL SERVICE] Expires: 2026-12-03 23:28:37
[EMAIL SERVICE] Sending email via SendGrid...
[EMAIL SERVICE] Email sent successfully to test@example.com
```

### Common Issues

#### Issue: "SENDGRID_API_KEY not configured"
**Check:**
1. Config file exists: `%APPDATA%\ThuumLauncher\sendgrid_config.json`
2. File contains ApiKey field
3. API key starts with "SG."
4. Restart app to reload config

#### Issue: Email not received
**Check:**
1. Check spam/junk folder
2. Verify sender email in SendGrid is verified
3. Check SendGrid activity log for bounces
4. Verify recipient email is valid
5. Check SendGrid account status (not suspended)

#### Issue: 400 Bad Request error
**Check:**
1. JSON format is correct
2. All required fields present
3. Email addresses are valid
4. API key is correct

#### Issue: 401 Unauthorized error
**Check:**
1. API key is valid
2. API key hasn't been revoked in SendGrid
3. API key starts with "SG."

## 📝 Test Cases Table

| Test | Input | Expected | Status |
|------|-------|----------|--------|
| Valid email | user@example.com | PIN sent, email received | |
| Invalid email | user.example.com | Error shown | |
| Empty email | (empty) | Error shown | |
| Correct PIN | 123456 | Login success | |
| Wrong PIN (1x) | 000000 | Error + 2 attempts left | |
| Wrong PIN (2x) | 000000 | Error + 1 attempt left | |
| Wrong PIN (3x) | 000000 | Error + must request new | |
| Expired PIN | 123456 (after 15 min) | PIN expired error | |
| Resend PIN | Click button twice | 2 new PINs generated | |
| Config window | App startup | Dialog shows if no key | |

## 🎯 Success Criteria

**All tests must pass for production release:**

- [x] SendGrid API responds with 202 Accepted
- [ ] Email arrives in recipient inbox
- [ ] Email contains correct PIN code
- [ ] PIN code is 6 digits
- [ ] PIN expires after 15 minutes
- [ ] Wrong PINs are rejected
- [ ] 3 attempt limit works
- [ ] User can request multiple PINs
- [ ] Microsoft authentication completes
- [ ] User is successfully logged in
- [ ] No debug errors in output
- [ ] Configuration persists across app restarts

## 📈 Performance Testing

### Load Test (Optional)
1. Send multiple PIN requests in succession
2. Measure time for each SendGrid response
3. Verify all emails are received
4. Check SendGrid rate limits (100 emails/sec)

### Response Time Benchmarks
| Operation | Target | Actual |
|-----------|--------|--------|
| Generate PIN | <1ms | |
| Load config | <10ms | |
| SendGrid API | <2000ms | |
| Total flow | <3000ms | |

## 📞 Support

If issues occur:
1. Check debug output in Visual Studio
2. Review SendGrid activity logs
3. Verify configuration file exists
4. Test with different email addresses
5. Contact SendGrid support if needed

---

**Last Updated:** December 3, 2026  
**Version:** 1.0

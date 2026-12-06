# Email PIN Authentication Setup Guide

## Overview

This guide explains how to set up **Microsoft Email PIN-based authentication** for the Thuum launcher. Players can now sign in passwordless by entering their email and verifying a PIN code sent to their Microsoft email account.

---

## 🎯 Key Features

✅ **Passwordless Sign-In** - No password needed  
✅ **Email PIN Delivery** - 6-digit codes sent to email  
✅ **Secure Verification** - 3 attempts, 15-minute expiration  
✅ **Device Code Flow** - Additional security layer  
✅ **User-Friendly UI** - Clear, modern interface  
✅ **Auto-Expire** - Codes invalidate after 15 minutes  
✅ **Resend Option** - Request new PIN if needed  

---

## 🏗️ Architecture

### Authentication Flow

```
Step 1: User enters email
        ↓
Step 2: System generates 6-digit PIN
        ↓
Step 3: PIN sent to user's email (via email service)
        ↓
Step 4: User receives PIN in inbox
        ↓
Step 5: User enters 6-digit PIN in app
        ↓
Step 6: System verifies PIN (checks expiration, attempts)
        ↓
Step 7: If valid, authenticate via Microsoft OAuth2
        ↓
Step 8: User profile loaded, login complete
```

### Components

**EmailPinAuthManager.cs**
- Core authentication logic
- PIN generation and verification
- Email delivery coordination
- User profile fetching
- Event system for UI updates

**EmailPinLoginWindow.xaml/xaml.cs**
- Two-step authentication UI
  - Step 1: Email entry with "Send PIN" button
  - Step 2: 6-digit PIN entry with auto-advance
- Real-time countdown timer (15 minutes)
- Attempt counter (3 max)
- Resend PIN option
- Error/success messaging

---

## 🔧 Integration Steps

### Step 1: Add References

Add these NuGet packages to your `.csproj` if not already present:

```xml
<ItemGroup>
    <PackageReference Include="Microsoft.Identity.Client" Version="4.56.0" />
    <PackageReference Include="Microsoft.Graph" Version="5.0.0" />
    <PackageReference Include="Microsoft.Kiota.Abstractions" Version="1.0.0" />
    <PackageReference Include="Microsoft.Graph.Core" Version="2.0.0" />
</ItemGroup>
```

### Step 2: Create Email Service Integration

The PIN authentication manager includes a placeholder for email sending. Integrate one of:

**Option A: SendGrid (Recommended)**
```csharp
// In SendPinEmailAsync method
using SendGrid;
using SendGrid.Helpers.Mail;

var client = new SendGridClient("SG.your-api-key");
var from = new EmailAddress("noreply@thuumlauncher.com", "Microsoft Thuum");
var to = new EmailAddress(email);
var subject = "Microsoft Thuum - Your Sign-In Code";
var htmlContent = $@"
    <h2>Your PIN Code: <strong>{pinCode}</strong></h2>
    <p>This code expires in 15 minutes.</p>
    <p>Do not share this code with anyone.</p>";

var msg = new SendGridMessage()
{
    From = from,
    Subject = subject,
    HtmlContent = htmlContent
};
msg.AddTo(to);

var response = await client.SendEmailAsync(msg);
return response.StatusCode == System.Net.HttpStatusCode.Accepted;
```

**Option B: Microsoft Graph Mail API**
```csharp
// Use the access token to send via user's own mailbox
var message = new Message
{
    Subject = "Your Microsoft Thuum Sign-In Code",
    Body = new ItemBody
    {
        ContentType = BodyType.Html,
        Content = $"Your PIN: {pinCode}<br/>Expires in 15 minutes"
    },
    ToRecipients = new List<Recipient>
    {
        new Recipient { EmailAddress = new EmailAddress { Address = email } }
    }
};

await client.Me.MailFolders["Drafts"].Messages
    .PostAsync(message);
```

**Option C: Azure Communication Services**
```csharp
using Azure.Communication.Email;

var client = new EmailClient(connectionString);
var emailMessage = new EmailMessage
{
    SenderAddress = "noreply@thuumlauncher.com",
    Content = new EmailContent("Your PIN Code")
    {
        Html = $"<h2>Your PIN: {pinCode}</h2><p>Expires in 15 minutes</p>"
    },
    Recipients = new EmailRecipients(new[] { new EmailAddress(email) })
};

var response = await client.SendAsync(emailMessage);
return response != null;
```

### Step 3: Update Main Login Window

Modify your `LoginWindow.xaml.cs` to include PIN auth option:

```csharp
private void PinLoginButton_Click(object sender, RoutedEventArgs e)
{
    EmailPinLoginWindow pinWindow = new EmailPinLoginWindow();
    
    if (pinWindow.ShowDialog() == true)
    {
        // User authenticated successfully
        var authManager = pinWindow.GetAuthManager();
        var userAccount = authManager.CurrentAccount;
        
        // Proceed with app initialization
        MainWindow mainWindow = new MainWindow();
        mainWindow.Show();
        this.Close();
    }
}
```

### Step 4: Configuration

Add to `app.config` or settings:

```xml
<!-- Email Configuration -->
<configuration>
  <appSettings>
    <add key="EmailService" value="SendGrid"/> <!-- SendGrid, GraphApi, or AzureComms -->
    <add key="SendGridApiKey" value="your-sendgrid-api-key"/>
    <add key="PinExpireMinutes" value="15"/>
    <add key="PinMaxAttempts" value="3"/>
    <add key="PinLength" value="6"/>
  </appSettings>
</configuration>
```

---

## 🔐 Security Considerations

### PIN Generation
- Uses `Random` for 6-digit codes
- For production, use `RNGCryptoServiceProvider`:
```csharp
private string GeneratePinCode()
{
    using (var rng = new System.Security.Cryptography.RNGCryptoServiceProvider())
    {
        byte[] data = new byte[4];
        rng.GetBytes(data);
        int value = BitConverter.ToInt32(data, 0) & int.MaxValue;
        return (value % 1000000).ToString("D6");
    }
}
```

### PIN Storage
- **NEVER** log or store PIN codes in plain text
- Clear PIN from memory after verification (✓ already done)
- Use secure string for sensitive data:
```csharp
private SecureString? currentPinCode;
```

### Email Verification
- Verify email domain when possible
- Rate limit PIN requests (add cooldown):
```csharp
private DateTime? lastPinRequestTime;
private const int PIN_REQUEST_COOLDOWN_SECONDS = 30;

public async Task<bool> RequestPinCodeAsync(string email)
{
    if (lastPinRequestTime != null && 
        (DateTime.Now - lastPinRequestTime.Value).TotalSeconds < PIN_REQUEST_COOLDOWN_SECONDS)
    {
        LoginFailed?.Invoke(this, "Please wait before requesting another PIN");
        return false;
    }
    
    lastPinRequestTime = DateTime.Now;
    // ... rest of method
}
```

### Token Management
- Access tokens stored in MSAL token cache (encrypted)
- Refresh tokens handled by MSAL automatically
- Logout clears all cached credentials

---

## 🧪 Testing

### Manual Testing

1. **Email Entry**
   ```
   Input: user@microsoft.com
   Expected: PIN sent message, switch to PIN entry
   ```

2. **PIN Delivery**
   ```
   Check email inbox for PIN code
   Verify expiration time (15 minutes)
   ```

3. **PIN Entry**
   ```
   Input: 6-digit code from email
   Expected: Auto-advance between boxes
   ```

4. **PIN Verification**
   ```
   Correct PIN: User authenticated, app opens
   Wrong PIN: Error message, attempt counter updates
   After 3 attempts: Reset to email screen
   ```

5. **Expiration**
   ```
   Wait 15 minutes without entering PIN
   Expected: "PIN expired" error, reset to email
   ```

6. **Resend**
   ```
   Click "Resend PIN" before expiration
   Expected: New PIN in email, 15-minute timer resets
   ```

### Unit Tests

```csharp
[TestClass]
public class EmailPinAuthTests
{
    [TestMethod]
    public void GeneratePinCode_Returns6Digits()
    {
        var manager = new EmailPinAuthManager();
        // Use reflection to call private method
        var method = typeof(EmailPinAuthManager).GetMethod("GeneratePinCode", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var pin = (string)method.Invoke(manager, null);
        
        Assert.AreEqual(6, pin.Length);
        Assert.IsTrue(pin.All(char.IsDigit));
    }

    [TestMethod]
    public async Task RequestPinCodeAsync_ValidEmail_ReturnsTrueAsync()
    {
        var manager = new EmailPinAuthManager();
        bool result = await manager.RequestPinCodeAsync("test@example.com");
        Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task VerifyPinCodeAsync_CorrectPin_AuthenticatesUserAsync()
    {
        var manager = new EmailPinAuthManager();
        // Setup...
        // This test requires mocking Microsoft OAuth
    }
}
```

---

## 🚀 Deployment

### Pre-Deployment Checklist

- [ ] Email service configured (SendGrid, etc.)
- [ ] API keys stored securely (not in source)
- [ ] PIN expiration time tuned for your needs
- [ ] Error messages reviewed and localized
- [ ] Rate limiting implemented
- [ ] Logging configured for security audit
- [ ] Privacy policy updated
- [ ] User documentation prepared

### Environment Variables

Set these on your deployment machine:

```powershell
# Email Configuration
$env:THUUM_EMAIL_SERVICE = "SendGrid"
$env:SENDGRID_API_KEY = "your-api-key"
$env:PIN_EXPIRE_MINUTES = "15"

# Azure AD Configuration
$env:AZURE_CLIENT_ID = "4c5587dd-9fe0-48a0-9400-73b16bd380bd"
$env:AZURE_TENANT_ID = "common"
```

---

## 📊 Monitoring

### Log Important Events

```csharp
// In EmailPinAuthManager
private void LogSecurityEvent(string eventType, string details)
{
    string logPath = Path.Combine(credentialsPath, "security_audit.log");
    string entry = $"[{DateTime.UtcNow:O}] {eventType}: {details}";
    File.AppendAllText(logPath, entry + Environment.NewLine);
}

// Usage
LogSecurityEvent("PIN_REQUESTED", $"Email: {email}");
LogSecurityEvent("PIN_VERIFIED", $"Email: {email}");
LogSecurityEvent("PIN_FAILED", $"Email: {email}, Attempts: {pinAttempts}");
LogSecurityEvent("LOGIN_SUCCESS", $"User: {userEmail}");
```

### Metrics to Track

- PIN requests per user/hour (for rate limiting)
- Failed PIN attempts (security concern)
- Average time from PIN send to verify
- Email delivery failures
- Authentication success rate

---

## ❓ Troubleshooting

### PIN Not Received

1. Check spam/junk folder
2. Verify email address is correct
3. Check email service logs (SendGrid, etc.)
4. Ensure API credentials are correct

### PIN Expired Too Quickly

1. Adjust `PIN_EXPIRATION_MINUTES` constant
2. Check system clock on user's machine
3. Verify server time sync

### "Too Many Attempts" Error

1. User exceeded 3 attempts
2. Have them request new PIN (5-minute wait recommended)
3. Consider adding account lock-out protection

### Authentication Fails After PIN Verify

1. Device Code flow may have timed out
2. Add more verbose logging to identify step
3. Check Microsoft OAuth2 service status

---

## 📚 Additional Resources

- **Microsoft Graph API**: https://docs.microsoft.com/graph
- **SendGrid Documentation**: https://docs.sendgrid.com
- **MSAL.NET**: https://docs.microsoft.com/azure/active-directory/develop/msal-overview
- **Azure Communication Services**: https://docs.microsoft.com/azure/communication-services

---

## ✅ Implementation Checklist

- [ ] Copy `EmailPinAuthManager.cs` to `Auth/` folder
- [ ] Copy `EmailPinLoginWindow.xaml` and `.xaml.cs` to project root
- [ ] Install required NuGet packages
- [ ] Configure email service (SendGrid/Graph/ACS)
- [ ] Update `LoginWindow.xaml.cs` to add PIN login button
- [ ] Test full PIN authentication flow
- [ ] Add security audit logging
- [ ] Configure rate limiting
- [ ] Deploy to test environment
- [ ] Get security review approved
- [ ] Deploy to production

---

**Version:** 1.0.0  
**Last Updated:** January 2025  
**Status:** Ready for Integration

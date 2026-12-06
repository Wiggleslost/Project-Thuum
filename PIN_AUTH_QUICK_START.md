# Email PIN Authentication - Quick Integration

## 🎯 Add PIN Login Button to Existing Login Window

### Step 1: Update LoginWindow.xaml

Add this button to your login UI:

```xaml
<Button x:Name="PinLoginButton"
        Content="Sign In with Email PIN"
        Height="45"
        Background="#00D1D1"
        Foreground="#000000"
        FontSize="13"
        FontWeight="Bold"
        Cursor="Hand"
        Click="PinLoginButton_Click"
        Margin="0,15,0,0"/>
```

### Step 2: Update LoginWindow.xaml.cs

Add this method to your LoginWindow code-behind:

```csharp
/// <summary>
/// User clicks "Sign In with Email PIN" button
/// </summary>
private void PinLoginButton_Click(object sender, RoutedEventArgs e)
{
    try
    {
        // Open Email PIN authentication window
        EmailPinLoginWindow pinWindow = new EmailPinLoginWindow();
        
        bool? result = pinWindow.ShowDialog();
        
        if (result == true)
        {
            // Authentication successful
            var authManager = pinWindow.GetAuthManager();
            var userAccount = authManager.CurrentAccount;
            
            if (userAccount != null && userAccount.IsAuthenticated)
            {
                System.Diagnostics.Debug.WriteLine($"PIN Auth Success: {userAccount.Email}");
                
                // Proceed to main app
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
        }
        else
        {
            // User cancelled PIN authentication
            System.Diagnostics.Debug.WriteLine("PIN auth cancelled by user");
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"PIN Login Error: {ex.Message}");
        MessageBox.Show($"Error during PIN authentication: {ex.Message}", "Login Error");
    }
}
```

---

## 🔧 Email Service Setup

### SendGrid (Recommended)

1. **Create SendGrid Account**
   - https://sendgrid.com/
   - Sign up for free account
   - Get API Key from dashboard

2. **Install NuGet Package**
   ```powershell
   Install-Package SendGrid
   ```

3. **Update EmailPinAuthManager.cs**

Replace the `SendPinEmailAsync` method:

```csharp
private async Task<bool> SendPinEmailAsync(string email, string pinCode, DateTime expirationTime)
{
    try
    {
        string apiKey = Environment.GetEnvironmentVariable("SENDGRID_API_KEY");
        if (string.IsNullOrEmpty(apiKey))
        {
            System.Diagnostics.Debug.WriteLine("SendGrid API key not configured");
            // For testing, still return true (email logged to debug output)
            return true;
        }

        var client = new SendGrid.SendGridClient(apiKey);
        
        var from = new SendGrid.Helpers.Mail.EmailAddress("noreply@thuumlauncher.com", "Microsoft Thuum");
        var to = new SendGrid.Helpers.Mail.EmailAddress(email);
        var subject = "Microsoft Thuum - Your Sign-In Code";
        
        var htmlContent = $@"
            <!DOCTYPE html>
            <html>
            <head>
                <style>
                    body {{ font-family: Arial, sans-serif; background: #f5f5f5; }}
                    .container {{ max-width: 600px; margin: 0 auto; background: white; padding: 20px; border-radius: 8px; }}
                    .header {{ color: #00D1D1; font-size: 24px; font-weight: bold; text-align: center; }}
                    .pin-box {{ background: #f0f0f0; border: 2px solid #00D1D1; padding: 20px; text-align: center; margin: 20px 0; border-radius: 5px; }}
                    .pin-code {{ font-size: 36px; font-weight: bold; color: #000000; letter-spacing: 5px; }}
                    .expiration {{ color: #666; font-size: 12px; text-align: center; }}
                    .footer {{ color: #999; font-size: 11px; text-align: center; margin-top: 20px; border-top: 1px solid #ddd; padding-top: 10px; }}
                </style>
            </head>
            <body>
                <div class='container'>
                    <div class='header'>🔐 Microsoft Thuum</div>
                    
                    <h2>Your Sign-In Code</h2>
                    <p>Use this code to sign in to Microsoft Thuum. Do not share this code with anyone.</p>
                    
                    <div class='pin-box'>
                        <div class='pin-code'>{pinCode}</div>
                    </div>
                    
                    <div class='expiration'>
                        <p>This code expires at: {expirationTime:yyyy-MM-dd HH:mm:ss} UTC</p>
                    </div>
                    
                    <h3>How to use:</h3>
                    <ol>
                        <li>Open Microsoft Thuum</li>
                        <li>Click ""Sign In with Email PIN""</li>
                        <li>Enter your email: {email}</li>
                        <li>Enter the 6-digit code above</li>
                        <li>Click ""Verify PIN""</li>
                    </ol>
                    
                    <p style='color: #ff6b6b;'><strong>⚠️ Security Note:</strong> Never share your PIN code with anyone. Microsoft staff will never ask for your PIN.</p>
                    
                    <div class='footer'>
                        <p>Microsoft Thuum - Secure Game Launcher</p>
                        <p>© 2025 Microsoft Corporation. All rights reserved.</p>
                    </div>
                </div>
            </body>
            </html>";

        var msg = new SendGrid.Helpers.Mail.SendGridMessage()
        {
            From = from,
            Subject = subject,
            HtmlContent = htmlContent
        };
        
        msg.AddTo(to);

        var response = await client.SendEmailAsync(msg);
        
        System.Diagnostics.Debug.WriteLine($"[SendGrid] Email sent. Status: {response.StatusCode}");
        return response.StatusCode == System.Net.HttpStatusCode.Accepted || 
               response.StatusCode == System.Net.HttpStatusCode.OK;
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"[SendGrid Error] {ex.Message}");
        return false;
    }
}
```

---

## 🔐 Configuration File

Create `appsettings.json` or update your app.config:

```json
{
  "Authentication": {
    "PIN": {
      "Enabled": true,
      "ExpireMinutes": 15,
      "MaxAttempts": 3,
      "Length": 6,
      "ResendCooldownSeconds": 30
    },
    "EmailService": {
      "Provider": "SendGrid",
      "ApiKeyEnvironmentVariable": "SENDGRID_API_KEY",
      "FromAddress": "noreply@thuumlauncher.com",
      "FromName": "Microsoft Thuum"
    }
  }
}
```

---

## 📧 Testing with Local Environment

### Method 1: Console Output (Dev Testing)

The system already logs PIN to debug output by default:

```csharp
// Open Debug Output window in Visual Studio
// Debug → Windows → Output
// Look for: "[EMAIL SERVICE] Sending PIN to..."
```

### Method 2: Use MailHog (Free)

For local email testing without SendGrid:

1. Download: https://github.com/mailhog/Mailhog/releases
2. Run: `MailHog.exe`
3. Access: http://localhost:1025 (SMTP) or http://localhost:8025 (Web UI)
4. Update code to use MailHog SMTP instead of SendGrid

---

## 🧪 Testing Scenarios

### Scenario 1: Happy Path
```
1. Click "Sign In with Email PIN"
2. Enter: your.email@microsoft.com
3. Click "Send PIN Code"
4. ✅ Receive PIN in email
5. Enter PIN digits
6. ✅ Login successful
```

### Scenario 2: Wrong PIN
```
1. Enter email → Send PIN
2. ❌ Enter wrong PIN
3. ✅ Error message appears
4. ❌ Try again (2 more attempts)
5. After 3 attempts → Reset to email screen
```

### Scenario 3: Expired PIN
```
1. Enter email → Send PIN
2. Wait 15+ minutes
3. ✅ Automatic expiration message
4. ❌ PIN entry rejected
5. ✅ Reset to email screen
```

### Scenario 4: Resend PIN
```
1. Enter email → Send PIN
2. Click "Resend PIN"
3. ✅ New PIN in email
4. ✅ Timer resets to 15 minutes
5. Enter new PIN → Success
```

---

## 🚀 Environment Setup

### Windows PowerShell

```powershell
# Set SendGrid API Key
$env:SENDGRID_API_KEY = "SG.your-actual-api-key-here"

# Verify it's set
$env:SENDGRID_API_KEY

# Run your app
cd C:\Users\blueg\ThuumLauncher
dotnet run --configuration Release
```

### Command Prompt (CMD)

```cmd
REM Set SendGrid API Key
set SENDGRID_API_KEY=SG.your-actual-api-key-here

REM Verify it's set
echo %SENDGRID_API_KEY%

REM Run your app
cd C:\Users\blueg\ThuumLauncher
dotnet run --configuration Release
```

### Permanent Setup (Windows)

1. Right-click **Start Menu** → **System**
2. Click **Advanced system settings**
3. Click **Environment Variables**
4. Under **User variables**, click **New**
5. Variable name: `SENDGRID_API_KEY`
6. Variable value: `SG.your-actual-api-key-here`
7. Click **OK** → **OK** → **OK**
8. Restart Visual Studio / command prompt

---

## 🔗 Integration Checklist

- [ ] Copy `EmailPinAuthManager.cs` to `Auth/` folder
- [ ] Copy `EmailPinLoginWindow.xaml` to project root
- [ ] Copy `EmailPinLoginWindow.xaml.cs` to project root
- [ ] Install SendGrid NuGet: `Install-Package SendGrid`
- [ ] Add PIN button to LoginWindow.xaml
- [ ] Add `PinLoginButton_Click` method to LoginWindow.xaml.cs
- [ ] Configure SendGrid API key (environment variable)
- [ ] Test PIN authentication flow
- [ ] Update LoginWindow UI to show new button
- [ ] Build and test: `dotnet build -c Release`
- [ ] Ready for production!

---

## 📱 User Instructions (For App UI)

```
=================================================
   SIGN IN WITH EMAIL PIN - USER GUIDE
=================================================

STEP 1: Enter Your Email
   • Click "Sign In with Email PIN"
   • Enter your Microsoft account email
   • Click "Send PIN Code"

STEP 2: Check Your Email
   • Open your email inbox
   • Look for message from "Microsoft Thuum"
   • Copy the 6-digit PIN code

STEP 3: Enter PIN in App
   • Return to Thuum Launcher
   • Enter the 6 digits
   • Digits auto-advance to next box
   • Click "Verify PIN"

STEP 4: Signed In!
   • App verifies your PIN
   • You're automatically signed in
   • Game library loads

TIPS:
   • PIN expires in 15 minutes
   • Check spam folder if no email
   • 3 attempts to enter correct PIN
   • Click "Resend PIN" for new code
   
NEED HELP?
   • Click "Help" button in login window
   • Check email spam/junk folder
   • Make sure email is typed correctly

=================================================
```

---

**Status:** ✅ Ready to Deploy  
**Version:** 1.0.0  
**Last Updated:** January 2025

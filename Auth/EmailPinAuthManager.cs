using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Identity.Client;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using SendGrid;
using SendGrid.Helpers.Mail;
using ThuumLauncher.Config;

namespace ThuumLauncher.Auth
{
    /// <summary>
    /// Email PIN Authentication Manager
    /// Sends a PIN code to the user's email for passwordless sign-in
    /// </summary>
    public class EmailPinAuthManager
    {
        private MicrosoftRealAccount? currentAccount;
        private string credentialsPath;
        private string credentialsFile = "account_pin.json";
        private IPublicClientApplication? pca;
        private string debugLogPath;
        
        // Azure AD App Registration
        private const string ClientId = "4c5587dd-9fe0-48a0-9400-73b16bd380bd";
        private const string TenantId = "common";
        private const string ClientSecret = "sjS8Q~yy3ydDrlQV2ISqAmt85qA_peDGCAzu7aPl";
        
        private static readonly string[] Scopes = new[] 
        { 
            "user.read",
            "mail.read"
        };

        // PIN Management
        private string? currentPinCode;
        private string? pendingEmail;
        private DateTime pinExpirationTime;
        private const int PIN_LENGTH = 6;
        private const int PIN_EXPIRATION_MINUTES = 15;
        private const int MAX_PIN_ATTEMPTS = 3;
        private int pinAttempts = 0;

        public event EventHandler<EventArgs>? LoginSuccessful;
        public event EventHandler<EventArgs>? LogoutSuccessful;
        public event EventHandler<string>? LoginFailed;
        public event EventHandler<string>? PinSentSuccessfully;
        public event EventHandler<string>? PinVerificationFailed;

        public MicrosoftRealAccount? CurrentAccount => currentAccount;
        public bool IsLoggedIn => currentAccount?.IsAuthenticated ?? false;
        public string? PendingEmail => pendingEmail;
        public int PinAttemptsRemaining => Math.Max(0, MAX_PIN_ATTEMPTS - pinAttempts);

        public EmailPinAuthManager()
        {
            credentialsPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "ThuumLauncher",
                "auth"
            );
            
            debugLogPath = Path.Combine(credentialsPath, "auth_debug.log");
            
            if (!Directory.Exists(credentialsPath))
                Directory.CreateDirectory(credentialsPath);

            InitializeMSAL();
        }
        
        private void LogDebug(string message)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine(message);
                File.AppendAllText(debugLogPath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} {message}\n");
            }
            catch { }
        }

        private void InitializeMSAL()
        {
            try
            {
                // Use ConfidentialClientApplicationBuilder for Device Code flow with client secret
                var confidential = ConfidentialClientApplicationBuilder
                    .Create(ClientId)
                    .WithAuthority($"https://login.microsoftonline.com/{TenantId}")
                    .WithClientSecret(ClientSecret)
                    .Build();
                
                // Store the confidential client for Device Code flow
                pca = confidential as IPublicClientApplication;

                // Setup token cache using IClientApplicationBase
                var cacheHelper = new TokenCacheHelper(credentialsPath);
                if (confidential is IClientApplicationBase clientApp)
                {
                    cacheHelper.RegisterCache(clientApp.UserTokenCache);
                }
                
                LogDebug($"Email PIN Auth Manager initialized");
            }
            catch (Exception ex)
            {
                LogDebug($"MSAL initialization error: {ex.Message}");
            }
        }

        /// <summary>
        /// Step 1: User enters email and requests PIN code
        /// </summary>
        public async Task<bool> RequestPinCodeAsync(string email)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[EmailPinAuthManager] RequestPinCodeAsync called with email: {email}");
                
                if (string.IsNullOrWhiteSpace(email))
                {
                    System.Diagnostics.Debug.WriteLine($"[EmailPinAuthManager] Email is empty");
                    LoginFailed?.Invoke(this, "Email cannot be empty");
                    return false;
                }

                // Validate email format
                if (!email.Contains("@"))
                {
                    System.Diagnostics.Debug.WriteLine($"[EmailPinAuthManager] Invalid email format: {email}");
                    LoginFailed?.Invoke(this, "Please enter a valid email address");
                    return false;
                }

                // Generate and send PIN
                currentPinCode = GeneratePinCode();
                pendingEmail = email;
                pinExpirationTime = DateTime.Now.AddMinutes(PIN_EXPIRATION_MINUTES);
                pinAttempts = 0;

                System.Diagnostics.Debug.WriteLine($"[EmailPinAuthManager] PIN generated: {currentPinCode} for email: {email}");
                System.Diagnostics.Debug.WriteLine($"[EmailPinAuthManager] PIN expires at: {pinExpirationTime:yyyy-MM-dd HH:mm:ss}");

                // Send PIN via email (simulate or use actual email service)
                System.Diagnostics.Debug.WriteLine($"[EmailPinAuthManager] Calling SendPinEmailAsync...");
                bool emailSent = await SendPinEmailAsync(email, currentPinCode, pinExpirationTime);
                System.Diagnostics.Debug.WriteLine($"[EmailPinAuthManager] SendPinEmailAsync returned: {emailSent}");

                if (emailSent)
                {
                    string message = $"PIN code sent to {email}. Code expires in {PIN_EXPIRATION_MINUTES} minutes.";
                    System.Diagnostics.Debug.WriteLine($"[EmailPinAuthManager] Invoking PinSentSuccessfully event with message: {message}");
                    PinSentSuccessfully?.Invoke(this, message);
                    return true;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[EmailPinAuthManager] Email send failed");
                    LoginFailed?.Invoke(this, "Failed to send PIN code. Please try again.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[EmailPinAuthManager] Request PIN error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[EmailPinAuthManager] Exception: {ex}");
                LoginFailed?.Invoke(this, $"Error requesting PIN: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Step 2: User enters the PIN code they received
        /// </summary>
        public async Task<bool> VerifyPinCodeAsync(string enteredPin)
        {
            try
            {
                // Trim and clean the entered PIN
                string cleanedPin = enteredPin?.Trim().Replace(" ", "").Replace("-", "") ?? "";
                
                System.Diagnostics.Debug.WriteLine($"[PIN VERIFICATION] Entered PIN: '{enteredPin}' -> Cleaned: '{cleanedPin}'");
                System.Diagnostics.Debug.WriteLine($"[PIN VERIFICATION] Expected PIN: '{currentPinCode}'");
                
                // Check if we're in a PIN flow
                if (string.IsNullOrWhiteSpace(currentPinCode) || string.IsNullOrWhiteSpace(pendingEmail))
                {
                    System.Diagnostics.Debug.WriteLine($"[PIN VERIFICATION] No active PIN request");
                    PinVerificationFailed?.Invoke(this, "No active PIN request. Please request a new PIN.");
                    return false;
                }

                // Check if PIN has expired
                if (DateTime.Now > pinExpirationTime)
                {
                    System.Diagnostics.Debug.WriteLine($"[PIN VERIFICATION] PIN expired at {pinExpirationTime}, current time: {DateTime.Now}");
                    currentPinCode = null;
                    pendingEmail = null;
                    PinVerificationFailed?.Invoke(this, "PIN code has expired. Please request a new one.");
                    return false;
                }

                // Check attempt limit
                if (pinAttempts >= MAX_PIN_ATTEMPTS)
                {
                    System.Diagnostics.Debug.WriteLine($"[PIN VERIFICATION] Max attempts exceeded: {pinAttempts}");
                    PinVerificationFailed?.Invoke(this, $"Too many failed attempts. Please request a new PIN.");
                    return false;
                }

                // Verify PIN - compare cleaned strings
                if (cleanedPin == currentPinCode)
                {
                    System.Diagnostics.Debug.WriteLine($"[PIN VERIFICATION] ✅ PIN verified successfully for {pendingEmail}");
                    
                    // Now authenticate the user with their email
                    bool authSuccess = await AuthenticateWithEmailAsync(pendingEmail);
                    
                    if (authSuccess)
                    {
                        // Clear PIN from memory
                        currentPinCode = null;
                        pinAttempts = 0;
                        
                        LoginSuccessful?.Invoke(this, EventArgs.Empty);
                        return true;
                    }
                    else
                    {
                        PinVerificationFailed?.Invoke(this, "PIN verified but authentication failed. Please try again.");
                        return false;
                    }
                }
                else
                {
                    pinAttempts++;
                    int attemptsLeft = PinAttemptsRemaining;
                    
                    System.Diagnostics.Debug.WriteLine($"[PIN VERIFICATION] ❌ Invalid PIN. Entered: '{cleanedPin}', Expected: '{currentPinCode}'. Attempts: {pinAttempts}/{MAX_PIN_ATTEMPTS}");
                    
                    string message = $"Invalid PIN. {attemptsLeft} attempts remaining.";
                    if (attemptsLeft == 0)
                        message = "Too many failed attempts. Please request a new PIN.";
                    
                    PinVerificationFailed?.Invoke(this, message);
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PIN verification error: {ex.Message}");
                PinVerificationFailed?.Invoke(this, $"Verification error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Authenticate user after PIN verification
        /// Uses Device Code flow for secure authentication
        /// </summary>
        private async Task<bool> AuthenticateWithEmailAsync(string email)
        {
            try
            {
                if (pca == null)
                {
                    LogDebug("[AUTH] ❌ MSAL not initialized");
                    LoginFailed?.Invoke(this, "MSAL not initialized");
                    return false;
                }

                LogDebug($"[AUTH] ========== STARTING DEVICE CODE AUTHENTICATION ==========");
                LogDebug($"[AUTH] Email: {email}");
                LogDebug($"[AUTH] Client ID: {ClientId}");
                LogDebug($"[AUTH] Tenant: {TenantId}");
                LogDebug($"[AUTH] Scopes: {string.Join(", ", Scopes)}");

                // Use Device Code flow - shows a code the user enters in browser
                LogDebug($"[AUTH] Building device code authentication request...");
                LogDebug($"[AUTH] About to call AcquireTokenWithDeviceCode()...");
                
                AuthenticationResult result = await pca.AcquireTokenWithDeviceCode(Scopes, 
                    deviceCodeCallback =>
                    {
                        LogDebug($"[AUTH] Device Code Callback Received!");
                        LogDebug($"[AUTH] Device Code: {deviceCodeCallback.DeviceCode}");
                        LogDebug($"[AUTH] User Code: {deviceCodeCallback.UserCode}");
                        LogDebug($"[AUTH] Verification URL: {deviceCodeCallback.VerificationUrl}");
                        LogDebug($"[AUTH] Message: {deviceCodeCallback.Message}");
                        return Task.FromResult(0);
                    }).ExecuteAsync();

                LogDebug($"[AUTH] ✅ AcquireTokenWithDeviceCode completed successfully");
                LogDebug($"[AUTH] Result is null: {result == null}");
                
                if (result != null)
                {
                    LogDebug($"[AUTH] Access Token exists: {!string.IsNullOrWhiteSpace(result.AccessToken)}");
                    LogDebug($"[AUTH] Access Token length: {result.AccessToken?.Length ?? 0}");
                }

                if (result != null && !string.IsNullOrWhiteSpace(result.AccessToken))
                {
                    LogDebug("[AUTH] ✅ ✅ ✅ AUTHENTICATION SUCCESSFUL! ✅ ✅ ✅");
                    LogDebug("[AUTH] Fetching user profile from Microsoft Graph...");
                    
                    // Get user profile from Microsoft Graph
                    await FetchUserProfileAsync(result.AccessToken, email);
                    
                    if (currentAccount == null)
                    {
                        LogDebug("[AUTH] ❌ Failed to retrieve user profile");
                        LoginFailed?.Invoke(this, "Failed to retrieve user profile from Microsoft Graph");
                        return false;
                    }

                    LogDebug($"[AUTH] ✅ User authenticated: {currentAccount.DisplayName} ({currentAccount.Email})");
                    
                    // Save authentication data
                    currentAccount.AccessToken = result.AccessToken;
                    currentAccount.TokenExpirationTime = result.ExpiresOn.UtcDateTime;
                    currentAccount.LoginTime = DateTime.Now;
                    currentAccount.IsAuthenticated = true;

                    SaveAccountLocally();
                    LoginSuccessful?.Invoke(this, EventArgs.Empty);
                    return true;
                }
                else
                {
                    LogDebug("[AUTH] ❌ Authentication result was null or no access token");
                    LoginFailed?.Invoke(this, "Browser authentication failed - no token returned");
                    return false;
                }
            }
            catch (OperationCanceledException ex)
            {
                LogDebug($"[AUTH] ============================================================");
                LogDebug($"[AUTH] ❌ CAUGHT OperationCanceledException ❌");
                LogDebug($"[AUTH] ============================================================");
                LogDebug($"[AUTH] Message: {ex.Message}");
                LogDebug($"[AUTH] User cancelled the browser login or timeout occurred");
                LogDebug($"[AUTH] Exception: {ex}");
                LogDebug($"[AUTH] ============================================================");
                LoginFailed?.Invoke(this, "Authentication cancelled by user");
                return false;
            }
            catch (MsalException ex)
            {
                LogDebug($"[AUTH] ============================================================");
                LogDebug($"[AUTH] ❌ CAUGHT MsalException ❌");
                LogDebug($"[AUTH] ============================================================");
                LogDebug($"[AUTH] Error Code: {ex.ErrorCode}");
                LogDebug($"[AUTH] Error Message: {ex.Message}");
                LogDebug($"[AUTH] Correlation ID: {ex.CorrelationId}");
                LogDebug($"[AUTH] Exception: {ex}");
                LogDebug($"[AUTH] ============================================================");
                LoginFailed?.Invoke(this, $"Microsoft authentication error: {ex.ErrorCode} - {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                LogDebug($"[AUTH] ============================================================");
                LogDebug($"[AUTH] ❌ CAUGHT UNEXPECTED Exception ❌");
                LogDebug($"[AUTH] ============================================================");
                LogDebug($"[AUTH] Error Message: {ex.Message}");
                LogDebug($"[AUTH] Exception Type: {ex.GetType().Name}");
                LogDebug($"[AUTH] Stack Trace: {ex.StackTrace}");
                LogDebug($"[AUTH] Full Exception: {ex}");
                LogDebug($"[AUTH] ============================================================");
                LoginFailed?.Invoke(this, $"Authentication failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Send PIN code via email using SendGrid
        /// </summary>
        private async Task<bool> SendPinEmailAsync(string email, string pinCode, DateTime expirationTime)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"[EMAIL SERVICE] Sending PIN to {email}");
                System.Diagnostics.Debug.WriteLine($"[EMAIL SERVICE] PIN Code: {pinCode}");
                System.Diagnostics.Debug.WriteLine($"[EMAIL SERVICE] Expires: {expirationTime:yyyy-MM-dd HH:mm:ss}");

                // Get SendGrid API key from configuration manager
                string? apiKey = SendGridConfig.GetApiKey();
                
                if (string.IsNullOrWhiteSpace(apiKey))
                {
                    System.Diagnostics.Debug.WriteLine($"[EMAIL SERVICE] SENDGRID_API_KEY not configured");
                    System.Diagnostics.Debug.WriteLine($"[EMAIL SERVICE] To enable email, set: setx SENDGRID_API_KEY \"your_key_here\"");
                    return false;
                }

                // Create SendGrid client
                var client = new SendGrid.SendGridClient(apiKey);
                
                // Use the verified email address
                var from = new SendGrid.Helpers.Mail.EmailAddress("blueguitar1978@gmail.com", "Microsoft Thuum");
                var to = new SendGrid.Helpers.Mail.EmailAddress(email);
                var subject = "Your Microsoft Thuum PIN Code";
                
                var htmlContent = $@"
                    <html>
                        <head>
                            <style>
                                body {{ font-family: 'Segoe UI', Arial, sans-serif; background-color: #f5f5f5; }}
                                .container {{ max-width: 600px; margin: 0 auto; background-color: white; padding: 40px; border-radius: 8px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }}
                                .header {{ text-align: center; border-bottom: 3px solid #00D1D1; padding-bottom: 20px; margin-bottom: 20px; }}
                                .header h1 {{ color: #00D1D1; margin: 0; font-size: 28px; }}
                                .content {{ text-align: center; }}
                                .pin-box {{ 
                                        background-color: #1E1E1E; 
                                        color: #00D1D1; 
                                        padding: 20px; 
                                        border-radius: 8px; 
                                        margin: 30px 0; 
                                        font-size: 32px; 
                                        font-weight: bold; 
                                        font-family: 'Courier New', monospace;
                                        letter-spacing: 2px;
                                    }}
                                    .expiration {{ color: #666; font-size: 12px; margin-top: 20px; }}
                                    .footer {{ text-align: center; color: #999; font-size: 12px; margin-top: 40px; border-top: 1px solid #eee; padding-top: 20px; }}
                                </style>
                            </head>
                            <body>
                                <div class='container'>
                                    <div class='header'>
                                        <h1>🔐 Microsoft Thuum</h1>
                                    </div>
                                    <div class='content'>
                                        <p>Your sign-in code is:</p>
                                        <div class='pin-box'>{pinCode}</div>
                                        <p>Enter this code in the Microsoft Thuum app to sign in.</p>
                                        <p class='expiration'>This code expires in 15 minutes at {expirationTime:hh:mm tt}</p>
                                        <p style='color: #999; font-size: 12px; margin-top: 30px;'>If you didn't request this code, you can safely ignore this email.</p>
                                    </div>
                                    <div class='footer'>
                                        <p>© 2026 Microsoft Thuum. All rights reserved.</p>
                                    </div>
                                </div>
                            </body>
                        </html>";

                var plainTextContent = $"Your Microsoft Thuum sign-in code is: {pinCode}\n\nEnter this code in the Microsoft Thuum app to sign in.\n\nThis code expires in 15 minutes at {expirationTime:hh:mm tt}\n\nIf you didn't request this code, you can safely ignore this email.";

                var msg = new SendGrid.Helpers.Mail.SendGridMessage()
                {
                    From = from,
                    Subject = subject,
                    HtmlContent = htmlContent,
                    PlainTextContent = plainTextContent
                };
                msg.AddTo(to);

                System.Diagnostics.Debug.WriteLine($"[EMAIL SERVICE] Sending email via SendGrid...");
                var response = await client.SendEmailAsync(msg);
                
                if (response.StatusCode == System.Net.HttpStatusCode.Accepted)
                {
                    System.Diagnostics.Debug.WriteLine($"[EMAIL SERVICE] Email sent successfully to {email}");
                    return true;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[EMAIL SERVICE] Failed to send email. Status: {response.StatusCode}");
                    var body = await response.Body.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"[EMAIL SERVICE] Response: {body}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[EMAIL SERVICE] Email send error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[EMAIL SERVICE] Exception: {ex}");
                return false;
            }
        }

        /// <summary>
        /// Generate a 6-digit PIN code
        /// </summary>
        private string GeneratePinCode()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        /// <summary>
        /// Fetch user profile from Microsoft Graph
        /// </summary>
        private async Task FetchUserProfileAsync(string accessToken, string verifiedEmail)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("Fetching user profile from Microsoft Graph...");
                
                var client = new GraphServiceClient(new BearerTokenAuthenticationProvider(accessToken));
                var user = await client.Me.GetAsync();

                if (user == null)
                {
                    System.Diagnostics.Debug.WriteLine("User object is null from Microsoft Graph");
                    return;
                }

                if (currentAccount == null)
                    currentAccount = new MicrosoftRealAccount();

                currentAccount.Id = user.Id ?? Guid.NewGuid().ToString();
                currentAccount.Email = verifiedEmail ?? user.UserPrincipalName ?? user.Mail;
                currentAccount.DisplayName = user.DisplayName;
                currentAccount.GivenName = user.GivenName;
                currentAccount.Surname = user.Surname;
                currentAccount.JobTitle = user.JobTitle;
                currentAccount.OfficeLocation = user.OfficeLocation;
                currentAccount.MobilePhone = user.MobilePhone;

                System.Diagnostics.Debug.WriteLine($"User profile fetched: {currentAccount.DisplayName} ({currentAccount.Email})");

                // Try to get user photo
                try
                {
                    var photoStream = await client.Me.Photo.Content.GetAsync();
                    if (photoStream != null)
                    {
                        string photoPath = Path.Combine(credentialsPath, "profile_photo_pin.jpg");
                        using (var file = File.Create(photoPath))
                        {
                            await photoStream.CopyToAsync(file);
                        }
                        currentAccount.AvatarUrl = photoPath;
                    }
                }
                catch
                {
                    currentAccount.AvatarUrl = GenerateAvatarUrl(currentAccount.Email ?? "");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Fetch user profile error: {ex.Message}");
            }
        }

        /// <summary>
        /// Auto-login with cached credentials
        /// </summary>
        public async Task<MicrosoftRealAccount?> TryAutoLoginAsync()
        {
            try
            {
                string credFile = Path.Combine(credentialsPath, credentialsFile);
                if (!File.Exists(credFile))
                    return null;

                string json = File.ReadAllText(credFile);
                currentAccount = JsonSerializer.Deserialize<MicrosoftRealAccount>(json);

                if (currentAccount == null || string.IsNullOrWhiteSpace(currentAccount.Id))
                    return null;

                currentAccount.IsAuthenticated = true;
                return currentAccount;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Auto-login error: {ex.Message}");
            }

            return null;
        }

        /// <summary>
        /// Logout and clear all credentials
        /// </summary>
        public async Task LogoutAsync()
        {
            try
            {
                if (currentAccount != null && pca != null)
                {
                    var accounts = await pca.GetAccountsAsync();
                    foreach (var account in accounts)
                    {
                        await pca.RemoveAsync(account);
                    }

                    currentAccount.IsAuthenticated = false;
                    currentAccount = null;
                    
                    // Clear saved credentials
                    string credFile = Path.Combine(credentialsPath, credentialsFile);
                    if (File.Exists(credFile))
                        File.Delete(credFile);

                    // Clear PIN from memory
                    currentPinCode = null;
                    pendingEmail = null;
                    pinAttempts = 0;

                    LogoutSuccessful?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logout error: {ex.Message}");
            }
        }

        /// <summary>
        /// Cancel PIN request
        /// </summary>
        public void CancelPinRequest()
        {
            currentPinCode = null;
            pendingEmail = null;
            pinAttempts = 0;
            System.Diagnostics.Debug.WriteLine("PIN request cancelled");
        }

        private void SaveAccountLocally()
        {
            try
            {
                string credFile = Path.Combine(credentialsPath, credentialsFile);
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(currentAccount, options);
                File.WriteAllText(credFile, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Save account error: {ex.Message}");
            }
        }

        private string GenerateAvatarUrl(string email)
        {
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] hash = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(email.ToLower()));
                string hashString = BitConverter.ToString(hash).Replace("-", "").ToLower();
                return $"https://www.gravatar.com/avatar/{hashString}?d=identicon&s=200";
            }
        }

        public string GetDisplayName() => currentAccount?.DisplayName ?? "Guest";
        public string GetEmail() => currentAccount?.Email ?? "Not logged in";
        public string? GetJobTitle() => currentAccount?.JobTitle;
    }
}


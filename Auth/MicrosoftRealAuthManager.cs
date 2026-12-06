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

namespace ThuumLauncher.Auth
{
    public class MicrosoftRealAccount
    {
        public string? Id { get; set; }
        public string? Email { get; set; }
        public string? DisplayName { get; set; }
        public string? GivenName { get; set; }
        public string? Surname { get; set; }
        public string? JobTitle { get; set; }
        public string? OfficeLocation { get; set; }
        public string? MobilePhone { get; set; }
        public string? AvatarUrl { get; set; }
        public DateTime LoginTime { get; set; }
        public bool IsAuthenticated { get; set; }
        public string? AccessToken { get; set; }
        public DateTime TokenExpirationTime { get; set; }
    }

    public class MicrosoftRealAuthManager
    {
        private MicrosoftRealAccount? currentAccount;
        private string credentialsPath;
        private string credentialsFile = "account_real.json";
        private IPublicClientApplication? pca;
        
        // Azure AD App Registration - configured for personal and work accounts
        private const string ClientId = "4c5587dd-9fe0-48a0-9400-73b16bd380bd";
        private const string TenantId = "common"; // Multi-tenant
        private const string ClientSecret = "sjS8Q~yy3ydDrlQV2ISqAmt85qA_peDGCAzu7aPl";
        
        private static readonly string[] Scopes = new[] 
        { 
            "user.read",
            "mail.read"
        };

        public event EventHandler<EventArgs>? LoginSuccessful;
        public event EventHandler<EventArgs>? LogoutSuccessful;
        public event EventHandler<string>? LoginFailed;

        public MicrosoftRealAccount? CurrentAccount => currentAccount;
        public bool IsLoggedIn => currentAccount?.IsAuthenticated ?? false;

        public MicrosoftRealAuthManager()
        {
            credentialsPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "ThuumLauncher",
                "auth"
            );
            
            if (!Directory.Exists(credentialsPath))
                Directory.CreateDirectory(credentialsPath);

            InitializeMSAL();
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
                
                pca = confidential as IPublicClientApplication;

                // Setup token cache using IClientApplicationBase
                var cacheHelper = new TokenCacheHelper(credentialsPath);
                if (confidential is IClientApplicationBase clientApp)
                {
                    cacheHelper.RegisterCache(clientApp.UserTokenCache);
                }
                
                System.Diagnostics.Debug.WriteLine($"MSAL initialized with ClientId: {ClientId}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"MSAL initialization error: {ex.Message}");
            }
        }

        public async Task<bool> LoginAsync()
        {
            try
            {
                if (pca == null)
                {
                    LoginFailed?.Invoke(this, "Authentication system not initialized");
                    return false;
                }

                System.Diagnostics.Debug.WriteLine("Starting interactive login...");

                AuthenticationResult result = await pca.AcquireTokenInteractive(Scopes)
                    .ExecuteAsync();

                System.Diagnostics.Debug.WriteLine($"Login result received. AccessToken length: {result?.AccessToken?.Length ?? 0}");

                if (result != null && !string.IsNullOrWhiteSpace(result.AccessToken))
                {
                    // Get user profile from Microsoft Graph
                    await FetchUserProfileAsync(result.AccessToken);
                    
                    if (currentAccount == null)
                    {
                        LoginFailed?.Invoke(this, "Failed to retrieve user profile");
                        return false;
                    }

                    System.Diagnostics.Debug.WriteLine($"User profile fetched: {currentAccount.DisplayName} ({currentAccount.Email})");
                    
                    // Save token and account info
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
                    LoginFailed?.Invoke(this, "No access token received from Microsoft");
                }
            }
            catch (MsalUiRequiredException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MsalUiRequiredException: {ex.Message}");
                LoginFailed?.Invoke(this, $"Interactive login required: {ex.Message}");
            }
            catch (MsalServiceException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MsalServiceException: {ex.Message} (Error: {ex.ErrorCode})");
                LoginFailed?.Invoke(this, $"Microsoft service error: {ex.ErrorCode} - {ex.Message}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Login exception: {ex.GetType().Name}: {ex.Message}");
                LoginFailed?.Invoke(this, $"Login failed: {ex.Message}");
            }

            return false;
        }

        public event EventHandler<string>? DeviceCodeDisplayRequested;

        public async Task<bool> LoginWithDeviceCodeAsync()
        {
            try
            {
                if (pca == null)
                {
                    LoginFailed?.Invoke(this, "Authentication system not initialized");
                    return false;
                }

                System.Diagnostics.Debug.WriteLine("Starting device code flow...");

                AuthenticationResult result = await pca.AcquireTokenWithDeviceCode(Scopes, 
                    deviceCodeCallback =>
                    {
                        System.Diagnostics.Debug.WriteLine($"Device Code: {deviceCodeCallback.DeviceCode}");
                        System.Diagnostics.Debug.WriteLine($"User Code: {deviceCodeCallback.UserCode}");
                        System.Diagnostics.Debug.WriteLine($"Message: {deviceCodeCallback.Message}");
                        
                        // Notify the UI with the device code message
                        string message = $"Sign in required!\n\n{deviceCodeCallback.Message}\n\nDevice Code: {deviceCodeCallback.UserCode}";
                        DeviceCodeDisplayRequested?.Invoke(this, message);
                        
                        return Task.CompletedTask;
                    }).ExecuteAsync();

                if (result != null && !string.IsNullOrWhiteSpace(result.AccessToken))
                {
                    System.Diagnostics.Debug.WriteLine("Device code auth successful, fetching user profile...");
                    
                    // Get user profile from Microsoft Graph
                    await FetchUserProfileAsync(result.AccessToken);
                    
                    if (currentAccount == null)
                    {
                        LoginFailed?.Invoke(this, "Failed to retrieve user profile");
                        return false;
                    }

                    System.Diagnostics.Debug.WriteLine($"User profile fetched: {currentAccount.DisplayName} ({currentAccount.Email})");
                    
                    // Save token and account info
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
                    LoginFailed?.Invoke(this, "No access token received from Microsoft");
                }
            }
            catch (OperationCanceledException)
            {
                System.Diagnostics.Debug.WriteLine("Device code flow was cancelled");
                LoginFailed?.Invoke(this, "Sign-in was cancelled");
            }
            catch (MsalServiceException ex)
            {
                System.Diagnostics.Debug.WriteLine($"MsalServiceException: {ex.Message} (Error: {ex.ErrorCode})");
                LoginFailed?.Invoke(this, $"Microsoft service error: {ex.ErrorCode} - {ex.Message}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Device code login exception: {ex.GetType().Name}: {ex.Message}");
                LoginFailed?.Invoke(this, $"Login failed: {ex.Message}");
            }

            return false;
        }

        public async Task<MicrosoftRealAccount?> TryAutoLoginAsync()
        {
            try
            {
                // First try to load from local cache
                string credFile = Path.Combine(credentialsPath, credentialsFile);
                if (!File.Exists(credFile))
                    return null;

                string json = File.ReadAllText(credFile);
                currentAccount = JsonSerializer.Deserialize<MicrosoftRealAccount>(json);

                if (currentAccount == null || string.IsNullOrWhiteSpace(currentAccount.Id))
                    return null;

                // Try to get a token silently
                if (pca == null)
                    return null;

                try
                {
                    var accounts = await pca.GetAccountsAsync();
                    if (accounts.Count() > 0)
                    {
                        AuthenticationResult result = await pca.AcquireTokenSilent(Scopes, accounts.FirstOrDefault())
                            .ExecuteAsync();

                        if (result != null && !string.IsNullOrWhiteSpace(result.AccessToken))
                        {
                            // Refresh user profile
                            await FetchUserProfileAsync(result.AccessToken);
                            currentAccount.AccessToken = result.AccessToken;
                            currentAccount.TokenExpirationTime = result.ExpiresOn.UtcDateTime;
                            currentAccount.IsAuthenticated = true;
                            SaveAccountLocally();
                            return currentAccount;
                        }
                    }
                }
                catch (MsalUiRequiredException)
                {
                    // Silent login failed, would need interactive login
                    currentAccount.IsAuthenticated = false;
                    return null;
                }

                // If we get here, use cached account info
                currentAccount.IsAuthenticated = true;
                return currentAccount;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Auto-login error: {ex.Message}");
            }

            return null;
        }

        private async Task FetchUserProfileAsync(string accessToken)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("Fetching user profile from Microsoft Graph...");
                
                // Create Graph client
                var client = new GraphServiceClient(new BearerTokenAuthenticationProvider(accessToken));

                // Get user info
                var user = await client.Me.GetAsync();

                if (user == null)
                {
                    System.Diagnostics.Debug.WriteLine("User object is null from Microsoft Graph");
                    return;
                }

                if (currentAccount == null)
                    currentAccount = new MicrosoftRealAccount();

                currentAccount.Id = user.Id ?? Guid.NewGuid().ToString();
                currentAccount.Email = user.UserPrincipalName ?? user.Mail;
                currentAccount.DisplayName = user.DisplayName;
                currentAccount.GivenName = user.GivenName;
                currentAccount.Surname = user.Surname;
                currentAccount.JobTitle = user.JobTitle;
                currentAccount.OfficeLocation = user.OfficeLocation;
                currentAccount.MobilePhone = user.MobilePhone;

                System.Diagnostics.Debug.WriteLine($"User profile fetched: ID={currentAccount.Id}, Email={currentAccount.Email}, DisplayName={currentAccount.DisplayName}");

                // Try to get user photo
                try
                {
                    var photoStream = await client.Me.Photo.Content.GetAsync();
                    if (photoStream != null)
                    {
                        // Save photo locally
                        string photoPath = Path.Combine(credentialsPath, "profile_photo.jpg");
                        using (var file = File.Create(photoPath))
                        {
                            await photoStream.CopyToAsync(file);
                        }
                        currentAccount.AvatarUrl = photoPath;
                        System.Diagnostics.Debug.WriteLine("User photo saved successfully");
                    }
                }
                catch (Exception photoEx)
                {
                    // Photo might not be available, use placeholder
                    System.Diagnostics.Debug.WriteLine($"Could not fetch user photo: {photoEx.Message}");
                    currentAccount.AvatarUrl = GenerateAvatarUrl(currentAccount.Email ?? "");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Fetch user profile error: {ex.GetType().Name}: {ex.Message}");
                throw;
            }
        }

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

                    // Clear photo cache
                    string photoPath = Path.Combine(credentialsPath, "profile_photo.jpg");
                    if (File.Exists(photoPath))
                        File.Delete(photoPath);

                    LogoutSuccessful?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logout error: {ex.Message}");
            }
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

        public string GetDisplayName()
        {
            return currentAccount?.DisplayName ?? "Guest";
        }

        public string GetEmail()
        {
            return currentAccount?.Email ?? "Not logged in";
        }

        public string GetFullName()
        {
            if (currentAccount == null)
                return "Not logged in";

            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(currentAccount.GivenName))
                parts.Add(currentAccount.GivenName);
            if (!string.IsNullOrWhiteSpace(currentAccount.Surname))
                parts.Add(currentAccount.Surname);

            return parts.Count > 0 ? string.Join(" ", parts) : currentAccount.DisplayName ?? "User";
        }

        public string? GetJobTitle()
        {
            return currentAccount?.JobTitle;
        }

        public string? GetOfficeLocation()
        {
            return currentAccount?.OfficeLocation;
        }

        public string? GetMobilePhone()
        {
            return currentAccount?.MobilePhone;
        }
    }

    // Helper class for MSAL token caching
    public class TokenCacheHelper
    {
        private readonly string cacheFilePath;

        public TokenCacheHelper(string basePath)
        {
            cacheFilePath = Path.Combine(basePath, "token_cache.json");
        }

        public void RegisterCache(ITokenCache tokenCache)
        {
            tokenCache.SetBeforeAccessAsync(BeforeAccessNotification);
            tokenCache.SetAfterAccessAsync(AfterAccessNotification);
        }

        private Task BeforeAccessNotification(TokenCacheNotificationArgs args)
        {
            lock (this)
            {
                if (File.Exists(cacheFilePath))
                {
                    byte[] cachedData = File.ReadAllBytes(cacheFilePath);
                    args.TokenCache.DeserializeMsalV3(cachedData);
                }
            }
            return Task.CompletedTask;
        }

        private Task AfterAccessNotification(TokenCacheNotificationArgs args)
        {
            lock (this)
            {
                if (args.HasStateChanged)
                {
                    byte[] data = args.TokenCache.SerializeMsalV3();
                    File.WriteAllBytes(cacheFilePath, data);
                }
            }
            return Task.CompletedTask;
        }
    }

    // Bearer token auth provider for Graph SDK
    public class BearerTokenAuthenticationProvider : IAuthenticationProvider
    {
        private readonly string accessToken;

        public BearerTokenAuthenticationProvider(string token)
        {
            accessToken = token;
        }

        public Task AuthenticateRequestAsync(RequestInformation request, Dictionary<string, object>? additionalAuthenticationContext = null, CancellationToken cancellationToken = default)
        {
            request.Headers.Add("Authorization", $"Bearer {accessToken}");
            return Task.CompletedTask;
        }
    }
}


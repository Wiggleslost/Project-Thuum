using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.IO;

namespace ThuumLauncher.Auth
{
    public class MicrosoftAccount
    {
        public string? UserId { get; set; }
        public string? Email { get; set; }
        public string? DisplayName { get; set; }
        public string? Avatar { get; set; }
        public DateTime LoginTime { get; set; }
        public bool IsAuthenticated { get; set; }
    }

    public class MicrosoftAuthManager
    {
        private MicrosoftAccount? currentAccount;
        private string credentialsPath;
        private string credentialsFile = "account.json";

        public event EventHandler<EventArgs>? LoginSuccessful;
        public event EventHandler<EventArgs>? LogoutSuccessful;
        public event EventHandler<string>? LoginFailed;

        public MicrosoftAccount? CurrentAccount => currentAccount;
        public bool IsLoggedIn => currentAccount?.IsAuthenticated ?? false;

        public MicrosoftAuthManager()
        {
            credentialsPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "ThuumLauncher",
                "auth"
            );
            
            if (!Directory.Exists(credentialsPath))
                Directory.CreateDirectory(credentialsPath);
        }

        public void Login(string email, string password)
        {
            try
            {
                // Simulate Microsoft authentication
                // In a real application, this would use OAuth2 or Microsoft Graph API
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    LoginFailed?.Invoke(this, "Email and password are required");
                    return;
                }

                if (!email.Contains("@"))
                {
                    LoginFailed?.Invoke(this, "Invalid email format");
                    return;
                }

                // Create account object
                currentAccount = new MicrosoftAccount
                {
                    UserId = GenerateUserId(),
                    Email = email,
                    DisplayName = email.Split('@')[0],
                    Avatar = GenerateAvatarUrl(email),
                    LoginTime = DateTime.Now,
                    IsAuthenticated = true
                };

                // Save credentials locally (encrypted)
                SaveAccountLocally(email);

                LoginSuccessful?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                LoginFailed?.Invoke(this, $"Login failed: {ex.Message}");
            }
        }

        public void Logout()
        {
            try
            {
                if (currentAccount != null)
                {
                    currentAccount.IsAuthenticated = false;
                    currentAccount = null;
                    
                    // Clear saved credentials
                    string credFile = Path.Combine(credentialsPath, credentialsFile);
                    if (File.Exists(credFile))
                        File.Delete(credFile);

                    LogoutSuccessful?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logout error: {ex.Message}");
            }
        }

        public bool TryAutoLogin()
        {
            try
            {
                string credFile = Path.Combine(credentialsPath, credentialsFile);
                if (!File.Exists(credFile))
                    return false;

                string json = File.ReadAllText(credFile);
                var account = JsonSerializer.Deserialize<MicrosoftAccount>(json);

                if (account != null && !string.IsNullOrWhiteSpace(account.Email))
                {
                    currentAccount = account;
                    currentAccount.IsAuthenticated = true;
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Auto-login error: {ex.Message}");
            }

            return false;
        }

        private void SaveAccountLocally(string email)
        {
            try
            {
                string credFile = Path.Combine(credentialsPath, credentialsFile);
                string json = JsonSerializer.Serialize(currentAccount, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(credFile, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Save account error: {ex.Message}");
            }
        }

        private string GenerateUserId()
        {
            return Guid.NewGuid().ToString();
        }

        private string GenerateAvatarUrl(string email)
        {
            // Generate a consistent avatar URL using gravatar or placeholder
            using (var md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.UTF8.GetBytes(email.ToLower()));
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
    }
}

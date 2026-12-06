using System;
using System.IO;
using System.Text.Json;

namespace ThuumLauncher.Config
{
    /// <summary>
    /// Manages SendGrid API key configuration
    /// Attempts to load from multiple sources in order:
    /// 1. Environment variable (SENDGRID_API_KEY)
    /// 2. Local config file
    /// 3. User profile directory
    /// </summary>
    public static class SendGridConfig
    {
        private static string? _cachedApiKey;
        private static string ConfigDirectory => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ThuumLauncher"
        );
        private static string ConfigFile => Path.Combine(ConfigDirectory, "sendgrid_config.json");

        /// <summary>
        /// Get the SendGrid API key from any available source
        /// </summary>
        public static string? GetApiKey()
        {
            // Return cached key if available
            if (!string.IsNullOrEmpty(_cachedApiKey))
                return _cachedApiKey;

            System.Diagnostics.Debug.WriteLine("[SendGridConfig] Attempting to load API key...");

            // 1. Try environment variable (set via setx command)
            string? envKey = Environment.GetEnvironmentVariable("SENDGRID_API_KEY");
            if (!string.IsNullOrWhiteSpace(envKey))
            {
                System.Diagnostics.Debug.WriteLine("[SendGridConfig] API key loaded from SENDGRID_API_KEY environment variable");
                _cachedApiKey = envKey;
                return envKey;
            }

            // 2. Try local config file
            string? fileKey = LoadFromConfigFile();
            if (!string.IsNullOrWhiteSpace(fileKey))
            {
                System.Diagnostics.Debug.WriteLine("[SendGridConfig] API key loaded from config file");
                _cachedApiKey = fileKey;
                return fileKey;
            }

            System.Diagnostics.Debug.WriteLine("[SendGridConfig] No API key found in any source");
            return null;
        }

        /// <summary>
        /// Save the API key to local config file for persistence
        /// </summary>
        public static bool SaveApiKey(string apiKey)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(apiKey))
                    return false;

                if (!Directory.Exists(ConfigDirectory))
                    Directory.CreateDirectory(ConfigDirectory);

                var config = new SendGridConfigData
                {
                    ApiKey = apiKey,
                    SavedAt = DateTime.UtcNow
                };

                string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConfigFile, json);

                _cachedApiKey = apiKey;
                System.Diagnostics.Debug.WriteLine("[SendGridConfig] API key saved to config file");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SendGridConfig] Error saving API key: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Load API key from config file
        /// </summary>
        private static string? LoadFromConfigFile()
        {
            try
            {
                if (!File.Exists(ConfigFile))
                    return null;

                string json = File.ReadAllText(ConfigFile);
                var config = JsonSerializer.Deserialize<SendGridConfigData>(json);

                if (config != null && !string.IsNullOrWhiteSpace(config.ApiKey))
                {
                    System.Diagnostics.Debug.WriteLine($"[SendGridConfig] Config file found, saved at {config.SavedAt}");
                    return config.ApiKey;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SendGridConfig] Error loading config file: {ex.Message}");
            }

            return null;
        }

        /// <summary>
        /// Clear cached API key (useful for logout)
        /// </summary>
        public static void ClearCache()
        {
            _cachedApiKey = null;
            System.Diagnostics.Debug.WriteLine("[SendGridConfig] API key cache cleared");
        }

        /// <summary>
        /// Check if API key is configured
        /// </summary>
        public static bool IsConfigured => !string.IsNullOrEmpty(GetApiKey());

        private class SendGridConfigData
        {
            public string? ApiKey { get; set; }
            public DateTime SavedAt { get; set; }
        }
    }
}

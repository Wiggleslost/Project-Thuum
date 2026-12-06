using System;

namespace ThuumLauncher.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Developer { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string ReleaseDate { get; set; } = string.Empty;
        public string CoverImagePath { get; set; } = string.Empty;
        public bool IsInstalled { get; set; }
        public string InstallPath { get; set; } = string.Empty;
        
        // Pricing and Purchase Information
        public bool IsFree { get; set; } = false;
        public decimal Price { get; set; } = 0m;
        public string Currency { get; set; } = "USD";
        public string? MicrosoftStoreUrl { get; set; }
        public string? GamePassUrl { get; set; }
        public bool AvailableOnGamePass { get; set; } = false;
        
        // Launch Information
        public string? ExecutablePath { get; set; }
        public string? LaunchArguments { get; set; }
        public string? AppId { get; set; }  // Microsoft Store app ID for launching via Store
        
        // Developer Additional Fees (Optional)
        public bool HasDeveloperFees { get; set; } = false;
        public decimal DeveloperFeeAmount { get; set; } = 0m;
        public string DeveloperFeeDescription { get; set; } = string.Empty;  // e.g., "Battle Pass", "Premium Membership"
        public string? DeveloperFeeUrl { get; set; }  // URL to subscribe to developer fees
    }
}



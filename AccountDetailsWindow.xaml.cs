using System;
using System.Windows;
using System.Windows.Media.Imaging;
using System.IO;
using ThuumLauncher.Auth;

namespace ThuumLauncher
{
    public partial class AccountDetailsWindow : Window
    {
        private MicrosoftRealAccount? account;

        public AccountDetailsWindow(MicrosoftRealAccount? userAccount)
        {
            InitializeComponent();
            account = userAccount;
            LoadAccountDetails();
        }

        private void LoadAccountDetails()
        {
            if (account == null)
            {
                DisplayNameText.Text = "Not logged in";
                return;
            }

            // Display Name
            DisplayNameText.Text = account.DisplayName ?? "User";

            // Full Name
            if (!string.IsNullOrWhiteSpace(account.GivenName) || !string.IsNullOrWhiteSpace(account.Surname))
            {
                var parts = new System.Collections.Generic.List<string>();
                if (!string.IsNullOrWhiteSpace(account.GivenName))
                    parts.Add(account.GivenName);
                if (!string.IsNullOrWhiteSpace(account.Surname))
                    parts.Add(account.Surname);
                FullNameText.Text = string.Join(" ", parts);
            }
            else
            {
                FullNameText.Text = "Not specified";
            }

            // Email
            EmailText.Text = account.Email ?? "Not available";

            // User ID
            UserIdText.Text = account.Id ?? "Not available";

            // Professional Info
            JobTitleText.Text = account.JobTitle ?? "Not specified";
            OfficeLocationText.Text = account.OfficeLocation ?? "Not specified";
            MobilePhoneText.Text = account.MobilePhone ?? "Not specified";

            // Login Time
            LoginTimeText.Text = account.LoginTime.ToString("g");

            // Profile Image
            try
            {
                if (!string.IsNullOrWhiteSpace(account.AvatarUrl))
                {
                    if (File.Exists(account.AvatarUrl))
                    {
                        // Load local profile photo
                        BitmapImage bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(account.AvatarUrl, UriKind.Absolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        ProfileImage.Source = bitmap;
                    }
                    else if (account.AvatarUrl.StartsWith("http"))
                    {
                        // Load web avatar (Gravatar)
                        BitmapImage bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(account.AvatarUrl, UriKind.Absolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        ProfileImage.Source = bitmap;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading profile image: {ex.Message}");
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}

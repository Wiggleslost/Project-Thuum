using System;
using System.Windows;
using System.Diagnostics;
using System.Threading.Tasks;
using ThuumLauncher.Auth;

namespace ThuumLauncher
{
    public partial class LoginWindow : Window
    {
        private MicrosoftRealAuthManager authManager;

        public MicrosoftRealAccount? LoginResult { get; private set; }

        public LoginWindow()
        {
            InitializeComponent();
            authManager = new MicrosoftRealAuthManager();
            authManager.LoginSuccessful += AuthManager_LoginSuccessful;
            authManager.LoginFailed += AuthManager_LoginFailed;

            // Try auto-login
            TryAutoLoginAsync();
        }

        private async void TryAutoLoginAsync()
        {
            try
            {
                var account = await authManager.TryAutoLoginAsync();
                if (account != null && account.IsAuthenticated)
                {
                    LoginResult = account;
                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Auto-login failed: {ex.Message}");
            }
        }

        private void AuthManager_LoginSuccessful(object? sender, EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                LoginResult = authManager.CurrentAccount;
                DialogResult = true;
                Close();
            });
        }

        private void AuthManager_LoginFailed(object? sender, string message)
        {
            Dispatcher.Invoke(() =>
            {
                StatusText.Text = message;
                LoginButton.IsEnabled = true;
                LoadingPanel.Visibility = Visibility.Collapsed;
            });
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            LoginButton.IsEnabled = false;
            LoadingPanel.Visibility = Visibility.Visible;
            StatusText.Text = "";

            LoginWithMicrosoftAsync();
        }

        private async void LoginWithMicrosoftAsync()
        {
            try
            {
                // Use Device Code Flow for better compatibility
                StatusText.Text = "Starting authentication...";
                await authManager.LoginWithDeviceCodeAsync();
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Login error: {ex.Message}";
                LoginButton.IsEnabled = true;
                LoadingPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void Hyperlink_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = e.Uri.AbsoluteUri,
                    UseShellExecute = true
                });
                e.Handled = true;
            }
            catch { }
        }
    }
}


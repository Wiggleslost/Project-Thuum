using System;
using System.Windows;
using System.Threading.Tasks;
using System.Windows.Input;
using ThuumLauncher.Auth;
using ThuumLauncher.Controllers;
using System.Diagnostics;

namespace ThuumLauncher
{
    public partial class LoginWindowNew : Window
    {
        private MicrosoftRealAuthManager authManager;
        private GamepadManager? _gamepadManager;

        public MicrosoftRealAccount? LoginResult { get; private set; }

        public LoginWindowNew()
        {
            try
            {
                InitializeComponent();
                
                // Ensure window visibility is set to Visible
                this.Visibility = Visibility.Visible;
                
                authManager = new MicrosoftRealAuthManager();
                
                authManager.LoginSuccessful += AuthManager_LoginSuccessful;
                authManager.LoginFailed += AuthManager_LoginFailed;
                authManager.DeviceCodeDisplayRequested += AuthManager_DeviceCodeDisplayRequested;
                
                // Show test credentials section
                RememberMeCheckbox.Visibility = Visibility.Visible;
                LoginButton.Visibility = Visibility.Visible;
                
                // Initialize gamepad on ContentRendered
                this.ContentRendered += (s, evt) =>
                {
                    InitializeGamepad();
                };
            }
            catch
            {
                throw;
            }
        }

        private void InitializeGamepad()
        {
            try
            {
                if (_gamepadManager == null)
                {
                    _gamepadManager = new GamepadManager();
                    _gamepadManager.ButtonPressed += GamepadManager_ButtonPressed;
                    _gamepadManager.Start();
                }
            }
            catch { }
        }

        private void GamepadManager_ButtonPressed(object? sender, GamepadEventArgs e)
        {
            if (e.Button == GamepadButton.A)
            {
                MicrosoftLoginButton_Click(this, new RoutedEventArgs());
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Enter)
            {
                MicrosoftLoginButton_Click(this, new RoutedEventArgs());
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        private void AuthManager_LoginSuccessful(object? sender, EventArgs e)
        {
            Dispatcher.Invoke(() => {
                try
                {
                    if (authManager.CurrentAccount != null)
                    {
                        LoginResult = authManager.CurrentAccount;
                        this.Close();
                    }
                }
                catch { }
            });
        }

        private void AuthManager_LoginFailed(object? sender, string message)
        {
            Dispatcher.Invoke(() => {
                StatusText.Text = $"Login failed: {message}";
                MicrosoftLoginButton.IsEnabled = true;
                EmailTextBox.IsEnabled = true;
                PasswordBox.IsEnabled = true;
                LoginButton.IsEnabled = true;
                LoadingPanel.Visibility = Visibility.Collapsed;
            });
        }

        private void AuthManager_DeviceCodeDisplayRequested(object? sender, string message)
        {
            Dispatcher.Invoke(() => {
                StatusText.Text = message;
                LoadingPanel.Visibility = Visibility.Visible;

                // Automatically open the browser to the device login page
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "https://www.microsoft.com/devicelogin",
                        UseShellExecute = true
                    });
                }
                catch { }
            });
        }

        private async void MicrosoftLoginButton_Click(object sender, RoutedEventArgs e)
        {
            MicrosoftLoginButton.IsEnabled = false;
            LoginButton.IsEnabled = false;
            EmailTextBox.IsEnabled = false;
            PasswordBox.IsEnabled = false;
            LoadingPanel.Visibility = Visibility.Visible;
            StatusText.Text = "";

            try
            {
                // Try interactive login first
                bool success = await authManager.LoginAsync();
                if (!success)
                {
                    // Fall back to device code flow
                    StatusText.Text = "Switching to device code flow...";
                    success = await authManager.LoginWithDeviceCodeAsync();
                }
                
                if (success && authManager.CurrentAccount != null)
                {
                    LoginResult = authManager.CurrentAccount;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Microsoft login failed: {ex.Message}";
                MicrosoftLoginButton.IsEnabled = true;
                LoginButton.IsEnabled = true;
                EmailTextBox.IsEnabled = true;
                PasswordBox.IsEnabled = true;
                LoadingPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string email = (EmailTextBox.Text ?? "").Trim();
                string password = (PasswordBox.Password ?? "").Trim();

                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    StatusText.Text = "Please enter both email and password";
                    return;
                }

                MicrosoftLoginButton.IsEnabled = false;
                LoginButton.IsEnabled = false;
                EmailTextBox.IsEnabled = false;
                PasswordBox.IsEnabled = false;
                LoadingPanel.Visibility = Visibility.Visible;
                StatusText.Text = "Signing in...";

                // For test account: testuser@test.local / password123
                if (email == "testuser@test.local" && password == "password123")
                {
                    // Create a test account
                    var testAccount = new MicrosoftRealAccount
                    {
                        Id = Guid.NewGuid().ToString(),
                        Email = email,
                        DisplayName = "Test User",
                        IsAuthenticated = true,
                        LoginTime = DateTime.Now
                    };
                    
                    LoginResult = testAccount;
                    this.Close();
                }
                else
                {
                    StatusText.Text = $"Invalid credentials. Use testuser@test.local / password123";
                    MicrosoftLoginButton.IsEnabled = true;
                    LoginButton.IsEnabled = true;
                    EmailTextBox.IsEnabled = true;
                    PasswordBox.IsEnabled = true;
                    LoadingPanel.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Error: {ex.Message}";
                MicrosoftLoginButton.IsEnabled = true;
                LoginButton.IsEnabled = true;
                EmailTextBox.IsEnabled = true;
                PasswordBox.IsEnabled = true;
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

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
        }

        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // Allow window to close normally
        }

        protected override void OnClosed(EventArgs e)
        {
            // Don't call base.OnClosed() as it might trigger app shutdown
            // base.OnClosed(e);
            
            // Clean up gamepad manager
            if (_gamepadManager != null)
            {
                try { _gamepadManager.Dispose(); } catch { }
                _gamepadManager = null;
            }
        }
    }
}

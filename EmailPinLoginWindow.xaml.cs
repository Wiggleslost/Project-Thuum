using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using System.Threading.Tasks;
using System.Linq;
using ThuumLauncher.Auth;

namespace ThuumLauncher
{
    public partial class EmailPinLoginWindow : Window
    {
        private EmailPinAuthManager authManager;
        private DispatcherTimer expirationTimer = new();
        private DispatcherTimer countdownTimer = new();
        private DateTime pinExpirationTime;
        public bool GuestModeSelected { get; private set; } = false;

        public EmailPinLoginWindow()
        {
            try
            {
                InitializeComponent();
                LogToFile("EmailPinLoginWindow constructor: InitializeComponent completed");
                
                authManager = new EmailPinAuthManager();
                LogToFile("EmailPinLoginWindow constructor: authManager created");
                
                // Wire up event handlers
                authManager.PinSentSuccessfully += AuthManager_PinSentSuccessfully;
                authManager.LoginSuccessful += AuthManager_LoginSuccessful;
                authManager.LoginFailed += AuthManager_LoginFailed;
                authManager.PinVerificationFailed += AuthManager_PinVerificationFailed;
                LogToFile("EmailPinLoginWindow constructor: event handlers wired");

                // Initialize timers
                InitializeTimers();
                LogToFile("EmailPinLoginWindow constructor: timers initialized");
                
                EmailTextBox.Focus();
                LogToFile("EmailPinLoginWindow constructor: completed successfully");
            }
            catch (Exception ex)
            {
                LogToFile($"EmailPinLoginWindow constructor EXCEPTION: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show($"Error initializing login window: {ex.Message}", "Critical Error");
                throw;
            }
        }

        private void LogToFile(string message)
        {
            try
            {
                var path = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "ThuumLauncher",
                    "startup.log"
                );
                System.IO.File.AppendAllText(path, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}\n");
            }
            catch { }
        }

        private void InitializeTimers()
        {
            // Expiration check timer
            expirationTimer = new DispatcherTimer();
            expirationTimer.Interval = TimeSpan.FromSeconds(1);
            expirationTimer.Tick += ExpirationTimer_Tick;

            // Countdown display timer
            countdownTimer = new DispatcherTimer();
            countdownTimer.Interval = TimeSpan.FromSeconds(1);
            countdownTimer.Tick += CountdownTimer_Tick;
        }

        /// <summary>
        /// User clicks "Send PIN Code" button
        /// </summary>
        private async void RequestPinButton_Click(object sender, RoutedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("[EmailPinLoginWindow] RequestPinButton_Click triggered");
            
            string email = EmailTextBox.Text.Trim();
            System.Diagnostics.Debug.WriteLine($"[EmailPinLoginWindow] Email entered: '{email}'");

            if (string.IsNullOrWhiteSpace(email))
            {
                System.Diagnostics.Debug.WriteLine("[EmailPinLoginWindow] Email is empty");
                ShowError("Please enter your email address");
                return;
            }

            if (!email.Contains("@"))
            {
                System.Diagnostics.Debug.WriteLine($"[EmailPinLoginWindow] Invalid email format: {email}");
                ShowError("Please enter a valid email address");
                return;
            }

            System.Diagnostics.Debug.WriteLine("[EmailPinLoginWindow] Email validation passed, calling RequestPinCodeAsync");
            ShowLoading(true);
            RequestPinButton.IsEnabled = false;

            try
            {
                System.Diagnostics.Debug.WriteLine("[EmailPinLoginWindow] Awaiting RequestPinCodeAsync...");
                bool success = await authManager.RequestPinCodeAsync(email);
                System.Diagnostics.Debug.WriteLine($"[EmailPinLoginWindow] RequestPinCodeAsync returned: {success}");

                if (success)
                {
                    System.Diagnostics.Debug.WriteLine("[EmailPinLoginWindow] Success! Switching to PIN section");
                    pinExpirationTime = DateTime.Now.AddMinutes(15);
                    SwitchToPhoneSection(email);
                    expirationTimer.Start();
                    countdownTimer.Start();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("[EmailPinLoginWindow] RequestPinCodeAsync returned false");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[EmailPinLoginWindow] Exception in RequestPinButton_Click: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"[EmailPinLoginWindow] Exception details: {ex}");
                ShowError($"Error: {ex.Message}");
            }
            finally
            {
                ShowLoading(false);
                RequestPinButton.IsEnabled = true;
            }
        }

        /// <summary>
        /// Switch UI from email input to PIN entry
        /// </summary>
        private void SwitchToPhoneSection(string email)
        {
            EmailSection.Visibility = Visibility.Collapsed;
            PinSection.Visibility = Visibility.Visible;
            
            PinEmailDisplay.Text = $"PIN code sent to: {email}";
            Pin1.Focus();

            ShowSuccess($"PIN sent to {email}. Code expires in 15 minutes.");
        }

        /// <summary>
        /// Handle PIN box input - auto-advance to next box
        /// </summary>
        private void PinBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Back)
            {
                // Handle backspace
                var textBox = sender as System.Windows.Controls.TextBox;
                if (textBox != null && textBox.CaretIndex == 0 && string.IsNullOrEmpty(textBox.Text))
                {
                    // Move to previous box
                    MoveToPreviousPin(textBox);
                    e.Handled = true;
                }
                return;
            }

            if (e.Key >= Key.D0 && e.Key <= Key.D9 || e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9)
            {
                var textBox = sender as System.Windows.Controls.TextBox;
                if (textBox != null && textBox.Text.Length >= 1)
                {
                    // Move to next PIN box
                    MoveToPreviousPin(textBox);
                    e.Handled = false;
                }
            }
        }

        /// <summary>
        /// Move focus to next PIN input box
        /// </summary>
        private void MoveToNextPin(System.Windows.Controls.TextBox current)
        {
            if (current == Pin1) Pin2.Focus();
            else if (current == Pin2) Pin3.Focus();
            else if (current == Pin3) Pin4.Focus();
            else if (current == Pin4) Pin5.Focus();
            else if (current == Pin5) Pin6.Focus();
            else if (current == Pin6) VerifyPinButton.Focus();
        }

        /// <summary>
        /// Move focus to previous PIN input box
        /// </summary>
        private void MoveToPreviousPin(System.Windows.Controls.TextBox current)
        {
            if (current == Pin2) Pin1.Focus();
            else if (current == Pin3) Pin2.Focus();
            else if (current == Pin4) Pin3.Focus();
            else if (current == Pin5) Pin4.Focus();
            else if (current == Pin6) Pin5.Focus();
        }

        /// <summary>
        /// User clicks "Verify PIN" button
        /// </summary>
        private async void VerifyPinButton_Click(object sender, RoutedEventArgs e)
        {
            string enteredPin = GetEnteredPin();

            if (enteredPin.Length != 6)
            {
                ShowError("Please enter all 6 digits of your PIN");
                return;
            }

            if (!enteredPin.All(char.IsDigit))
            {
                ShowError("PIN must contain only digits");
                return;
            }

            ShowLoading(true);
            VerifyPinButton.IsEnabled = false;

            try
            {
                bool success = await authManager.VerifyPinCodeAsync(enteredPin);

                if (success)
                {
                    ShowSuccess("PIN verified! Signing you in...");
                    expirationTimer.Stop();
                    countdownTimer.Stop();
                    
                    // Authentication will trigger LoginSuccessful event
                }
                else
                {
                    ClearPinBoxes();
                    Pin1.Focus();
                }
            }
            finally
            {
                ShowLoading(false);
                VerifyPinButton.IsEnabled = true;
            }
        }

        /// <summary>
        /// User clicks "Resend PIN" button
        /// </summary>
        private async void ResendPinButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(authManager.PendingEmail))
            {
                ShowError("No email on file. Please start over.");
                return;
            }

            ShowLoading(true);
            ResendPinButton.IsEnabled = false;

            try
            {
                bool success = await authManager.RequestPinCodeAsync(authManager.PendingEmail);

                if (success)
                {
                    pinExpirationTime = DateTime.Now.AddMinutes(15);
                    ClearPinBoxes();
                    Pin1.Focus();
                    expirationTimer.Start();
                    countdownTimer.Start();
                    ShowSuccess("New PIN sent! Check your email.");
                }
            }
            finally
            {
                ShowLoading(false);
                ResendPinButton.IsEnabled = true;
            }
        }

        /// <summary>
        /// Get the full 6-digit PIN from input boxes
        /// </summary>
        private string GetEnteredPin()
        {
            return $"{Pin1.Text}{Pin2.Text}{Pin3.Text}{Pin4.Text}{Pin5.Text}{Pin6.Text}";
        }

        /// <summary>
        /// Clear all PIN input boxes
        /// </summary>
        private void ClearPinBoxes()
        {
            Pin1.Text = "";
            Pin2.Text = "";
            Pin3.Text = "";
            Pin4.Text = "";
            Pin5.Text = "";
            Pin6.Text = "";
        }

        /// <summary>
        /// Handle PIN expiration
        /// </summary>
        private void ExpirationTimer_Tick(object? sender, EventArgs e)
        {
            if (DateTime.Now >= pinExpirationTime)
            {
                expirationTimer.Stop();
                countdownTimer.Stop();
                authManager.CancelPinRequest();
                
                ShowError("PIN has expired. Please request a new one.");
                ClearPinBoxes();
                ResetToEmailSection();
            }
        }

        /// <summary>
        /// Update countdown display
        /// </summary>
        private void CountdownTimer_Tick(object? sender, EventArgs e)
        {
            TimeSpan remaining = pinExpirationTime - DateTime.Now;
            if (remaining.TotalSeconds > 0)
            {
                int minutes = (int)remaining.TotalMinutes;
                int seconds = remaining.Seconds;
                PinExpiredMessage.Text = $"Code expires in: {minutes:D2}:{seconds:D2}";
            }
        }

        /// <summary>
        /// Reset UI back to email entry
        /// </summary>
        private void ResetToEmailSection()
        {
            PinSection.Visibility = Visibility.Collapsed;
            EmailSection.Visibility = Visibility.Visible;
            EmailTextBox.Text = "";
            EmailTextBox.Focus();
        }

        /// <summary>
        /// Show error message
        /// </summary>
        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorBorder.Visibility = Visibility.Visible;
            SuccessBorder.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Show success message
        /// </summary>
        private void ShowSuccess(string message)
        {
            SuccessMessage.Text = message;
            SuccessBorder.Visibility = Visibility.Visible;
            ErrorBorder.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Show/hide loading state
        /// </summary>
        private void ShowLoading(bool isLoading)
        {
            // Loading state is indicated by disabling buttons during async operations
        }

        /// <summary>
        /// Help button clicked
        /// </summary>
        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "PIN Authentication Help\n\n" +
                "1. Enter your Microsoft email address\n" +
                "2. Click 'Send PIN Code'\n" +
                "3. Check your email for the 6-digit PIN\n" +
                "4. Enter the PIN in the boxes above\n" +
                "5. Click 'Verify PIN'\n\n" +
                "PIN codes expire after 15 minutes.\n" +
                "You have 3 attempts to enter the correct PIN.\n" +
                "Click 'Resend PIN' to request a new code.",
                "PIN Login Help",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        /// <summary>
        /// Guest Mode button clicked
        /// </summary>
        private void GuestModeButton_Click(object sender, RoutedEventArgs e)
        {
            LogToFile("GuestModeButton_Click: User selected Guest Mode");
            authManager.CancelPinRequest();
            expirationTimer.Stop();
            countdownTimer.Stop();
            GuestModeSelected = true;
            this.Close();
        }

        /// <summary>
        /// Cancel button clicked
        /// </summary>
        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            authManager.CancelPinRequest();
            expirationTimer.Stop();
            countdownTimer.Stop();
            this.Close();
        }

        // Event Handlers
        private void AuthManager_PinSentSuccessfully(object? sender, string message)
        {
            Dispatcher.Invoke(() => ShowSuccess(message));
        }

        private void AuthManager_LoginSuccessful(object? sender, EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                this.Close();
            });
        }

        private void AuthManager_LoginFailed(object? sender, string message)
        {
            Dispatcher.Invoke(() => ShowError(message));
        }

        private void AuthManager_PinVerificationFailed(object? sender, string message)
        {
            Dispatcher.Invoke(() =>
            {
                ShowError(message);
                PinAttemptsMessage.Text = $"Attempts remaining: {authManager.PinAttemptsRemaining}";
                
                if (authManager.PinAttemptsRemaining == 0)
                {
                    ClearPinBoxes();
                    ResetToEmailSection();
                }
            });
        }

        /// <summary>
        /// Handle window closed
        /// </summary>
        protected override void OnClosed(EventArgs e)
        {
            expirationTimer?.Stop();
            countdownTimer?.Stop();
            base.OnClosed(e);
        }

        /// <summary>
        /// Expose auth manager for parent window
        /// </summary>
        public EmailPinAuthManager GetAuthManager()
        {
            return authManager;
        }
    }
}

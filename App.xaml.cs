using System;
using System.Windows;
using System.Windows.Threading;
using System.IO;
using ThuumLauncher.Auth;
using ThuumLauncher.Config;

namespace ThuumLauncher
{
    public partial class App : Application
    {
        // Keep track of the main window
        private EmailPinLoginWindow? loginWindow;

        private void LogStartup(string message)
        {
            try
            {
                var path = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "ThuumLauncher",
                    "startup.log"
                );
                File.AppendAllText(path, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [APP] {message}\n");
            }
            catch { }
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            LogStartup("=== App OnStartup started ===");
            
            // Setup unhandled exception handler
            AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
            {
                LogStartup($"UNHANDLED EXCEPTION: {args.ExceptionObject}");
                MessageBox.Show($"Unhandled Exception: {args.ExceptionObject}", "Critical Error");
            };

            Dispatcher.UnhandledException += (sender, args) =>
            {
                LogStartup($"DISPATCHER EXCEPTION: {args.Exception.Message}");
                MessageBox.Show($"Unhandled Dispatcher Exception: {args.Exception.Message}\n\n{args.Exception.StackTrace}", "Critical Error");
                args.Handled = true;
            };

            base.OnStartup(e);

            try
            {
                LogStartup("Initializing SendGrid config...");
                // Initialize SendGrid configuration on startup
                InitializeSendGridConfig();
                LogStartup("SendGrid config initialized");

                // Skip splash screen, go directly to game library
                LogStartup("Skipping splash screen, showing MainWindow with game library...");
                MainWindow mainWindow = new MainWindow { ForceGuestMode = true };
                this.MainWindow = mainWindow;
                LogStartup("MainWindow created and set as MainWindow");
                
                LogStartup("Showing MainWindow...");
                mainWindow.Show();
                LogStartup("MainWindow shown successfully");
            }
            catch (Exception ex)
            {
                LogStartup($"ERROR IN ONSTARTUP: {ex.Message}\n{ex.StackTrace}");
                MessageBox.Show($"Error in app startup: {ex.Message}\n{ex.StackTrace}", "Critical Error");
                this.Shutdown();
            }

            LogStartup("=== App OnStartup completed ===");
        }

        private void InitializeSendGridConfig()
        {
            // Check if SendGrid API key is configured
            if (!SendGridConfig.IsConfigured)
            {
                LogStartup("SendGrid not configured, prompting user...");
                // Optionally prompt user to configure it
                var result = MessageBox.Show(
                    "SendGrid API key is not configured.\n\n" +
                    "To enable email PIN authentication, you need to configure your SendGrid API key.\n\n" +
                    "Would you like to configure it now?",
                    "SendGrid Configuration",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result == MessageBoxResult.Yes)
                {
                    LogStartup("User chose to configure SendGrid");
                    // Show configuration dialog
                    var configWindow = new SendGridConfigWindow();
                    configWindow.ShowDialog();
                }
                else
                {
                    LogStartup("User skipped SendGrid configuration");
                }
            }
            else
            {
                LogStartup("SendGrid already configured");
            }
        }
    }
}




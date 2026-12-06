using System;
using System.Windows;
using System.IO;
using System.Windows.Input;
using System.Windows.Threading;

namespace ThuumLauncher
{
    public partial class SplashWindow : Window
    {
        // Event to notify App when to show login window
        public event EventHandler? SplashClosed;

        public SplashWindow()
        {
            try
            {
                InitializeComponent();
                
                // Set the image source from the Assets folder
                string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Thuum_Dragon_Logo.png");
                
                if (!File.Exists(imagePath))
                {
                    imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Thuum_cover.png");
                }
                
                if (!File.Exists(imagePath))
                {
                    imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "ThuumDragonCover.png");
                }
                
                if (File.Exists(imagePath))
                {
                    var uri = new Uri(imagePath, UriKind.Absolute);
                    SplashImage.Source = new System.Windows.Media.Imaging.BitmapImage(uri);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading splash: {ex.Message}", "Error");
            }
        }

        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);

            try
            {
                // Show "INITIALIZING LAUNCHER..." for 10 seconds
                var initTimer = new DispatcherTimer();
                initTimer.Interval = TimeSpan.FromSeconds(10);
                initTimer.Tick += (s, evt) =>
                {
                    initTimer.Stop();
                    
                    // After 10 seconds, hide loading panel and show login button
                    if (this.IsActive)
                    {
                        LoadingPanel.Visibility = Visibility.Collapsed;
                        LoginButton.Visibility = Visibility.Visible;
                    }
                };
                initTimer.Start();

                // Auto-click login button after 13 seconds total
                var autoDismissTimer = new DispatcherTimer();
                autoDismissTimer.Interval = TimeSpan.FromSeconds(13);
                autoDismissTimer.Tick += (s, evt) =>
                {
                    autoDismissTimer.Stop();
                    LoginButton_Click(this, new RoutedEventArgs());
                };
                autoDismissTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in splash: {ex.Message}", "Error");
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // Simply close this window and notify App to show login
            this.Close();
            SplashClosed?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            
            // If login button is visible and Enter pressed, click it
            if (LoginButton.Visibility == Visibility.Visible && e.Key == Key.Return)
            {
                e.Handled = true;
                LoginButton_Click(this, new RoutedEventArgs());
            }
        }
    }
}


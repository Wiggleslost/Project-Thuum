using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Threading.Tasks;
using ThuumLauncher.Models;
using ThuumLauncher.Controllers;
using ThuumLauncher.Auth;
using ThuumLauncher.Data;

namespace ThuumLauncher
{
    public partial class MainWindow : Window
    {
        private GamepadManager? gamepadManager;
        private MicrosoftRealAuthManager authManager;
        private bool isAuthenticated = false;
        private MicrosoftRealAccount? currentUser = null;
        private DateTime lastAxisInputTime = DateTime.MinValue;
        private const int AxisInputDebounceMs = 300; // Debounce time for stick input
        public bool ForceGuestMode { get; set; } = false;

        public ObservableCollection<Game> Games { get; set; }
        public MicrosoftRealAccount? PreAuthenticatedUser { get; set; }

        public MainWindow()
        {
            System.Diagnostics.Trace.WriteLine("MainWindow: Constructor called");
            System.Diagnostics.Trace.Flush();
            
            InitializeComponent();
            Games = new ObservableCollection<Game>();
            DataContext = this;

            authManager = new MicrosoftRealAuthManager();
            
            // Try to auto-login with cached credentials or use pre-authenticated user
            Loaded += async (s, e) => {
                System.Diagnostics.Trace.WriteLine("MainWindow: Loaded event fired");
                System.Diagnostics.Trace.Flush();
                await TryAutoLogin();
            };
            
            System.Diagnostics.Trace.WriteLine("MainWindow: Constructor complete");
            System.Diagnostics.Trace.Flush();
        }

        private async Task TryAutoLogin()
        {
            System.Diagnostics.Trace.WriteLine("MainWindow: TryAutoLogin started");
            System.Diagnostics.Trace.Flush();
            
            try
            {
                // Check if we should force guest mode
                if (ForceGuestMode)
                {
                    System.Diagnostics.Trace.WriteLine("MainWindow: ForceGuestMode is true, enabling guest mode");
                    System.Diagnostics.Trace.Flush();
                    EnableGuestMode();
                    return;
                }

                // Check if we have a pre-authenticated user from the login window
                if (PreAuthenticatedUser != null)
                {
                    System.Diagnostics.Trace.WriteLine("MainWindow: Using PreAuthenticatedUser");
                    System.Diagnostics.Trace.Flush();
                    
                    isAuthenticated = true;
                    currentUser = PreAuthenticatedUser;
                    AccountButton.Content = "Account";
                    LoadGames();
                    InitializeGamepad();
                    return;
                }

                var user = await authManager.TryAutoLoginAsync();
                if (user != null)
                {
                    System.Diagnostics.Trace.WriteLine("MainWindow: Auto-login succeeded");
                    System.Diagnostics.Trace.Flush();
                    
                    isAuthenticated = true;
                    currentUser = user;
                    AccountButton.Content = "Account";
                    LoadGames();
                    InitializeGamepad();
                }
                else
                {
                    System.Diagnostics.Trace.WriteLine("MainWindow: Auto-login failed, showing login window");
                    System.Diagnostics.Trace.Flush();
                    
                    ShowLoginWindow();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine($"MainWindow: TryAutoLogin exception: {ex.Message}");
                System.Diagnostics.Trace.Flush();
                
                MessageBox.Show($"Auto-login failed: {ex.Message}");
                ShowLoginWindow();
            }
        }

        private void ShowLoginWindow()
        {
            System.Diagnostics.Trace.WriteLine("MainWindow: ShowLoginWindow called");
            System.Diagnostics.Trace.Flush();
            
            // GUEST MODE: Offer choice to login or continue as guest
            var result = MessageBox.Show(
                "Would you like to sign in to access your personal game library?\n\nClick 'Yes' to sign in, or 'No' to continue as Guest.",
                "Thuum Launcher - Sign In",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                // User wants to sign in
                LoginWindowNew loginWindow = new LoginWindowNew();
                var loginResult = loginWindow.ShowDialog();
                
                System.Diagnostics.Trace.WriteLine($"MainWindow: ShowLoginWindow - loginWindow.ShowDialog() returned {loginResult}");
                System.Diagnostics.Trace.Flush();
                
                if (loginResult == true)
                {
                    System.Diagnostics.Trace.WriteLine("MainWindow: Login successful");
                    System.Diagnostics.Trace.Flush();
                    
                    isAuthenticated = true;
                    currentUser = loginWindow.LoginResult;
                    AccountButton.Content = currentUser?.DisplayName ?? "Account";
                    LoadGames();
                    InitializeGamepad();
                }
                else
                {
                    System.Diagnostics.Trace.WriteLine("MainWindow: Login cancelled, using guest mode");
                    System.Diagnostics.Trace.Flush();
                    
                    EnableGuestMode();
                }
            }
            else
            {
                // User chose Guest Mode
                System.Diagnostics.Trace.WriteLine("MainWindow: Guest Mode enabled");
                System.Diagnostics.Trace.Flush();
                
                EnableGuestMode();
            }
        }

        private void EnableGuestMode()
        {
            try
            {
                System.Diagnostics.Trace.WriteLine("MainWindow: EnableGuestMode starting");
                System.Diagnostics.Trace.Flush();
                
                isAuthenticated = true;
                currentUser = new MicrosoftRealAccount
                {
                    DisplayName = "Guest",
                    Email = "guest@thuum.local",
                    IsAuthenticated = true,
                    LoginTime = DateTime.Now
                };
                
                System.Diagnostics.Trace.WriteLine("MainWindow: MicrosoftRealAccount created");
                System.Diagnostics.Trace.Flush();
                
                UserDisplayName.Text = "Guest";
                AccountButton.Content = "Sign In";
                
                System.Diagnostics.Trace.WriteLine("MainWindow: UI updated, loading games");
                System.Diagnostics.Trace.Flush();
                
                LoadGames();
                
                System.Diagnostics.Trace.WriteLine("MainWindow: Games loaded, initializing gamepad");
                System.Diagnostics.Trace.Flush();
                
                InitializeGamepad();
                
                System.Diagnostics.Trace.WriteLine("MainWindow: Guest Mode activated successfully");
                System.Diagnostics.Trace.Flush();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine($"MainWindow: EnableGuestMode EXCEPTION: {ex.Message}");
                System.Diagnostics.Trace.WriteLine($"MainWindow: EnableGuestMode Stack: {ex.StackTrace}");
                System.Diagnostics.Trace.Flush();
                throw;
            }
        }

        private void InitializeGamepad()
        {
            gamepadManager = new GamepadManager();
            gamepadManager.ButtonPressed += GamepadManager_ButtonPressed;
            gamepadManager.ButtonReleased += GamepadManager_ButtonReleased;
            gamepadManager.AxisChanged += GamepadManager_AxisChanged;
            gamepadManager.GamepadConnected += GamepadManager_GamepadConnected;
            gamepadManager.GamepadDisconnected += GamepadManager_GamepadDisconnected;
            gamepadManager.Start();
        }

        private void LoadGames()
        {
            var microsoftGames = MicrosoftGamesCatalog.GetMicrosoftGames();
            
            Games.Clear();
            foreach (var game in microsoftGames)
            {
                Games.Add(game);
            }

            GameListView.ItemsSource = Games;
            
            // Auto-select first game to display cover
            if (Games.Count > 0)
            {
                GameListView.SelectedIndex = 0;
            }
        }

        private void GamepadManager_ButtonPressed(object? sender, GamepadEventArgs e)
        {
            if (e.PlayerIndex != 0) return;
            
            Dispatcher.Invoke(() =>
            {
                switch (e.Button)
                {
                    case GamepadButton.DPadUp:
                    case GamepadButton.LS:  // Left stick up
                        ScrollGameList(-1);
                        break;
                    case GamepadButton.DPadDown:
                        ScrollGameList(1);
                        break;
                    case GamepadButton.A:
                        LaunchButton_Click(null, new RoutedEventArgs());
                        break;
                    case GamepadButton.B:
                        SettingsButton_Click(null, null);
                        break;
                    case GamepadButton.X:
                        PlayButton_Click(null, new RoutedEventArgs());
                        break;
                    case GamepadButton.Y:
                        AccountButton_Click(null, null);
                        break;
                    case GamepadButton.LB:
                        ScrollGameList(-3);  // Page up
                        break;
                    case GamepadButton.RB:
                        ScrollGameList(3);   // Page down
                        break;
                }
            });
        }

        private void GamepadManager_ButtonReleased(object? sender, GamepadEventArgs e) { }

        private void GamepadManager_AxisChanged(object? sender, GamepadAxisEventArgs e)
        {
            if (e.PlayerIndex != 0) return;
            
            // Debounce axis input to prevent rapid repeated actions
            var now = DateTime.UtcNow;
            if ((now - lastAxisInputTime).TotalMilliseconds < AxisInputDebounceMs)
            {
                return;
            }
            
            Dispatcher.Invoke(() =>
            {
                switch (e.Axis)
                {
                    case GamepadAxis.LeftStickY:
                        // Left stick Y-axis for vertical scrolling
                        if (e.Value > 0.5f)
                        {
                            lastAxisInputTime = now;
                            ScrollGameList(-1);
                        }
                        else if (e.Value < -0.5f)
                        {
                            lastAxisInputTime = now;
                            ScrollGameList(1);
                        }
                        break;
                    case GamepadAxis.LeftStickX:
                        // Left stick X-axis (placeholder for future horizontal navigation)
                        break;
                    case GamepadAxis.RightStickY:
                        // Right stick for settings menu scroll
                        if (e.Value > 0.5f)
                        {
                            // Scroll settings up
                        }
                        else if (e.Value < -0.5f)
                        {
                            // Scroll settings down
                        }
                        break;
                }
            });
        }

        private void GamepadManager_GamepadConnected(object? sender, EventArgs e) 
        {
            Dispatcher.Invoke(() =>
            {
                if (ControllerStatusText != null)
                {
                    ControllerStatusText.Text = "Status: Controller connected ✓";
                }
            });
        }

        private void GamepadManager_GamepadDisconnected(object? sender, EventArgs e) 
        {
            Dispatcher.Invoke(() =>
            {
                if (ControllerStatusText != null)
                {
                    ControllerStatusText.Text = "Status: No controller connected";
                }
            });
        }

        private void LaunchGame(Game game)
        {
            if (!string.IsNullOrEmpty(game.InstallPath))
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = game.InstallPath,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to launch {game.Title}: {ex.Message}");
                }
            }
        }

        private void ScrollGameList(int direction)
        {
            if (GameListView.SelectedIndex == -1)
            {
                GameListView.SelectedIndex = 0;
            }
            else
            {
                int newIndex = GameListView.SelectedIndex + direction;
                if (newIndex >= 0 && newIndex < Games.Count)
                {
                    GameListView.SelectedIndex = newIndex;
                    GameListView.ScrollIntoView(GameListView.SelectedItem);
                }
            }
        }

        private void AccountButton_Click(object? sender, RoutedEventArgs? e)
        {
            if (!isAuthenticated || currentUser == null)
            {
                ShowLoginWindow();
            }
            else
            {
                AccountDetailsWindow detailsWindow = new AccountDetailsWindow(currentUser);
                detailsWindow.ShowDialog();
            }
        }

        private void GameListView_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (GameListView.SelectedItem is Game selectedGame)
            {
                ShowGameDetails(selectedGame);
            }
        }

        private void ShowGameDetails(Game game)
        {
            GameTitle.Text = game.Title;
            GameDeveloper.Text = $"Developer: {game.Developer}";
            GameDescription.Text = game.Description;
            GameGenre.Text = $"Genre: {game.Genre}";
            GameReleaseDate.Text = $"Released: {game.ReleaseDate}";
            
            // Set price display
            if (game.IsFree)
            {
                GamePrice.Text = "FREE";
            }
            else
            {
                GamePrice.Text = $"${game.Price:F2}";
            }

            // Debug: Log to file
            string debugFile = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug_image_load.txt");
            void LogDebug(string msg)
            {
                try { System.IO.File.AppendAllText(debugFile, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{game.Title}] {msg}\n"); }
                catch { }
            }

            // Try to load game cover image for all games
            bool coverLoaded = false;
            try
            {
                if (!string.IsNullOrWhiteSpace(game.CoverImagePath))
                {
                    // Build absolute file path
                    string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                    string filePath = System.IO.Path.Combine(baseDirectory, game.CoverImagePath);
                    
                    LogDebug($"Looking for image: {filePath}");
                    
                    if (System.IO.File.Exists(filePath))
                    {
                        LogDebug($"File found, checking size...");
                        var fileInfo = new System.IO.FileInfo(filePath);
                        LogDebug($"File size: {fileInfo.Length} bytes");
                        
                        try
                        {
                            LogDebug($"Creating BitmapImage...");
                            var bitmap = new System.Windows.Media.Imaging.BitmapImage();
                            bitmap.BeginInit();
                            bitmap.UriSource = new Uri(filePath, UriKind.Absolute);
                            bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                            bitmap.EndInit();
                            bitmap.Freeze();
                            
                            LogDebug($"BitmapImage created successfully");
                            
                            GameCoverImage.Source = bitmap;
                            GameCoverImage.Visibility = Visibility.Visible;
                            DefaultDragonImage.Visibility = Visibility.Collapsed;
                            coverLoaded = true;
                            
                            LogDebug($"✓ Image loaded and displayed successfully");
                        }
                        catch (Exception bitmapEx)
                        {
                            LogDebug($"✗ BitmapImage error: {bitmapEx.Message}");
                            LogDebug($"Stack: {bitmapEx.StackTrace}");
                        }
                    }
                    else
                    {
                        LogDebug($"✗ File not found: {filePath}");
                    }
                }
                else
                {
                    LogDebug($"No CoverImagePath specified");
                }
            }
            catch (Exception ex)
            {
                LogDebug($"✗ Outer error: {ex.Message}");
                LogDebug($"Stack: {ex.StackTrace}");
            }

            // If no cover loaded, show dragon
            if (!coverLoaded)
            {
                LogDebug($"Using fallback dragon logo");
                DefaultDragonImage.Visibility = Visibility.Visible;
                GameCoverImage.Visibility = Visibility.Collapsed;
            }

            // Show/hide play and purchase buttons based on installation status
            if (game.IsInstalled)
            {
                // Show Play button for installed games
                PlayButton.IsEnabled = true;
                PlayButton.Visibility = Visibility.Visible;
                LaunchButton.Visibility = Visibility.Collapsed;
                PurchaseSection.Visibility = Visibility.Collapsed;
            }
            else
            {
                // Show Install/Buy buttons for uninstalled games
                PlayButton.Visibility = Visibility.Collapsed;
                LaunchButton.IsEnabled = true;
                LaunchButton.Visibility = Visibility.Visible;
                LaunchButton.Content = "📥 Get Game";
                PurchaseSection.Visibility = Visibility.Visible;
                
                // Show appropriate purchase options
                if (game.IsFree)
                {
                    FreeGameText.Visibility = Visibility.Visible;
                    BuyButton.Visibility = Visibility.Collapsed;
                }
                else
                {
                    FreeGameText.Visibility = Visibility.Collapsed;
                    BuyButton.Visibility = Visibility.Visible;
                }
            }
        }

        private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            var query = SearchBox.Text.ToLower();
            var filtered = Games.Where(g => g.Title.ToLower().Contains(query)).ToList();
            
            GameListView.ItemsSource = filtered;
        }

        private void SettingsButton_Click(object? sender, RoutedEventArgs? e)
        {
            SettingsPanel.Visibility = SettingsPanel.Visibility == Visibility.Visible
                ? Visibility.Collapsed
                : Visibility.Visible;
        }

        private void EnableControllerCheckbox_Checked(object sender, RoutedEventArgs e)
        {
            if (gamepadManager != null)
            {
                gamepadManager.Start();
            }
        }

        private void EnableControllerCheckbox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (gamepadManager != null)
            {
                gamepadManager.Stop();
            }
        }

        private void VibrateCheckbox_Checked(object sender, RoutedEventArgs e)
        {
            if (gamepadManager != null)
            {
                gamepadManager.VibrateEnabled = true;
            }
        }

        private void VibrateCheckbox_Unchecked(object sender, RoutedEventArgs e)
        {
            if (gamepadManager != null)
            {
                gamepadManager.VibrateEnabled = false;
            }
        }

        private void BuyButton_Click(object? sender, RoutedEventArgs e)
        {
            if (GameListView.SelectedItem is Game selectedGame && !string.IsNullOrWhiteSpace(selectedGame.MicrosoftStoreUrl))
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = selectedGame.MicrosoftStoreUrl,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to open Microsoft Store: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void LaunchButton_Click(object? sender, RoutedEventArgs e)
        {
            if (GameListView.SelectedItem is Game selectedGame && selectedGame.IsInstalled)
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = selectedGame.InstallPath,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to launch game: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void PlayButton_Click(object? sender, RoutedEventArgs e)
        {
            if (GameListView.SelectedItem is Game selectedGame && selectedGame.IsInstalled)
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine($"Playing game: {selectedGame.Title}");
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = selectedGame.InstallPath,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to play game: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            gamepadManager?.Stop();
            gamepadManager?.Dispose();
            base.OnClosed(e);
        }
    }
}

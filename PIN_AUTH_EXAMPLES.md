# Email PIN Authentication - Integration Examples

## Example 1: Minimal Integration (5 lines of code)

### In your LoginWindow.xaml.cs:

```csharp
private void PinLoginButton_Click(object sender, RoutedEventArgs e)
{
    if (new EmailPinLoginWindow().ShowDialog() == true)
    {
        new MainWindow().Show();
        this.Close();
    }
}
```

---

## Example 2: Full Integration with Error Handling

### In your LoginWindow.xaml.cs:

```csharp
private async void PinLoginButton_Click(object sender, RoutedEventArgs e)
{
    try
    {
        PinLoginButton.IsEnabled = false;
        
        // Open PIN login window
        EmailPinLoginWindow pinWindow = new EmailPinLoginWindow();
        bool? result = pinWindow.ShowDialog();
        
        if (result == true)
        {
            // Get the authenticated user info
            var authManager = pinWindow.GetAuthManager();
            if (authManager.IsLoggedIn)
            {
                // Store user info for later use
                App.CurrentUser = authManager.CurrentAccount;
                
                // Log the successful login
                LogLoginEvent(authManager.CurrentAccount);
                
                // Navigate to main app
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Login failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    }
    finally
    {
        PinLoginButton.IsEnabled = true;
    }
}

private void LogLoginEvent(MicrosoftRealAccount account)
{
    string logPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ThuumLauncher",
        "login_history.txt"
    );
    
    string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] PIN Login Success: {account.Email} - {account.DisplayName}";
    File.AppendAllText(logPath, entry + Environment.NewLine);
}
```

---

## Example 3: Combined Traditional + PIN Login

### In your LoginWindow.xaml.cs:

```csharp
private async void MicrosoftLoginButton_Click(object sender, RoutedEventArgs e)
{
    // Traditional Microsoft login flow
    var authManager = new MicrosoftRealAuthManager();
    if (await authManager.LoginAsync())
    {
        ProceedToMainApp(authManager.CurrentAccount);
    }
}

private async void PinLoginButton_Click(object sender, RoutedEventArgs e)
{
    // Email PIN login flow
    EmailPinLoginWindow pinWindow = new EmailPinLoginWindow();
    if (pinWindow.ShowDialog() == true)
    {
        var authManager = pinWindow.GetAuthManager();
        ProceedToMainApp(authManager.CurrentAccount);
    }
}

private void ProceedToMainApp(MicrosoftRealAccount account)
{
    if (account != null && account.IsAuthenticated)
    {
        // Show welcome message
        WelcomeLabel.Text = $"Welcome, {account.GivenName ?? account.DisplayName}!";
        
        // Store globally
        App.CurrentUser = account;
        
        // Load user preferences
        LoadUserSettings(account.Id);
        
        // Open main window
        MainWindow mainWindow = new MainWindow();
        mainWindow.Show();
        this.Close();
    }
}

private void LoadUserSettings(string userId)
{
    // Load user-specific settings
    string settingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ThuumLauncher",
        $"user_{userId}.json"
    );
    
    if (File.Exists(settingsPath))
    {
        // Parse and apply settings
    }
}
```

---

## Example 4: With Remember Me / Auto-Login

### In your App.xaml.cs:

```csharp
public partial class App : Application
{
    public static MicrosoftRealAccount CurrentUser;
    
    private async void Application_Startup(object sender, StartupEventArgs e)
    {
        // Try to auto-login with cached credentials
        bool autoLoginSuccess = await TryAutoLoginAsync();
        
        if (!autoLoginSuccess)
        {
            // Show login window
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
    
    private async Task<bool> TryAutoLoginAsync()
    {
        try
        {
            // Try PIN auth cache first
            var pinAuthManager = new EmailPinAuthManager();
            var account = await pinAuthManager.TryAutoLoginAsync();
            
            if (account != null && account.IsAuthenticated)
            {
                CurrentUser = account;
                
                // Skip login window, go straight to main
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                return true;
            }
            
            // Try traditional auth cache
            var msalAuthManager = new MicrosoftRealAuthManager();
            account = await msalAuthManager.TryAutoLoginAsync();
            
            if (account != null && account.IsAuthenticated)
            {
                CurrentUser = account;
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                return true;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Auto-login failed: {ex.Message}");
        }
        
        return false;
    }
}
```

---

## Example 5: With "Remember This Device" Option

### In EmailPinLoginWindow.xaml, add:

```xaml
<CheckBox x:Name="RememberDeviceCheckBox"
          Content="Remember this device for 30 days"
          Foreground="#CCCCCC"
          Margin="0,10,0,0"/>
```

### In EmailPinLoginWindow.xaml.cs, modify:

```csharp
private async void VerifyPinButton_Click(object sender, RoutedEventArgs e)
{
    // ... existing verification code ...
    
    if (success)
    {
        // Check if user selected "Remember This Device"
        if (RememberDeviceCheckBox.IsChecked == true)
        {
            await authManager.SaveDeviceTrustAsync();
        }
        
        ShowSuccess("PIN verified! Signing you in...");
    }
}

// Add to EmailPinAuthManager.cs:
public async Task SaveDeviceTrustAsync()
{
    try
    {
        string trustPath = Path.Combine(credentialsPath, "device_trust.json");
        var trustInfo = new
        {
            TrustedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(30),
            DeviceName = Environment.MachineName,
            DeviceId = GetDeviceId()
        };
        
        string json = JsonSerializer.Serialize(trustInfo, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(trustPath, json);
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"Device trust save error: {ex.Message}");
    }
}

private string GetDeviceId()
{
    // Generate unique device ID
    string deviceId = "DEVICE_" + Environment.MachineName.ToUpper();
    return deviceId;
}
```

---

## Example 6: Account Selector (Multiple Users)

### Create AccountSelectorWindow.xaml:

```xaml
<Window x:Class="ThuumLauncher.AccountSelectorWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        Title="Select Account"
        Height="400"
        Width="500"
        Background="#1E1E1E"
        Foreground="#FFFFFF">
    <Grid>
        <StackPanel Margin="20" VerticalAlignment="Center">
            <TextBlock Text="Select Account" FontSize="20" FontWeight="Bold" Margin="0,0,0,20"/>
            
            <ListBox x:Name="AccountList"
                     Height="250"
                     Background="#2D2D2D"
                     BorderBrush="#00D1D1"
                     Foreground="#FFFFFF"
                     SelectionMode="Single"
                     MouseDoubleClick="AccountList_DoubleClick"/>
            
            <StackPanel Orientation="Horizontal" Margin="0,20,0,0" HorizontalAlignment="Right" Spacing="10">
                <Button Content="Use Selected" Click="UseAccountButton_Click" Width="100"/>
                <Button Content="Add Account" Click="AddAccountButton_Click" Width="100"/>
                <Button Content="Cancel" Click="CancelButton_Click" Width="100"/>
            </StackPanel>
        </StackPanel>
    </Grid>
</Window>
```

### In AccountSelectorWindow.xaml.cs:

```csharp
public partial class AccountSelectorWindow : Window
{
    public AccountSelectorWindow()
    {
        InitializeComponent();
        LoadCachedAccounts();
    }
    
    private void LoadCachedAccounts()
    {
        string authPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ThuumLauncher",
            "auth"
        );
        
        // Load all cached accounts
        var pinAccount = LoadAccountFromFile(Path.Combine(authPath, "account_pin.json"));
        var msalAccount = LoadAccountFromFile(Path.Combine(authPath, "account_real.json"));
        
        if (pinAccount != null)
            AccountList.Items.Add($"{pinAccount.DisplayName} ({pinAccount.Email})");
        
        if (msalAccount != null)
            AccountList.Items.Add($"{msalAccount.DisplayName} ({msalAccount.Email})");
    }
    
    private MicrosoftRealAccount LoadAccountFromFile(string path)
    {
        try
        {
            if (!File.Exists(path)) return null;
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<MicrosoftRealAccount>(json);
        }
        catch { return null; }
    }
    
    private void AccountList_DoubleClick(object sender, MouseButtonEventArgs e)
    {
        this.DialogResult = true;
        this.Close();
    }
    
    private void UseAccountButton_Click(object sender, RoutedEventArgs e)
    {
        this.DialogResult = true;
        this.Close();
    }
    
    private void AddAccountButton_Click(object sender, RoutedEventArgs e)
    {
        this.DialogResult = false;
        this.Close();
    }
    
    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        this.DialogResult = false;
        this.Close();
    }
}
```

---

## Example 7: Settings Page - Account Management

### In MainWindow.xaml.cs:

```csharp
public void ShowAccountSettings()
{
    SettingsPanel.Children.Clear();
    
    var accountSection = new StackPanel { Spacing = 10, Margin = new Thickness(20) };
    
    // Current user info
    if (App.CurrentUser != null)
    {
        accountSection.Children.Add(new TextBlock 
        { 
            Text = $"Logged in as: {App.CurrentUser.DisplayName}",
            FontSize = 14,
            Foreground = new SolidColorBrush(Colors.White)
        });
        
        accountSection.Children.Add(new TextBlock 
        { 
            Text = App.CurrentUser.Email,
            FontSize = 12,
            Foreground = new SolidColorBrush(Colors.Gray)
        });
        
        // Logout button
        Button logoutBtn = new Button 
        { 
            Content = "Logout",
            Height = 40,
            Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF6B6B")),
            Foreground = new SolidColorBrush(Colors.White),
            Margin = new Thickness(0, 20, 0, 0)
        };
        logoutBtn.Click += LogoutButton_Click;
        accountSection.Children.Add(logoutBtn);
    }
    
    SettingsPanel.Children.Add(accountSection);
}

private async void LogoutButton_Click(object sender, RoutedEventArgs e)
{
    if (MessageBox.Show("Sign out?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
    {
        // Clear cached credentials
        var pinAuthManager = new EmailPinAuthManager();
        await pinAuthManager.LogoutAsync();
        
        // Return to login
        LoginWindow loginWindow = new LoginWindow();
        loginWindow.Show();
        this.Close();
    }
}
```

---

## 🎯 All-in-One Integration Template

```csharp
// STEP 1: Add to App.xaml.cs
public partial class App : Application
{
    public static MicrosoftRealAccount CurrentUser;
    
    private async void Application_Startup(object sender, StartupEventArgs e)
    {
        if (await TryAutoLoginAsync()) return;
        
        new LoginWindow().Show();
    }
    
    private async Task<bool> TryAutoLoginAsync()
    {
        try
        {
            var pinAuth = new EmailPinAuthManager();
            var account = await pinAuth.TryAutoLoginAsync();
            if (account?.IsAuthenticated == true)
            {
                CurrentUser = account;
                new MainWindow().Show();
                return true;
            }
        }
        catch { }
        return false;
    }
}

// STEP 2: Add button to LoginWindow.xaml
<Button Content="Sign In with Email PIN" Click="PinLoginButton_Click"/>

// STEP 3: Add to LoginWindow.xaml.cs
private void PinLoginButton_Click(object sender, RoutedEventArgs e)
{
    if (new EmailPinLoginWindow().ShowDialog() == true)
    {
        new MainWindow().Show();
        this.Close();
    }
}

// STEP 4: Add to MainWindow.xaml.cs
private async void LogoutButton_Click(object sender, RoutedEventArgs e)
{
    await new EmailPinAuthManager().LogoutAsync();
    new LoginWindow().Show();
    this.Close();
}
```

---

**Ready to Integrate!** ✅  
Choose the example that best fits your needs and start coding!

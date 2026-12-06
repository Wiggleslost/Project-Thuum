using System;
using System.Windows;
using ThuumLauncher.Config;

namespace ThuumLauncher
{
    public partial class SendGridConfigWindow : Window
    {
        public SendGridConfigWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string apiKey = ApiKeyTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                MessageBox.Show("Please enter your SendGrid API key.", "Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!apiKey.StartsWith("SG."))
            {
                MessageBox.Show("Invalid API key format. SendGrid API keys start with 'SG.'", "Invalid Format", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SendGridConfig.SaveApiKey(apiKey))
            {
                MessageBox.Show("SendGrid API key saved successfully!\n\nYou can now send PIN codes via email.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to save API key. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}

using System;
using System.Linq;
using System.Windows;
using BussinesLayer.Services;
using EntitiesLayer;
using PlanIt.Resources;

namespace PlanIt.Views
{
    public partial class SendEmailWindow : Window
    {
        private readonly Dogadaj _dogadaj;
        private readonly string _organizerName;
        private readonly EmailService _emailService;

        public SendEmailWindow(Dogadaj dogadaj, string organizerName)
        {
            InitializeComponent();
            _dogadaj = dogadaj;
            _organizerName = organizerName;
            _emailService = new EmailService();

            txtEventName.Text = dogadaj.Naziv;
            UpdateLanguage();
        }

        private void UpdateLanguage()
        {
            txtTitle.Text = LanguageManager.GetString("SendEmailTitle");
            lblRecipients.Text = LanguageManager.GetString("Recipients");
            txtRecipientsHint.Text = LanguageManager.GetString("RecipientsPlaceholder");
            btnSend.Content = LanguageManager.GetString("Send");
            btnCancel.Content = LanguageManager.GetString("Cancel");
        }

        private async void BtnSend_Click(object sender, RoutedEventArgs e)
        {
            string recipientsText = txtRecipients.Text.Trim();

            if (string.IsNullOrWhiteSpace(recipientsText))
            {
                MessageBox.Show(
                    LanguageManager.GetString("NoRecipients"),
                    LanguageManager.GetString("Error"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            string[] recipients = recipientsText
                .Split(new[] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(r => r.Trim())
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .ToArray();

            foreach (var email in recipients)
            {
                if (!_emailService.IsValidEmail(email))
                {
                    MessageBox.Show(
                        $"{LanguageManager.GetString("InvalidEmail")}: {email}",
                        LanguageManager.GetString("Error"),
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }
            }

            btnSend.IsEnabled = false;
            btnCancel.IsEnabled = false;
            txtStatus.Text = LanguageManager.GetString("Sending");
            txtStatus.Visibility = Visibility.Visible;

            try
            {
                bool success = await _emailService.SendEventInvitationAsync(
                    _dogadaj,
                    _organizerName,
                    recipients,
                    LanguageManager.CurrentLanguage);

                if (success)
                {
                    MessageBox.Show(
                        LanguageManager.GetString("EmailSent"),
                        "Email",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        LanguageManager.GetString("EmailError"),
                        LanguageManager.GetString("Error"),
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"{LanguageManager.GetString("EmailError")}: {ex.Message}",
                    LanguageManager.GetString("Error"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                btnSend.IsEnabled = true;
                btnCancel.IsEnabled = true;
                txtStatus.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
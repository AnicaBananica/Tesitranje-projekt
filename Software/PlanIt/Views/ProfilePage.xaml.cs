using System.Windows;
using System.Windows.Controls;
using BussinesLayer.Services;
using PlanIt.Resources;

namespace PlanIt.Views
{
    public partial class ProfilePage : Page
    {
        private readonly ProfileService _profileService;

        public ProfilePage()
        {
            InitializeComponent();
            _profileService = new ProfileService();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateLanguage();
            LoadUserData();
        }

        private void LoadUserData()
        {
            txtCurrentUsername.Text = MainWindow.CurrentUser.Korisnicko_ime;
        }

        private void UpdateLanguage()
        {
            txtTitle.Text = LanguageManager.GetString("ProfileSettings");
            lblChangeUsername.Text = LanguageManager.GetString("ChangeUsername");
            lblCurrentUsername.Text = LanguageManager.GetString("CurrentUsername");
            lblNewUsername.Text = LanguageManager.GetString("NewUsername");
            txtNewUsername.ToolTip = LanguageManager.GetString("EnterNewUsername");
            btnChangeUsername.Content = LanguageManager.GetString("ChangeUsername");
            lblDangerZone.Text = LanguageManager.GetString("DangerZone");
            txtDeleteWarning.Text = LanguageManager.GetString("DeleteAccountWarning");
            btnDeleteAccount.Content = "🗑️ " + LanguageManager.GetString("DeleteAccount");
        }

        private void BtnChangeUsername_Click(object sender, RoutedEventArgs e)
        {
            string newUsername = txtNewUsername.Text.Trim();

            if (string.IsNullOrWhiteSpace(newUsername))
            {
                MessageBox.Show(
                    LanguageManager.GetString("UsernameRequired"),
                    LanguageManager.GetString("Error"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (newUsername.Length < 3)
            {
                MessageBox.Show(
                    LanguageManager.CurrentLanguage == "HR"
                        ? "Korisničko ime mora imati najmanje 3 znaka."
                        : "Username must be at least 3 characters.",
                    LanguageManager.GetString("Error"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (_profileService.ChangeUsername(MainWindow.CurrentUser.Organizator_id, newUsername))
            {
                MainWindow.CurrentUser.Korisnicko_ime = newUsername;
                txtCurrentUsername.Text = newUsername;
                txtNewUsername.Text = "";

                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.UpdateLanguage();

                MessageBox.Show(
                    LanguageManager.GetString("UsernameChanged"),
                    "Info",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(
                    LanguageManager.GetString("UsernameExists"),
                    LanguageManager.GetString("Error"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnDeleteAccount_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                LanguageManager.GetString("DeleteAccountWarning") + "\n\n" + LanguageManager.GetString("TypeDeleteToConfirm"),
                LanguageManager.GetString("Confirm"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                var confirmResult = MessageBox.Show(
                    LanguageManager.CurrentLanguage == "HR"
                        ? "Ovo je zadnja potvrda. Jeste li POTPUNO sigurni?"
                        : "This is the final confirmation. Are you ABSOLUTELY sure?",
                    "⚠️ " + LanguageManager.GetString("Confirm"),
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Stop);

                if (confirmResult == MessageBoxResult.Yes)
                {
                    if (_profileService.DeleteAccount(MainWindow.CurrentUser.Organizator_id))
                    {
                        MessageBox.Show(
                            LanguageManager.GetString("AccountDeleted"),
                            "Info",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        MainWindow.CurrentUser = null;
                        LoginWindow loginWindow = new LoginWindow();
                        loginWindow.Show();
                        Window.GetWindow(this)?.Close();
                    }
                    else
                    {
                        MessageBox.Show(
                            LanguageManager.GetString("Error"),
                            LanguageManager.GetString("Error"),
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}
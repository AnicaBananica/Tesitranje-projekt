using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BussinesLayer.Services;

namespace PlanIt.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService _authService;

        public LoginWindow()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void LoginTab_Click(object sender, MouseButtonEventArgs e)
        {
            LoginTab.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF4081"));
            LoginTab.FontWeight = FontWeights.Bold;
            RegisterTab.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#888888"));
            RegisterTab.FontWeight = FontWeights.Normal;

            LoginForm.Visibility = Visibility.Visible;
            RegisterForm.Visibility = Visibility.Collapsed;
        }

        private void RegisterTab_Click(object sender, MouseButtonEventArgs e)
        {
            RegisterTab.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF4081"));
            RegisterTab.FontWeight = FontWeights.Bold;
            LoginTab.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#888888"));
            LoginTab.FontWeight = FontWeights.Normal;

            RegisterForm.Visibility = Visibility.Visible;
            LoginForm.Visibility = Visibility.Collapsed;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = txtLoginUsername.Text;
            string password = txtLoginPassword.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ShowLoginError("Molimo unesite korisničko ime i lozinku!");
                return;
            }

            var organizator = _authService.Login(username, password);

            if (organizator != null)
            {
                MessageBox.Show($"Dobrodošli, {organizator.Korisnicko_ime}!", "Uspješna prijava", MessageBoxButton.OK, MessageBoxImage.Information);
                txtLoginError.Visibility = Visibility.Collapsed;
            }
            else
            {
                ShowLoginError("Pogrešno korisničko ime ili lozinka!");
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string email = txtRegisterEmail.Text;
            string username = txtRegisterUsername.Text;
            string password = txtRegisterPassword.Password;

            var result = _authService.Register(email, username, password);

            if (result.Success)
            {
                MessageBox.Show("Registracija uspješna! Sada se možete prijaviti.", "Uspjeh", MessageBoxButton.OK, MessageBoxImage.Information);

                txtRegisterEmail.Text = "";
                txtRegisterUsername.Text = "";
                txtRegisterPassword.Password = "";
                txtRegisterError.Visibility = Visibility.Collapsed;

                LoginTab_Click(null, null);
            }
            else
            {
                ShowRegisterError(result.ErrorMessage);
            }
        }

        private void ShowLoginError(string message)
        {
            txtLoginError.Text = message;
            txtLoginError.Visibility = Visibility.Visible;
        }

        private void ShowRegisterError(string message)
        {
            txtRegisterError.Text = message;
            txtRegisterError.Visibility = Visibility.Visible;
        }
    }
}
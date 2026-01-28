using BussinesLayer.Services;
using PlanIt.Resources;
using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Input;
using System.Windows.Media;

namespace PlanIt.Views
{
    public partial class LoginWindow : Window //Ana Bilić
    {
        private readonly AuthService _authService;
        private bool _loginPasswordVisible = false;
        private bool _registerPasswordVisible = false;

        public LoginWindow()
        {
            InitializeComponent();
            _authService = new AuthService();
            UpdateLanguage();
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

        private void LoginForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                LoginButton_Click(sender, e);
            }
        }

        private void RegisterForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                RegisterButton_Click(sender, e);
            }
        }

        private void ToggleLoginPassword_Click(object sender, RoutedEventArgs e)
        {
            _loginPasswordVisible = !_loginPasswordVisible;

            if (_loginPasswordVisible)
            {
                txtLoginPasswordVisible.Text = txtLoginPassword.Password;
                txtLoginPassword.Visibility = Visibility.Collapsed;
                txtLoginPasswordVisible.Visibility = Visibility.Visible;
                txtLoginEye.Text = "🙈";
            }
            else
            {
                txtLoginPassword.Password = txtLoginPasswordVisible.Text;
                txtLoginPasswordVisible.Visibility = Visibility.Collapsed;
                txtLoginPassword.Visibility = Visibility.Visible;
                txtLoginEye.Text = "👁";
            }
        }

        private void ToggleRegisterPassword_Click(object sender, RoutedEventArgs e)
        {
            _registerPasswordVisible = !_registerPasswordVisible;

            if (_registerPasswordVisible)
            {
                txtRegisterPasswordVisible.Text = txtRegisterPassword.Password;
                txtRegisterPassword.Visibility = Visibility.Collapsed;
                txtRegisterPasswordVisible.Visibility = Visibility.Visible;
                txtRegisterEye.Text = "🙈";
            }
            else
            {
                txtRegisterPassword.Password = txtRegisterPasswordVisible.Text;
                txtRegisterPasswordVisible.Visibility = Visibility.Collapsed;
                txtRegisterPassword.Visibility = Visibility.Visible;
                txtRegisterEye.Text = "👁";
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = txtLoginUsername.Text;
            string password = _loginPasswordVisible ? txtLoginPasswordVisible.Text : txtLoginPassword.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ShowLoginError(LanguageManager.GetString("LoginError"));
                return;
            }

            var organizator = _authService.Login(username, password);

            if (organizator != null)
            {
                NavigateToMainWindow(organizator);
            }
            else
            {
                ShowLoginError(LanguageManager.GetString("WrongCredentials"));
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string email = txtRegisterEmail.Text;
            string username = txtRegisterUsername.Text;
            string password = _registerPasswordVisible ? txtRegisterPasswordVisible.Text : txtRegisterPassword.Password;

            var result = _authService.Register(email, username, password);

            if (result.Success)
            {
                var organizator = _authService.Login(username, password);
                if (organizator != null)
                {
                    NavigateToMainWindow(organizator);
                }
            }
            else
            {
                ShowRegisterError(result.ErrorMessage);
            }
        }

        private void NavigateToMainWindow(EntitiesLayer.Organizator user)
        {
            MainWindow mainWindow = new MainWindow(user);
            mainWindow.Show();
            this.Close();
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

        private void TxtHR_Click(object sender, MouseButtonEventArgs e)
        {
            if (LanguageManager.CurrentLanguage == "HR") return;

            LanguageManager.SetLanguage("HR");
            UpdateLanguageUI();
            UpdateLanguage();
        }

        private void TxtEN_Click(object sender, MouseButtonEventArgs e)
        {
            if (LanguageManager.CurrentLanguage == "EN") return;

            LanguageManager.SetLanguage("EN");
            UpdateLanguageUI();
            UpdateLanguage();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                OpenHelp();
            }
        }

        private void OpenHelp()
        {
            string helpPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Assets",
                "PlanIt_Help.pdf");

            if (System.IO.File.Exists(helpPath))
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = helpPath,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox.Show(
                    LanguageManager.CurrentLanguage == "HR"
                        ? "Datoteka pomoći nije pronađena."
                        : "Help file not found.",
                    "Help",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void UpdateLanguageUI()
        {
            if (LanguageManager.CurrentLanguage == "HR")
            {
                txtHR.FontSize = 14;
                txtHR.FontWeight = FontWeights.Bold;
                txtHR.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF4081"));

                txtEN.FontSize = 12;
                txtEN.FontWeight = FontWeights.Normal;
                txtEN.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#888888"));
            }
            else
            {
                txtEN.FontSize = 14;
                txtEN.FontWeight = FontWeights.Bold;
                txtEN.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF4081"));

                txtHR.FontSize = 12;
                txtHR.FontWeight = FontWeights.Normal;
                txtHR.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#888888"));
            }
        }

        private void UpdateLanguage()
        {
            LoginTab.Text = LanguageManager.GetString("Login");
            RegisterTab.Text = LanguageManager.GetString("Register");

            lblLoginUsername.Text = LanguageManager.GetString("Username");
            lblLoginPassword.Text = LanguageManager.GetString("Password");
            btnLogin.Content = LanguageManager.GetString("LoginButton");

            lblRegisterEmail.Text = LanguageManager.GetString("Email");
            lblRegisterUsername.Text = LanguageManager.GetString("Username");
            lblRegisterPassword.Text = LanguageManager.GetString("Password");
            btnRegister.Content = LanguageManager.GetString("RegisterButton");

            if (LanguageManager.CurrentLanguage == "HR")
            {
                txtSlogan.Text = "Planiraj svoje događaje na jednom mjestu";
            }
            else
            {
                txtSlogan.Text = "Plan your events in one place";
            }
        }
    }
}
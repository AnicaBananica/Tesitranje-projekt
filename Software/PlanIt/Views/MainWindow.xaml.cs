using EntitiesLayer;
using PlanIt.Resources;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Input;
using System.Windows.Media;

namespace PlanIt.Views
{
    public partial class MainWindow : Window //Ana Bilić
    {
        public static Organizator CurrentUser { get; set; }

        public MainWindow(Organizator user)
        {
            InitializeComponent();
            CurrentUser = user;
            UpdateLanguage();
            UpdateLanguageUI();
            MainFrame.Navigate(new EventsPage());
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton(btnHome);
            MainFrame.Navigate(new EventsPage());
        }

        private void BtnArhiva_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton(btnArhiva);
            MainFrame.Navigate(new ArchivePage());
        }

        private void BtnStatistika_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton(btnStatistika);
            MainFrame.Navigate(new StatisticsPage());
        }

        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton(btnProfile);
            MainFrame.Navigate(new ProfilePage());
        }

        private void SetActiveButton(Button activeButton)
        {
            btnHome.Style = (Style)FindResource("MenuButton");
            btnArhiva.Style = (Style)FindResource("MenuButton");
            btnStatistika.Style = (Style)FindResource("MenuButton");
            btnProfile.Style = (Style)FindResource("MenuButton");

            activeButton.Style = (Style)FindResource("ActiveMenuButton");
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser = null;
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void TxtHR_Click(object sender, MouseButtonEventArgs e)
        {
            if (LanguageManager.CurrentLanguage == "HR") return;

            LanguageManager.SetLanguage("HR");
            UpdateLanguageUI();
            UpdateLanguage();
            RefreshCurrentPage();
        }

        private void TxtEN_Click(object sender, MouseButtonEventArgs e)
        {
            if (LanguageManager.CurrentLanguage == "EN") return;

            LanguageManager.SetLanguage("EN");
            UpdateLanguageUI();
            UpdateLanguage();
            RefreshCurrentPage();
        }

        private void RefreshCurrentPage()
        {
            if (MainFrame.Content is EventsPage)
            {
                MainFrame.Navigate(new EventsPage());
            }
            else if (MainFrame.Content is ArchivePage)
            {
                MainFrame.Navigate(new ArchivePage());
            }
            else if (MainFrame.Content is StatisticsPage)
            {
                MainFrame.Navigate(new StatisticsPage());
            }
            else if (MainFrame.Content is ProfilePage)
            {
                MainFrame.Navigate(new ProfilePage());
            }
            else if (MainFrame.Content is EventDetailsPage)
            {
                MainFrame.Navigate(new EventsPage());
                SetActiveButton(btnHome);
            }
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

        public void UpdateLanguage()
        {
            txtWelcome.Text = $"{LanguageManager.GetString("Welcome")}, {CurrentUser.Korisnicko_ime}!";
            btnHome.Content = LanguageManager.GetString("Home");
            btnArhiva.Content = LanguageManager.GetString("EventArchive");
            btnStatistika.Content = LanguageManager.GetString("EventStatistics");
            btnProfile.Content = LanguageManager.GetString("MyProfile");
            btnLogout.Content = LanguageManager.GetString("Logout");
        }
    }
}
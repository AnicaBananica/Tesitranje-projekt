using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BusinessLogicLayer;
using EntitiesLayer;
using PlanIt.Resources;

namespace PlanIt.Views
{
    public partial class ArchivePage : Page
    {
        private DogadajServices _dogadajServices = new DogadajServices();

        public ArchivePage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
            UpdateLanguage();
        }

        private void LoadData()
        {
            var list = _dogadajServices.GetPastDogadjajiByOrganizer(MainWindow.CurrentUser.Organizator_id);

            if (list == null || list.Count == 0)
            {
                icEvents.Visibility = Visibility.Collapsed;
                txtNoEvents.Visibility = Visibility.Visible;
            }
            else
            {
                icEvents.ItemsSource = list;
                icEvents.Visibility = Visibility.Visible;
                txtNoEvents.Visibility = Visibility.Collapsed;
            }
        }

        private void UpdateLanguage()
        {
            txtTitle.Text = LanguageManager.GetString("MyEvents");
            txtNoEvents.Text = LanguageManager.CurrentLanguage == "HR" ? "Nema arhiviranih događaja" : "No archived events";
        }

        private void EventCard_Click(object sender, MouseButtonEventArgs e)
        {
            var selectedEvent = (sender as Border)?.DataContext as Dogadaj;
            if (selectedEvent != null)
            {
                NavigationService.Navigate(new AddReflectionPage(selectedEvent));
            }
        }
    }
}
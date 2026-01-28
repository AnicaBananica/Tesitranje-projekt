using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BusinessLogicLayer;
using EntitiesLayer;
using PlanIt.Resources;

namespace PlanIt.Views
{
    public partial class EventsPage : Page //Marina Jendrašić, Ana Bilić (samo prijevodi UI-a)
    {
        private DogadajServices _dogadajServices = new DogadajServices();

        public EventsPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
            UpdateLanguage();
        }

        public void LoadData()
        {
            var list = _dogadajServices.GetFutureDogadjajiByOrganizer(MainWindow.CurrentUser.Organizator_id);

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
            txtNoEvents.Text = LanguageManager.GetString("NoEvents");
        }

        private void BtnAddEvent_Click(object sender, RoutedEventArgs e)
        {
            AddEventWindow addWindow = new AddEventWindow();
            if (addWindow.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void EventCard_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is TextBlock tb && tb.Text == "🗑️")
                return;

            var selectedEvent = (sender as Border)?.DataContext as Dogadaj;
            if (selectedEvent != null)
            {
                NavigationService.Navigate(new EventDetailsPage(selectedEvent));
            }
        }

        private void DeleteEvent_Click(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;

            var selectedEvent = (sender as TextBlock)?.DataContext as Dogadaj;
            if (selectedEvent != null)
            {
                var result = MessageBox.Show(
                    LanguageManager.GetString("ConfirmDelete"),
                    LanguageManager.GetString("Confirm"),
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    if (_dogadajServices.RemoveDogadaj(selectedEvent))
                    {
                        LoadData();
                    }
                }
            }
        }
    }
}
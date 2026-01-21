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

        public void LoadData()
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
            txtTitle.Text = LanguageManager.GetString("ArchivedEvents");
            txtNoEvents.Text = LanguageManager.GetString("NoArchivedEvents");
        }

        private void EventCard_Click(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var grid = border?.Parent as Grid;
            var outerBorder = grid?.Parent as Border;
            var selectedEvent = outerBorder?.DataContext as Dogadaj;

            if (selectedEvent == null)
            {
                selectedEvent = (sender as FrameworkElement)?.DataContext as Dogadaj;
            }

            if (selectedEvent != null)
            {
                NavigationService.Navigate(new AddReflectionPage(selectedEvent));
            }
        }

        private void DeleteEvent_Click(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;

            var border = sender as Border;
            var grid = border?.Parent as StackPanel;
            var parentGrid = grid?.Parent as Grid;
            var selectedEvent = parentGrid?.DataContext as Dogadaj;

            if (selectedEvent == null)
            {
                selectedEvent = (sender as FrameworkElement)?.DataContext as Dogadaj;
            }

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
                        MessageBox.Show(
                            LanguageManager.GetString("EventDeleted"),
                            "Info",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                        LoadData();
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
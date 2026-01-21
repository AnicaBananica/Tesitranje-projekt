using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using BusinessLogicLayer;
using EntitiesLayer;

namespace PlanIt.Views
{
    public partial class EventsPage : Page
    {
        private DogadajServices dogadajServices = new DogadajServices();

        public EventsPage()
        {
            InitializeComponent();
            LoadData();
        }

        public void LoadData()
        {
            var list = dogadajServices.GetDogadajiByOrganizer(MainWindow.CurrentUser.Organizator_id);
            icEvents.ItemsSource = list;
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = txtSearch.Text.ToLower();
            var list = dogadajServices.GetFutureDogadjajiByOrganizer(MainWindow.CurrentUser.Organizator_id);

            icEvents.ItemsSource = list.Where(d => d.Naziv.ToLower().Contains(filter) ||
                                                   d.Lokacija.ToLower().Contains(filter)).ToList();
        }

        private void BtnAddEvent_Click(object sender, RoutedEventArgs e)
        {
            AddEventWindow addWindow = new AddEventWindow();
            if (addWindow.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void EventCard_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var selectedEvent = (sender as Border).DataContext as Dogadaj;
            if (selectedEvent != null)
            {
                NavigationService.Navigate(new EventDetailsPage(selectedEvent));
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }
    }
}

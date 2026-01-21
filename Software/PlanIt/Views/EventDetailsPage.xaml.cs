using BusinessLogicLayer;
using EntitiesLayer;
using System;
using System.Windows;
using System.Windows.Controls;

namespace PlanIt.Views
{
    public partial class EventDetailsPage : Page
    {
        private DogadajServices dogadajServices = new DogadajServices();
        private Dogadaj _currentDogadaj;

        public EventDetailsPage(Dogadaj dogadaj)
        {
            InitializeComponent();
            _currentDogadaj = dogadaj;
            PopulateFields();
        }

        private void PopulateFields()
        {
            txtNaziv.Text = _currentDogadaj.Naziv;
            txtLokacija.Text = _currentDogadaj.Lokacija;
            txtKategorija.Text = _currentDogadaj.Kategorija;
            dpDatum.SelectedDate = _currentDogadaj.Datum;
            txtVrijeme.Text = _currentDogadaj.Vrijeme.ToString("HH:mm");
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            _currentDogadaj.Naziv = txtNaziv.Text;
            _currentDogadaj.Lokacija = txtLokacija.Text;
            _currentDogadaj.Kategorija = txtKategorija.Text;
            _currentDogadaj.Datum = dpDatum.SelectedDate ?? DateTime.Now;
            _currentDogadaj.Vrijeme = DateTime.Parse(txtVrijeme.Text);

            if (dogadajServices.UpdateDogadaj(_currentDogadaj))
            {
                MessageBox.Show("Događaj uspješno ažuriran!");
                NavigationService.GoBack();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Jeste li sigurni da želite obrisati ovaj događaj?", "Potvrda", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                if (dogadajServices.RemoveDogadaj(_currentDogadaj))
                {
                    NavigationService.GoBack();
                }
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
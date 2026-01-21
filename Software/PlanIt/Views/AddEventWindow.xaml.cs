using BusinessLogicLayer;
using EntitiesLayer;
using System;
using System.Windows;

namespace PlanIt.Views
{
    public partial class AddEventWindow : Window
    {
        private DogadajServices _services = new DogadajServices();

        public AddEventWindow()
        {
            InitializeComponent();
            dpDatum.SelectedDate = DateTime.Now;
        }

        private void BtnSpremi_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNaziv.Text))
            {
                MessageBox.Show("Molimo unesite naziv.");
                return;
            }

            var noviDogadaj = new Dogadaj
            {
                Naziv = txtNaziv.Text,
                Lokacija = txtLokacija.Text,
                Kategorija = txtKategorija.Text,
                Datum = dpDatum.SelectedDate ?? DateTime.Now,
                Vrijeme = DateTime.Parse(txtVrijeme.Text), 
                Organizator_id = MainWindow.CurrentUser.Organizator_id 
            };

            if (_services.AddDogadaj(noviDogadaj))
            {
                this.DialogResult = true; 
                this.Close();
            }
            else
            {
                MessageBox.Show("Greška prilikom spremanja.");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
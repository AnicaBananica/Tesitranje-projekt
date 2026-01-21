using System;
using System.Windows;
using BusinessLogicLayer;
using EntitiesLayer;
using PlanIt.Resources;

namespace PlanIt.Views
{
    public partial class AddEventWindow : Window
    {
        private DogadajServices _services = new DogadajServices();

        public AddEventWindow()
        {
            InitializeComponent();
            dpDatum.SelectedDate = DateTime.Now;
            LoadCategories();
            UpdateLanguage();
        }

        private void LoadCategories()
        {
            cmbKategorija.ItemsSource = LanguageManager.GetCategories();
            cmbKategorija.SelectedIndex = 0;
        }

        private void UpdateLanguage()
        {
            txtWindowTitle.Text = LanguageManager.GetString("CreateNewEvent");
            lblName.Text = LanguageManager.GetString("EventName");
            lblDate.Text = LanguageManager.GetString("Date");
            lblTime.Text = LanguageManager.GetString("Time");
            lblLocation.Text = LanguageManager.GetString("Location");
            lblCategory.Text = LanguageManager.GetString("Category");
            btnCreate.Content = LanguageManager.GetString("CreateEvent");
            btnCancel.Content = LanguageManager.GetString("Cancel");
        }

        private void BtnSpremi_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNaziv.Text))
            {
                MessageBox.Show(LanguageManager.GetString("EnterName"), LanguageManager.GetString("Error"), MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            TimeSpan vrijeme;
            if (!TimeSpan.TryParse(txtVrijeme.Text, out vrijeme))
            {
                vrijeme = new TimeSpan(19, 0, 0);
            }

            var noviDogadaj = new Dogadaj
            {
                Naziv = txtNaziv.Text,
                Lokacija = txtLokacija.Text,
                Kategorija = cmbKategorija.SelectedItem?.ToString() ?? "",
                Datum = dpDatum.SelectedDate ?? DateTime.Now,
                Vrijeme = DateTime.Today.Add(vrijeme),
                Organizator_id = MainWindow.CurrentUser.Organizator_id
            };

            if (_services.AddDogadaj(noviDogadaj))
            {
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                MessageBox.Show(LanguageManager.GetString("SaveError"), LanguageManager.GetString("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
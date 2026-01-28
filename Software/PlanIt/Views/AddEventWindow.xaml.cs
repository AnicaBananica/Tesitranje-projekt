using System;
using System.Windows;
using BusinessLogicLayer;
using EntitiesLayer;
using PlanIt.Resources;

namespace PlanIt.Views
{
    public partial class AddEventWindow : Window //Marina Jendrašić
    {
        private DogadajServices _services = new DogadajServices();
        private Dogadaj _existingDogadaj;

        public AddEventWindow(Dogadaj dogadajToEdit = null)
        {
            _existingDogadaj = dogadajToEdit;
            InitializeComponent();
            dpDatum.SelectedDate = DateTime.Now;
            LoadCategories();
            UpdateLanguage();
            if(_existingDogadaj != null)
            {
                PopulateFields();
                    btnDeleteEvent.Visibility = Visibility.Visible;
                btnDeleteEvent.Content = LanguageManager.GetString("Delete");
            }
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

            if (_existingDogadaj == null)
            {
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
            else
            {
                _existingDogadaj.Naziv = txtNaziv.Text;
                _existingDogadaj.Lokacija = txtLokacija.Text;
                _existingDogadaj.Kategorija = cmbKategorija.SelectedItem?.ToString() ?? "";
                _existingDogadaj.Datum = dpDatum.SelectedDate ?? DateTime.Now;
                _existingDogadaj.Vrijeme = DateTime.Today.Add(vrijeme);

                if (_services.UpdateDogadaj(_existingDogadaj)) 
                {
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(LanguageManager.GetString("SaveError"), LanguageManager.GetString("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void PopulateFields()
        {
            
                txtNaziv.Text = _existingDogadaj.Naziv;
                txtLokacija.Text = _existingDogadaj.Lokacija;
                dpDatum.SelectedDate = _existingDogadaj.Datum;
                txtVrijeme.Text = _existingDogadaj.Vrijeme.ToString("HH:mm");
                cmbKategorija.SelectedItem = _existingDogadaj.Kategorija;

                txtWindowTitle.Text = LanguageManager.GetString("EditEvent");
                btnCreate.Content = LanguageManager.GetString("Save");
            
            
        }

        private void BtnDeleteEvent_Click(object sender, RoutedEventArgs e)
        {
            var confirmMsg = LanguageManager.GetString("ConfirmDelete");
            var confirmTitle = LanguageManager.GetString("Delete") ?? "Brisanje";

            if (MessageBox.Show(confirmMsg, confirmTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                if (_services.RemoveDogadaj(_existingDogadaj))
                {
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(LanguageManager.GetString("DeleteError"), LanguageManager.GetString("Error"), MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
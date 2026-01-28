using System.Windows;
using BusinessLogicLayer;
using BussinesLayer.Services;
using EntitiesLayer;
using PlanIt.Resources;

namespace PlanIt.Views
{
    public partial class AddZaduzenjeWindow : Window //Marina Jendrašić
    {
        private AssigmentService _service = new AssigmentService();
        private Zaduzenje _existingZaduzenje;
        private int _dogadajId;

        public AddZaduzenjeWindow(int dogadajId, Zaduzenje zaduzenje = null)
        {
            InitializeComponent();
            _dogadajId = dogadajId;
            _existingZaduzenje = zaduzenje;

            UpdateLanguage();
            PopulateFields();
        }

        private void UpdateLanguage()
        {
            lblDescription.Text = LanguageManager.GetString("Description");
            lblResponsible.Text = LanguageManager.GetString("ResponsiblePerson");
            btnCancel.Content = LanguageManager.GetString("Cancel");
            btnSave.Content = LanguageManager.GetString("Save");
            btnDelete.Content = LanguageManager.GetString("Delete");
            txtWindowTitle.Text = _existingZaduzenje == null ? "Novo Zaduženje" : "Uredi Zaduženje";
        }

        private void PopulateFields()
        {
            if (_existingZaduzenje != null)
            {
                txtOpis.Text = _existingZaduzenje.Opis;
                txtOsoba.Text = _existingZaduzenje.Odgovorna_osoba;
                btnDelete.Visibility = Visibility.Visible;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOpis.Text)) return;

            if (_existingZaduzenje == null)
            {
                _service.AddZaduzenje(new Zaduzenje
                {
                    Opis = txtOpis.Text,
                    Odgovorna_osoba = txtOsoba.Text,
                    Dogadaj_id = _dogadajId
                });
            }
            else
            {
                _existingZaduzenje.Opis = txtOpis.Text;
                _existingZaduzenje.Odgovorna_osoba = txtOsoba.Text;
                _service.UpdateZaduzenje(_existingZaduzenje);
            }
            this.DialogResult = true;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(LanguageManager.GetString("ConfirmDeleteZaduzenje"), "", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _service.RemoveZaduzenje(_existingZaduzenje);
                this.DialogResult = true;
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => this.DialogResult = false;
    }
}
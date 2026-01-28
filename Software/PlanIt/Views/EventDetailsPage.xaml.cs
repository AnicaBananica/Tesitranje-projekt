using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BusinessLogicLayer;
using BussinesLayer.Services;
using EntitiesLayer;
using PlanIt.Resources;

namespace PlanIt.Views
{
    public partial class EventDetailsPage : Page //Marina Jendrašić, Ana Bilić (unaprijeđenje dizajna)
    {
        private DogadajServices _dogadajServices = new DogadajServices();
        private Dogadaj _currentDogadaj;
        private TodoService _todoService= new TodoService();
        private AssigmentService _zaduzenjeService= new AssigmentService();

        public EventDetailsPage(Dogadaj dogadaj)
        {
            InitializeComponent();
            _currentDogadaj = dogadaj;
            PopulateFields();
            UpdateLanguage();
        }

        private void PopulateFields()
        {
            txtEventName.Text = _currentDogadaj.Naziv;
            txtDateTime.Text = $"{_currentDogadaj.Datum:MMM d, yyyy} • {_currentDogadaj.Vrijeme:HH:mm} h";
            txtLocation.Text = _currentDogadaj.Lokacija;

            txtNazivDisplay.Text = _currentDogadaj.Naziv;
            txtKategorijaDisplay.Text = _currentDogadaj.Kategorija;
            txtDatumVrijemeDisplay.Text = $"{_currentDogadaj.Datum:d.M.yyyy} u {_currentDogadaj.Vrijeme:HH:mm} h";
            txtLokacijaDisplay.Text = _currentDogadaj.Lokacija;

            if (_currentDogadaj.Datum < DateTime.Now)
            {
                txtStatusDisplay.Text = LanguageManager.GetString("Held");
                txtStatusDisplay.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2196F3"));
                (txtStatusDisplay.Parent as Border).Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E3F2FD"));
            }
            else
            {
                txtStatusDisplay.Text = LanguageManager.GetString("Created");
            }
        }

        private void UpdateLanguage()
        {
            tabPregled.Text = LanguageManager.GetString("Overview");
            tabToDo.Text = LanguageManager.GetString("ToDo");
            tabZaduzenja.Text = LanguageManager.GetString("Tasks");

            lblInfoTitle.Text = LanguageManager.GetString("EventInfo");
            lblNaziv.Text = LanguageManager.GetString("EventName");
            lblKategorija.Text = LanguageManager.GetString("Category");
            lblDatumVrijeme.Text = LanguageManager.GetString("DateAndTime");
            lblStatus.Text = LanguageManager.GetString("Status");
            lblLokacija.Text = LanguageManager.GetString("Location");
            btnGeneratePDF.Content = LanguageManager.GetString("GeneratePDF");
            btnSendEmail.Content = LanguageManager.GetString("SendEmail");
            lblTodoTitle.Text = LanguageManager.GetString("TodoTitle");
            btnAddTodo.Content = LanguageManager.GetString("AddTodo");
            txtNoTasks.Text = LanguageManager.GetString("NoTasks");
            lblZaduzenjaTitle.Text = LanguageManager.GetString("Assignments");
            btnAddZaduzenje.Content = "+ " + LanguageManager.GetString("Add");
            txtNoZaduzenja.Text = LanguageManager.GetString("NoAssignmentsMessage");
        }

        private void SetActiveTab(TextBlock activeTab)
        {
            tabPregled.Style = (Style)FindResource("TabTextBlock");
            tabToDo.Style = (Style)FindResource("TabTextBlock");
            tabZaduzenja.Style = (Style)FindResource("TabTextBlock");

            activeTab.Style = (Style)FindResource("ActiveTabTextBlock");
        }

        private void TabPregled_Click(object sender, MouseButtonEventArgs e)
        {
            SetActiveTab(tabPregled);
            panelPregled.Visibility = Visibility.Visible;
            panelToDo.Visibility = Visibility.Collapsed;
            panelZaduzenja.Visibility = Visibility.Collapsed;
        }

        private void TabToDo_Click(object sender, MouseButtonEventArgs e)
        {
            LoadTodoData();
            SetActiveTab(tabToDo);
            panelPregled.Visibility = Visibility.Collapsed;
            panelToDo.Visibility = Visibility.Visible;
            panelZaduzenja.Visibility = Visibility.Collapsed;
        }

        private void TabZaduzenja_Click(object sender, MouseButtonEventArgs e)
        {
            LoadZaduzenjaData();

            SetActiveTab(tabZaduzenja);
            panelPregled.Visibility = Visibility.Collapsed;
            panelToDo.Visibility = Visibility.Collapsed;
            panelZaduzenja.Visibility = Visibility.Visible;
        }

        private void BtnBack_Click(object sender, MouseButtonEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void BtnGeneratePDF_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var pdfService = new BussinesLayer.Services.PdfService();
                string organizerName = MainWindow.CurrentUser.Korisnicko_ime;
                string currentLanguage = LanguageManager.CurrentLanguage;

                string filePath = pdfService.GenerateEventFlyer(_currentDogadaj, organizerName, currentLanguage);

                var result = MessageBox.Show(
                    $"{LanguageManager.GetString("PdfGenerated")}\n\n{LanguageManager.GetString("PdfSavedTo")}:\n{filePath}\n\n{LanguageManager.GetString("OpenFile")}?",
                    "PDF",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Information);

                if (result == MessageBoxResult.Yes)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = filePath,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"{LanguageManager.GetString("PdfError")}: {ex.Message}",
                    LanguageManager.GetString("Error"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnSendEmail_Click(object sender, RoutedEventArgs e)
        {
            string organizerName = MainWindow.CurrentUser.Korisnicko_ime;
            SendEmailWindow emailWindow = new SendEmailWindow(_currentDogadaj, organizerName);
            emailWindow.ShowDialog();
        }


        private void LoadTodoData()
        {
            var tasks = _todoService.GetTodosByDogadaj(_currentDogadaj.Dogadaj_id);
            var sortedTasks = tasks.OrderBy(t => {
                switch (t.Status)
                {
                    case "To-do": return 1;
                    case "In Progress": return 2;
                    case "Done": return 3;
                    default: return 4; 
                }
            }).ToList();
            foreach (var t in sortedTasks)
            {
                t.Status = LanguageManager.GetString(t.Status);
            }
            icTodoList.ItemsSource = sortedTasks;

            txtNoTasks.Visibility = sortedTasks.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

    

        private void BtnAddTodo_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddTodoWindow(_currentDogadaj.Dogadaj_id);

            addWindow.Owner = Window.GetWindow(this);

            if (addWindow.ShowDialog() == true)
            {
                LoadTodoData();
            }
        }

        private void BtnEditTodo_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var selectedTodo = button?.DataContext as TODO_lista;

            if (selectedTodo != null)
            {
                var editWindow = new AddTodoWindow(_currentDogadaj.Dogadaj_id, selectedTodo);
                editWindow.Owner = Window.GetWindow(this);

                if (editWindow.ShowDialog() == true)
                {
                    LoadTodoData();
                }
            }
        }
        private void BtnEditEvent_Click(object sender, RoutedEventArgs e)
        {
            var editEventWindow = new AddEventWindow(_currentDogadaj);
            editEventWindow.Owner = Window.GetWindow(this);

            if (editEventWindow.ShowDialog() == true)
            {
                var checkExists = _dogadajServices.GetDogadajById(_currentDogadaj.Dogadaj_id);

                if (checkExists == null)
                {
                    NavigationService.GoBack();
                }
                else
                {
                    PopulateFields();
                }
            }
        }

        private void LoadZaduzenjaData()
        {
            var zaduzenja = _zaduzenjeService.GetZaduzenjaByDogadaj(_currentDogadaj.Dogadaj_id);

            icZaduzenjaList.ItemsSource = null;
            icZaduzenjaList.ItemsSource = zaduzenja;

            txtNoZaduzenja.Visibility = zaduzenja.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void BtnEditZaduzenje_Click(object sender, RoutedEventArgs e)
        {
            var zaduzenje = (sender as Button).DataContext as Zaduzenje;
            var win = new AddZaduzenjeWindow(_currentDogadaj.Dogadaj_id, zaduzenje);
            win.Owner = Window.GetWindow(this);
            if (win.ShowDialog() == true) LoadZaduzenjaData();
        }

        private void BtnAddZaduzenje_Click(object sender, RoutedEventArgs e)
        {
            var win = new AddZaduzenjeWindow(_currentDogadaj.Dogadaj_id);
            win.Owner = Window.GetWindow(this);
            if (win.ShowDialog() == true) LoadZaduzenjaData();
        }
    }
}
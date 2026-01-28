using System;
using System.Windows;
using System.Windows.Controls;
using BusinessLogicLayer;
using EntitiesLayer;
using PlanIt.Resources;

namespace PlanIt.Views
{
    public partial class AddTodoWindow : Window //Marina Jendrašić
    {
        private TodoService _todoServices = new TodoService();
        private int _dogadajId;

        private TODO_lista _existingTodo;

        public AddTodoWindow(int dogadajId, TODO_lista todoToEdit = null)
        {
            InitializeComponent();
            _dogadajId = dogadajId;
            _existingTodo = todoToEdit;

            UpdateLanguage();

            if (_existingTodo != null)
            {
                txtNaziv.Text = _existingTodo.Naziv;
                dpRok.SelectedDate = _existingTodo.Rok;
                SetStatusInComboBox(_existingTodo.Status);
                btnDelete.Visibility = Visibility.Visible;

            }
            else
            {
                lblStatus.Visibility = Visibility.Collapsed;
                cmbStatus.Visibility = Visibility.Collapsed;
                dpRok.SelectedDate = DateTime.Now;
            }
        }

        private void UpdateLanguage()
        {
            lblHeader.Text = LanguageManager.GetString("TodoTitle");
            lblTaskName.Text = LanguageManager.GetString("TaskName");
            lblDeadline.Text = LanguageManager.GetString("Deadline");
            lblStatus.Text = LanguageManager.GetString("Status");

            btnSave.Content = LanguageManager.GetString("Save");
            btnCancel.Content = LanguageManager.GetString("Cancel");

            cbiTodo.Content = LanguageManager.GetString("StatusTodo");
            cbiInProgress.Content = LanguageManager.GetString("StatusInProgress");
            cbiDone.Content = LanguageManager.GetString("StatusDone");
            btnDelete.Content = LanguageManager.GetString("Delete");
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNaziv.Text)) return;

            if (_existingTodo == null)
            {
                var novi = new TODO_lista
                {
                    Naziv = txtNaziv.Text,
                    Rok = dpRok.SelectedDate ?? DateTime.Now,
                    Status = "To-do",
                    Dogadaj_id = _dogadajId
                };
                if (_todoServices.AddTodo(novi)) this.DialogResult = true;
            }
            else
            {
                string databaseStatus = (cmbStatus.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "To-do";
                _existingTodo.Naziv = txtNaziv.Text;
                _existingTodo.Rok = dpRok.SelectedDate ?? DateTime.Now;
                _existingTodo.Status = databaseStatus;

                if (_todoServices.UpdateTodo(_existingTodo)) this.DialogResult = true;
            }
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var confirmMsg = LanguageManager.GetString("ConfirmDeleteTODO") ?? "Are you sure?";
            var confirmTitle = LanguageManager.GetString("Delete") ?? "Delete";

            if (MessageBox.Show(confirmMsg, confirmTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                if (_todoServices.RemoveTodo(_existingTodo))
                {
                    this.DialogResult = true;
                    this.Close();
                }
            }
        }
        private void SetStatusInComboBox(string status)
        {
            if (string.IsNullOrEmpty(status))
            {
                cmbStatus.SelectedIndex = 0;
                return;
            }

            foreach (ComboBoxItem item in cmbStatus.Items)
            {
                if (item.Tag?.ToString() == status || item.Content?.ToString() == status)
                {
                    cmbStatus.SelectedItem = item;
                    return;
                }
            }
        }
    }
}
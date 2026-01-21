using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using EntitiesLayer;
using PlanIt.Resources;
using BussinesLayer.Services;

namespace PlanIt.Views
{
    public partial class AddReflectionPage : Page
    {
        private Dogadaj _currentDogadaj;
        private OsvrtService _osvrtService;
        private FotografijeService _fotografijeService;
        private List<string> _newPhotoPaths = new List<string>();

        public AddReflectionPage(Dogadaj dogadaj)
        {
            InitializeComponent();
            _currentDogadaj = dogadaj;
            _osvrtService = new OsvrtService();
            _fotografijeService = new FotografijeService();

            txtEventName.Text = dogadaj.Naziv;
            txtReflection.TextChanged += TxtReflection_TextChanged;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateLanguage();
            LoadExistingData();
        }

        private void LoadExistingData()
        {
            var existingOsvrt = _osvrtService.GetByDogadajId(_currentDogadaj.Dogadaj_id);
            if (existingOsvrt != null && !string.IsNullOrEmpty(existingOsvrt.Opis))
            {
                txtReflection.Text = existingOsvrt.Opis;
                txtPlaceholder.Visibility = Visibility.Collapsed;
            }

            var existingPhotos = _fotografijeService.GetByDogadajId(_currentDogadaj.Dogadaj_id);
            foreach (var photo in existingPhotos)
            {
                AddPhotoToUI(photo.URL, false);
            }
        }

        private void UpdateLanguage()
        {
            btnSave.Content = LanguageManager.GetString("Save");
            txtPlaceholder.Text = LanguageManager.GetString("AddReflection");
        }

        private void TxtReflection_TextChanged(object sender, TextChangedEventArgs e)
        {
            txtPlaceholder.Visibility = string.IsNullOrEmpty(txtReflection.Text)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void BtnBack_Click(object sender, MouseButtonEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void AddPhoto_Click(object sender, MouseButtonEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpg;*.jpeg;*.gif;*.bmp)|*.png;*.jpg;*.jpeg;*.gif;*.bmp";
            openFileDialog.Multiselect = true;

            if (openFileDialog.ShowDialog() == true)
            {
                foreach (string filename in openFileDialog.FileNames)
                {
                    _newPhotoPaths.Add(filename);
                    AddPhotoToUI(filename, true);
                }
            }
        }

        private void AddPhotoToUI(string imagePath, bool isNew)
        {
            try
            {
                var border = new Border
                {
                    Width = 120,
                    Height = 120,
                    CornerRadius = new CornerRadius(12),
                    Background = new SolidColorBrush(Color.FromRgb(248, 248, 248)),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(232, 232, 232)),
                    BorderThickness = new Thickness(2),
                    Margin = new Thickness(0, 0, 15, 15),
                    ClipToBounds = true
                };

                if (File.Exists(imagePath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();

                    var image = new Image
                    {
                        Source = bitmap,
                        Stretch = Stretch.UniformToFill
                    };

                    border.Child = image;
                }
                else
                {
                    var textBlock = new TextBlock
                    {
                        Text = "📷",
                        FontSize = 32,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    border.Child = textBlock;
                }

                photosPanel.Children.Insert(photosPanel.Children.Count, border);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading image: {ex.Message}");
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(txtReflection.Text))
                {
                    _osvrtService.AddOrUpdate(_currentDogadaj.Dogadaj_id, txtReflection.Text);
                }

                foreach (var photoPath in _newPhotoPaths)
                {
                    _fotografijeService.AddPhoto(_currentDogadaj.Dogadaj_id, photoPath);
                }

                MessageBox.Show(
                    LanguageManager.GetString("ReflectionSaved"),
                    "Info",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"{LanguageManager.GetString("Error")}: {ex.Message}",
                    LanguageManager.GetString("Error"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
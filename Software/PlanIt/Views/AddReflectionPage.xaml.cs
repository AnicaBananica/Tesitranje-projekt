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
        private OverviewService _osvrtService;
        private FotoService _fotografijeService;
        private List<string> _newPhotoPaths = new List<string>();
        private List<int> _photosToDelete = new List<int>();
        private List<Fotografije> _existingPhotos = new List<Fotografije>();

        public AddReflectionPage(Dogadaj dogadaj)
        {
            InitializeComponent();
            _currentDogadaj = dogadaj;
            _osvrtService = new OverviewService();
            _fotografijeService = new FotoService();

            txtEventName.Text = dogadaj.Naziv;
            txtReflection.TextChanged += TxtReflection_TextChanged;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateLanguage();
            LoadExistingData();
            RefreshPhotosUI();
        }

        private void LoadExistingData()
        {
            var existingOsvrt = _osvrtService.GetByDogadajId(_currentDogadaj.Dogadaj_id);
            if (existingOsvrt != null && !string.IsNullOrEmpty(existingOsvrt.Opis))
            {
                txtReflection.Text = existingOsvrt.Opis;
                txtPlaceholder.Visibility = Visibility.Collapsed;
            }

            _existingPhotos = _fotografijeService.GetByDogadajId(_currentDogadaj.Dogadaj_id);
        }

        private void RefreshPhotosUI()
        {
            photosPanel.Children.Clear();

            foreach (var photo in _existingPhotos)
            {
                if (!_photosToDelete.Contains(photo.Foto_id))
                {
                    string fullPath = _fotografijeService.GetFullPath(photo.URL);
                    AddPhotoToUI(fullPath, photo.Foto_id, false);
                }
            }

            foreach (var photoPath in _newPhotoPaths)
            {
                AddPhotoToUI(photoPath, 0, true);
            }

            AddAddPhotoButton();
        }

        private void AddAddPhotoButton()
        {
            var addBorder = new Border
            {
                Width = 120,
                Height = 120,
                CornerRadius = new CornerRadius(12),
                Background = new SolidColorBrush(Color.FromRgb(248, 248, 248)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(232, 232, 232)),
                BorderThickness = new Thickness(2),
                Margin = new Thickness(0, 0, 15, 15),
                Cursor = Cursors.Hand
            };

            var plusText = new TextBlock
            {
                Text = "+",
                FontSize = 32,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF4081")),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            addBorder.Child = plusText;
            addBorder.MouseLeftButtonUp += AddPhoto_Click;

            photosPanel.Children.Add(addBorder);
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
                }
                RefreshPhotosUI();
            }
        }

        private void AddPhotoToUI(string imagePath, int photoId, bool isNew)
        {
            try
            {
                var container = new Grid
                {
                    Width = 120,
                    Height = 120,
                    Margin = new Thickness(0, 0, 15, 15)
                };

                var border = new Border
                {
                    CornerRadius = new CornerRadius(12),
                    Background = new SolidColorBrush(Color.FromRgb(248, 248, 248)),
                    BorderBrush = new SolidColorBrush(Color.FromRgb(232, 232, 232)),
                    BorderThickness = new Thickness(2),
                    ClipToBounds = true
                };

                if (File.Exists(imagePath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.DecodePixelWidth = 200;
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

                container.Children.Add(border);

                var removeButton = new Button
                {
                    Width = 24,
                    Height = 24,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(0, 5, 5, 0),
                    Cursor = Cursors.Hand,
                    Tag = isNew ? imagePath : photoId.ToString()
                };

                removeButton.Style = (Style)FindResource("RemoveButton");
                removeButton.Click += (s, args) => RemovePhoto_Click(s, args, isNew);

                container.Children.Add(removeButton);

                photosPanel.Children.Add(container);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading image: {ex.Message}");
            }
        }

        private void RemovePhoto_Click(object sender, RoutedEventArgs e, bool isNew)
        {
            var result = MessageBox.Show(
                LanguageManager.GetString("ConfirmRemovePhoto"),
                LanguageManager.GetString("Confirm"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var button = sender as Button;
                if (button != null)
                {
                    if (isNew)
                    {
                        string path = button.Tag.ToString();
                        _newPhotoPaths.Remove(path);
                    }
                    else
                    {
                        int photoId = int.Parse(button.Tag.ToString());
                        _photosToDelete.Add(photoId);
                    }
                    RefreshPhotosUI();
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(txtReflection.Text) &&
                    txtReflection.Text != LanguageManager.GetString("AddReflection"))
                {
                    _osvrtService.AddOrUpdate(_currentDogadaj.Dogadaj_id, txtReflection.Text);
                }

                foreach (var photoId in _photosToDelete)
                {
                    _fotografijeService.DeletePhoto(photoId);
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
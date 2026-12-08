using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using SoundDiary.Models;
using SoundDiary.Services;
using System.Linq;
using System;

namespace SoundDiary
{
    public partial class MainWindow : Window
    {
        private bool isInitializing = true;
        private readonly JsonDataService dataService;
        private MusicLibrary library;

        public MainWindow()
        {
            InitializeComponent();

            dataService = new JsonDataService();
            library = dataService.Load();

            SongsGrid.ItemsSource = library.Songs;

            RefreshGenreFilter();
            SortBox.Items.Add("Без сортировки");
            SortBox.Items.Add("По названию");
            SortBox.Items.Add("По исполнителю");
            SortBox.Items.Add("По оценке");
            SortBox.SelectedIndex = 0;

            SortBox.SelectionChanged += SortBox_SelectionChanged;

            SearchBox.TextChanged += SearchBox_TextChanged;

            UpdateSongCount();

            isInitializing = false;
            ApplyFilters();
        }

        private void SortBox_SelectionChanged(
    object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void OpenRoulette_Click(object sender, RoutedEventArgs e)
        {
            RouletteWindow window = new RouletteWindow(library);
            window.Owner = this;
            window.ShowDialog();
        }

        private void EditSong_Click(object sender, RoutedEventArgs e)
        {
            if (SongsGrid.SelectedItem is Song selectedSong)
            {
                AddSongWindow window = new AddSongWindow(selectedSong);
                window.Owner = this;

                if (window.ShowDialog() == true)
                {
                    RefreshGenreFilter();
                    ApplyFilters();
                    dataService.Save(library);
                }
            }
            else
            {
                MessageBox.Show("Сначала выбери композицию.");
            }
        }

        private void SearchBox_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void GenreFilter_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void OpenCollections_Click(
            object sender, RoutedEventArgs e)
        {
            CollectionsWindow window =
                new CollectionsWindow(library, dataService);

            window.Owner = this;
            window.ShowDialog();
        }

        private void AddSong_Click(object sender, RoutedEventArgs e)
        {
            AddSongWindow window = new AddSongWindow();
            window.Owner = this;

            if (window.ShowDialog() == true &&
                window.CreatedSong != null)
            {
                library.Songs.Add(window.CreatedSong);

                RefreshGenreFilter();
                ApplyFilters();
                UpdateSongCount();

                dataService.Save(library);
            }
        }

        private void DeleteSong_Click(object sender, RoutedEventArgs e)
        {
            if (SongsGrid.SelectedItem is Song selectedSong)
            {
                MessageBoxResult result = MessageBox.Show(
                    "Удалить выбранную композицию?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    library.Songs.Remove(selectedSong);

                    RefreshGenreFilter();
                    ApplyFilters();
                    UpdateSongCount();

                    dataService.Save(library);
                }
            }
            else
            {
                MessageBox.Show("Сначала выбери композицию.");
            }
        }

        private void ApplyFilters()
        {
            if (isInitializing)
                return;

            string search = SearchBox.Text.Trim();

            string selectedGenre =
                (GenreFilter.SelectedItem as ComboBoxItem)?.Content?.ToString()
                ?? "Все жанры";

            var filteredSongs = library.Songs.Where(song =>
                song.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                song.Artist.Contains(search, StringComparison.OrdinalIgnoreCase));

            if (selectedGenre != "Все жанры")
            {
                filteredSongs = filteredSongs.Where(song =>
                    song.Genre == selectedGenre);
            }

            var result = filteredSongs.ToList();

            switch (SortBox.SelectedItem?.ToString())
            {
                case "По названию":
                    result = result.OrderBy(song => song.Title).ToList();
                    break;

                case "По исполнителю":
                    result = result.OrderBy(song => song.Artist).ToList();
                    break;

                case "По оценке":
                    result = result.OrderByDescending(song => song.Rating).ToList();
                    break;
            }

            SongsGrid.ItemsSource = result;
        }
        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Clear();
            GenreFilter.SelectedIndex = 0;
            SortBox.SelectedIndex = 0;
            ApplyFilters();
        }

        private void RefreshGenreFilter()
        {
            string selectedGenre =
                (GenreFilter.SelectedItem as ComboBoxItem)?.Content?.ToString()
                ?? "Все жанры";

            GenreFilter.SelectionChanged -= GenreFilter_SelectionChanged;

            GenreFilter.Items.Clear();
            GenreFilter.Items.Add(
                new ComboBoxItem { Content = "Все жанры" });

            foreach (string genre in library.Songs
                .Select(song => song.Genre)
                .Where(genre => !string.IsNullOrWhiteSpace(genre))
                .Distinct()
                .OrderBy(genre => genre))
            {
                GenreFilter.Items.Add(
                    new ComboBoxItem { Content = genre });
            }

            GenreFilter.SelectedItem = GenreFilter.Items
                .Cast<ComboBoxItem>()
                .FirstOrDefault(item =>
                    item.Content?.ToString() == selectedGenre)
                ?? GenreFilter.Items[0];

            GenreFilter.SelectionChanged += GenreFilter_SelectionChanged;
        }

        private void UpdateSongCount()
        {
            SongCountText.Text =
                $"Всего композиций: {library.Songs.Count}";
        }

        protected override void OnClosed(EventArgs e)
        {
            dataService.Save(library);
            base.OnClosed(e);
        }
    }
}

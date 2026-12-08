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

namespace SoundDiary
{
    public partial class MainWindow : Window
    {
        private readonly JsonDataService dataService;
        private MusicLibrary library;

        public MainWindow()
        {
            InitializeComponent();

            GenreFilter.Items.Clear();
            GenreFilter.Items.Add(new ComboBoxItem { Content = "Все жанры" });
            GenreFilter.SelectedIndex = 0;

            foreach (string genre in library.Songs
                .Select(s => s.Genre)
                .Where(g => !string.IsNullOrWhiteSpace(g))
                .Distinct())
            {
                GenreFilter.Items.Add(new ComboBoxItem { Content = genre });
            }

            dataService = new JsonDataService();
            library = dataService.Load();

            SongsGrid.ItemsSource = library.Songs;
            UpdateSongCount();
        }

        private void GenreFilter_SelectionChanged(
    object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void OpenCollections_Click(object sender, RoutedEventArgs e)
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
                    UpdateSongCount();
                    dataService.Save(library);
                }
            }
            else
            {
                MessageBox.Show("Сначала выбери композицию.");
            }
        }


        private void FilterSongs(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string search = SearchBox.Text.Trim().ToLower();

            string selectedGenre =
                (GenreFilter.SelectedItem as ComboBoxItem)?.Content?.ToString()
                ?? "Все жанры";

            var filteredSongs = library.Songs.Where(song =>
                (song.Title ?? "").ToLower().Contains(search) ||
                (song.Artist ?? "").ToLower().Contains(search));

            if (selectedGenre != "Все жанры")
            {
                filteredSongs = filteredSongs.Where(song =>
                    song.Genre == selectedGenre);
            }

            SongsGrid.ItemsSource = filteredSongs.ToList();
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            GenreFilter.SelectedIndex = 0;
            ApplyFilters();
        }

        private void RefreshGenreFilter()
        {
            string selectedGenre =
                (GenreFilter.SelectedItem as ComboBoxItem)?.Content?.ToString()
                ?? "Все жанры";

            GenreFilter.SelectionChanged -= GenreFilter_SelectionChanged;

            GenreFilter.Items.Clear();
            GenreFilter.Items.Add(new ComboBoxItem { Content = "Все жанры" });

            foreach (string genre in library.Songs
                .Select(song => song.Genre)
                .Where(genre => !string.IsNullOrWhiteSpace(genre))
                .Distinct()
                .OrderBy(genre => genre))
            {
                GenreFilter.Items.Add(new ComboBoxItem { Content = genre });
            }

            GenreFilter.SelectedItem = GenreFilter.Items
                .Cast<ComboBoxItem>()
                .FirstOrDefault(item => item.Content?.ToString() == selectedGenre)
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

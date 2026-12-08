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

namespace SoundDiary
{
    public partial class MainWindow : Window
    {
        private readonly JsonDataService dataService;
        private MusicLibrary library;

        public MainWindow()
        {
            InitializeComponent();

            dataService = new JsonDataService();
            library = dataService.Load();

            SongsGrid.ItemsSource = library.Songs;
            UpdateSongCount();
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
                    UpdateSongCount();
                    dataService.Save(library);
                }
            }
            else
            {
                MessageBox.Show("Сначала выбери композицию.");
            }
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

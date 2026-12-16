using System.Windows;
using SoundDiary.Models;
using SoundDiary.Services;

namespace SoundDiary
{
    public partial class PodcastsWindow : BaseWindow
    {
        private readonly MusicLibrary library;
        private readonly IDataStorage dataService;

        public PodcastsWindow(MusicLibrary library, IDataStorage dataService)
        {
            InitializeComponent();
            this.library = library;
            this.dataService = dataService;
            PodcastsGrid.ItemsSource = library.Podcasts;
            library.PodcastAdded += Library_PodcastChanged;
            library.PodcastRemoved += Library_PodcastChanged;
            library.PodcastUpdated += Library_PodcastChanged;
            RefreshCount();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            AddPodcastWindow window = new AddPodcastWindow { Owner = this };
            if (window.ShowDialog() == true && window.CreatedPodcast != null)
            {
                library.AddPodcast(window.CreatedPodcast);
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (PodcastsGrid.SelectedItem is not Podcast selectedPodcast)
            {
                ShowError("Сначала выбери подкаст.");
                return;
            }

            AddPodcastWindow window = new AddPodcastWindow(selectedPodcast) { Owner = this };
            if (window.ShowDialog() == true)
            {
                library.NotifyPodcastUpdated(selectedPodcast);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (PodcastsGrid.SelectedItem is not Podcast selectedPodcast)
            {
                ShowError("Сначала выбери подкаст.");
                return;
            }

            if (ConfirmAction("Удалить выбранный подкаст?"))
            {
                library.RemovePodcast(selectedPodcast);
            }
        }

        private void Library_PodcastChanged(object? sender, PodcastEventArgs e)
        {
            dataService.Save(library);
            PodcastsGrid.Items.Refresh();
            RefreshCount();
        }

        protected override void OnClosed(System.EventArgs e)
        {
            library.PodcastAdded -= Library_PodcastChanged;
            library.PodcastRemoved -= Library_PodcastChanged;
            library.PodcastUpdated -= Library_PodcastChanged;
            base.OnClosed(e);
        }

        private void RefreshCount()
        {
            PodcastCountText.Text = $"Подкастов: {library.Podcasts.Count}";
        }
    }
}

using System;
using System.Windows;
using SoundDiary.Models;

namespace SoundDiary
{
    public partial class AddPodcastWindow : BaseWindow
    {
        private readonly Podcast? podcastToEdit;
        public Podcast? CreatedPodcast { get; private set; }

        public AddPodcastWindow(Podcast? podcast = null)
        {
            InitializeComponent();
            podcastToEdit = podcast;

            if (podcastToEdit != null)
            {
                TitleBox.Text = podcastToEdit.Title;
                AuthorBox.Text = podcastToEdit.Author;
                CategoryBox.Text = podcastToEdit.Category;
                EpisodeNumberBox.Text = podcastToEdit.EpisodeNumber.ToString();
                DurationBox.Text = podcastToEdit.DurationMinutes.ToString();
                NotesBox.Text = podcastToEdit.Notes;
                SaveButton.Content = "Сохранить изменения";
                Title = "Редактирование подкаста";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text) ||
                string.IsNullOrWhiteSpace(AuthorBox.Text))
            {
                ShowError("Укажи название и автора / ведущего.");
                return;
            }

            if (!int.TryParse(EpisodeNumberBox.Text, out int episodeNumber) || episodeNumber < 0)
            {
                ShowError("Номер выпуска должен быть целым неотрицательным числом.");
                return;
            }

            if (!int.TryParse(DurationBox.Text, out int duration) || duration <= 0)
            {
                ShowError("Длительность должна быть положительным целым числом.");
                return;
            }

            CreatedPodcast = podcastToEdit ?? new Podcast();
            CreatedPodcast.Title = TitleBox.Text.Trim();
            CreatedPodcast.Author = AuthorBox.Text.Trim();
            CreatedPodcast.Category = CategoryBox.Text.Trim();
            CreatedPodcast.EpisodeNumber = episodeNumber;
            CreatedPodcast.DurationMinutes = duration;
            CreatedPodcast.Notes = NotesBox.Text.Trim();
            DialogResult = true;
        }
    }
}

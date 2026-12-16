using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System;
using System.Linq;
using SoundDiary.Models;

namespace SoundDiary
{
    public partial class RouletteWindow : BaseWindow
    {
        private readonly MusicLibrary library;

        public RouletteWindow(MusicLibrary library)
        {
            InitializeComponent();

            this.library = library;

            CollectionBox.Items.Add(new MoodCollection
            {
                Name = "Вся библиотека"
            });

            foreach (MoodCollection collection in library.Collections)
            {
                CollectionBox.Items.Add(collection);
            }

            CollectionBox.SelectedIndex = 0;
        }

        private void ChooseSong_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = CollectionBox.SelectedItem;

            var songs = library.Songs.AsEnumerable();

            if (selectedItem is MoodCollection collection &&
    collection.Name != "Вся библиотека")
            {
                songs = songs.Where(song =>
                    collection.SongIds.Contains(song.Id));
            }

            var availableSongs = songs.ToList();

            if (availableSongs.Count == 0)
            {
                ResultText.Text = "В этой коллекции пока нет композиций.";
                return;
            }

            int index = Random.Shared.Next(availableSongs.Count);

            Song selectedSong = availableSongs[index];

            ResultText.Text =
                $"{selectedSong.Title}\n" +
                $"{selectedSong.Artist}\n\n" +
                $"Альбом: {selectedSong.Album}\n" +
                $"Жанр: {selectedSong.Genre}\n" +
                $"Оценка: {selectedSong.Rating}/10";
        }
    }
}

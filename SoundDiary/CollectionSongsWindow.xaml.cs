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
using System.Collections.ObjectModel;
using System.Linq;
using SoundDiary.Models;
using SoundDiary.Services;

namespace SoundDiary
{
    public partial class CollectionSongsWindow : BaseWindow
    {
        private readonly MusicLibrary library;
        private readonly MoodCollection collection;
        private readonly IDataStorage dataService;

        private readonly ObservableCollection<Song> collectionSongs = new();

        public CollectionSongsWindow(
            MusicLibrary library,
            MoodCollection collection,
            IDataStorage dataService)
        {
            InitializeComponent();

            this.library = library;
            this.collection = collection;
            this.dataService = dataService;

            CollectionTitle.Text = collection.Name;

            AvailableSongsBox.ItemsSource = library.Songs;
            CollectionSongsGrid.ItemsSource = collectionSongs;

            RefreshSongs();
        }

        private void RefreshSongs()
        {
            collectionSongs.Clear();

            foreach (Guid songId in collection.SongIds)
            {
                Song? song = library.Songs.FirstOrDefault(
                    s => s.Id == songId);

                if (song != null)
                {
                    collectionSongs.Add(song);
                }
            }
        }

        private void AddSong_Click(object sender, RoutedEventArgs e)
        {
            if (AvailableSongsBox.SelectedItem is not Song selectedSong)
            {
                ShowError("Выбери песню из списка.");
                return;
            }

            if (collection.SongIds.Contains(selectedSong.Id))
            {
                ShowError("Эта песня уже есть в коллекции.");
                return;
            }

            collection.SongIds.Add(selectedSong.Id);

            collectionSongs.Add(selectedSong);

            dataService.Save(library);
        }

        private void RemoveSong_Click(object sender, RoutedEventArgs e)
        {
            if (CollectionSongsGrid.SelectedItem is not Song selectedSong)
            {
                ShowError("Сначала выбери песню.");
                return;
            }

            collection.SongIds.Remove(selectedSong.Id);
            collectionSongs.Remove(selectedSong);

            dataService.Save(library);
        }
    }
}

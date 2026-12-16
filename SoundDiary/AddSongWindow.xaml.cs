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
using SoundDiary.Models;

namespace SoundDiary
{
    public partial class AddSongWindow : BaseWindow
    {
        private readonly Song? songToEdit;

        public Song? CreatedSong { get; private set; }

        //получ песн но не замен

        public AddSongWindow(Song? song = null)
        {
            InitializeComponent();

            songToEdit = song;

            if (songToEdit != null)
            {
                TitleBox.Text = songToEdit.Title;
                ArtistBox.Text = songToEdit.Artist;
                AlbumBox.Text = songToEdit.Album;
                GenreBox.Text = songToEdit.Genre;
                RatingBox.Text = songToEdit.Rating.ToString();
                NotesBox.Text = songToEdit.Notes;

                SaveButton.Content = "Сохранить изменения";
                Title = "Редактирование композиции";
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text) ||
                string.IsNullOrWhiteSpace(ArtistBox.Text))
            {
                ShowError("Укажи название и исполнителя.");
                return;
            }

            if (!int.TryParse(RatingBox.Text, out int rating) ||
                rating < 1 || rating > 10)
            {
                ShowError("Оценка должна быть от 1 до 10.");
                return;
            }

            CreatedSong = songToEdit ?? new Song();

            CreatedSong.Title = TitleBox.Text;
            CreatedSong.Artist = ArtistBox.Text;
            CreatedSong.Album = AlbumBox.Text;
            CreatedSong.Genre = GenreBox.Text;
            CreatedSong.Rating = rating;
            CreatedSong.Notes = NotesBox.Text;

            DialogResult = true;
        }
    }
}
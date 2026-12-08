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
    public partial class AddSongWindow : Window
    {
        public Song? CreatedSong { get; private set; }

        public AddSongWindow()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text) ||
                string.IsNullOrWhiteSpace(ArtistBox.Text))
            {
                MessageBox.Show("Укажи название и исполнителя.");
                return;
            }

            if (!int.TryParse(RatingBox.Text, out int rating) ||
                rating < 1 || rating > 10)
            {
                MessageBox.Show("Оценка должна быть от 1 до 10.");
                return;
            }

            CreatedSong = new Song
            {
                Title = TitleBox.Text,
                Artist = ArtistBox.Text,
                Album = AlbumBox.Text,
                Genre = GenreBox.Text,
                Rating = rating,
                Notes = NotesBox.Text
            };

            DialogResult = true;
        }
    }
}

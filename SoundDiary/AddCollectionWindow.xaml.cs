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
using SoundDiary.Models;

namespace SoundDiary
{
    public partial class AddCollectionWindow : Window
    {
        public MoodCollection? CreatedCollection { get; private set; }

        public AddCollectionWindow()
        {
            InitializeComponent();
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Укажи название коллекции.");
                return;
            }

            string mood = (MoodBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Другое";

            CreatedCollection = new MoodCollection
            {
                Name = NameBox.Text.Trim(),
                Mood = mood,
                Description = DescriptionBox.Text.Trim()
            };

            DialogResult = true;
        }
    }
}

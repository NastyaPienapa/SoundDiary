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
using SoundDiary.Services;

namespace SoundDiary
{
    public partial class CollectionsWindow : BaseWindow
    {
        private readonly MusicLibrary library;
        private readonly IDataStorage dataService;

        public CollectionsWindow(
            MusicLibrary library,
            IDataStorage dataService)
        {
            InitializeComponent();

            this.library = library;
            this.dataService = dataService;

            RefreshCollections();
        }

        private void OpenSongs_Click(object sender, RoutedEventArgs e)
        {
            if (CollectionsGrid.SelectedItem is not MoodCollection selectedCollection)
            {
                ShowError("Сначала выбери коллекцию.");
                return;
            }

            CollectionSongsWindow window = new CollectionSongsWindow(
                library,
                selectedCollection,
                dataService);

            window.Owner = this;
            window.ShowDialog();
        }


        private void RefreshCollections()
        {
            CollectionsGrid.ItemsSource = null;
            CollectionsGrid.ItemsSource = library.Collections;

            CollectionCountText.Text =
                $"Коллекций: {library.Collections.Count}";
        }

        private void AddCollection_Click(object sender, RoutedEventArgs e)
        {
            AddCollectionWindow window = new AddCollectionWindow();
            window.Owner = this;

            if (window.ShowDialog() == true &&
                window.CreatedCollection != null)
            {
                library.Collections.Add(window.CreatedCollection);

                dataService.Save(library);
                RefreshCollections();
            }
        }

        private void DeleteCollection_Click(object sender, RoutedEventArgs e)
        {
            if (CollectionsGrid.SelectedItem is MoodCollection selectedCollection)
            {
                if (ConfirmAction("Удалить выбранную коллекцию?"))
                {
                    library.Collections.Remove(selectedCollection);

                    dataService.Save(library);
                    RefreshCollections();
                }
            }
            else
            {
                ShowError("Сначала выбери коллекцию.");
            }
        }
    }
}

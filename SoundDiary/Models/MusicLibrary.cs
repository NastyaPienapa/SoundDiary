using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.ObjectModel;

namespace SoundDiary.Models
{
    public class MusicLibrary
    {
        public ObservableCollection<Song> Songs { get; set; } = new();

        public List<MoodCollection> Collections { get; set; } = new();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace SoundDiary.Models
{
    public class MusicLibrary
    {
        public List<Song> Songs { get; set; } = new();

        public List<MoodCollection> Collections { get; set; } = new();
    }
}

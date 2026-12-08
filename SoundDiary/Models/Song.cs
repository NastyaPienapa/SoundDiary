using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundDiary.Models
{
    public class Song
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Title { get; set; } = "";

        public string Artist { get; set; } = "";

        public string Album { get; set; } = "";

        public string Genre { get; set; } = "";

        public int Rating { get; set; }

        public string Notes { get; set; } = "";
    }
}

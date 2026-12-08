using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SoundDiary.Models
{
    public class MoodCollection
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public string Mood { get; set; } = "";

        public List<Guid> SongIds { get; set; } = new();
    }
}

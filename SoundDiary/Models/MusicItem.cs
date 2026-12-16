using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace SoundDiary.Models
{
    public abstract class MusicItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = "";

        public abstract string GetDescription();

        [JsonIgnore]
        [XmlIgnore]
        public string Description => GetDescription();
    }
}

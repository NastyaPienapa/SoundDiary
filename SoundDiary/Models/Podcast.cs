namespace SoundDiary.Models
{
    public class Podcast : MusicItem
    {
        public string Author { get; set; } = "";
        public string Category { get; set; } = "";
        public int EpisodeNumber { get; set; }
        public int DurationMinutes { get; set; }
        public string Notes { get; set; } = "";

        public override string GetDescription()
        {
            string episode = EpisodeNumber > 0 ? $", выпуск №{EpisodeNumber}" : "";
            return $"{Title} — {Author}{episode} ({Category})";
        }
    }
}

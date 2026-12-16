namespace SoundDiary.Models
{
    public class Song : MusicItem
    {
        public string Artist { get; set; } = "";
        public string Album { get; set; } = "";
        public string Genre { get; set; } = "";
        public int Rating { get; set; }
        public string Notes { get; set; } = "";

        public override string GetDescription()
        {
            return $"{Title} — {Artist} ({Genre})";
        }
    }
}

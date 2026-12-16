using System.IO;
using System.Text.Json;
using SoundDiary.Models;

namespace SoundDiary.Services
{
    public class JsonDataService : IDataStorage
    {
        private readonly string filePath;

        public JsonDataService(string filePath = "library.json")
        {
            this.filePath = Path.Combine(AppContext.BaseDirectory, filePath);
        }

        public void Save(MusicLibrary library)
        {
            string json = JsonSerializer.Serialize(
                library,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(filePath, json);
        }

        public MusicLibrary Load()
        {
            if (!File.Exists(filePath))
                return new MusicLibrary();

            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<MusicLibrary>(json)
                   ?? new MusicLibrary();
        }
    }
}

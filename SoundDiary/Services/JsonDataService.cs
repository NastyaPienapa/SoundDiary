using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Text.Json;
using SoundDiary.Models;

namespace SoundDiary.Services
{
    public class JsonDataService
    {
        private readonly string filePath = "library.json";

        public void Save(MusicLibrary library)
        {
            string json = JsonSerializer.Serialize(
                library,
                new JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(filePath, json);
        }

        public MusicLibrary Load()
        {
            if (!File.Exists(filePath))
            {
                return new MusicLibrary();
            }

            string json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<MusicLibrary>(json)
                   ?? new MusicLibrary();
        }
    }
}

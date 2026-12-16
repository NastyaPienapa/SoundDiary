using System.IO;
using System.Xml.Serialization;
using SoundDiary.Models;

namespace SoundDiary.Services
{
    public class XmlDataService : IDataStorage
    {
        private readonly string filePath;

        public XmlDataService(string filePath = "library.xml")
        {
            this.filePath = Path.Combine(AppContext.BaseDirectory, filePath);
        }

        public void Save(MusicLibrary library)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(MusicLibrary));

            using FileStream stream = new FileStream(filePath, FileMode.Create);
            serializer.Serialize(stream, library);
        }

        public MusicLibrary Load()
        {
            if (!File.Exists(filePath))
                return new MusicLibrary();

            XmlSerializer serializer = new XmlSerializer(typeof(MusicLibrary));

            using FileStream stream = new FileStream(filePath, FileMode.Open);
            return serializer.Deserialize(stream) as MusicLibrary
                   ?? new MusicLibrary();
        }
    }
}

namespace SoundDiary.Services
{
    // создаёт нужный объект хранения данных в зависимости от выбранного формата
    public static class StorageFactory
    {
        public static IDataStorage Create(string format)
        {
            if (format == "XML")
                return new XmlDataService();

            return new JsonDataService();
        }
    }
}

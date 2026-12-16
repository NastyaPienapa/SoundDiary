namespace SoundDiary.Services
{
    public static class StorageFactory
    {
        public static IDataStorage Create(string format)
        {
            return format.Equals("XML", System.StringComparison.OrdinalIgnoreCase)
                ? new XmlDataService()
                : new JsonDataService();
        }
    }
}

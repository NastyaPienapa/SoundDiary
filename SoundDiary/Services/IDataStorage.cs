using SoundDiary.Models;

namespace SoundDiary.Services
{
    //  для сервисов, которые сохраняют и загружают библиотеку
    public interface IDataStorage
    {
        void Save(MusicLibrary library);
        MusicLibrary Load();
    }
}

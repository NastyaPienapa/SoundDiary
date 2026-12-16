using SoundDiary.Models;

namespace SoundDiary.Services
{
    // Контракт для сервисов, которые сохраняют и загружают музыкальную библиотеку.
    public interface IDataStorage
    {
        void Save(MusicLibrary library);
        MusicLibrary Load();
    }
}

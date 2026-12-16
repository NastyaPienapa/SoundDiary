using System;

namespace SoundDiary.Models
{
    // Данные, передаваемые подписчикам событий музыкальной библиотеки.
    public sealed class SongEventArgs : EventArgs
    {
        public Song Song { get; }

        public SongEventArgs(Song song)
        {
            Song = song;
        }
    }
}

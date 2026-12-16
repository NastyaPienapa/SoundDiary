using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SoundDiary.Models
{
    public class MusicLibrary
    {
        public ObservableCollection<Song> Songs { get; set; } = new();

        public List<MoodCollection> Collections { get; set; } = new();

        // Собственные события модели: уведомляют интерфейс об изменениях библиотеки.
        public event EventHandler<SongEventArgs>? SongAdded;
        public event EventHandler<SongEventArgs>? SongRemoved;
        public event EventHandler<SongEventArgs>? SongUpdated;

        public void AddSong(Song song)
        {
            if (song == null)
                throw new ArgumentNullException(nameof(song));

            Songs.Add(song);
            OnSongAdded(song);
        }

        public bool RemoveSong(Song song)
        {
            if (!Songs.Remove(song))
                return false;

            OnSongRemoved(song);
            return true;
        }

        public void NotifySongUpdated(Song song)
        {
            if (song == null)
                throw new ArgumentNullException(nameof(song));

            OnSongUpdated(song);
        }

        protected virtual void OnSongAdded(Song song)
        {
            SongAdded?.Invoke(this, new SongEventArgs(song));
        }

        protected virtual void OnSongRemoved(Song song)
        {
            SongRemoved?.Invoke(this, new SongEventArgs(song));
        }

        protected virtual void OnSongUpdated(Song song)
        {
            SongUpdated?.Invoke(this, new SongEventArgs(song));
        }
    }
}

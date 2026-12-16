using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace SoundDiary.Models
{
    public class MusicLibrary
    {
        public ObservableCollection<Song> Songs { get; set; } = new();
        public ObservableCollection<Podcast> Podcasts { get; set; } = new();
        public List<MoodCollection> Collections { get; set; } = new();

        public event EventHandler<SongEventArgs>? SongAdded;
        public event EventHandler<SongEventArgs>? SongRemoved;
        public event EventHandler<SongEventArgs>? SongUpdated;
        public event EventHandler<PodcastEventArgs>? PodcastAdded;
        public event EventHandler<PodcastEventArgs>? PodcastRemoved;
        public event EventHandler<PodcastEventArgs>? PodcastUpdated;

       
        public IEnumerable<MusicItem> GetAllItems()
        {
            return Songs.Cast<MusicItem>().Concat(Podcasts);
        }

        public void AddSong(Song song)
        {
            if (song == null) throw new ArgumentNullException(nameof(song));
            Songs.Add(song);
            SongAdded?.Invoke(this, new SongEventArgs(song));
        }

        public bool RemoveSong(Song song)
        {
            if (!Songs.Remove(song)) return false;
            SongRemoved?.Invoke(this, new SongEventArgs(song));
            return true;
        }

        public void NotifySongUpdated(Song song)
        {
            if (song == null) throw new ArgumentNullException(nameof(song));
            SongUpdated?.Invoke(this, new SongEventArgs(song));
        }

        public void AddPodcast(Podcast podcast)
        {
            if (podcast == null) throw new ArgumentNullException(nameof(podcast));
            Podcasts.Add(podcast);
            PodcastAdded?.Invoke(this, new PodcastEventArgs(podcast));
        }

        public bool RemovePodcast(Podcast podcast)
        {
            if (!Podcasts.Remove(podcast)) return false;
            PodcastRemoved?.Invoke(this, new PodcastEventArgs(podcast));
            return true;
        }

        public void NotifyPodcastUpdated(Podcast podcast)
        {
            if (podcast == null) throw new ArgumentNullException(nameof(podcast));
            PodcastUpdated?.Invoke(this, new PodcastEventArgs(podcast));
        }
    }
}

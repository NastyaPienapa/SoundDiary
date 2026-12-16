using System;

namespace SoundDiary.Models
{
    public sealed class PodcastEventArgs : EventArgs
    {
        public Podcast Podcast { get; }

        public PodcastEventArgs(Podcast podcast)
        {
            Podcast = podcast;
        }
    }
}

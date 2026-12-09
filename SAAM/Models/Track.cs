namespace SAAM.Models
{
    public class Track
    {
        public int Id {  get; set; }
        public int AlbumId { get; set; }
        public string SpotifyId { get; set; } = string.Empty;
        public Album? Album { get; set; }
        public int TrackNumber { get; set; }
        public int DurationSeconds { get; set; }
        public double AverageRating { get; set; } = 0.0;
        public string Title { get; set; }

        public List<TrackReview> TrackReviews { get; set; } = new List<TrackReview>();

        public Track(int albumId, string spotifyId, int trackNumber, int durationSeconds, string title) 
        {
            AlbumId = albumId;
            SpotifyId = spotifyId;
            TrackNumber = trackNumber;
            DurationSeconds = durationSeconds;
            Title = title;
        }
  
    }
}

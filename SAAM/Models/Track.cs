namespace SAAM.Models
{
    public class Track
    {
        public int Id {  get; set; }
        public int AlbumId { get; set; }
        public int TrackNumber { get; set; }
        public int DurationSeconds { get; set; }
        public int RatingCount { get; set; } = 0;
        public double AverageRating { get; set; } = 0.0;
        public string? Title { get; set; }

        public Track(int id, int albumId, int trackNumber, int durationSeconds, string title) 
        {
            Id = id;
            AlbumId = albumId;
            TrackNumber = trackNumber;
            DurationSeconds = durationSeconds;
            Title = title;
        }

        public Track() { }

        // TODO: tratamento de erros.
        public void UpdateAverageRating(double newRating)
        {
            RatingCount++;
            AverageRating = (AverageRating + newRating)/RatingCount;
        }
    }
}

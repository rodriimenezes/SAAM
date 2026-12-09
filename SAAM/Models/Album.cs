namespace SAAM.Models
{
    public class Album
    {
        public int Id { get; set; }
        public int TotalTracks { get; set; }
        public double AverageRating { get; set; } = 0.0;
        public string Name { get; set; } = string.Empty;
        public string SpotifyId { get; set; } = string.Empty;
        public string ReleaseDate { get; set; } = string.Empty;
        public string? CoverUrl { get; set; }
        public string? SpotifyUrl { get; set; }
        public string Artists { get; set; } = string.Empty;

        public List<Track> Tracks { get; set; } = new List<Track>();
        public List<AlbumReview> AlbumReviews { get; set; } = new List<AlbumReview>();

        public Album() { }

        public Album(
            string name,
            string spotifyId,
            int totalTracks,
            string releaseDate,
            string? coverUrl,
            string? spotifyUrl,
            string artists
            )
        {
            Name = name;
            SpotifyId = spotifyId;
            TotalTracks = totalTracks;
            ReleaseDate = releaseDate;
            CoverUrl = coverUrl;
            SpotifyUrl = spotifyUrl;
            Artists = artists;
        }
    }
}
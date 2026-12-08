namespace SAAM.Models
{
    public class Album
    {
        public string Id { get; set; }
        
        public double AverageRating { get; set; } = 0.0;

        public List<Track> Tracks { get; set; } = new List<Track>();
        public List<AlbumReview> AlbumReviews { get; set; } = new List<AlbumReview>();


        public Album(string id) 
        { 
            Id = id;
        }

        public void UpdateAverageRating()
        {
            if (AlbumReviews.Any())
            {
                foreach(var rating in AlbumReviews)
                {
                    AverageRating += rating.Rating;
                }
                AverageRating /= AlbumReviews.Count;
            }
        }
    }
}

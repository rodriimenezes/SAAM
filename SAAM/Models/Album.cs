namespace SAAM.Models
{
    public class Album
    {
        public string Id { get; set; }
        
        public double AverageRating { get; set; } = 0.0;

        public List<AlbumReview> Ratings { get; set; } = new List<AlbumReview>();


        public Album(string id) 
        { 
            Id = id;
        }

        public void UpdateAverageRating()
        {
            if (Ratings.Any())
            {
                foreach(var rating in Ratings)
                {
                    AverageRating += rating.Rating;
                }
                AverageRating /= Ratings.Count;
            }
        }
    }
}

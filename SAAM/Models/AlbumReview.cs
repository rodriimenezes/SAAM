namespace SAAM.Models
{
    public class AlbumReview
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public int AlbumId { get; set; }
        public Album? Album { get; set; }
        public double Rating { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime ReviewDate { get; set; } = DateTime.Now;

        public AlbumReview(int id, int userId, int albumId, double rating, string? description)
        {
            Id = id;
            UserId = userId;
            AlbumId = albumId;
            Rating = rating;

            if (description != null)
            {
                Description = description;
            }

        }
    }
}

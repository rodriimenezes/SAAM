namespace SAAM.Models
{
    public class AlbumReview
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public int AlbumId { get; set; }
        public Album? Album { get; set; }
        public double Rating { get; set; } = 0.0;
        public string Description { get; set; } = string.Empty;
        public DateTime ReviewDate { get; set; } = DateTime.Now;

        public AlbumReview()
        {

        }

        public AlbumReview(int userId, int albumId)
        {
            UserId = userId;
            AlbumId = albumId;
        }
    }
}

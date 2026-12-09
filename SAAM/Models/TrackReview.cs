namespace SAAM.Models
{
    public class TrackReview
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        public int TrackId { get; set; }
        public Track? Track { get; set; }
        public double Rating { get; set; } = 0.0;
        public DateTime ReviewDate { get; set; } = DateTime.Now;

        public TrackReview()
        {

        }

        public TrackReview(int userId, int trackId)
        {
            UserId = userId;
            TrackId = trackId;
        }
    }
}

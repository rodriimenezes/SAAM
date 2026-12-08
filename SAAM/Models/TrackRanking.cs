namespace SAAM.Models
{
    public class TrackRanking
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TrackId { get; set; }
        public double Rating { get; set; }
        public DateTime ReviewDate { get; set; } = DateTime.Now;

        public TrackRanking(int id, int userId, int trackId, double rating)
        {
            Id = id;
            UserId = userId;
            TrackId = trackId;
            Rating = rating;
        }

        // TODO: tratar os erros.
        public void UpdateRating(double newRating)
        {
            Rating = newRating;
            ReviewDate = DateTime.Now;
        }
    }
}

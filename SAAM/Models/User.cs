namespace SAAM.Models
{
    public class User
    {
        public int Id {  get; set; }
        public string Username { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string ProfilePicturePath { get; set; }
        public string Biography { get; set; }
        public DateTime RegisterDate { get; set; } = DateTime.Now;

        public List<TrackReview> TrackReviews { get; set; } = new List<TrackReview>();
        public List<AlbumReview> AlbumReviews { get; set; } = new List<AlbumReview>();

        public User(int id, string username, string displayName, string email, string profilePicturePath, string biography)
        {
            Id = id;
            Username = username;
            DisplayName = displayName;
            Email = email;
            ProfilePicturePath = profilePicturePath;
            Biography = biography;
        }

        // TODO: implementar as lógicas
        public void UpdateDisplayName() { }
        public void UpdateBiography() { }
        public void UpdateProfilePicture() { }
    }
}

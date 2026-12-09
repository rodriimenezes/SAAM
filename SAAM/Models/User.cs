using System.ComponentModel.DataAnnotations;

namespace SAAM.Models
{
    public class User
    {
        public int Id {  get; set; }

        [Required(ErrorMessage = "O nome de usuário é obrigatório.")]
        [MinLength(3, ErrorMessage = "O nome de usuário deve ter pelo menos 3 caracteres.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress(ErrorMessage = "O email não é válido.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
        public string Password { get; set; }

        public string DisplayName { get; set; } = string.Empty;
        public string ProfilePicturePath { get; set; } = string.Empty;
        public string Biography { get; set; } = string.Empty;
        public DateTime RegisterDate { get; set; } = DateTime.Now;

        public List<TrackReview> TrackReviews { get; set; } = new List<TrackReview>();
        public List<AlbumReview> AlbumReviews { get; set; } = new List<AlbumReview>();

        public User(string username, string email, string password) { 
            Username = username;
            Email = email;
            Password = password;
        }

        public User() { }

        // TODO: implementar as lógicas
        public void UpdateDisplayName() { }
        public void UpdateBiography() { }
        public void UpdateProfilePicture() { }
    }
}

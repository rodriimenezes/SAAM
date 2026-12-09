using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SAAM.Data;
using SAAM.Models;

namespace SAAM.Pages.Account
{
    public class ProfileModel : PageModel
    {
        private readonly SAAMContext _context;

        public ProfileModel(SAAMContext context)
        {
            _context = context;
        }

        public User ProfileUser { get; set; } = null!;
        public List<AlbumReview> AlbumReviews { get; set; } = [];
        public int TotalTracksReviewed { get; set; }
        public double AverageGivenRating { get; set; }
        public bool IsOwnProfile { get; set; }

        public async Task<IActionResult> OnGetAsync(string? username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                if (User.Identity?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(User.Identity.Name))
                {
                    return RedirectToPage("/Account/Profile", new { username = User.Identity.Name });
                }

                return RedirectToPage("/Index");
            }

            var cleanUsername = username.Trim();

            var user = await _context.Users
                .AsNoTracking()
                .Include(u => u.AlbumReviews)
                    .ThenInclude(r => r.Album)
                .Include(u => u.TrackReviews)
                .FirstOrDefaultAsync(u => u.Username == cleanUsername);

            if (user == null)
            {
                return NotFound();
            }

            ProfileUser = user;
            AlbumReviews = user.AlbumReviews
                .OrderByDescending(r => r.Id)
                .ToList();

            TotalTracksReviewed = user.TrackReviews.Count;
            AverageGivenRating = AlbumReviews.Any()
                ? Math.Round(AlbumReviews.Average(r => r.Rating), 1)
                : 0.0;

            IsOwnProfile = User.Identity?.IsAuthenticated == true
                && string.Equals(User.Identity.Name, user.Username, StringComparison.OrdinalIgnoreCase);

            return Page();
        }
    }
}
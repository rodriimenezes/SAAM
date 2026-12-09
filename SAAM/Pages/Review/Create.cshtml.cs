using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SAAM.Data;
using SAAM.Models;
using SpotifyAPI.Web;
using System.Security.Claims;

namespace SAAM.Pages.Review
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly SAAMContext _context;
        private readonly ISpotifyClient _spotifyClient;

        public CreateModel(SAAMContext context, ISpotifyClient spotifyClient)
        {
            _context = context;
            _spotifyClient = spotifyClient;
        }

        public Models.Album? Album { get; set; }

        [BindProperty]
        public AlbumReview AlbumReview { get; set; } = null!;

        [BindProperty]
        public List<TrackReview> TrackReviews { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(string? spotifyId)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId))
            {
                return RedirectToPage("/Account/Login");
            }

            if (string.IsNullOrWhiteSpace(spotifyId))
            {
                return RedirectToPage("/Search");
            }

            Album = await _context.Albums
                .Include(a => a.Tracks.OrderBy(t => t.TrackNumber))
                .FirstOrDefaultAsync(a => a.SpotifyId == spotifyId);

            if (Album == null)
            {
                try
                {
                    var spotifyAlbum = await _spotifyClient.Albums.Get(spotifyId);
                    Album = new Models.Album(
                        name: spotifyAlbum.Name,
                        spotifyId: spotifyId,
                        totalTracks: spotifyAlbum.TotalTracks,
                        releaseDate: spotifyAlbum.ReleaseDate,
                        coverUrl: spotifyAlbum.Images.FirstOrDefault()?.Url,
                        spotifyUrl: spotifyAlbum.ExternalUrls.GetValueOrDefault("spotify"),
                        artists: string.Join(", ", spotifyAlbum.Artists.Select(a => a.Name))
                    );

                    var spotifyTracks = await _spotifyClient.PaginateAll(spotifyAlbum.Tracks);
                    foreach (var spotifyTrack in spotifyTracks)
                    {
                        var track = new Track(Album.Id, spotifyTrack.Id, spotifyTrack.TrackNumber, spotifyTrack.DurationMs / 1000, spotifyTrack.Name);
                        Album.Tracks.Add(track);
                    }

                    _context.Albums.Add(Album);
                    await _context.SaveChangesAsync();
                }
                catch (APIException)
                {
                    return NotFound();
                }
            }
            else if (!Album.Tracks.Any())
            {
                var spotifyTracks = await _spotifyClient.PaginateAll(
                    await _spotifyClient.Albums.GetTracks(spotifyId));

                foreach (var spotifyTrack in spotifyTracks)
                {
                    var track = new Track(Album.Id, spotifyTrack.Id, spotifyTrack.TrackNumber, spotifyTrack.DurationMs / 1000, spotifyTrack.Name);
                    Album.Tracks.Add(track);
                }

                await _context.SaveChangesAsync();
            }

            foreach (var track in Album.Tracks.OrderBy(t => t.TrackNumber))
            {
                TrackReviews.Add(new TrackReview(userId, track.Id));
            }

            AlbumReview = new AlbumReview(userId, Album.Id);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string spotifyId)
        {
            if (!ModelState.IsValid)
            {
                Album = await _context.Albums
                    .Include(a => a.Tracks.OrderBy(t => t.TrackNumber))
                    .FirstOrDefaultAsync(a => a.SpotifyId == spotifyId);

                return Page();
            }

            double averageRating = 0.0;

            foreach (var trackReview in TrackReviews)
            {
                averageRating += trackReview.Rating;
                _context.TrackRankings.Add(trackReview);
            }

            if (TrackReviews.Count > 0)
            {
                averageRating /= TrackReviews.Count;
            }

            AlbumReview.Rating = Math.Round(averageRating, 1);
            _context.AlbumReviews.Add(AlbumReview);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Album/Index", new { id = spotifyId });
        }
    }
}
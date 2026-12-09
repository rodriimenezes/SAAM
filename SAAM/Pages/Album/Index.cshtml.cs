using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SAAM.Data;
using SpotifyAPI.Web;

namespace SAAM.Pages.Album
{
    public class IndexModel : PageModel
    {
        private readonly SAAMContext _context;
        private readonly ISpotifyClient _spotifyClient;

        public IndexModel(SAAMContext context, ISpotifyClient spotifyClient)
        {
            _context = context;
            _spotifyClient = spotifyClient;
        }

        public FullAlbum? SpotifyAlbum { get; set; }
        public Models.Album? DbAlbum { get; set; }
        public IList<SimpleTrack> Tracks { get; set; } = [];
        public Image? AlbumCover { get; set; }

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return RedirectToPage("/Search");
            }

            DbAlbum = await _context.Albums
                .Include(a => a.Tracks)
                .Include(a => a.AlbumReviews)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(a => a.SpotifyId == id);

            if (DbAlbum == null)
            {
                try
                {
                    SpotifyAlbum = await _spotifyClient.Albums.Get(id);
                    Tracks = await _spotifyClient.PaginateAll(SpotifyAlbum.Tracks);
                    AlbumCover = SpotifyAlbum.Images.FirstOrDefault();
                }
                catch (APIException)
                {
                    return NotFound();
                }
            }
            else
            {
                if (NeedsMetadataUpdate(DbAlbum))
                {
                    await SyncWithSpotifyAsync(DbAlbum);
                }

                if (UpdateAverageRating(DbAlbum))
                {
                    await _context.SaveChangesAsync();
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostSyncAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return RedirectToPage("/Search");
            }

            var album = await _context.Albums
                .Include(a => a.Tracks)
                .Include(a => a.AlbumReviews)
                .FirstOrDefaultAsync(a => a.SpotifyId == id);

            if (album != null)
            {
                await SyncWithSpotifyAsync(album);
                UpdateAverageRating(album);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { id });
        }

        private static bool UpdateAverageRating(Models.Album album)
        {
            double newAverage = album.AlbumReviews.Any()
                ? Math.Round(album.AlbumReviews.Average(r => r.Rating), 1)
                : 0.0;

            if (Math.Abs(album.AverageRating - newAverage) > 0.001)
            {
                album.AverageRating = newAverage;
                return true;
            }

            return false;
        }

        private static bool NeedsMetadataUpdate(Models.Album album)
        {
            return string.IsNullOrWhiteSpace(album.Artists)
                || string.IsNullOrWhiteSpace(album.ReleaseDate)
                || string.IsNullOrWhiteSpace(album.CoverUrl)
                || string.IsNullOrWhiteSpace(album.SpotifyUrl)
                || album.TotalTracks == 0;
        }

        private async Task SyncWithSpotifyAsync(Models.Album album)
        {
            try
            {
                var spotifyAlbum = await _spotifyClient.Albums.Get(album.SpotifyId);

                album.Name = spotifyAlbum.Name;
                album.TotalTracks = spotifyAlbum.TotalTracks;
                album.ReleaseDate = spotifyAlbum.ReleaseDate;
                album.CoverUrl = spotifyAlbum.Images.FirstOrDefault()?.Url;
                album.SpotifyUrl = spotifyAlbum.ExternalUrls.GetValueOrDefault("spotify");
                album.Artists = string.Join(", ", spotifyAlbum.Artists.Select(a => a.Name));

                if (!album.Tracks.Any())
                {
                    var spotifyTracks = await _spotifyClient.PaginateAll(spotifyAlbum.Tracks);
                    foreach (var spotifyTrack in spotifyTracks)
                    {
                        album.Tracks.Add(new Models.Track(
                            album.Id,
                            spotifyTrack.Id,
                            spotifyTrack.TrackNumber,
                            spotifyTrack.DurationMs / 1000,
                            spotifyTrack.Name));
                    }
                }

                await _context.SaveChangesAsync();
            }
            catch (APIException)
            {
            }
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SpotifyAPI.Web;

namespace SAAM.Pages.Album
{
    public class IndexModel : PageModel
    {
        private readonly ISpotifyClient _spotifyClient;

        public IndexModel(ISpotifyClient spotifyClient)
        {
            _spotifyClient = spotifyClient;
        }

        public FullAlbum? Album { get; set; }
        public IList<SimpleTrack> Tracks { get; set; } = [];
        public Image? AlbumCover { get; set; }

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return RedirectToPage("/Search");
            }

            try
            {
                Album = await _spotifyClient.Albums.Get(id);

                Tracks = await _spotifyClient.PaginateAll(Album.Tracks);
                
                AlbumCover = Album.Images.FirstOrDefault();

                return Page();
            }
            catch (APIException)
            {
                return NotFound();
            }
        }
    }
}

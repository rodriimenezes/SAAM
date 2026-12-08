using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SpotifyAPI.Web;

namespace SAAM.Pages
{
    public class ResultsModel : PageModel
    {
        private readonly ISpotifyClient SpotifyClient;

        public ResultsModel(ISpotifyClient spotifyClient)
        {
            SpotifyClient = spotifyClient;
        }

        public List<SimpleAlbum>? SearchResults { get; set; } = new List<SimpleAlbum>();


        public async Task<IActionResult> OnGetAsync(string searchTerm)
        {
            var request = new SearchRequest(SearchRequest.Types.Album, searchTerm)
            {
                Limit = 10
            };

            var response = await SpotifyClient.Search.Item(request);
            SearchResults = response.Albums.Items ?? new List<SimpleAlbum>();
            return Page();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SAAM.Pages
{
    public class SearchModel : PageModel
    {
        [BindProperty]
        public string? SearchTerm { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if(!ModelState.IsValid || string.IsNullOrWhiteSpace(SearchTerm))
            {
                TempData["Error"] = "Digite um termo de busca válido";
                return Page();
            }

            return RedirectToPage("/Results", new { searchTerm = SearchTerm });
        }
    }
}

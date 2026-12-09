using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SAAM.Data;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace SAAM.Pages.Account
{
    public class LoginModel : PageModel
    {

        private readonly SAAMContext _context;

        public LoginModel(SAAMContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Required(ErrorMessage = "Informe o usuário.")]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Informe a senha.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == Username);

            if (user == null)
            {
                TempData["ErrorMessage"] = "Usuário não encontrado.";
                return Page();
            }

            if (user.Password != Password)
            {
                TempData["ErrorMessage"] = "Senha inválida.";
                return Page();
            }

            var claims = new List<Claim> 
            { 
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, "User")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToPage("/Index");
        }
    }
}

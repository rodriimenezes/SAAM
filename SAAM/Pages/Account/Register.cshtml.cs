using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SAAM.Data;
using SAAM.Models;

namespace SAAM.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SAAMContext _context;

        public RegisterModel(SAAMContext context)
        {
            _context = context;
        }

        [BindProperty]
        public User NewUser { get; set; } = new User();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {

                if (string.IsNullOrWhiteSpace(NewUser.Username) || 
                    string.IsNullOrWhiteSpace(NewUser.Email) || 
                    string.IsNullOrWhiteSpace(NewUser.Password))
                {
                    TempData["ErrorMessage"] = "Todos os campos são obrigatórios.";
                    return Page();
                }

                var existingUser = await _context
                    .Users.FirstOrDefaultAsync(u => u.Username == NewUser.Username || u.Email == NewUser.Email);
                if (existingUser != null)
                {
                    TempData["ErrorMessage"] = "Username ou email já existem.";
                    return Page();
                }

                _context.Users.Add(NewUser);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Registro realizado com sucesso! Faça login para continuar.";
                return RedirectToPage("/Account/Login");
            }
            return Page();
        }
    }
}

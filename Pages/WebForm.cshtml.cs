using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using SafeVault.Data;
using SafeVault.Models;
using SafeVault.Utilities;

namespace SafeVault.Pages
{
    [Authorize]
    public class WebFormModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public WebFormModel(ApplicationDbContext context)
        {
            _context = context;
        }
        [BindProperty]
        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // 🔒 SANITIZACIÓN DE ENTRADAS: Eliminar caracteres maliciosos
            var sanitizedUsername = InputSanitizer.SanitizeInput(Username);
            var sanitizedEmail = InputSanitizer.SanitizeInput(Email);

            // 🔒 VALIDACIÓN ADICIONAL: Verificar formatos seguros
            if (!InputSanitizer.IsValidUsername(sanitizedUsername))
            {
                ModelState.AddModelError("Username", "Username contains invalid characters. Only letters, numbers, hyphens and underscores allowed.");
                return Page();
            }

            if (!InputSanitizer.IsValidEmail(sanitizedEmail))
            {
                ModelState.AddModelError("Email", "Invalid email format.");
                return Page();
            }

            // 🔒 CONSULTA PARAMETRIZADA: Entity Framework Core automáticamente usa consultas parametrizadas
            // Esto previene SQL Injection al separar el código SQL de los datos
            var user = new User
            {
                Username = sanitizedUsername,
                Email = sanitizedEmail
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = $"User {sanitizedUsername} registered successfully with ID: {user.UserID}!";
            
            return RedirectToPage("./Index");
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SafeVault.Services;
using SafeVault.Utilities;
using System.ComponentModel.DataAnnotations;

namespace SafeVault.Pages
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly IAuthService _authService;

        public RegisterModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Username is required")]
            [StringLength(100, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 100 characters")]
            [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Username can only contain letters, numbers and underscores")]
            public string Username { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email address is required")]
            [EmailAddress(ErrorMessage = "Invalid email address")]
            [StringLength(100, ErrorMessage = "Email address cannot exceed 100 characters")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Password is required")]
            [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long")]
            [RegularExpression(@"^(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "Password must contain at least one uppercase letter and one number")]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "You must confirm your password")]
            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessage = "Passwords do not match")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Sanitizar las entradas del usuario
            string sanitizedUsername = InputSanitizer.SanitizeForSql(Input.Username);
            string sanitizedEmail = InputSanitizer.SanitizeForSql(Input.Email);

            // Intentar registrar al usuario
            var user = await _authService.RegisterAsync(sanitizedUsername, sanitizedEmail, Input.Password);

            if (user == null)
            {
                // Verificar si es el usuario o el email el que ya existe
                if (await _authService.UserExistsAsync(sanitizedUsername))
                {
                    ErrorMessage = "Username is already taken. Please choose another one.";
                }
                else if (await _authService.EmailExistsAsync(sanitizedEmail))
                {
                    ErrorMessage = "Email address is already registered. Please use another one.";
                }
                else
                {
                    ErrorMessage = "An error occurred while creating your account. Please try again.";
                }
                return Page();
            }

            // Registro exitoso
            SuccessMessage = "Account created successfully! You can now sign in.";
            
            // Limpiar el formulario
            ModelState.Clear();
            Input = new InputModel();
            
            return Page();
        }
    }
}

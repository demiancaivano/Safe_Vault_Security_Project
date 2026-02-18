using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using SafeVault.Services;
using SafeVault.Utilities;

namespace SafeVault.Pages
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly IAuthService _authService;
        private readonly IJwtService _jwtService;
        private readonly ISecurityLogger _securityLogger;

        public LoginModel(IAuthService authService, IJwtService jwtService, ISecurityLogger securityLogger)
        {
            _authService = authService;
            _jwtService = jwtService;
            _securityLogger = securityLogger;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        public string? ErrorMessage { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Username is required")]
            [StringLength(100, ErrorMessage = "Username cannot exceed 100 characters")]
            public string Username { get; set; } = string.Empty;

            [Required(ErrorMessage = "Password is required")]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;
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

            // Sanitizar la entrada del usuario
            string sanitizedUsername = InputSanitizer.SanitizeForSql(Input.Username);

            // Intentar autenticar al usuario
            var user = await _authService.LoginAsync(sanitizedUsername, Input.Password);

            if (user == null)
            {
                await _securityLogger.LogLoginAttemptAsync(sanitizedUsername, false, "Invalid credentials");
                ErrorMessage = "Incorrect username or password.";
                return Page();
            }

            // Log successful login
            await _securityLogger.LogLoginAttemptAsync(user.Username, true);

            // Generar JWT access token
            var accessToken = _jwtService.GenerateAccessToken(user);

            // Generar refresh token
            var refreshToken = _jwtService.GenerateRefreshToken();
            await _jwtService.SaveRefreshTokenAsync(user.UserID, refreshToken);

            // Guardar tokens en cookies seguras
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddMinutes(15)
            };

            Response.Cookies.Append("access_token", accessToken, cookieOptions);

            var refreshCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            };

            Response.Cookies.Append("refresh_token", refreshToken.Token, refreshCookieOptions);

            // Almacenar información básica en sesión para compatibilidad
            HttpContext.Session.SetInt32("UserId", user.UserID);
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role);

            // Redirigir según el rol
            if (user.Role == "admin")
            {
                return RedirectToPage("/Admin/Dashboard");
            }

            // Redirigir a la página principal
            return RedirectToPage("/Index");
        }
    }
}

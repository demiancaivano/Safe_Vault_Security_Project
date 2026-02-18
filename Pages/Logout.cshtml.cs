using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SafeVault.Services;

namespace SafeVault.Pages
{
    public class LogoutModel : PageModel
    {
        private readonly IJwtService _jwtService;
        private readonly ISecurityLogger _securityLogger;

        public LogoutModel(IJwtService jwtService, ISecurityLogger securityLogger)
        {
            _jwtService = jwtService;
            _securityLogger = securityLogger;
        }

        public async Task<IActionResult> OnGet()
        {
            // Obtener el nombre de usuario de la sesión antes de limpiar
            var username = HttpContext.Session.GetString("Username") ?? "Unknown";

            // Revocar refresh token si existe
            if (Request.Cookies.TryGetValue("refresh_token", out var refreshToken))
            {
                await _jwtService.RevokeRefreshTokenAsync(refreshToken);
            }

            // Log logout
            await _securityLogger.LogLogoutAsync(username);

            // Limpiar cookies
            Response.Cookies.Delete("access_token");
            Response.Cookies.Delete("refresh_token");
            
            // Limpiar la sesión
            HttpContext.Session.Clear();
            
            return RedirectToPage("/Login");
        }
    }
}

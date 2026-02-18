using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SafeVault.Services;
using SafeVault.Data;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace SafeVault.Pages
{
    [AllowAnonymous]
    public class RefreshTokenModel : PageModel
    {
        private readonly IJwtService _jwtService;
        private readonly ISecurityLogger _securityLogger;
        private readonly ILogger<RefreshTokenModel> _logger;
        private readonly ApplicationDbContext _context;

        public RefreshTokenModel(
            IJwtService jwtService,
            ISecurityLogger securityLogger,
            ILogger<RefreshTokenModel> logger,
            ApplicationDbContext context)
        {
            _jwtService = jwtService;
            _securityLogger = securityLogger;
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                // Obtener el refresh token de las cookies
                if (!Request.Cookies.TryGetValue("refresh_token", out var refreshToken) || string.IsNullOrEmpty(refreshToken))
                {
                    HttpContext.Response.ContentType = "application/json";
                    return Content(JsonSerializer.Serialize(new { error = "Refresh token not found" }));
                }

                // Obtener el access token actual para extraer el UserId
                if (!Request.Cookies.TryGetValue("access_token", out var accessToken) || string.IsNullOrEmpty(accessToken))
                {
                    HttpContext.Response.ContentType = "application/json";
                    return Content(JsonSerializer.Serialize(new { error = "Access token not found" }));
                }

                // Extraer principal del access token (puede estar expirado)
                ClaimsPrincipal principal;
                try
                {
                    principal = _jwtService.GetPrincipalFromExpiredToken(accessToken);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Invalid access token during refresh: {Message}", ex.Message);
                    HttpContext.Response.ContentType = "application/json";
                    HttpContext.Response.StatusCode = 401;
                    return Content(JsonSerializer.Serialize(new { error = "Invalid access token" }));
                }

                var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    HttpContext.Response.ContentType = "application/json";
                    HttpContext.Response.StatusCode = 401;
                    return Content(JsonSerializer.Serialize(new { error = "Invalid token claims" }));
                }

                var username = principal.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown";

                // Validar el refresh token en la base de datos
                var storedRefreshToken = await _jwtService.GetValidRefreshTokenAsync(userId, refreshToken);
                if (storedRefreshToken == null)
                {
                    await _securityLogger.LogLoginAttemptAsync(username, false, "Invalid or expired refresh token");
                    HttpContext.Response.ContentType = "application/json";
                    HttpContext.Response.StatusCode = 401;
                    return Content(JsonSerializer.Serialize(new { error = "Invalid or expired refresh token" }));
                }

                // Recuperar el usuario completo de la base de datos
                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserID == userId);
                if (user == null)
                {
                    _logger.LogWarning("User {UserId} not found during token refresh", userId);
                    HttpContext.Response.ContentType = "application/json";
                    HttpContext.Response.StatusCode = 401;
                    return Content(JsonSerializer.Serialize(new { error = "User not found" }));
                }

                // Log de acceso
                await _securityLogger.LogAccessAsync(username, "TokenRefresh", "New access token issued");

                // Generar nuevo access token
                var newAccessToken = _jwtService.GenerateAccessToken(user);

                // Guardar el nuevo access token en cookie
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTimeOffset.UtcNow.AddMinutes(15)
                };

                Response.Cookies.Append("access_token", newAccessToken, cookieOptions);

                // Retornar el nuevo token en la respuesta
                HttpContext.Response.ContentType = "application/json";
                return Content(JsonSerializer.Serialize(new
                {
                    accessToken = newAccessToken,
                    expiresIn = 15 * 60 // en segundos
                }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during token refresh");
                HttpContext.Response.ContentType = "application/json";
                return StatusCode(500, JsonSerializer.Serialize(new { error = "Internal server error" }));
            }
        }
    }
}

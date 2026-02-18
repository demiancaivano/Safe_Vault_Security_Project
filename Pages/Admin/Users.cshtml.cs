using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SafeVault.Data;
using SafeVault.Models;
using Microsoft.EntityFrameworkCore;

namespace SafeVault.Pages.Admin
{
    [Authorize(Policy = "RequireAdminRole")]
    public class UsersModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public UsersModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<User> Users { get; set; } = new List<User>();
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            Users = await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            
            if (user == null)
            {
                ErrorMessage = "User not found.";
                return RedirectToPage();
            }

            // No permitir que se elimine a sí mismo
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId == userId.ToString())
            {
                ErrorMessage = "You cannot delete your own account.";
                return RedirectToPage();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            SuccessMessage = $"User {user.Username} deleted successfully.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostToggleRoleAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            
            if (user == null)
            {
                ErrorMessage = "User not found.";
                return RedirectToPage();
            }

            // Cambiar rol
            user.Role = user.Role == "admin" ? "user" : "admin";
            await _context.SaveChangesAsync();

            SuccessMessage = $"Role of {user.Username} changed to {user.Role}.";
            return RedirectToPage();
        }
    }
}

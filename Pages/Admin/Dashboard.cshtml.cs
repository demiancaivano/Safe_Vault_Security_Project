using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SafeVault.Data;
using Microsoft.EntityFrameworkCore;

namespace SafeVault.Pages.Admin
{
    [Authorize(Policy = "RequireAdminRole")]
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DashboardModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public int TotalUsers { get; set; }
        public int AdminUsers { get; set; }
        public int RegularUsers { get; set; }
        public List<UserInfo> RecentUsers { get; set; } = new List<UserInfo>();

        public async Task OnGetAsync()
        {
            TotalUsers = await _context.Users.CountAsync();
            AdminUsers = await _context.Users.CountAsync(u => u.Role == "admin");
            RegularUsers = await _context.Users.CountAsync(u => u.Role == "user");
            
            RecentUsers = await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .Take(10)
                .Select(u => new UserInfo
                {
                    UserID = u.UserID,
                    Username = u.Username,
                    Email = u.Email,
                    Role = u.Role,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();
        }

        public class UserInfo
        {
            public int UserID { get; set; }
            public string Username { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; }
        }
    }
}

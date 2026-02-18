using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SafeVault.Pages.Admin
{
    [Authorize(Policy = "RequireAdminRole")]
    public class SettingsModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SafeVault.Models;

namespace SafeVault.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public int TotalUsers { get; private set; }
        public int TotalAdmins { get; private set; }
        public int TotalUsersRole { get; private set; }
        public int TotalGuests { get; private set; }

        public IndexModel(UserManager<ApplicationUser> userManager,
                          RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task OnGetAsync()
        {
            TotalUsers = _userManager.Users.Count();

            if (await _roleManager.RoleExistsAsync("Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                TotalAdmins = admins.Count;
            }

            if (await _roleManager.RoleExistsAsync("User"))
            {
                var users = await _userManager.GetUsersInRoleAsync("User");
                TotalUsersRole = users.Count;
            }

            if (await _roleManager.RoleExistsAsync("Guest"))
            {
                var guests = await _userManager.GetUsersInRoleAsync("Guest");
                TotalGuests = guests.Count;
            }
        }
    }
}

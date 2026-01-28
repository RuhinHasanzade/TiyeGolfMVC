using Microsoft.AspNetCore.Identity;
using TiyeGolfClubProject.Models;
using TiyeGolfClubProject.Views.Auth;

namespace TiyeGolfClubProject.Helpers
{
    public class DbContextInitalizer
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly AdminVm _admin;
        public DbContextInitalizer(RoleManager<IdentityRole> roleManager, UserManager<AppUser> userManager, IConfiguration configuration)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _configuration = configuration;

        }
    }
}

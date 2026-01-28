using Microsoft.AspNetCore.Identity;

namespace TiyeGolfClubProject.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}

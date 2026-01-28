using System.ComponentModel.DataAnnotations;

namespace TiyeGolfClubProject.ViewModels.AuthViewModels
{
    public class LoginVm
    {
        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}

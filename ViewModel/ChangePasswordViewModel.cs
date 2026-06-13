using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DMS.WebApp.ViewModel
{
    public class ChangePasswordViewModel
    {
      
        [Required]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; } = string.Empty;

        [Required]
        [PasswordPropertyText]
        public string Password { get; set; } = string.Empty ;

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password",ErrorMessage ="Passwords must match")]
        public string RePassword { get; set; }

    }
}

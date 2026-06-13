using System.ComponentModel.DataAnnotations;

namespace DMS.WebApp.ViewModel
{
    public class CreateUserViewModel
    {
        [Required]
        [Display(Name ="User Name")]
        public string UserName
        {
            get; set;
        }

        [Required]
        [Display(Name = "Role")]
        public string Role { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;    
        public string? MiddleName { get; set; }

        [Required]
        public string EmployeeId { get; set; } = string.Empty;
    }
}

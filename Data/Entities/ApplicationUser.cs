using Microsoft.AspNetCore.Identity;

namespace DMS.WebApp.Data.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string  EmployeeId { get; set; } = string.Empty ;
        public string Department { get; set; } = string.Empty;
    }
}

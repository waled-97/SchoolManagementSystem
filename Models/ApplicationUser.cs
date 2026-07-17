using Microsoft.AspNetCore.Identity;

namespace SchoolManagementLMS.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string UserType { get; set; } = "Student";
}

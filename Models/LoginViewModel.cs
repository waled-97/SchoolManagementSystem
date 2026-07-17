using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "البريد الإلكتروني مطلوب"), EmailAddress]
    [Display(Name = "البريد الإلكتروني")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "كلمة المرور مطلوبة"), DataType(DataType.Password)]
    [Display(Name = "كلمة المرور")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "نوع الحساب")]
    public string Role { get; set; } = "Student";

    [Display(Name = "تذكرني")]
    public bool RememberMe { get; set; }
}

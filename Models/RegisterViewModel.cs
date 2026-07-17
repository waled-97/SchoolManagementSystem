using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "الاسم مطلوب"), Display(Name = "الاسم الكامل")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "البريد مطلوب"), EmailAddress, Display(Name = "البريد الإلكتروني")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "كلمة المرور مطلوبة"), DataType(DataType.Password), Display(Name = "كلمة المرور")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "كلمة المرور غير متطابقة"), Display(Name = "تأكيد كلمة المرور")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Display(Name = "نوع الحساب")]
    public string Role { get; set; } = "Student";
}

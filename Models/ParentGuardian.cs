using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class ParentGuardian
{
    public int Id { get; set; }
    [Required(ErrorMessage = "اسم ولي الأمر مطلوب"), Display(Name = "اسم ولي الأمر"), StringLength(150)]
    public string FullName { get; set; } = string.Empty;
    [Display(Name = "البريد الإلكتروني"), EmailAddress, StringLength(180)]
    public string? Email { get; set; }
    [Display(Name = "الهاتف"), StringLength(40)]
    public string? Phone { get; set; }
    [Display(Name = "العنوان"), StringLength(250)]
    public string? Address { get; set; }
    [Display(Name = "صلة القرابة"), StringLength(80)]
    public string? Relation { get; set; }
    [Display(Name = "حساب الدخول")]
    public string? ApplicationUserId { get; set; }
    public ApplicationUser? ApplicationUser { get; set; }
    public List<Student> Students { get; set; } = new();
}

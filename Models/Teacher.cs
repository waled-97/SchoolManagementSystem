using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class Teacher
{
    public int Id { get; set; }
    [Required(ErrorMessage = "اسم المعلم مطلوب"), Display(Name = "اسم المعلم"), StringLength(150)]
    public string FullName { get; set; } = string.Empty;
    [Display(Name = "البريد الإلكتروني"), EmailAddress, StringLength(180)]
    public string? Email { get; set; }
    [Display(Name = "الهاتف"), StringLength(40)]
    public string? Phone { get; set; }
    [Display(Name = "الاختصاص"), StringLength(120)]
    public string? Specialization { get; set; }
    [Display(Name = "تاريخ التعيين")]
    public DateTime HireDate { get; set; } = DateTime.Today;
    [Display(Name = "حساب الدخول")]
    public string? ApplicationUserId { get; set; }
    public ApplicationUser? ApplicationUser { get; set; }
    public List<Section> SupervisedSections { get; set; } = new();
    public List<Subject> Subjects { get; set; } = new();
    public List<Course> Courses { get; set; } = new();
}

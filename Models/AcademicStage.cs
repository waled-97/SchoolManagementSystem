using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class AcademicStage
{
    public int Id { get; set; }
    [Required(ErrorMessage = "اسم المرحلة مطلوب"), Display(Name = "اسم المرحلة"), StringLength(120)]
    public string Name { get; set; } = string.Empty;
    [Display(Name = "الوصف"), StringLength(300)]
    public string? Description { get; set; }
    [Display(Name = "الترتيب")]
    public int Order { get; set; }
    public List<Classroom> Classrooms { get; set; } = new();
}

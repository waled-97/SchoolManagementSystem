using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class Classroom
{
    public int Id { get; set; }
    [Required(ErrorMessage = "اسم الصف مطلوب"), Display(Name = "اسم الصف"), StringLength(120)]
    public string Name { get; set; } = string.Empty;
    [Required, Display(Name = "المرحلة")]
    public int AcademicStageId { get; set; }
    public AcademicStage? AcademicStage { get; set; }
    [Display(Name = "السعة")]
    public int Capacity { get; set; }
    [Display(Name = "ملاحظات"), StringLength(300)]
    public string? Description { get; set; }
    public List<Section> Sections { get; set; } = new();
    public List<Subject> Subjects { get; set; } = new();
}

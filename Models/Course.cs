using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class Course
{
    public int Id { get; set; }
    [Required(ErrorMessage = "اسم المقرر مطلوب"), Display(Name = "اسم المقرر"), StringLength(120)]
    public string Title { get; set; } = string.Empty;
    [Required(ErrorMessage = "رمز المقرر مطلوب"), Display(Name = "رمز المقرر"), StringLength(40)]
    public string Code { get; set; } = string.Empty;
    [Range(1, 6), Display(Name = "عدد الساعات")]
    public int Credits { get; set; } = 3;
    [Display(Name = "الفصل"), StringLength(50)]
    public string Semester { get; set; } = "2026-Spring";
    [Display(Name = "وصف المقرر"), StringLength(500)]
    public string? Description { get; set; }
    [Display(Name = "المادة")]
    public int? SubjectId { get; set; }
    public Subject? Subject { get; set; }
    [Display(Name = "المعلم")]
    public int? TeacherId { get; set; }
    public Teacher? Teacher { get; set; }
    [Display(Name = "الشعبة")]
    public int? SectionId { get; set; }
    public Section? Section { get; set; }
    public List<Enrollment> Enrollments { get; set; } = new();
    public List<Grade> Grades { get; set; } = new();
}

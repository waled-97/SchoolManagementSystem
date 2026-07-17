using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class Enrollment
{
    public int Id { get; set; }
    [Required, Display(Name = "الطالب")]
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    [Required, Display(Name = "المقرر")]
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    [Display(Name = "الفصل"), StringLength(50)]
    public string Semester { get; set; } = "2026-Spring";
    [Display(Name = "تاريخ التسجيل")]
    public DateTime EnrolledAt { get; set; } = DateTime.Today;
    [Display(Name = "الحالة"), StringLength(40)]
    public string Status { get; set; } = "Active";
    public List<Grade> Grades { get; set; } = new();
}

using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class Grade
{
    public int Id { get; set; }
    [Display(Name = "التسجيل")]
    public int? EnrollmentId { get; set; }
    public Enrollment? Enrollment { get; set; }
    [Required, Display(Name = "الطالب")]
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    [Required, Display(Name = "المقرر")]
    public int CourseId { get; set; }
    public Course? Course { get; set; }
    [Display(Name = "الفصل"), StringLength(50)]
    public string Semester { get; set; } = "2026-Spring";
    [Range(0, 100), Display(Name = "الدرجة")]
    public double Score { get; set; }
    [Display(Name = "تاريخ الإدخال")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string LetterGrade => Score switch { >= 90 => "A", >= 80 => "B", >= 70 => "C", >= 60 => "D", _ => "F" };
    public double GradePoint => Score switch { >= 90 => 4.0, >= 80 => 3.0, >= 70 => 2.0, >= 60 => 1.0, _ => 0.0 };
}

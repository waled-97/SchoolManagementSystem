using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class Subject
{
    public int Id { get; set; }
    [Required(ErrorMessage = "اسم المادة مطلوب"), Display(Name = "اسم المادة"), StringLength(120)]
    public string Name { get; set; } = string.Empty;
    [Display(Name = "الكود"), StringLength(40)]
    public string? Code { get; set; }
    [Display(Name = "المعلم")]
    public int? TeacherId { get; set; }
    public Teacher? Teacher { get; set; }
    [Display(Name = "الصف")]
    public int? ClassroomId { get; set; }
    public Classroom? Classroom { get; set; }
    [Display(Name = "الساعات الأسبوعية")]
    public int WeeklyHours { get; set; }
    public List<Course> Courses { get; set; } = new();
    public List<Quiz> Quizzes { get; set; } = new();
    public List<AttendanceRecord> AttendanceRecords { get; set; } = new();
}

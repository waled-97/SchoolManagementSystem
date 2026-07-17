using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class AttendanceRecord
{
    public int Id { get; set; }
    [Required, Display(Name = "الطالب")]
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    [Display(Name = "المادة")]
    public int? SubjectId { get; set; }
    public Subject? Subject { get; set; }
    [Display(Name = "التاريخ")]
    public DateTime AttendanceDate { get; set; } = DateTime.Today;
    [Display(Name = "الحالة"), StringLength(50)]
    public string? Status { get; set; } = "حاضر";
    [Display(Name = "ملاحظات"), StringLength(300)]
    public string? Notes { get; set; }
}

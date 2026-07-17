using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class Student
{
    public int Id { get; set; }
    [Required(ErrorMessage = "اسم الطالب مطلوب"), Display(Name = "اسم الطالب"), StringLength(150)]
    public string FullName { get; set; } = string.Empty;
    [Required(ErrorMessage = "رقم الطالب مطلوب"), Display(Name = "رقم الطالب"), StringLength(40)]
    public string StudentNumber { get; set; } = string.Empty;
    [Display(Name = "البريد الإلكتروني"), EmailAddress, StringLength(180)]
    public string? Email { get; set; }
    [Display(Name = "الهاتف"), StringLength(40)]
    public string? Phone { get; set; }
    [Display(Name = "الفصل الحالي"), StringLength(50)]
    public string Semester { get; set; } = "2026-Spring";
    [Display(Name = "تاريخ التسجيل")]
    public DateTime EnrollmentDate { get; set; } = DateTime.Today;
    [Display(Name = "ولي الأمر")]
    public int? ParentGuardianId { get; set; }
    public ParentGuardian? ParentGuardian { get; set; }
    [Display(Name = "الشعبة")]
    public int? SectionId { get; set; }
    public Section? Section { get; set; }
    [Display(Name = "حساب الدخول")]
    public string? ApplicationUserId { get; set; }
    public ApplicationUser? ApplicationUser { get; set; }
    public List<Enrollment> Enrollments { get; set; } = new();
    public List<Grade> Grades { get; set; } = new();
    public List<AttendanceRecord> AttendanceRecords { get; set; } = new();
    public List<FeeInvoice> FeeInvoices { get; set; } = new();
}

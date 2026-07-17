using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class Section
{
    public int Id { get; set; }
    [Required(ErrorMessage = "اسم الشعبة مطلوب"), Display(Name = "اسم الشعبة"), StringLength(80)]
    public string Name { get; set; } = string.Empty;
    [Required, Display(Name = "الصف")]
    public int ClassroomId { get; set; }
    public Classroom? Classroom { get; set; }
    [Display(Name = "المشرف")]
    public int? SupervisorTeacherId { get; set; }
    public Teacher? SupervisorTeacher { get; set; }
    [Display(Name = "رقم القاعة"), StringLength(50)]
    public string? RoomNumber { get; set; }
    public List<Student> Students { get; set; } = new();
    public List<Course> Courses { get; set; } = new();
}

using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class OnlineClass
{
    public int Id { get; set; }
    [Required(ErrorMessage = "عنوان الحصة مطلوب"), Display(Name = "عنوان الحصة"), StringLength(150)]
    public string Title { get; set; } = string.Empty;
    [Display(Name = "المعلم")]
    public int? TeacherId { get; set; }
    public Teacher? Teacher { get; set; }
    [Display(Name = "المادة")]
    public int? SubjectId { get; set; }
    public Subject? Subject { get; set; }
    [Display(Name = "الشعبة")]
    public int? SectionId { get; set; }
    public Section? Section { get; set; }
    [Display(Name = "رابط الاجتماع"), StringLength(250)]
    public string? MeetingUrl { get; set; }
    [Display(Name = "تاريخ ووقت البداية")]
    public DateTime StartsAt { get; set; } = DateTime.Now;
}

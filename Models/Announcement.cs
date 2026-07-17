using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class Announcement
{
    public int Id { get; set; }
    [Required(ErrorMessage = "عنوان الإعلان مطلوب"), Display(Name = "عنوان الإعلان"), StringLength(150)]
    public string Title { get; set; } = string.Empty;
    [Display(Name = "نص الإعلان"), StringLength(1000)]
    public string? Body { get; set; }
    [Display(Name = "الفئة المستهدفة"), StringLength(80)]
    public string? Audience { get; set; }
    [Display(Name = "تاريخ النشر")]
    public DateTime PublishDate { get; set; } = DateTime.Today;
    [Display(Name = "المرحلة")]
    public int? AcademicStageId { get; set; }
    public AcademicStage? AcademicStage { get; set; }
    [Display(Name = "الصف")]
    public int? ClassroomId { get; set; }
    public Classroom? Classroom { get; set; }
    [Display(Name = "الشعبة")]
    public int? SectionId { get; set; }
    public Section? Section { get; set; }
}

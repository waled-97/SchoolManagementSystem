using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManagementLMS.Models;

public class Quiz
{
    public int Id { get; set; }
    [Required(ErrorMessage = "عنوان الاختبار مطلوب"), Display(Name = "عنوان الاختبار"), StringLength(150)]
    public string Title { get; set; } = string.Empty;
    [Display(Name = "المادة")]
    public int? SubjectId { get; set; }
    public Subject? Subject { get; set; }
    [Display(Name = "المعلم")]
    public int? TeacherId { get; set; }
    public Teacher? Teacher { get; set; }
    [Display(Name = "تاريخ الاختبار")]
    public DateTime QuizDate { get; set; } = DateTime.Today;
    [Display(Name = "الدرجة العظمى"), Column(TypeName = "decimal(18,2)")]
    public decimal MaxScore { get; set; } = 100;
    public List<Question> Questions { get; set; } = new();
}

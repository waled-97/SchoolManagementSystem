using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManagementLMS.Models;

public class Question
{
    public int Id { get; set; }
    [Required, Display(Name = "الاختبار")]
    public int QuizId { get; set; }
    public Quiz? Quiz { get; set; }
    [Display(Name = "نص السؤال"), StringLength(500)]
    public string? Text { get; set; }
    [Display(Name = "الخيار A"), StringLength(180)]
    public string? OptionA { get; set; }
    [Display(Name = "الخيار B"), StringLength(180)]
    public string? OptionB { get; set; }
    [Display(Name = "الإجابة الصحيحة"), StringLength(180)]
    public string? CorrectAnswer { get; set; }
    [Display(Name = "النقاط"), Column(TypeName = "decimal(18,2)")]
    public decimal Points { get; set; }
}

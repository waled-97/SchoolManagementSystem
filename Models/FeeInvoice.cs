using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolManagementLMS.Models;

public class FeeInvoice
{
    public int Id { get; set; }
    [Required, Display(Name = "الطالب")]
    public int StudentId { get; set; }
    public Student? Student { get; set; }
    [Required(ErrorMessage = "البند مطلوب"), Display(Name = "البند"), StringLength(150)]
    public string Title { get; set; } = string.Empty;
    [Display(Name = "المبلغ"), Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    [Display(Name = "المدفوع"), Column(TypeName = "decimal(18,2)")]
    public decimal PaidAmount { get; set; }
    [Display(Name = "تاريخ الاستحقاق")]
    public DateTime DueDate { get; set; } = DateTime.Today;
    [Display(Name = "الحالة"), StringLength(50)]
    public string? Status { get; set; }
    public decimal Remaining => Amount - PaidAmount;
}

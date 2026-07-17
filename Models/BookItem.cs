using System.ComponentModel.DataAnnotations;

namespace SchoolManagementLMS.Models;

public class BookItem
{
    public int Id { get; set; }
    [Required(ErrorMessage = "عنوان الكتاب مطلوب"), Display(Name = "عنوان الكتاب"), StringLength(150)]
    public string Title { get; set; } = string.Empty;
    [Display(Name = "المؤلف"), StringLength(150)]
    public string? Author { get; set; }
    [Display(Name = "التصنيف"), StringLength(100)]
    public string? Category { get; set; }
    [Display(Name = "عدد النسخ")]
    public int Copies { get; set; }
    [Display(Name = "رمز الرف"), StringLength(50)]
    public string? ShelfCode { get; set; }
}

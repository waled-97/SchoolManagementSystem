using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Data;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        // حماية من كوكيز قديمة أو حساب محذوف: لا نكمل أي استعلام إذا لم نجد المستخدم داخل Identity.
        var currentUser = await _userManager.GetUserAsync(User);
        if (currentUser == null)
            return RedirectToAction("Selection", "Account");

        if (User.IsInRole("Admin")) return await AdminDashboard();
        if (User.IsInRole("Teacher")) return await TeacherDashboard();
        if (User.IsInRole("Parent")) return await ParentDashboard();
        return await StudentDashboard();
    }

    private async Task<IActionResult> AdminDashboard()
    {
        ViewBag.Role = "Admin";
        ViewData["Title"] = "لوحة المدير";
        ViewBag.Students = await _context.Students.CountAsync();
        ViewBag.Teachers = await _context.Teachers.CountAsync();
        ViewBag.Courses = await _context.Courses.CountAsync();
        ViewBag.Enrollments = await _context.Enrollments.CountAsync();
        var fees = await _context.Fees.Select(x => new { x.Amount, x.PaidAmount }).ToListAsync();
        ViewBag.Fees = fees.Sum(x => x.Amount);
        ViewBag.Paid = fees.Sum(x => x.PaidAmount);
        ViewBag.RecentStudents = await _context.Students.Include(x => x.Section).ThenInclude(x => x!.Classroom).OrderByDescending(x => x.Id).Take(5).ToListAsync();
        ViewBag.RecentGrades = await _context.Grades.Include(x => x.Student).Include(x => x.Course).OrderByDescending(x => x.CreatedAt).Take(5).ToListAsync();
        return View("Index");
    }

    private async Task<IActionResult> TeacherDashboard()
    {
        ViewBag.Role = "Teacher";
        ViewData["Title"] = "لوحة المعلم";
        var user = await _userManager.GetUserAsync(User);
        var userId = user?.Id ?? string.Empty;
        var email = user?.Email ?? User.Identity?.Name ?? string.Empty;
        var teacher = await _context.Teachers.FirstOrDefaultAsync(x =>
            (!string.IsNullOrEmpty(userId) && x.ApplicationUserId == userId) ||
            (!string.IsNullOrEmpty(email) && x.Email == email));
        ViewBag.Teacher = teacher;
        var teacherId = teacher?.Id ?? 0;
        ViewBag.MyCourses = await _context.Courses.Include(x => x.Section).ThenInclude(x => x!.Classroom).Where(x => x.TeacherId == teacherId).ToListAsync();
        var courseIds = await _context.Courses.Where(x => x.TeacherId == teacherId).Select(x => x.Id).ToListAsync();
        var sectionIds = await _context.Courses.Where(x => x.TeacherId == teacherId && x.SectionId != null).Select(x => x.SectionId!.Value).Distinct().ToListAsync();
        ViewBag.MyStudents = await _context.Students.Include(x => x.Section).Where(x => x.SectionId != null && sectionIds.Contains(x.SectionId.Value)).ToListAsync();
        ViewBag.MyGrades = await _context.Grades.Include(x => x.Student).Include(x => x.Course).Where(x => courseIds.Contains(x.CourseId)).OrderByDescending(x => x.CreatedAt).Take(10).ToListAsync();
        ViewBag.MyQuizzes = await _context.Quizzes.Include(x => x.Subject).Where(x => x.TeacherId == teacherId).ToListAsync();
        ViewBag.MyOnlineClasses = await _context.OnlineClasses.Include(x => x.Subject).Include(x => x.Section).Where(x => x.TeacherId == teacherId).ToListAsync();
        return View("Index");
    }

    private async Task<IActionResult> StudentDashboard()
    {
        ViewBag.Role = "Student";
        ViewData["Title"] = "لوحة الطالب";
        var user = await _userManager.GetUserAsync(User);
        var userId = user?.Id ?? string.Empty;
        var email = user?.Email ?? User.Identity?.Name ?? string.Empty;
        var student = await _context.Students
            .Include(x => x.Section).ThenInclude(x => x!.Classroom)
            .FirstOrDefaultAsync(x =>
                (!string.IsNullOrEmpty(userId) && x.ApplicationUserId == userId) ||
                (!string.IsNullOrEmpty(email) && x.Email == email));
        ViewBag.Student = student;
        var studentId = student?.Id ?? 0;
        ViewBag.MyCourses = await _context.Enrollments.Include(x => x.Course).ThenInclude(x => x!.Teacher).Where(x => x.StudentId == studentId).ToListAsync();
        ViewBag.MyGrades = await _context.Grades.Include(x => x.Course).Where(x => x.StudentId == studentId).ToListAsync();
        ViewBag.MyAttendance = await _context.AttendanceRecords.Include(x => x.Subject).Where(x => x.StudentId == studentId).OrderByDescending(x => x.AttendanceDate).Take(10).ToListAsync();
        ViewBag.MyFees = await _context.Fees.Where(x => x.StudentId == studentId).ToListAsync();
        ViewBag.Gpa = CalculateGpa(await _context.Grades.Include(x => x.Course).Where(x => x.StudentId == studentId).ToListAsync());
        return View("Index");
    }

    private async Task<IActionResult> ParentDashboard()
    {
        ViewBag.Role = "Parent";
        ViewData["Title"] = "لوحة ولي الأمر";
        var user = await _userManager.GetUserAsync(User);
        var userId = user?.Id ?? string.Empty;
        var email = user?.Email ?? User.Identity?.Name ?? string.Empty;
        var parent = await _context.Parents.FirstOrDefaultAsync(x =>
            (!string.IsNullOrEmpty(userId) && x.ApplicationUserId == userId) ||
            (!string.IsNullOrEmpty(email) && x.Email == email));
        ViewBag.Parent = parent;
        var parentId = parent?.Id ?? 0;
        var children = await _context.Students.Include(x => x.Section).ThenInclude(x => x!.Classroom).Where(x => x.ParentGuardianId == parentId).ToListAsync();
        var childIds = children.Select(x => x.Id).ToList();
        ViewBag.Children = children;
        ViewBag.ChildrenGrades = await _context.Grades.Include(x => x.Student).Include(x => x.Course).Where(x => childIds.Contains(x.StudentId)).ToListAsync();
        ViewBag.ChildrenFees = await _context.Fees.Include(x => x.Student).Where(x => childIds.Contains(x.StudentId)).ToListAsync();
        ViewBag.ChildrenAttendance = await _context.AttendanceRecords.Include(x => x.Student).Include(x => x.Subject).Where(x => childIds.Contains(x.StudentId)).OrderByDescending(x => x.AttendanceDate).Take(10).ToListAsync();
        return View("Index");
    }

    private static double CalculateGpa(List<Grade> grades)
    {
        var totalCredits = grades.Sum(x => x.Course?.Credits ?? 0);
        if (totalCredits == 0) return 0;
        var weighted = grades.Sum(x => x.GradePoint * (x.Course?.Credits ?? 0));
        return Math.Round(weighted / totalCredits, 2);
    }
}

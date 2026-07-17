using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Data;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Controllers;

[Authorize(Roles = "Admin,Teacher")]
public class GradesController : Controller
{
    private readonly ApplicationDbContext _context;
    public GradesController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "الدرجات";
        var items = await _context.Grades.Include(x => x.Student).Include(x => x.Course).Include(x => x.Enrollment).AsNoTracking().ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Grades.Include(x => x.Student).Include(x => x.Course).Include(x => x.Enrollment).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        PopulateSelectLists();
        return View(new Grade());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,EnrollmentId,StudentId,CourseId,Semester,Score,CreatedAt")] Grade item)
    {
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.EnrollmentId, item.StudentId, item.CourseId);
            return View(item);
        }
        _context.Add(item);
        await _context.SaveChangesAsync();
        TempData["Success"] = "تمت الإضافة بنجاح";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Grades.FindAsync(id);
        if (item == null) return NotFound();
        PopulateSelectLists(item.EnrollmentId, item.StudentId, item.CourseId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,EnrollmentId,StudentId,CourseId,Semester,Score,CreatedAt")] Grade item)
    {
        if (id != item.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.EnrollmentId, item.StudentId, item.CourseId);
            return View(item);
        }
        try
        {
            _context.Update(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم التعديل بنجاح";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Grades.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Grades.Include(x => x.Student).Include(x => x.Course).Include(x => x.Enrollment).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.Grades.FindAsync(id);
        if (item != null)
        {
            _context.Grades.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم الحذف بنجاح";
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateSelectLists(int? selectedEnrollmentId = null, int? selectedStudentId = null, int? selectedCourseId = null)
    {
        ViewBag.EnrollmentId = new SelectList(_context.Enrollments.Include(x => x.Student).Include(x => x.Course).OrderBy(x => x.Id).Select(x => new { x.Id, Name = x.Student!.FullName + " - " + x.Course!.Title + " - " + x.Semester }).ToList(), "Id", "Name", selectedEnrollmentId);
        ViewBag.StudentId = new SelectList(_context.Students.OrderBy(x => x.FullName).ToList(), "Id", "FullName", selectedStudentId);
        ViewBag.CourseId = new SelectList(_context.Courses.OrderBy(x => x.Title).ToList(), "Id", "Title", selectedCourseId);
    }
}

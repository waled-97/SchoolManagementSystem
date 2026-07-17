using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Data;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Controllers;

[Authorize(Roles = "Admin")]
public class EnrollmentsController : Controller
{
    private readonly ApplicationDbContext _context;
    public EnrollmentsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "التسجيلات";
        var items = await _context.Enrollments.Include(x => x.Student).Include(x => x.Course).AsNoTracking().ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Enrollments.Include(x => x.Student).Include(x => x.Course).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        PopulateSelectLists();
        return View(new Enrollment());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,StudentId,CourseId,Semester,EnrolledAt,Status")] Enrollment item)
    {
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.StudentId, item.CourseId);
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
        var item = await _context.Enrollments.FindAsync(id);
        if (item == null) return NotFound();
        PopulateSelectLists(item.StudentId, item.CourseId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,StudentId,CourseId,Semester,EnrolledAt,Status")] Enrollment item)
    {
        if (id != item.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.StudentId, item.CourseId);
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
            if (!await _context.Enrollments.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Enrollments.Include(x => x.Student).Include(x => x.Course).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.Enrollments.FindAsync(id);
        if (item != null)
        {
            _context.Enrollments.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم الحذف بنجاح";
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateSelectLists(int? selectedStudentId = null, int? selectedCourseId = null)
    {
        ViewBag.StudentId = new SelectList(_context.Students.OrderBy(x => x.FullName).ToList(), "Id", "FullName", selectedStudentId);
        ViewBag.CourseId = new SelectList(_context.Courses.OrderBy(x => x.Title).ToList(), "Id", "Title", selectedCourseId);
    }
}

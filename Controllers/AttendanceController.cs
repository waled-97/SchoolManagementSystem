using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Data;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Controllers;

[Authorize(Roles = "Admin,Teacher")]
public class AttendanceController : Controller
{
    private readonly ApplicationDbContext _context;
    public AttendanceController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "الحضور والغياب";
        var items = await _context.AttendanceRecords.Include(x => x.Student).Include(x => x.Subject).AsNoTracking().ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.AttendanceRecords.Include(x => x.Student).Include(x => x.Subject).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        PopulateSelectLists();
        return View(new AttendanceRecord());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,StudentId,SubjectId,AttendanceDate,Status,Notes")] AttendanceRecord item)
    {
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.StudentId, item.SubjectId, item.Status);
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
        var item = await _context.AttendanceRecords.FindAsync(id);
        if (item == null) return NotFound();
        PopulateSelectLists(item.StudentId, item.SubjectId, item.Status);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,StudentId,SubjectId,AttendanceDate,Status,Notes")] AttendanceRecord item)
    {
        if (id != item.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.StudentId, item.SubjectId, item.Status);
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
            if (!await _context.AttendanceRecords.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.AttendanceRecords.Include(x => x.Student).Include(x => x.Subject).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.AttendanceRecords.FindAsync(id);
        if (item != null)
        {
            _context.AttendanceRecords.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم الحذف بنجاح";
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateSelectLists(int? selectedStudentId = null, int? selectedSubjectId = null, string? selectedStatus = null)
    {
        ViewBag.StudentId = new SelectList(_context.Students.OrderBy(x => x.FullName).ToList(), "Id", "FullName", selectedStudentId);
        ViewBag.SubjectId = new SelectList(_context.Subjects.OrderBy(x => x.Name).ToList(), "Id", "Name", selectedSubjectId);
        ViewBag.StatusOptions = new SelectList(new[] { "حاضر", "غائب", "متأخر", "مأذون" }, selectedStatus);
    }
}

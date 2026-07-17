using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Data;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Controllers;

[Authorize(Roles = "Admin,Teacher")]
public class CoursesController : Controller
{
    private readonly ApplicationDbContext _context;
    public CoursesController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "المقررات";
        var items = await _context.Courses.Include(x => x.Subject).Include(x => x.Teacher).Include(x => x.Section).AsNoTracking().ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Courses.Include(x => x.Subject).Include(x => x.Teacher).Include(x => x.Section).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        PopulateSelectLists();
        return View(new Course());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,Code,Credits,Semester,Description,SubjectId,TeacherId,SectionId")] Course item)
    {
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.SubjectId, item.TeacherId, item.SectionId);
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
        var item = await _context.Courses.FindAsync(id);
        if (item == null) return NotFound();
        PopulateSelectLists(item.SubjectId, item.TeacherId, item.SectionId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Code,Credits,Semester,Description,SubjectId,TeacherId,SectionId")] Course item)
    {
        if (id != item.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.SubjectId, item.TeacherId, item.SectionId);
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
            if (!await _context.Courses.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Courses.Include(x => x.Subject).Include(x => x.Teacher).Include(x => x.Section).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.Courses.FindAsync(id);
        if (item != null)
        {
            _context.Courses.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم الحذف بنجاح";
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateSelectLists(int? selectedSubjectId = null, int? selectedTeacherId = null, int? selectedSectionId = null)
    {
        ViewBag.SubjectId = new SelectList(_context.Subjects.OrderBy(x => x.Name).ToList(), "Id", "Name", selectedSubjectId);
        ViewBag.TeacherId = new SelectList(_context.Teachers.OrderBy(x => x.FullName).ToList(), "Id", "FullName", selectedTeacherId);
        ViewBag.SectionId = new SelectList(_context.Sections.OrderBy(x => x.Name).ToList(), "Id", "Name", selectedSectionId);
    }
}

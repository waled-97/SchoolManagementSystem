using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Data;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Controllers;

[Authorize(Roles = "Admin,Teacher")]
public class SubjectsController : Controller
{
    private readonly ApplicationDbContext _context;
    public SubjectsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "المواد";
        var items = await _context.Subjects.Include(x => x.Teacher).Include(x => x.Classroom).AsNoTracking().ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Subjects.Include(x => x.Teacher).Include(x => x.Classroom).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        PopulateSelectLists();
        return View(new Subject());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Code,TeacherId,ClassroomId,WeeklyHours")] Subject item)
    {
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.TeacherId, item.ClassroomId);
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
        var item = await _context.Subjects.FindAsync(id);
        if (item == null) return NotFound();
        PopulateSelectLists(item.TeacherId, item.ClassroomId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Code,TeacherId,ClassroomId,WeeklyHours")] Subject item)
    {
        if (id != item.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.TeacherId, item.ClassroomId);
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
            if (!await _context.Subjects.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Subjects.Include(x => x.Teacher).Include(x => x.Classroom).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.Subjects.FindAsync(id);
        if (item != null)
        {
            _context.Subjects.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم الحذف بنجاح";
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateSelectLists(int? selectedTeacherId = null, int? selectedClassroomId = null)
    {
        ViewBag.TeacherId = new SelectList(_context.Teachers.OrderBy(x => x.FullName).ToList(), "Id", "FullName", selectedTeacherId);
        ViewBag.ClassroomId = new SelectList(_context.Classrooms.OrderBy(x => x.Name).ToList(), "Id", "Name", selectedClassroomId);
    }
}

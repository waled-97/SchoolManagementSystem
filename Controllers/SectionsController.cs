using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Data;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Controllers;

[Authorize(Roles = "Admin")]
public class SectionsController : Controller
{
    private readonly ApplicationDbContext _context;
    public SectionsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "الشعب";
        var items = await _context.Sections.Include(x => x.Classroom).Include(x => x.SupervisorTeacher).AsNoTracking().ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Sections.Include(x => x.Classroom).Include(x => x.SupervisorTeacher).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        PopulateSelectLists();
        return View(new Section());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,ClassroomId,SupervisorTeacherId,RoomNumber")] Section item)
    {
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.ClassroomId, item.SupervisorTeacherId);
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
        var item = await _context.Sections.FindAsync(id);
        if (item == null) return NotFound();
        PopulateSelectLists(item.ClassroomId, item.SupervisorTeacherId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,ClassroomId,SupervisorTeacherId,RoomNumber")] Section item)
    {
        if (id != item.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.ClassroomId, item.SupervisorTeacherId);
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
            if (!await _context.Sections.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Sections.Include(x => x.Classroom).Include(x => x.SupervisorTeacher).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.Sections.FindAsync(id);
        if (item != null)
        {
            _context.Sections.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم الحذف بنجاح";
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateSelectLists(int? selectedClassroomId = null, int? selectedSupervisorTeacherId = null)
    {
        ViewBag.ClassroomId = new SelectList(_context.Classrooms.OrderBy(x => x.Name).ToList(), "Id", "Name", selectedClassroomId);
        ViewBag.SupervisorTeacherId = new SelectList(_context.Teachers.OrderBy(x => x.FullName).ToList(), "Id", "FullName", selectedSupervisorTeacherId);
    }
}

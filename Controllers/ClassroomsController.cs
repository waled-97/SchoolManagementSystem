using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Data;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Controllers;

[Authorize(Roles = "Admin")]
public class ClassroomsController : Controller
{
    private readonly ApplicationDbContext _context;
    public ClassroomsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "الصفوف";
        var items = await _context.Classrooms.Include(x => x.AcademicStage).AsNoTracking().ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Classrooms.Include(x => x.AcademicStage).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        PopulateSelectLists();
        return View(new Classroom());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,AcademicStageId,Capacity,Description")] Classroom item)
    {
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.AcademicStageId);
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
        var item = await _context.Classrooms.FindAsync(id);
        if (item == null) return NotFound();
        PopulateSelectLists(item.AcademicStageId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,AcademicStageId,Capacity,Description")] Classroom item)
    {
        if (id != item.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.AcademicStageId);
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
            if (!await _context.Classrooms.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Classrooms.Include(x => x.AcademicStage).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.Classrooms.FindAsync(id);
        if (item != null)
        {
            _context.Classrooms.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم الحذف بنجاح";
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateSelectLists(int? selectedAcademicStageId = null)
    {
        ViewBag.AcademicStageId = new SelectList(_context.AcademicStages.OrderBy(x => x.Name).ToList(), "Id", "Name", selectedAcademicStageId);
    }
}

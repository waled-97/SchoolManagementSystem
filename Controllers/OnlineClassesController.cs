using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Data;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Controllers;

[Authorize(Roles = "Admin,Teacher")]
public class OnlineClassesController : Controller
{
    private readonly ApplicationDbContext _context;
    public OnlineClassesController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "الحصص الأونلاين";
        var items = await _context.OnlineClasses.Include(x => x.Teacher).Include(x => x.Subject).Include(x => x.Section).AsNoTracking().ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.OnlineClasses.Include(x => x.Teacher).Include(x => x.Subject).Include(x => x.Section).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        PopulateSelectLists();
        return View(new OnlineClass());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,TeacherId,SubjectId,SectionId,MeetingUrl,StartsAt")] OnlineClass item)
    {
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.TeacherId, item.SubjectId, item.SectionId);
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
        var item = await _context.OnlineClasses.FindAsync(id);
        if (item == null) return NotFound();
        PopulateSelectLists(item.TeacherId, item.SubjectId, item.SectionId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,TeacherId,SubjectId,SectionId,MeetingUrl,StartsAt")] OnlineClass item)
    {
        if (id != item.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.TeacherId, item.SubjectId, item.SectionId);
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
            if (!await _context.OnlineClasses.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.OnlineClasses.Include(x => x.Teacher).Include(x => x.Subject).Include(x => x.Section).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.OnlineClasses.FindAsync(id);
        if (item != null)
        {
            _context.OnlineClasses.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم الحذف بنجاح";
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateSelectLists(int? selectedTeacherId = null, int? selectedSubjectId = null, int? selectedSectionId = null)
    {
        ViewBag.TeacherId = new SelectList(_context.Teachers.OrderBy(x => x.FullName).ToList(), "Id", "FullName", selectedTeacherId);
        ViewBag.SubjectId = new SelectList(_context.Subjects.OrderBy(x => x.Name).ToList(), "Id", "Name", selectedSubjectId);
        ViewBag.SectionId = new SelectList(_context.Sections.OrderBy(x => x.Name).ToList(), "Id", "Name", selectedSectionId);
    }
}

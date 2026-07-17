using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Data;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Controllers;

[Authorize(Roles = "Admin")]
public class StudentsController : Controller
{
    private readonly ApplicationDbContext _context;
    public StudentsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "الطلاب";
        var items = await _context.Students.Include(x => x.ParentGuardian).Include(x => x.Section).Include(x => x.Section.Classroom).AsNoTracking().ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Students.Include(x => x.ParentGuardian).Include(x => x.Section).Include(x => x.Section.Classroom).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        PopulateSelectLists();
        return View(new Student());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,FullName,StudentNumber,Email,Phone,Semester,EnrollmentDate,ParentGuardianId,SectionId")] Student item)
    {
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.ParentGuardianId, item.SectionId);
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
        var item = await _context.Students.FindAsync(id);
        if (item == null) return NotFound();
        PopulateSelectLists(item.ParentGuardianId, item.SectionId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,StudentNumber,Email,Phone,Semester,EnrollmentDate,ParentGuardianId,SectionId")] Student item)
    {
        if (id != item.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.ParentGuardianId, item.SectionId);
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
            if (!await _context.Students.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Students.Include(x => x.ParentGuardian).Include(x => x.Section).Include(x => x.Section.Classroom).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.Students.FindAsync(id);
        if (item != null)
        {
            _context.Students.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم الحذف بنجاح";
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateSelectLists(int? selectedParentGuardianId = null, int? selectedSectionId = null)
    {
        ViewBag.ParentGuardianId = new SelectList(_context.Parents.OrderBy(x => x.FullName).ToList(), "Id", "FullName", selectedParentGuardianId);
        ViewBag.SectionId = new SelectList(_context.Sections.OrderBy(x => x.Name).ToList(), "Id", "Name", selectedSectionId);
    }
}

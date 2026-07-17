using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Data;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Controllers;

[Authorize(Roles = "Admin")]
public class AnnouncementsController : Controller
{
    private readonly ApplicationDbContext _context;
    public AnnouncementsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "الإعلانات";
        var items = await _context.Announcements.Include(x => x.AcademicStage).Include(x => x.Classroom).Include(x => x.Section).AsNoTracking().ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Announcements.Include(x => x.AcademicStage).Include(x => x.Classroom).Include(x => x.Section).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        PopulateSelectLists();
        return View(new Announcement());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,Body,Audience,PublishDate,AcademicStageId,ClassroomId,SectionId")] Announcement item)
    {
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.Audience, item.AcademicStageId, item.ClassroomId, item.SectionId);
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
        var item = await _context.Announcements.FindAsync(id);
        if (item == null) return NotFound();
        PopulateSelectLists(item.Audience, item.AcademicStageId, item.ClassroomId, item.SectionId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Body,Audience,PublishDate,AcademicStageId,ClassroomId,SectionId")] Announcement item)
    {
        if (id != item.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.Audience, item.AcademicStageId, item.ClassroomId, item.SectionId);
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
            if (!await _context.Announcements.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Announcements.Include(x => x.AcademicStage).Include(x => x.Classroom).Include(x => x.Section).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.Announcements.FindAsync(id);
        if (item != null)
        {
            _context.Announcements.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم الحذف بنجاح";
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateSelectLists(string? selectedAudience = null, int? selectedAcademicStageId = null, int? selectedClassroomId = null, int? selectedSectionId = null)
    {
        ViewBag.AudienceOptions = new SelectList(new[] { "الجميع", "الطلاب", "المعلمون", "أولياء الأمور" }, selectedAudience);
        ViewBag.AcademicStageId = new SelectList(_context.AcademicStages.OrderBy(x => x.Name).ToList(), "Id", "Name", selectedAcademicStageId);
        ViewBag.ClassroomId = new SelectList(_context.Classrooms.OrderBy(x => x.Name).ToList(), "Id", "Name", selectedClassroomId);
        ViewBag.SectionId = new SelectList(_context.Sections.OrderBy(x => x.Name).ToList(), "Id", "Name", selectedSectionId);
    }
}

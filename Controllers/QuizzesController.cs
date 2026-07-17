using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Data;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Controllers;

[Authorize(Roles = "Admin,Teacher")]
public class QuizzesController : Controller
{
    private readonly ApplicationDbContext _context;
    public QuizzesController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "الاختبارات";
        var items = await _context.Quizzes.Include(x => x.Subject).Include(x => x.Teacher).AsNoTracking().ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Quizzes.Include(x => x.Subject).Include(x => x.Teacher).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        PopulateSelectLists();
        return View(new Quiz());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,SubjectId,TeacherId,QuizDate,MaxScore")] Quiz item)
    {
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.SubjectId, item.TeacherId);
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
        var item = await _context.Quizzes.FindAsync(id);
        if (item == null) return NotFound();
        PopulateSelectLists(item.SubjectId, item.TeacherId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,SubjectId,TeacherId,QuizDate,MaxScore")] Quiz item)
    {
        if (id != item.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.SubjectId, item.TeacherId);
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
            if (!await _context.Quizzes.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Quizzes.Include(x => x.Subject).Include(x => x.Teacher).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.Quizzes.FindAsync(id);
        if (item != null)
        {
            _context.Quizzes.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم الحذف بنجاح";
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateSelectLists(int? selectedSubjectId = null, int? selectedTeacherId = null)
    {
        ViewBag.SubjectId = new SelectList(_context.Subjects.OrderBy(x => x.Name).ToList(), "Id", "Name", selectedSubjectId);
        ViewBag.TeacherId = new SelectList(_context.Teachers.OrderBy(x => x.FullName).ToList(), "Id", "FullName", selectedTeacherId);
    }
}

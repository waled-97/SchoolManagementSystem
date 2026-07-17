using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Data;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Controllers;

[Authorize(Roles = "Admin,Teacher")]
public class QuestionsController : Controller
{
    private readonly ApplicationDbContext _context;
    public QuestionsController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "الأسئلة";
        var items = await _context.Questions.Include(x => x.Quiz).AsNoTracking().ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Questions.Include(x => x.Quiz).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    public IActionResult Create()
    {
        PopulateSelectLists();
        return View(new Question());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,QuizId,Text,OptionA,OptionB,CorrectAnswer,Points")] Question item)
    {
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.QuizId);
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
        var item = await _context.Questions.FindAsync(id);
        if (item == null) return NotFound();
        PopulateSelectLists(item.QuizId);
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,QuizId,Text,OptionA,OptionB,CorrectAnswer,Points")] Question item)
    {
        if (id != item.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            PopulateSelectLists(item.QuizId);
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
            if (!await _context.Questions.AnyAsync(e => e.Id == id)) return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var item = await _context.Questions.Include(x => x.Quiz).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.Questions.FindAsync(id);
        if (item != null)
        {
            _context.Questions.Remove(item);
            await _context.SaveChangesAsync();
            TempData["Success"] = "تم الحذف بنجاح";
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateSelectLists(int? selectedQuizId = null)
    {
        ViewBag.QuizId = new SelectList(_context.Quizzes.OrderBy(x => x.Title).ToList(), "Id", "Title", selectedQuizId);
    }
}

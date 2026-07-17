using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Data;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Controllers.Api;

[ApiController]
[Authorize(Roles = "Admin,Teacher")]
[Route("api/grades")]
public class GradesApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public GradesApiController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var grades = await _context.Grades
            .Include(x => x.Student)
            .Include(x => x.Course)
            .Select(x => new
            {
                x.Id,
                StudentId = x.StudentId,
                Student = x.Student!.FullName,
                CourseId = x.CourseId,
                Course = x.Course!.Title,
                x.Semester,
                x.Score,
                x.LetterGrade,
                x.GradePoint
            }).ToListAsync();
        return Ok(grades);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var grade = await _context.Grades.Include(x => x.Student).Include(x => x.Course).FirstOrDefaultAsync(x => x.Id == id);
        if (grade == null) return NotFound();
        return Ok(new { grade.Id, grade.StudentId, Student = grade.Student!.FullName, grade.CourseId, Course = grade.Course!.Title, grade.Semester, grade.Score, grade.LetterGrade, grade.GradePoint });
    }

    [HttpPost]
    public async Task<IActionResult> Create(Grade grade)
    {
        _context.Grades.Add(grade);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = grade.Id }, grade);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Grade grade)
    {
        if (id != grade.Id) return BadRequest();
        _context.Entry(grade).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var grade = await _context.Grades.FindAsync(id);
        if (grade == null) return NotFound();
        _context.Grades.Remove(grade);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("gpa")]
    public async Task<IActionResult> Gpa(int studentId, string semester)
    {
        var grades = await _context.Grades.Include(x => x.Course)
            .Where(x => x.StudentId == studentId && x.Semester == semester)
            .ToListAsync();
        if (!grades.Any()) return Ok(new { studentId, semester, gpa = 0, message = "لا توجد درجات" });
        var totalCredits = grades.Sum(x => x.Course?.Credits ?? 0);
        var weighted = grades.Sum(x => x.GradePoint * (x.Course?.Credits ?? 0));
        var gpa = totalCredits == 0 ? 0 : Math.Round(weighted / totalCredits, 2);
        return Ok(new { studentId, semester, gpa, totalCredits });
    }
}

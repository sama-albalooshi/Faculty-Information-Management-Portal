using FIMP.API.Data;
using FIMP.API.DTOs;
using FIMP.API.Helpers;
using FIMP.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FIMP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PiloAssessmentController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PiloAssessmentController(AppDbContext context) => _context = context;

        [HttpGet("me")]
        public async Task<IActionResult> GetMine()
        {
            var faculty = await this.GetCurrentFacultyAsync(_context);
            if (faculty == null) return NotFound();

            var records = await _context.Assessments
                .Include(a => a.Course)
                .Include(a => a.Semester).ThenInclude(s => s!.AcademicYear)
                .Where(a => a.FacultyId == faculty.FacultyId)
                .Select(a => new AssessmentDto
                {
                    Id = a.AssessmentId,
                    AcademicYearId = a.Semester!.AcademicYearId,
                    SemesterId = a.SemesterId,
                    AcademicYear = a.Semester.AcademicYear!.YearName,
                    Semester = a.Semester.SemesterName,
                    CourseId = a.CourseId,
                    Course = a.Course!.CourseName,
                    PiloResults = a.ImprovementActions,
                    AchievementPercentage = a.AchievementPercentage,
                    SheetUrl = a.SheetUrl,
                })
                .ToListAsync();

            return Ok(records);
        }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateAssessmentForm form)
    {
        var faculty = await this.GetCurrentFacultyAsync(_context);
        if (faculty == null) return NotFound();

        if (form.Sheet == null || form.Sheet.Length == 0)
            return BadRequest(new { message = "Assessment sheet is required" });

        var currentSemester = await ControllerExtensions.GetCurrentSemesterAsync(_context);
        if (currentSemester == null) return BadRequest(new { message = "No active semester is defined in the system" });

        var course = await _context.Courses.FindAsync(form.CourseId);
        if (course == null) return BadRequest(new { message = "Invalid course selected" });

        var alreadyExists = await _context.Assessments.AnyAsync(a =>
            a.FacultyId == faculty.FacultyId && a.SemesterId == currentSemester.SemesterId && a.CourseId == form.CourseId);
        if (alreadyExists)
            return BadRequest(new { message = "A PILO/CILO record already exists for this course this semester. Delete it first to add a new one." });

        var uploadsPath = Path.Combine("wwwroot", "uploads", "documents");
        Directory.CreateDirectory(uploadsPath);
        var fileName = $"pilo_{faculty.FacultyId}_{Guid.NewGuid()}{Path.GetExtension(form.Sheet.FileName)}";
        var filePath = Path.Combine(uploadsPath, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await form.Sheet.CopyToAsync(stream);
        }
        var sheetUrl = $"/uploads/documents/{fileName}";

        var assessment = new Assessment
        {
            FacultyId = faculty.FacultyId,
            SemesterId = currentSemester.SemesterId,
            CourseId = form.CourseId,
            PiloCode = "PILO-1",
            CiloCode = "CILO-1",
            ImprovementActions = form.PiloResults,
            AchievementPercentage = form.AchievementPercentage,
            SheetUrl = sheetUrl,
        };
        _context.Assessments.Add(assessment);
        await _context.SaveChangesAsync();

        return Ok(new { id = assessment.AssessmentId });
    }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var assessment = await _context.Assessments.FindAsync(id);
            if (assessment == null) return NotFound();

            var currentSemester = await ControllerExtensions.GetCurrentSemesterAsync(_context);
            if (currentSemester == null || assessment.SemesterId != currentSemester.SemesterId)
                return BadRequest(new { message = "You can only delete records from the current semester" });

            _context.Assessments.Remove(assessment);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
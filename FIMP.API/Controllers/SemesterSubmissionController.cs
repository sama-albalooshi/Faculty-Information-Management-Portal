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
    public class SemesterSubmissionController : ControllerBase
    {
        private readonly AppDbContext _context;
        public SemesterSubmissionController(AppDbContext context) => _context = context;
        
        [HttpGet("current")]
        public async Task<IActionResult> GetCurrent()
        {
            var faculty = await this.GetCurrentFacultyAsync(_context);
            if (faculty == null) return NotFound();

            var semester = await ControllerExtensions.GetCurrentSemesterAsync(_context);
            if (semester == null) return NotFound();

            var submission = await _context.SemesterSubmissions
                .Include(s => s.Semester).ThenInclude(s => s!.AcademicYear)
                .FirstOrDefaultAsync(s => s.FacultyId == faculty.FacultyId && s.SemesterId == semester.SemesterId);

            var completion = await ControllerExtensions.GetSemesterSubmissionCompletionAsync(_context, faculty.FacultyId, semester.SemesterId);

            if (submission == null)
            {
                return Ok(new SemesterSubmissionDto
                {
                    Semester = $"{semester.SemesterName} {semester.AcademicYear?.YearName}",
                    CompletionPercentage = completion,
                    Status = "Draft",
                    SubmissionDate = null,
                });
            }

            return Ok(new SemesterSubmissionDto
            {
                Semester = $"{semester.SemesterName} {semester.AcademicYear?.YearName}",
                CompletionPercentage = completion,
                Status = submission.Status,
                SubmissionDate = submission.SubmissionDate,
            });
        }
        [HttpPost("submit")]
        public async Task<IActionResult> Submit()
        {
            var faculty = await this.GetCurrentFacultyAsync(_context);
            if (faculty == null) return NotFound();

            var semester = await ControllerExtensions.GetCurrentSemesterAsync(_context);
            if (semester == null) return NotFound();

            var completion = await ControllerExtensions.GetSemesterSubmissionCompletionAsync(_context, faculty.FacultyId, semester.SemesterId);
            if (completion < 100)
                return BadRequest(new { message = "Add your teaching info and complete PILO/CILO assessment for all your courses before submitting" });

            var submission = await _context.SemesterSubmissions
                .FirstOrDefaultAsync(s => s.FacultyId == faculty.FacultyId && s.SemesterId == semester.SemesterId);

            if (submission == null)
            {
                submission = new SemesterSubmission
                {
                    FacultyId = faculty.FacultyId,
                    SemesterId = semester.SemesterId,
                };
                _context.SemesterSubmissions.Add(submission);
            }

            submission.Status = "Submitted";
            submission.SubmissionDate = DateTime.UtcNow;
            submission.CompletionPercentage = completion;

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
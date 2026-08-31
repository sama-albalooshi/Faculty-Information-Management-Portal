using FIMP.API.Data;
using FIMP.API.DTOs;
using FIMP.API.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using FIMP.API.Services;

namespace FIMP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Dean")]
    public class DeanController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ReportService _reportService;

        public DeanController(AppDbContext context, ReportService reportService)
        {
            _context = context;
            _reportService = reportService;
        }
        
    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {
        var departments = await _context.Departments.ToListAsync();
        var semester = await ControllerExtensions.GetCurrentSemesterAsync(_context);
        string currentYearText = "";
        if (semester != null)
        {
            var academicYear = await _context.AcademicYears.FindAsync(semester.AcademicYearId);
            currentYearText = academicYear?.YearName?.Split('/')[0] ?? "";
        }

        var byDepartment = new List<DepartmentStatDto>();
        int totalFaculty = 0, totalSubmitted = 0;

        foreach (var dept in departments)
        {
            var faculties = await _context.Faculties.Where(f => f.DepartmentId == dept.DepartmentId).ToListAsync();
            totalFaculty += faculties.Count;

            int sumPercentage = 0, submittedCount = 0;
            foreach (var f in faculties)
            {
                var (percentage, _) = await ControllerExtensions.GetCompletionDetailsAsync(_context, f.FacultyId);
                sumPercentage += percentage;

                var submission = semester == null ? null : await _context.SemesterSubmissions
                    .FirstOrDefaultAsync(s => s.FacultyId == f.FacultyId && s.SemesterId == semester.SemesterId);
                if (submission?.Status == "Submitted" || submission?.Status == "Approved") submittedCount++;
            }

            totalSubmitted += submittedCount;

            byDepartment.Add(new DepartmentStatDto
            {
                Department = dept.DepartmentName,
                Faculty = faculties.Count,
                CompletionRate = faculties.Count == 0 ? 0 : (int)Math.Round((double)sumPercentage / faculties.Count),
            });
        }

        // Publications This Year: نفلتر بالسنة الميلادية الحالية بس، مو كل السنوات
        var totalPublications = string.IsNullOrEmpty(currentYearText)
            ? 0
            : await _context.Publications.CountAsync(p => p.PublicationYear == currentYearText);

        var totalCourses = await _context.Courses.CountAsync();

        return Ok(new DeanStatisticsDto
        {
            TotalFaculty = totalFaculty,
            SubmissionRate = totalFaculty == 0 ? 0 : (int)Math.Round((double)totalSubmitted / totalFaculty * 100),
            TotalPublications = totalPublications,
            TotalCourses = totalCourses,
            ByDepartment = byDepartment,
        });
    }

    [HttpGet("publications-summary")]
    public async Task<IActionResult> GetPublicationsSummary()
    {
        var semester = await ControllerExtensions.GetCurrentSemesterAsync(_context);

        string currentYearText = "";
        if (semester != null)
        {
            var academicYear = await _context.AcademicYears.FindAsync(semester.AcademicYearId);
            currentYearText = academicYear?.YearName?.Split('/')[0] ?? "";
        }

        var departments = await _context.Departments.ToListAsync();
        var result = new List<PublicationsByDepartmentDto>();

        foreach (var dept in departments)
        {
            var query = _context.Publications
                .Include(p => p.Faculty)
                .Where(p => p.Faculty!.DepartmentId == dept.DepartmentId);

            if (!string.IsNullOrEmpty(currentYearText))
                query = query.Where(p => p.PublicationYear == currentYearText);

            var publications = await query
                .OrderByDescending(p => p.PublicationYear)
                .Select(p => new PublicationSummaryItemDto
                {
                    Title = p.Title,
                    FacultyName = p.Faculty!.FullName,
                    PublicationYear = p.PublicationYear,
                    Status = p.Status,
                })
                .ToListAsync();

            result.Add(new PublicationsByDepartmentDto
            {
                Department = dept.DepartmentName,
                Count = publications.Count,
                Publications = publications,
            });
        }

        return Ok(result);
    }

        [HttpGet("summaries")]
        public async Task<IActionResult> GetDepartmentSummaries()
        {
            var departments = await _context.Departments.ToListAsync();
            var semester = await ControllerExtensions.GetCurrentSemesterAsync(_context);
            var result = new List<DepartmentSummaryDto>();

            foreach (var dept in departments)
            {
                var faculties = await _context.Faculties.Where(f => f.DepartmentId == dept.DepartmentId).ToListAsync();

                int submittedCount = 0;
                foreach (var f in faculties)
                {
                    var submission = semester == null ? null : await _context.SemesterSubmissions
                        .FirstOrDefaultAsync(s => s.FacultyId == f.FacultyId && s.SemesterId == semester.SemesterId);
                    if (submission?.Status == "Submitted" || submission?.Status == "Approved") submittedCount++;
                }

                var facultyIds = faculties.Select(f => f.FacultyId).ToList();
                var publicationsCount = await _context.Publications.CountAsync(p => facultyIds.Contains(p.FacultyId));

                result.Add(new DepartmentSummaryDto
                {
                    Department = dept.DepartmentName,
                    Faculty = faculties.Count,
                    Submitted = submittedCount,
                    Publications = publicationsCount,
                });
            }

            return Ok(result);
        }

        [HttpGet("summaries/{department}/download")]
        public async Task<IActionResult> DownloadSummary(string department)
        {
            var dept = await _context.Departments.FirstOrDefaultAsync(d => d.DepartmentName == department);
            if (dept == null) return NotFound();

            var faculties = await _context.Faculties
                .Include(f => f.Department)
                .Where(f => f.DepartmentId == dept.DepartmentId)
                .ToListAsync();

            var bytes = _reportService.GenerateFacultyPdf($"{department} — Faculty Summary", faculties, f => f.Position);
            return File(bytes, "application/pdf", $"{department}-summary.pdf");
        }
    }
}
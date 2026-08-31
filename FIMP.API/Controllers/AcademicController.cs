using FIMP.API.Data;
using FIMP.API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FIMP.API.Helpers;

namespace FIMP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AcademicController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AcademicController(AppDbContext context) => _context = context;

        [HttpGet("years")]
        public async Task<IActionResult> GetYears()
        {
            var years = await _context.AcademicYears
                .OrderByDescending(y => y.AcademicYearId)
                .Select(y => new AcademicYearDto { Id = y.AcademicYearId, YearName = y.YearName })
                .ToListAsync();

            return Ok(years);
        }

        [HttpGet("semesters")]
        public async Task<IActionResult> GetSemesters(int academicYearId)
        {
            var semesters = await _context.Semesters
                .Where(s => s.AcademicYearId == academicYearId)
                .Select(s => new SemesterDto { Id = s.SemesterId, SemesterName = s.SemesterName })
                .ToListAsync();

            return Ok(semesters);
        }

        [HttpGet("current")]
        public async Task<IActionResult> GetCurrent()
        {
            var semester = await ControllerExtensions.GetCurrentSemesterAsync(_context);
            if (semester == null) return NotFound();

            var year = await _context.AcademicYears.FindAsync(semester.AcademicYearId);

            return Ok(new CurrentAcademicDto
            {
                AcademicYearId = semester.AcademicYearId,
                AcademicYearName = year?.YearName ?? "",
                SemesterId = semester.SemesterId,
                SemesterName = semester.SemesterName,
            });
        }
    }
}
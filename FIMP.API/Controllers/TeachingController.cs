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
    public class TeachingInfoController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TeachingInfoController(AppDbContext context) => _context = context;

        private async Task<FacultySemester> GetOrCreateFacultySemesterAsync(int facultyId, int semesterId)
        {
            var fs = await _context.FacultySemesters
                .FirstOrDefaultAsync(x => x.FacultyId == facultyId && x.SemesterId == semesterId);

            if (fs == null)
            {
                fs = new FacultySemester { FacultyId = facultyId, SemesterId = semesterId };
                _context.FacultySemesters.Add(fs);
                await _context.SaveChangesAsync();
            }
            return fs;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMine()
        {
            var faculty = await this.GetCurrentFacultyAsync(_context);
            if (faculty == null) return NotFound();

            var records = await _context.Teachings
                .Include(t => t.Course)
                .Include(t => t.FacultySemester).ThenInclude(fs => fs!.Semester).ThenInclude(s => s!.AcademicYear)
                .Where(t => t.FacultySemester!.FacultyId == faculty.FacultyId)
                .Select(t => new TeachingDto
                {
                    Id = t.TeachingId,
                    AcademicYearId = t.FacultySemester!.Semester!.AcademicYearId,
                    SemesterId = t.FacultySemester.SemesterId,
                    AcademicYear = t.FacultySemester.Semester.AcademicYear!.YearName,
                    Semester = t.FacultySemester.Semester.SemesterName,
                    CourseCode = t.Course!.CourseCode,
                    CourseName = t.Course.CourseName,
                    Sections = t.NumOfSections,
                    Students = t.NumOfStudents,
                    LabSupervision = t.LabSupervisor,
                })
                .ToListAsync();

            return Ok(records);
        }

        [HttpGet("my-courses")]
        public async Task<IActionResult> GetMyCourses(int semesterId)
        {
            var faculty = await this.GetCurrentFacultyAsync(_context);
            if (faculty == null) return NotFound();

            var rows = await _context.Teachings
                .Include(t => t.Course)
                .Where(t => t.FacultySemester!.FacultyId == faculty.FacultyId && t.FacultySemester.SemesterId == semesterId)
                .Select(t => new { t.Course!.CourseId, t.Course.CourseCode, t.Course.CourseName })
                .ToListAsync();

            var distinctCourses = rows
                .GroupBy(c => c.CourseId)
                .Select(g => new CourseOptionDto { Id = g.Key, CourseCode = g.First().CourseCode, CourseName = g.First().CourseName })
                .ToList();

            return Ok(distinctCourses);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTeachingDto dto)
        {
            var faculty = await this.GetCurrentFacultyAsync(_context);
            if (faculty == null) return NotFound();

            var currentSemester = await ControllerExtensions.GetCurrentSemesterAsync(_context);
            if (currentSemester == null) return BadRequest(new { message = "No active semester is defined in the system" });
            
            var fs = await GetOrCreateFacultySemesterAsync(faculty.FacultyId, currentSemester.SemesterId);

            var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseCode == dto.CourseCode);
            if (course == null)
            {
                course = new Course
                {
                    CourseCode = dto.CourseCode,
                    CourseName = dto.CourseName,
                    DepartmentId = faculty.DepartmentId,
                };
                _context.Courses.Add(course);
                await _context.SaveChangesAsync();
            }

            var teaching = new Teaching
            {
                FacultySemesterId = fs.FacultySemesterId,
                CourseId = course.CourseId,
                NumOfSections = dto.Sections,
                NumOfStudents = dto.Students,
                LabSupervisor = dto.LabSupervision,
            };
            _context.Teachings.Add(teaching);
            await _context.SaveChangesAsync();

            return Ok(new { id = teaching.TeachingId });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateTeachingDto dto)
        {
            var teaching = await _context.Teachings
                .Include(t => t.Course)
                .Include(t => t.FacultySemester)
                .FirstOrDefaultAsync(t => t.TeachingId == id);

            if (teaching == null) return NotFound();

            var currentSemester = await ControllerExtensions.GetCurrentSemesterAsync(_context);
            if (currentSemester == null || teaching.FacultySemester!.SemesterId != currentSemester.SemesterId)
                return BadRequest(new { message = "You can only edit courses from the current semester" });

            teaching.NumOfSections = dto.Sections;
            teaching.NumOfStudents = dto.Students;
            teaching.LabSupervisor = dto.LabSupervision;
            if (teaching.Course != null) teaching.Course.CourseName = dto.CourseName;

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var teaching = await _context.Teachings
                .Include(t => t.FacultySemester)
                .FirstOrDefaultAsync(t => t.TeachingId == id);

            if (teaching == null) return NotFound();

            var currentSemester = await ControllerExtensions.GetCurrentSemesterAsync(_context);
            if (currentSemester == null || teaching.FacultySemester!.SemesterId != currentSemester.SemesterId)
                return BadRequest(new { message = "You can only delete courses from the current semester" });

            _context.Teachings.Remove(teaching);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
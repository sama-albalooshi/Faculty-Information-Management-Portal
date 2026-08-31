using FIMP.API.Data;
using FIMP.API.DTOs;
using FIMP.API.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FIMP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FacultyProfileController : ControllerBase
    {
        private readonly AppDbContext _context;
        public FacultyProfileController(AppDbContext context) => _context = context;

        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = this.GetUserId();
            var faculty = await _context.Faculties
                .Include(f => f.Department)
                .Include(f => f.User)
                .FirstOrDefaultAsync(f => f.UserId == userId);

            if (faculty == null) return NotFound();

            return Ok(new FacultyProfileDto
            {
                Id = faculty.FacultyId,
                FullName = faculty.FullName,
                Department = faculty.Department?.DepartmentName ?? "",
                OfficeNumber = faculty.OfficeNumber,
                OfficeHours = faculty.OfficeHours,
                Email = faculty.User?.Email ?? "",
                Position = faculty.Position,
                HighestQualification = faculty.HighestQualification,
                Specialization = faculty.Specialization,
                ResearchInterests = faculty.ResearchInterests,
                LinkedIn = faculty.LinkedIn,
                Biography = faculty.Biography,
                PhotoUrl = faculty.ProfilePhotoUrl,
            });
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateMyProfile(UpdateFacultyProfileDto dto)
        {
            var userId = this.GetUserId();
            var faculty = await _context.Faculties.FirstOrDefaultAsync(f => f.UserId == userId);
            if (faculty == null) return NotFound();

            var dept = await _context.Departments.FirstOrDefaultAsync(d => d.DepartmentName == dto.Department);

            faculty.FullName = dto.FullName;
            if (dept != null) faculty.DepartmentId = dept.DepartmentId;
            faculty.OfficeNumber = dto.OfficeNumber;
            faculty.OfficeHours = dto.OfficeHours;
            faculty.Position = dto.Position;
            faculty.HighestQualification = dto.HighestQualification;
            faculty.Specialization = dto.Specialization;
            faculty.ResearchInterests = dto.ResearchInterests;
            faculty.LinkedIn = dto.LinkedIn;
            faculty.Biography = dto.Biography;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user != null)
            {
                user.FullName = dto.FullName;
            }

            await _context.SaveChangesAsync();
            return Ok();
    }       

        [HttpPost("me/photo")]
        public async Task<IActionResult> UploadPhoto(IFormFile photo)
        {
            var userId = this.GetUserId();
            var faculty = await _context.Faculties.FirstOrDefaultAsync(f => f.UserId == userId);
            if (faculty == null) return NotFound();

            var uploadsPath = Path.Combine("wwwroot", "uploads", "photos");
            Directory.CreateDirectory(uploadsPath);

            var fileName = $"{faculty.FacultyId}_{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await photo.CopyToAsync(stream);
            }

            faculty.ProfilePhotoUrl = $"/uploads/photos/{fileName}";
            await _context.SaveChangesAsync();

            return Ok(new { photoUrl = faculty.ProfilePhotoUrl });
        }

        [HttpGet("me/completion")]
        public async Task<IActionResult> GetMyCompletion()
        {
            var faculty = await this.GetCurrentFacultyAsync(_context);
            if (faculty == null) return NotFound();

            var (percentage, _) = await ControllerExtensions.GetCompletionDetailsAsync(_context, faculty.FacultyId);
            return Ok(new { percentage });
        }
            }
}
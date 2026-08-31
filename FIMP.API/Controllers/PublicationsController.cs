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
    public class PublicationsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PublicationsController(AppDbContext context) => _context = context;

        [HttpGet("me")]
        public async Task<IActionResult> GetMine()
        {
            var faculty = await this.GetCurrentFacultyAsync(_context);
            if (faculty == null) return NotFound();

            var records = await _context.Publications
                .Where(p => p.FacultyId == faculty.FacultyId)
                .Select(p => new PublicationDto
                {
                    Id = p.PublicationId,
                    Title = p.Title,
                    Authors = p.Authors,
                    Publisher = p.Publisher,
                    PublicationYear = p.PublicationYear,
                    Doi = p.Doi,
                    Status = p.Status,
                    PdfUrl = p.PdfUrl,
                })
                .ToListAsync();

            return Ok(records);
        }

        [HttpPost]
        [HttpPost]
public async Task<IActionResult> Create([FromForm] PublicationForm form)
{
    var faculty = await this.GetCurrentFacultyAsync(_context);
    if (faculty == null) return NotFound();

    if (string.IsNullOrWhiteSpace(form.Title) || string.IsNullOrWhiteSpace(form.Authors) ||
        string.IsNullOrWhiteSpace(form.Publisher) || string.IsNullOrWhiteSpace(form.PublicationYear) ||
        string.IsNullOrWhiteSpace(form.Doi) || string.IsNullOrWhiteSpace(form.Status))
    {
        return BadRequest(new { message = "All publication details are required" });
    }

    string pdfUrl = "";
    if (form.Pdf != null)
        pdfUrl = await SavePdfAsync(form.Pdf);

    var publication = new Publication
    {
        FacultyId = faculty.FacultyId,
        Title = form.Title,
        Authors = form.Authors,
        Publisher = form.Publisher,
        PublicationYear = form.PublicationYear,
        Doi = form.Doi,
        Status = form.Status,
        PdfUrl = pdfUrl,
    };
    _context.Publications.Add(publication);
    await _context.SaveChangesAsync();

    return Ok(new { id = publication.PublicationId });
}
        [HttpPut("{id}")]
public async Task<IActionResult> Update(int id, [FromForm] PublicationForm form)
{
    var publication = await _context.Publications.FindAsync(id);
    if (publication == null) return NotFound();

    if (string.IsNullOrWhiteSpace(form.Title) || string.IsNullOrWhiteSpace(form.Authors) ||
        string.IsNullOrWhiteSpace(form.Publisher) || string.IsNullOrWhiteSpace(form.PublicationYear) ||
        string.IsNullOrWhiteSpace(form.Doi) || string.IsNullOrWhiteSpace(form.Status))
    {
        return BadRequest(new { message = "All publication details are required" });
    }

    publication.Title = form.Title;
    publication.Authors = form.Authors;
    publication.Publisher = form.Publisher;
    publication.PublicationYear = form.PublicationYear;
    publication.Doi = form.Doi;
    publication.Status = form.Status;

    if (form.Pdf != null)
        publication.PdfUrl = await SavePdfAsync(form.Pdf);

    await _context.SaveChangesAsync();
    return Ok();
}

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var publication = await _context.Publications.FindAsync(id);
            if (publication == null) return NotFound();

            _context.Publications.Remove(publication);
            await _context.SaveChangesAsync();
            return Ok();
        }

        private async Task<string> SavePdfAsync(IFormFile file)
        {
            var uploadsPath = Path.Combine("wwwroot", "uploads", "documents");
            Directory.CreateDirectory(uploadsPath);
            var fileName = $"pub_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/documents/{fileName}";
        }
    }
}
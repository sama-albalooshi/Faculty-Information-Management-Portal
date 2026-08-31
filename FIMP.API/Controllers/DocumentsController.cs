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
    public class DocumentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public DocumentsController(AppDbContext context) => _context = context;

        [HttpGet("me")]
        public async Task<IActionResult> GetMine()
        {
            var faculty = await this.GetCurrentFacultyAsync(_context);
            if (faculty == null) return NotFound();

            var records = await _context.Documents
                .Include(d => d.DocumentType)
                .Where(d => d.FacultyId == faculty.FacultyId)
                .OrderByDescending(d => d.UploadedAt)
                .Select(d => new DocumentDto
                {
                    Id = d.DocumentId,
                    FileName = d.FileName,
                    DocumentType = d.DocumentType!.TypeName,
                    FilePath = d.FilePath,
                    UploadedAt = d.UploadedAt,
                })
                .ToListAsync();

            return Ok(records);
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file, [FromForm] string documentType)
        {
            var faculty = await this.GetCurrentFacultyAsync(_context);
            if (faculty == null) return NotFound();

            var docType = await _context.DocumentTypes.FirstOrDefaultAsync(d => d.TypeName == documentType);
            if (docType == null) return BadRequest(new { message = "Document type not found" });

            if (documentType == "CV")
            {
                var existingCv = await _context.Documents
                    .AnyAsync(d => d.FacultyId == faculty.FacultyId && d.DocumentTypeId == docType.DocumentTypeId);
                if (existingCv)
                    return BadRequest(new { message = "A CV has already been uploaded. Please delete it first before uploading a new one." });
            }

            var uploadsPath = Path.Combine("wwwroot", "uploads", "documents");
            Directory.CreateDirectory(uploadsPath);

            var fileName = $"{faculty.FacultyId}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var document = new Document
            {
                FacultyId = faculty.FacultyId,
                DocumentTypeId = docType.DocumentTypeId,
                FileName = file.FileName,
                FilePath = $"/uploads/documents/{fileName}",
                UploadedAt = DateTime.UtcNow,
            };
            _context.Documents.Add(document);
            await _context.SaveChangesAsync();

            return Ok(new { id = document.DocumentId });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var document = await _context.Documents.FindAsync(id);
            if (document == null) return NotFound();

            var links = _context.PublicationDocuments.Where(pd => pd.DocumentId == id);
            _context.PublicationDocuments.RemoveRange(links);

            _context.Documents.Remove(document);
            await _context.SaveChangesAsync();

            var fullPath = Path.Combine("wwwroot", document.FilePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString()));
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);

            return Ok();
        }
    }
}
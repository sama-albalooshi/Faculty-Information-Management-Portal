using FIMP.API.Data;
using FIMP.API.DTOs;
using FIMP.API.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using FIMP.API.Services;
using FIMP.API.Models;
namespace FIMP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrator")]
    public class AdminController : ControllerBase
    {
        
        private readonly AppDbContext _context;
        private readonly ReportService _reportService;

        public AdminController(AppDbContext context, ReportService reportService)
        {
            _context = context;
            _reportService = reportService;
        }

        [HttpGet("faculty")]
        public async Task<IActionResult> GetAllFaculty(string? search, string? status, string? department)
        {
            var query = _context.Faculties
                .Include(f => f.Department)
                .Include(f => f.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(f => f.FullName.Contains(search));

            if (!string.IsNullOrWhiteSpace(department) && department != "all")
                query = query.Where(f => f.Department!.DepartmentName == department);

            var faculties = await query.ToListAsync();
            var semester = await ControllerExtensions.GetCurrentSemesterAsync(_context);

            var result = new List<FacultyRecordDto>();
            foreach (var f in faculties)
            {
                var percentage = semester == null ? 0 : await ControllerExtensions.GetSemesterSubmissionCompletionAsync(_context, f.FacultyId, semester.SemesterId);

                var submission = semester == null ? null : await _context.SemesterSubmissions
                    .FirstOrDefaultAsync(s => s.FacultyId == f.FacultyId && s.SemesterId == semester.SemesterId);

                var recordStatus = submission?.Status ?? "Draft";

                if (!string.IsNullOrWhiteSpace(status) && recordStatus != status) continue;

                result.Add(new FacultyRecordDto
                {
                    Id = f.FacultyId,
                    FullName = f.FullName,
                    Department = f.Department?.DepartmentName ?? "",
                    Email = f.User?.Email ?? "",
                    Position = f.Position,
                    CompletionPercentage = percentage,
                    Status = recordStatus,
                    Approved = recordStatus == "Approved",
                });
            }

            return Ok(result);
        }

        [HttpGet("faculty/{id}")]
        public async Task<IActionResult> GetFacultyDetail(int id)
        {
            var f = await _context.Faculties
                .Include(x => x.Department)
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.FacultyId == id);

            if (f == null) return NotFound();

            var (percentage, _) = await ControllerExtensions.GetCompletionDetailsAsync(_context, id);

            return Ok(new FacultyRecordDto
            {
                Id = f.FacultyId,
                FullName = f.FullName,
                Department = f.Department?.DepartmentName ?? "",
                Email = f.User?.Email ?? "",
                Position = f.Position,
                CompletionPercentage = percentage,
            });
        }

        [HttpPost("faculty/{id}/approve")]
        public async Task<IActionResult> ApproveSubmission(int id)
        {
            var semester = await ControllerExtensions.GetCurrentSemesterAsync(_context);
            if (semester == null) return NotFound();

            var submission = await _context.SemesterSubmissions
                .FirstOrDefaultAsync(s => s.FacultyId == id && s.SemesterId == semester.SemesterId);

            if (submission == null) return NotFound(new { message = "ما فيه تسليم لهذا العضو بعد" });

            submission.Status = "Approved";
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("dashboard/stats")]
        public async Task<IActionResult> GetStats()
        {
            var faculties = await _context.Faculties.ToListAsync();
            var semester = await ControllerExtensions.GetCurrentSemesterAsync(_context);

            int submitted = 0, draft = 0, incomplete = 0;

            foreach (var f in faculties)
            {
                var (percentage, _) = await ControllerExtensions.GetCompletionDetailsAsync(_context, f.FacultyId);
                if (percentage < 100) incomplete++;

                var submission = semester == null ? null : await _context.SemesterSubmissions
                    .FirstOrDefaultAsync(s => s.FacultyId == f.FacultyId && s.SemesterId == semester.SemesterId);

                if (submission?.Status == "Submitted" || submission?.Status == "Approved") submitted++;
                else draft++;
            }

            return Ok(new AdminStatsDto
            {
                Total = faculties.Count,
                Submitted = submitted,
                Draft = draft,
                Incomplete = incomplete,
            });
        }
        private static readonly Dictionary<string, string> ReminderMessages = new()
{
    ["UpdateProfile"] = "Please update your profile information on FIMP.",
    ["SubmitSemesterReport"] = "Please submit your semester report on FIMP before the deadline.",
};

        private async Task<bool> IsCandidateForType(int facultyId, string type, Semester? semester)
{
    switch (type)
    {
        case "UpdateProfile":
            var (percentage, _) = await ControllerExtensions.GetCompletionDetailsAsync(_context, facultyId);
            return percentage < 100;

        case "SubmitSemesterReport":
            if (semester == null) return false;
            var submission = await _context.SemesterSubmissions
                .FirstOrDefaultAsync(s => s.FacultyId == facultyId && s.SemesterId == semester.SemesterId);
            return submission == null || (submission.Status != "Submitted" && submission.Status != "Approved");

        default:
            return false;
    }
}

        [HttpGet("reminders/candidates")]
        public async Task<IActionResult> GetCandidates(string type)
        {
            var faculties = await _context.Faculties.Include(f => f.Department).ToListAsync();
            var semester = await ControllerExtensions.GetCurrentSemesterAsync(_context);

            var result = new List<ReminderCandidateDto>();
            foreach (var f in faculties)
            {
                if (await IsCandidateForType(f.FacultyId, type, semester))
                {
                    var lastNotification = await _context.Notifications
                        .Where(n => n.UserId == f.UserId && n.Type == type)
                        .OrderByDescending(n => n.CreateDate)
                        .FirstOrDefaultAsync();

                    result.Add(new ReminderCandidateDto
                    {
                        Id = f.FacultyId,
                        FullName = f.FullName,
                        Department = f.Department?.DepartmentName ?? "",
                        Detail = type switch
                        {
                            "UpdateProfile" => "Incomplete profile",
                            "SubmitSemesterReport" => "Not submitted",
                            "MissingPiloReport" => "No PILO record",
                            "MissingPublicationDetails" => "No publications",
                            _ => "",
                        },
                        SentAt = lastNotification == null ? null : DateTime.SpecifyKind(lastNotification.CreateDate, DateTimeKind.Utc),
                    });
                }
            }

            return Ok(result);
        }


        [HttpPost("reminders/bulk")]
        public async Task<IActionResult> SendBulkReminders(SendReminderRequest request)
        {
            var faculties = await _context.Faculties.ToListAsync();
            var semester = await ControllerExtensions.GetCurrentSemesterAsync(_context);
            var message = ReminderMessages.GetValueOrDefault(request.Type, "Please check your information on FIMP.");

            foreach (var f in faculties)
            {
                if (await IsCandidateForType(f.FacultyId, request.Type, semester))
                {
                    _context.Notifications.Add(new Models.Notification
                    {
                        UserId = f.UserId,
                        Type = request.Type,
                        Message = message,
                    });
                }
            }
            await _context.SaveChangesAsync();

            return Ok();
        }

[HttpGet("reports/generate")]
public async Task<IActionResult> GenerateReport(string type, string format, string? department)
{
    var facultyQuery = _context.Faculties.Include(f => f.Department).AsQueryable();
    if (!string.IsNullOrWhiteSpace(department) && department != "all")
        facultyQuery = facultyQuery.Where(f => f.Department!.DepartmentName == department);

    var faculties = await facultyQuery.ToListAsync();

    if (type == "teaching-load")
    {
        var currentSemester = await ControllerExtensions.GetCurrentSemesterAsync(_context);

        var data = new List<(Models.Faculty, List<Models.Teaching>)>();
        foreach (var f in faculties)
        {
            var query = _context.Teachings
                .Include(t => t.Course)
                .Include(t => t.FacultySemester)
                .Where(t => t.FacultySemester!.FacultyId == f.FacultyId);

            if (currentSemester != null)
                query = query.Where(t => t.FacultySemester!.SemesterId == currentSemester.SemesterId);

            var teachings = await query.ToListAsync();
            data.Add((f, teachings));
        }

        if (format == "excel")
        {
            var bytes = _reportService.GenerateTeachingLoadExcel(data);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "teaching-load.xlsx");
        }
        else
        {
            var bytes = _reportService.GenerateTeachingLoadPdf(data);
            return File(bytes, "application/pdf", "teaching-load.pdf");
        }
    }

    if (type == "publications")
    {
        var data = new List<(Models.Faculty, List<Models.Publication>)>();
        foreach (var f in faculties)
        {
            var pubs = await _context.Publications
                .Where(p => p.FacultyId == f.FacultyId)
                .ToListAsync();
            data.Add((f, pubs));
        }

        if (format == "excel")
        {
            var bytes = _reportService.GeneratePublicationsExcel(data);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "publications.xlsx");
        }
        else
        {
            var bytes = _reportService.GeneratePublicationsPdf(data);
            return File(bytes, "application/pdf", "publications.pdf");
        }
    }

    // faculty-summary
    var title = "Faculty Summary Report";

    if (format == "excel")
    {
        var bytes2 = _reportService.GenerateFacultyExcel(title, faculties, f => f.Department?.DepartmentName ?? "");
        return File(bytes2, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{type}.xlsx");
    }
    else
    {
        var bytes2 = _reportService.GenerateFacultyPdf(title, faculties, f => f.Department?.DepartmentName ?? "");
        return File(bytes2, "application/pdf", $"{type}.pdf");
    }
}
        }
    }

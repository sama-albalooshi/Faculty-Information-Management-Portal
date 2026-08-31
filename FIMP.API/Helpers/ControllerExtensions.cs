using System.Security.Claims;
using FIMP.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FIMP.API.Models;

namespace FIMP.API.Helpers
{
    public static class ControllerExtensions
    {
        public static string? GetUserId(this ControllerBase controller) =>
            controller.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        public static async Task<Faculty?> GetCurrentFacultyAsync(this ControllerBase controller, AppDbContext context)
        {
            var userId = controller.GetUserId();
            if (userId == null) return null;
            return await context.Faculties.FirstOrDefaultAsync(f => f.UserId == userId);
        }

        public static async Task<Semester?> GetCurrentSemesterAsync(AppDbContext context)
        {
            var today = DateTime.UtcNow.Date;

            var current = await context.Semesters
                .Where(s => s.StartDate <= today && s.EndDate >= today)
                .OrderByDescending(s => s.SemesterId)
                .FirstOrDefaultAsync();

            if (current != null) return current;

            return await context.Semesters.OrderByDescending(s => s.SemesterId).FirstOrDefaultAsync();
        }
                public static async Task<(int Percentage, List<string> Missing)> GetCompletionDetailsAsync(AppDbContext context, int facultyId)
        {
            var faculty = await context.Faculties.FindAsync(facultyId);
            var missing = new List<string>();

            if (string.IsNullOrWhiteSpace(faculty?.Position)) missing.Add("Position");
            if (string.IsNullOrWhiteSpace(faculty?.Specialization)) missing.Add("Specialization");
            if (string.IsNullOrWhiteSpace(faculty?.HighestQualification)) missing.Add("Highest Qualification");
            if (string.IsNullOrWhiteSpace(faculty?.OfficeNumber)) missing.Add("Office Number");
            if (string.IsNullOrWhiteSpace(faculty?.OfficeHours)) missing.Add("Office Hours");
            if (string.IsNullOrWhiteSpace(faculty?.ResearchInterests)) missing.Add("Research Interests");
            if (string.IsNullOrWhiteSpace(faculty?.Biography)) missing.Add("Biography");
            if (string.IsNullOrWhiteSpace(faculty?.LinkedIn)) missing.Add("LinkedIn");
            if (string.IsNullOrWhiteSpace(faculty?.ProfilePhotoUrl)) missing.Add("Profile Photo");

            int total = 9;
            int filled = total - missing.Count;
            int percentage = (int)Math.Round((double)filled / total * 100);

            return (percentage, missing);
        }

        public static async Task<bool> HasPiloForAllCoursesAsync(AppDbContext context, int facultyId, int semesterId)
        {
            var courseIds = await context.Teachings
                .Where(t => t.FacultySemester!.FacultyId == facultyId && t.FacultySemester.SemesterId == semesterId)
                .Select(t => t.CourseId)
                .Distinct()
                .ToListAsync();

            if (courseIds.Count == 0) return false;

            foreach (var courseId in courseIds)
            {
                var hasAssessment = await context.Assessments
                    .AnyAsync(a => a.FacultyId == facultyId && a.SemesterId == semesterId && a.CourseId == courseId);
                if (!hasAssessment) return false;
            }

            return true;
        }

        public static async Task<int> GetSemesterSubmissionCompletionAsync(AppDbContext context, int facultyId, int semesterId)
        {
            int total = 2, filled = 0;

            var hasTeaching = await context.Teachings.AnyAsync(t => t.FacultySemester!.FacultyId == facultyId && t.FacultySemester.SemesterId == semesterId);
            if (hasTeaching) filled++;

            var piloComplete = await HasPiloForAllCoursesAsync(context, facultyId, semesterId);
            if (piloComplete) filled++;

            return (int)Math.Round((double)filled / total * 100);
        }
    }
        
}
namespace FIMP.API.DTOs
{
    public class AssessmentDto
    {
        public int Id { get; set; }
        public int AcademicYearId { get; set; }
        public int SemesterId { get; set; }
        public string AcademicYear { get; set; } = "";
        public string Semester { get; set; } = "";
        public int CourseId { get; set; }
        public string Course { get; set; } = "";
        public string PiloResults { get; set; } = "";
        public decimal AchievementPercentage { get; set; }
        public string SheetUrl { get; set; } = "";
    }

    public class CreateAssessmentForm
    {
        public int CourseId { get; set; }
        public string PiloResults { get; set; } = "";
        public decimal AchievementPercentage { get; set; }
        public IFormFile? Sheet { get; set; }
    }
}
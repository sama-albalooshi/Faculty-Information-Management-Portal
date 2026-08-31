namespace FIMP.API.Models
{
    public class Assessment
    {
        public int AssessmentId { get; set; }

        public int FacultyId { get; set; }
        public Faculty? Faculty { get; set; }

        public int SemesterId { get; set; }
        public Semester? Semester { get; set; }

        public int CourseId { get; set; }
        public Course? Course { get; set; }

        public string ImprovementActions { get; set; } = string.Empty;
        public string PiloCode { get; set; } = string.Empty;
        public string CiloCode { get; set; } = string.Empty;
        public decimal AchievementPercentage { get; set; }
        public string SheetUrl { get; set; } = string.Empty;
    }
}
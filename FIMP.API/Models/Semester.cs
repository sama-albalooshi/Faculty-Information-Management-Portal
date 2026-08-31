namespace FIMP.API.Models
{
    public class Semester
    {
        public int SemesterId { get; set; }

        public int AcademicYearId { get; set; }
        public AcademicYear? AcademicYear { get; set; }

        public string SemesterName { get; set; } = string.Empty; // First, Second, Summer
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
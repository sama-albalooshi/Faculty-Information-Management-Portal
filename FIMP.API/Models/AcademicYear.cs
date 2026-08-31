namespace FIMP.API.Models
{
    public class AcademicYear
    {
        public int AcademicYearId { get; set; }
        public string YearName { get; set; } = string.Empty; // "2025/2026"
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public ICollection<Semester> Semesters { get; set; } = new List<Semester>();
    }
}
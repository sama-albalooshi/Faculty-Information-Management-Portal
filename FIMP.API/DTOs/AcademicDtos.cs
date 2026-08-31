namespace FIMP.API.DTOs
{
    public class AcademicYearDto
    {
        public int Id { get; set; }
        public string YearName { get; set; } = "";
    }

    public class SemesterDto
    {
        public int Id { get; set; }
        public string SemesterName { get; set; } = "";
    }

    public class CourseOptionDto
    {
        public int Id { get; set; }
        public string CourseCode { get; set; } = "";
        public string CourseName { get; set; } = "";
    }

    public class CurrentAcademicDto
    {
        public int AcademicYearId { get; set; }
        public string AcademicYearName { get; set; } = "";
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = "";
    }
}
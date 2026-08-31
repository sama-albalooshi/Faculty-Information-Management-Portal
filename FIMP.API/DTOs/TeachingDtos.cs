namespace FIMP.API.DTOs
{
    public class TeachingDto
    {
        public int Id { get; set; }
        public int AcademicYearId { get; set; }
        public int SemesterId { get; set; }
        public string AcademicYear { get; set; } = "";
        public string Semester { get; set; } = "";
        public string CourseCode { get; set; } = "";
        public string CourseName { get; set; } = "";
        public int Sections { get; set; }
        public int Students { get; set; }
        public string LabSupervision { get; set; } = "";
    }

    public class CreateTeachingDto
    {
        public string CourseCode { get; set; } = "";
        public string CourseName { get; set; } = "";
        public int Sections { get; set; }
        public int Students { get; set; }
        public string LabSupervision { get; set; } = "";
    }
}
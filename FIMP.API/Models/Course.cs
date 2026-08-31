namespace FIMP.API.Models
{
    public class Course
    {
        public int CourseId { get; set; }

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        public string CourseCode { get; set; } = string.Empty; // ITCS 214
        public string CourseName { get; set; } = string.Empty;
    }
}
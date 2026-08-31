namespace FIMP.API.DTOs
{
    public class DepartmentStatDto
    {
        public string Department { get; set; } = "";
        public int Faculty { get; set; }
        public int CompletionRate { get; set; }
    }

    public class DeanStatisticsDto
    {
        public int TotalFaculty { get; set; }
        public int SubmissionRate { get; set; }
        public int TotalPublications { get; set; }
        public int TotalCourses { get; set; }
        public List<DepartmentStatDto> ByDepartment { get; set; } = new();
    }

    public class DepartmentSummaryDto
    {
        public string Department { get; set; } = "";
        public int Faculty { get; set; }
        public int Submitted { get; set; }
        public int Publications { get; set; }
    }

    public class PublicationsByDepartmentDto
    {
        public string Department { get; set; } = "";
        public int Count { get; set; }
        public List<PublicationSummaryItemDto> Publications { get; set; } = new();
    }

    public class PublicationSummaryItemDto
    {
        public string Title { get; set; } = "";
        public string FacultyName { get; set; } = "";
        public string PublicationYear { get; set; } = "";
        public string Status { get; set; } = "";
    }
}
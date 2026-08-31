namespace FIMP.API.DTOs
{
    public class SemesterSubmissionDto
    {
        public string Semester { get; set; } = "";
        public int CompletionPercentage { get; set; }
        public string Status { get; set; } = "";
        public DateTime? SubmissionDate { get; set; }
    }
}
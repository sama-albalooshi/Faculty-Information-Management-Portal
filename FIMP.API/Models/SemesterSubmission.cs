namespace FIMP.API.Models
{
    public class SemesterSubmission
    {
        public int SemesterSubmissionId { get; set; }

        public int FacultyId { get; set; }
        public Faculty? Faculty { get; set; }

        public int SemesterId { get; set; }
        public Semester? Semester { get; set; }

        public DateTime? SubmissionDate { get; set; }
        public decimal CompletionPercentage { get; set; }
        public string Status { get; set; } = "Draft";
    }
}
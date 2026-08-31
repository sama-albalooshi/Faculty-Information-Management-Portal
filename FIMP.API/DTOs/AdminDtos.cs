namespace FIMP.API.DTOs
{
    public class FacultyRecordDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Department { get; set; } = "";
        public string Email { get; set; } = "";
        public string Position { get; set; } = "";
        public int CompletionPercentage { get; set; }
        public string Status { get; set; } = "";
        public bool Approved { get; set; }
    }

    public class AdminStatsDto
    {
        public int Total { get; set; }
        public int Submitted { get; set; }
        public int Draft { get; set; }
        public int Incomplete { get; set; }
    }

    public class IncompleteFacultyDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public int CompletionPercentage { get; set; }
        public List<string> MissingFields { get; set; } = new();
    }
    public class ReminderCandidateDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Department { get; set; } = "";
        public string Detail { get; set; } = "";
        public DateTime? SentAt { get; set; }
    }

    public class SendReminderRequest
    {
        public string Type { get; set; } = "";
    }
}
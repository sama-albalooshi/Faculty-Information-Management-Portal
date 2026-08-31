namespace FIMP.API.Models
{
    public class Faculty
    {
        public int FacultyId { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        public string FullName { get; set; } = string.Empty;
        public string OfficeNumber { get; set; } = string.Empty;
        public string OfficeHours { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string HighestQualification { get; set; } = string.Empty;
        public string ResearchInterests { get; set; } = string.Empty;
        public string LinkedIn { get; set; } = string.Empty;
        public string Biography { get; set; } = string.Empty;
        public string ProfilePhotoUrl { get; set; } = string.Empty;
    }
}
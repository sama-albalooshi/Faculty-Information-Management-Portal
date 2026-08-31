namespace FIMP.API.DTOs
{
    public class FacultyProfileDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Department { get; set; } = "";
        public string OfficeNumber { get; set; } = "";
        public string OfficeHours { get; set; } = "";
        public string Email { get; set; } = "";
        public string Position { get; set; } = "";
        public string HighestQualification { get; set; } = "";
        public string Specialization { get; set; } = "";
        public string ResearchInterests { get; set; } = "";
        public string LinkedIn { get; set; } = "";
        public string Biography { get; set; } = "";
        public string PhotoUrl { get; set; } = "";
    }

    public class UpdateFacultyProfileDto
    {
        public string FullName { get; set; } = "";
        public string Department { get; set; } = "";
        public string OfficeNumber { get; set; } = "";
        public string OfficeHours { get; set; } = "";
        public string Position { get; set; } = "";
        public string HighestQualification { get; set; } = "";
        public string Specialization { get; set; } = "";
        public string ResearchInterests { get; set; } = "";
        public string LinkedIn { get; set; } = "";
        public string Biography { get; set; } = "";
    }
}
namespace FIMP.API.Models
{
    public class Teaching
    {
        public int TeachingId { get; set; }

        public int FacultySemesterId { get; set; }
        public FacultySemester? FacultySemester { get; set; }
        public int CourseId { get; set; }
        public Course? Course { get; set; }
        public int NumOfSections { get; set; }
        public int NumOfStudents { get; set; }
        public string LabSupervisor { get; set; } = string.Empty;
    }
}
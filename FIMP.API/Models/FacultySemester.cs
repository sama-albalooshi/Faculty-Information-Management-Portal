namespace FIMP.API.Models
{
    public class FacultySemester
    {
        public int FacultySemesterId { get; set; }

        public int FacultyId { get; set; }
        public Faculty? Faculty { get; set; }

        public int SemesterId { get; set; }
        public Semester? Semester { get; set; }
    }
}
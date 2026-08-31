namespace FIMP.API.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;

        public ICollection<Faculty> Faculties { get; set; } = new List<Faculty>();
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
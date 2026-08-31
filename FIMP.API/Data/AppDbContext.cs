using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FIMP.API.Models;

namespace FIMP.API.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<AcademicYear> AcademicYears { get; set; }
        public DbSet<Semester> Semesters { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<FacultySemester> FacultySemesters { get; set; }
        public DbSet<Teaching> Teachings { get; set; }
        public DbSet<Publication> Publications { get; set; }
        public DbSet<DocumentType> DocumentTypes { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<PublicationDocument> PublicationDocuments { get; set; }
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<SemesterSubmission> SemesterSubmissions { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
    base.OnModelCreating(builder);

    builder.Entity<Faculty>()
        .HasOne(f => f.Department)
        .WithMany(d => d.Faculties)
        .HasForeignKey(f => f.DepartmentId)
        .OnDelete(DeleteBehavior.Restrict);

    // Semester -> AcademicYear
    builder.Entity<Semester>()
        .HasOne(s => s.AcademicYear)
        .WithMany(ay => ay.Semesters)
        .HasForeignKey(s => s.AcademicYearId)
        .OnDelete(DeleteBehavior.Cascade);

    // Course -> Department
    builder.Entity<Course>()
        .HasOne(c => c.Department)
        .WithMany(d => d.Courses)
        .HasForeignKey(c => c.DepartmentId)
        .OnDelete(DeleteBehavior.Restrict);

    // FacultySemester -> Faculty + Semester
    builder.Entity<FacultySemester>()
        .HasOne(fs => fs.Faculty)
        .WithMany()
        .HasForeignKey(fs => fs.FacultyId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.Entity<FacultySemester>()
        .HasOne(fs => fs.Semester)
        .WithMany()
        .HasForeignKey(fs => fs.SemesterId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.Entity<FacultySemester>()
        .HasIndex(fs => new { fs.FacultyId, fs.SemesterId })
        .IsUnique();

    // Teaching -> FacultySemester + Course
    builder.Entity<Teaching>()
        .HasOne(t => t.FacultySemester)
        .WithMany()
        .HasForeignKey(t => t.FacultySemesterId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.Entity<Teaching>()
        .HasOne(t => t.Course)
        .WithMany()
        .HasForeignKey(t => t.CourseId)
        .OnDelete(DeleteBehavior.Restrict);

    // Publication -> Faculty
    builder.Entity<Publication>()
        .HasOne(p => p.Faculty)
        .WithMany()
        .HasForeignKey(p => p.FacultyId)
        .OnDelete(DeleteBehavior.Restrict);

    
    // Document -> Faculty + DocumentType
    builder.Entity<Document>()
        .HasOne(d => d.Faculty)
        .WithMany()
        .HasForeignKey(d => d.FacultyId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.Entity<Document>()
        .HasOne(d => d.DocumentType)
        .WithMany()
        .HasForeignKey(d => d.DocumentTypeId)
        .OnDelete(DeleteBehavior.Restrict);

    // PublicationDocument -> Publication + Document
    builder.Entity<PublicationDocument>()
        .HasOne(pd => pd.Publication)
        .WithMany()
        .HasForeignKey(pd => pd.PublicationId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.Entity<PublicationDocument>()
        .HasOne(pd => pd.Document)
        .WithMany()
        .HasForeignKey(pd => pd.DocumentId)
        .OnDelete(DeleteBehavior.Restrict);

    // Assessment -> Faculty + Semester + Course
    builder.Entity<Assessment>()
        .HasOne(a => a.Faculty)
        .WithMany()
        .HasForeignKey(a => a.FacultyId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.Entity<Assessment>()
        .HasOne(a => a.Semester)
        .WithMany()
        .HasForeignKey(a => a.SemesterId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.Entity<Assessment>()
        .HasOne(a => a.Course)
        .WithMany()
        .HasForeignKey(a => a.CourseId)
        .OnDelete(DeleteBehavior.Restrict);

    // SemesterSubmission -> Faculty + Semester
    builder.Entity<SemesterSubmission>()
        .HasOne(ss => ss.Faculty)
        .WithMany()
        .HasForeignKey(ss => ss.FacultyId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.Entity<SemesterSubmission>()
        .HasOne(ss => ss.Semester)
        .WithMany()
        .HasForeignKey(ss => ss.SemesterId)
        .OnDelete(DeleteBehavior.Restrict);

    // Notification -> User
    builder.Entity<Notification>()
        .HasOne(n => n.User)
        .WithMany()
        .HasForeignKey(n => n.UserId)
        .OnDelete(DeleteBehavior.Cascade);

    // AuditLog -> User
    builder.Entity<AuditLog>()
        .HasOne(a => a.User)
        .WithMany()
        .HasForeignKey(a => a.UserId)
        .OnDelete(DeleteBehavior.Restrict);

    builder.Entity<Assessment>()
        .Property(a => a.AchievementPercentage)
        .HasPrecision(5, 2);

    builder.Entity<SemesterSubmission>()
        .Property(s => s.CompletionPercentage)
        .HasPrecision(5, 2);
        } 
    }
}
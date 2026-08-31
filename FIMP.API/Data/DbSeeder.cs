using FIMP.API.Models;
using Microsoft.AspNetCore.Identity;

namespace FIMP.API.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var context = services.GetRequiredService<AppDbContext>();

            string[] roles = { "Faculty", "Administrator", "Dean" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            if (!context.Departments.Any())
            {
                context.Departments.AddRange(
                    new Department { DepartmentName = "Information Systems" },
                    new Department { DepartmentName = "Computer Science" },
                    new Department { DepartmentName = "Computer Engineering" }
                );
                await context.SaveChangesAsync();
            }

            if (!context.DocumentTypes.Any())
            {
                context.DocumentTypes.AddRange(
                    new DocumentType { TypeName = "CV" },
                    new DocumentType { TypeName = "Teaching Portfolio" },
                    new DocumentType { TypeName = "Certificates" },
                    new DocumentType { TypeName = "Annual Reports" },
                    new DocumentType { TypeName = "Course Reports" },
                    new DocumentType { TypeName = "Other" }
                );
                await context.SaveChangesAsync();
            }

            if (!context.AcademicYears.Any())
            {
                var year = new AcademicYear
                {
                    YearName = "2025/2026",
                    StartDate = new DateTime(2025, 9, 1),
                    EndDate = new DateTime(2026, 6, 30)
                };
                context.AcademicYears.Add(year);
                await context.SaveChangesAsync();

                context.Semesters.Add(new Semester
                {
                    AcademicYearId = year.AcademicYearId,
                    SemesterName = "First",
                    StartDate = new DateTime(2025, 9, 1),
                    EndDate = new DateTime(2026, 1, 15)
                });
                await context.SaveChangesAsync();
            }

            var adminEmail = "admin@uob.edu.bh";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Fatima Al-Khalifa",
                    Role = "Administrator",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(adminUser, "Administrator");
            }

            var deanEmail = "dean@uob.edu.bh";
            if (await userManager.FindByEmailAsync(deanEmail) == null)
            {
                var deanUser = new ApplicationUser
                {
                    UserName = deanEmail,
                    Email = deanEmail,
                    FullName = "Dr. Ali Mansour",
                    Role = "Dean",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(deanUser, "Dean@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(deanUser, "Dean");
            }

            var facultyEmail = "faculty@uob.edu.bh";
            var facultyUser = await userManager.FindByEmailAsync(facultyEmail);
            if (facultyUser == null)
            {
                facultyUser = new ApplicationUser
                {
                    UserName = facultyEmail,
                    Email = facultyEmail,
                    FullName = "Dr. Sara Ahmed",
                    Role = "Faculty",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(facultyUser, "Faculty@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(facultyUser, "Faculty");

                    var itDept = context.Departments.First(d => d.DepartmentName == "Information Technology");
                    context.Faculties.Add(new Faculty
                    {
                        UserId = facultyUser.Id,
                        DepartmentId = itDept.DepartmentId,
                        FullName = "Dr. Sara Ahmed",
                        Position = "Assistant Professor",
                        OfficeNumber = "A204",
                        Specialization = "Software Engineering"
                    });
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
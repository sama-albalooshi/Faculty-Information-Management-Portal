using Microsoft.AspNetCore.Identity;

namespace FIMP.API.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Faculty"; // Faculty, Administrator, Dean
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
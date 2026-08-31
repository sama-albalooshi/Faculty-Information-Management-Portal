namespace FIMP.API.Models
{
    public class Notification
    {
        public int NotificationId { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public string Type { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;
    }
}
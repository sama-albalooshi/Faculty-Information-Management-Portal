namespace FIMP.API.DTOs
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime CreateDate { get; set; }
        public bool IsRead { get; set; }
    }
}
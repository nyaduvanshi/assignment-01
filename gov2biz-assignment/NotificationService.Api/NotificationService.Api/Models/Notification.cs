namespace NotificationService.Api.Models
{
    public class Notification
    {
        public string TenantId { get; set; } = "";
        public string To { get; set; } = "";
        public string Subject { get; set; } = "";
        public string Body { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool Sent { get; set; } = false;
    }
}

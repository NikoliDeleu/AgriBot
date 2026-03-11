namespace AgriSense.API.Models
{
    public class EmailNotificationJob
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public string EmailTo { get; set; } = null!;
        public string Subject { get; set; } = null!;
        public string Body { get; set; } = null!;
        public DateTime ScheduledFor { get; set; }
        public bool IsSent { get; set; } = false;
        public DateTime? SentAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public User User { get; set; } = null!;
    }
}

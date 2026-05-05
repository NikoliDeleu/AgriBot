public class User
{
    public Guid Id { get; set; }

    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;

    public UserRole Role { get; set; }
    
    public bool IsSubscribedToNotifications { get; set; } = false;
    
    public string? TelegramHandle { get; set; }
    
    // Telegram Bot API requires ChatId (a number like 123456789) to send messages, 
    // handle (@username) alone is not enough for bots to initiate chats.
    public string? TelegramChatId { get; set; } 

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<YieldPrediction> YieldPredictions { get; set; } = new List<YieldPrediction>();
    public ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
    public ICollection<UserHistory> History { get; set; } = new List<UserHistory>();
    public ICollection<UserLocality> UserLocalities { get; set; } = new List<UserLocality>();
    public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
}
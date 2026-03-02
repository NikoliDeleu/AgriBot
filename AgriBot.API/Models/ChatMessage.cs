public class ChatMessage
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    public string Message { get; set; } = null!;
    public MessageSender Sender { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}

namespace AgriSense.API.DTOs.Chat;

public class ChatMessageDto
{
    public int Id { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Sender { get; set; } = string.Empty; // "User" or "AI"
    public DateTime Timestamp { get; set; }
}

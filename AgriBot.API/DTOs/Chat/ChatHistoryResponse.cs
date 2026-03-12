namespace AgriSense.API.DTOs.Chat;

public class ChatHistoryResponse
{
    public List<ChatMessageDto> Messages { get; set; } = new();
    public int TotalMessages { get; set; }
    public DateTime? FirstMessageDate { get; set; }
    public DateTime? LastMessageDate { get; set; }
}

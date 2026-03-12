namespace AgriSense.API.DTOs.Chat;

public class ChatStatisticsResponse
{
    public int TotalMessages { get; set; }
    public int UserMessages { get; set; }
    public int AiMessages { get; set; }
    public DateTime? FirstChatDate { get; set; }
    public DateTime? LastChatDate { get; set; }
    public int ConversationsToday { get; set; }
    public int ConversationsThisWeek { get; set; }
}

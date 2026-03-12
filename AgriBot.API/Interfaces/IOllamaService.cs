using AgriSense.API.DTOs.Chat;

namespace AgriSense.API.Interfaces;

public interface IOllamaService
{
    Task<string> GenerateResponseAsync(string userMessage, Guid userId);
    Task<bool> IsServiceAvailableAsync();
    Task<ChatHistoryResponse> GetChatHistoryAsync(Guid userId, int pageNumber = 1, int pageSize = 50);
    Task<List<ChatMessageDto>> GetRecentMessagesAsync(Guid userId, int count = 10);
    Task<bool> ClearChatHistoryAsync(Guid userId);
    Task<ChatStatisticsResponse> GetChatStatisticsAsync(Guid userId);
}

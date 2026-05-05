namespace AgriSense.API.Interfaces
{
    public interface ITelegramService
    {
        Task<bool> SendMessageAsync(string? chatId, string message);
    }
}

namespace AgriSense.API.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string toEmail, string subject, string body);
        Task<bool> SubscribeUserAsync(Guid userId);
        Task<bool> UnsubscribeUserAsync(Guid userId);
        Task<bool> IsUserSubscribedAsync(Guid userId);
        Task ScheduleYieldPredictionReminderAsync(Guid userId);
    }
}

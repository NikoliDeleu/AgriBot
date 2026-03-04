namespace AgriSense.API.Interfaces
{
    public interface IUserHistoryService
    {
        Task AddHistoryAsync(Guid userId, string actionType, string title, string description, int? relatedId = null, string? relatedType = null, string? additionalData = null);
        Task<DTOs.UserHistory.UserHistoryResponseDto> GetUserHistoryAsync(Guid userId, int pageNumber = 1, int pageSize = 20);
    }
}

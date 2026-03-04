using AgriSense.API.DTOs.UserHistory;
using AgriSense.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgriSense.API.Services
{
    public class UserHistoryService : IUserHistoryService
    {
        private readonly AgriSenseDbContext _context;

        public UserHistoryService(AgriSenseDbContext context)
        {
            _context = context;
        }

        public async Task AddHistoryAsync(Guid userId, string actionType, string title, string description, int? relatedId = null, string? relatedType = null, string? additionalData = null)
        {
            var userHistory = new UserHistory
            {
                UserId = userId,
                ActionType = actionType,
                Title = title,
                Description = description,
                RelatedId = relatedId,
                RelatedType = relatedType ?? "None",
                AdditionalData = additionalData,
                CreatedAt = DateTime.UtcNow
            };

            await _context.UserHistories.AddAsync(userHistory);
            await _context.SaveChangesAsync();
        }

        public async Task<UserHistoryResponseDto> GetUserHistoryAsync(Guid userId, int pageNumber = 1, int pageSize = 20)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new ArgumentException($"User with ID {userId} not found");

            var totalCount = await _context.UserHistories
                .Where(uh => uh.UserId == userId)
                .CountAsync();

            var items = await _context.UserHistories
                .Where(uh => uh.UserId == userId)
                .OrderByDescending(uh => uh.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(uh => new UserHistoryItemDto
                {
                    Id = uh.Id,
                    ActionType = uh.ActionType,
                    Title = uh.Title,
                    Description = uh.Description,
                    RelatedId = uh.RelatedId,
                    RelatedType = uh.RelatedType,
                    AdditionalData = uh.AdditionalData,
                    CreatedAt = uh.CreatedAt
                })
                .ToListAsync();

            return new UserHistoryResponseDto
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}

using System.Text.Json.Serialization;

namespace AgriSense.API.DTOs.UserHistory
{
    public class UserHistoryItemDto
    {
        public int Id { get; set; }
        public string ActionType { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int? RelatedId { get; set; }
        public string RelatedType { get; set; } = null!;
        
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? AdditionalData { get; set; }
        
        public DateTime CreatedAt { get; set; }
    }

    public class UserHistoryResponseDto
    {
        public List<UserHistoryItemDto> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}

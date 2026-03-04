public class UserHistory
{
    public int Id { get; set; }

    public Guid UserId { get; set; }
    
    public string ActionType { get; set; } = null!;
    
    public string Title { get; set; } = null!;
    
    public string Description { get; set; } = null!;
    
    public int? RelatedId { get; set; }
    
    public string RelatedType { get; set; } = null!;
    
    public string? AdditionalData { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}

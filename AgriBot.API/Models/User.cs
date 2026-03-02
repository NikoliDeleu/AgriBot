public class User
{
    public Guid Id { get; set; }

    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;

    public UserRole Role { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<LandPlot> LandPlots { get; set; } = new List<LandPlot>();
    public ICollection<YieldPrediction> YieldPredictions { get; set; } = new List<YieldPrediction>();
    public ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
}
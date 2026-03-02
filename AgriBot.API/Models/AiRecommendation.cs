public class AiRecommendation
{
    public int Id { get; set; }

    public Guid UserId { get; set; }
    public int CropId { get; set; }
    public int LocalityId { get; set; }

    public string Prompt { get; set; } = null!;
    public string Response { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Crop Crop { get; set; } = null!;
    public Locality Locality { get; set; } = null!;
}

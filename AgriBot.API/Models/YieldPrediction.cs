public class YieldPrediction
{
    public int Id { get; set; }

    public Guid UserId { get; set; }
    public int CropId { get; set; }
    public int LocalityId { get; set; }
    public int SeasonId { get; set; }
    public int SoilTypeId { get; set; }

    public double SeededAreaHectares { get; set; }
    public double EstimatedYield { get; set; }
    public int ConfidencePercent { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Crop Crop { get; set; } = null!;
    public Locality Locality { get; set; } = null!;
    public Season Season { get; set; } = null!;
}

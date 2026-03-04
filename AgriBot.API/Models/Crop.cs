using AgriSense.API.Models;

public class Crop
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public SoilType OptimalSoilType { get; set; }

    public double MinTemperature { get; set; }
    public double MaxTemperature { get; set; }

    public double AvgYieldPerHa { get; set; }

    public decimal SeedPricePerHectareMdl { get; set; }

    public decimal ProductPricePerTonMdl { get; set; }

    public double LikeabilityModifier { get; set; }

    public int SuitableSeasonId { get; set; }
    public Season SuitableSeason { get; set; } = null!;

    public ICollection<YieldPrediction> YieldPredictions { get; set; } = new List<YieldPrediction>();
    
    public ICollection<Culture> Cultures { get; set; } = new List<Culture>();
}

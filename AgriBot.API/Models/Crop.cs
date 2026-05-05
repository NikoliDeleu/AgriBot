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

    // SoilGrids Parameters
    public double MinPh { get; set; } = 5.5;
    public double MaxPh { get; set; } = 7.5;
    public double MinSoc { get; set; } = 150; // Soil Organic Carbon (dg/kg)
    public double MaxSoc { get; set; } = 1000;

    public int SuitableSeasonId { get; set; }
    public Season SuitableSeason { get; set; } = null!;

    public ICollection<YieldPrediction> YieldPredictions { get; set; } = new List<YieldPrediction>();
    
    public ICollection<Culture> Cultures { get; set; } = new List<Culture>();
}

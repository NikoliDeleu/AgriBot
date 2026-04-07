using AgriSense.API.Models;

public class Locality
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    public string Region { get; set; } = null!;

    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public double AverageSoilFertility { get; set; }

    public ICollection<YieldPrediction> YieldPredictions { get; set; } = new List<YieldPrediction>();
    public ICollection<UserLocality> UserLocalities { get; set; } = new List<UserLocality>();
}

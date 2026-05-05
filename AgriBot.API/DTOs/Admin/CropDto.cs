namespace AgriSense.API.DTOs.Admin
{
    public class CropDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int OptimalSoilType { get; set; }
        public double MinTemperature { get; set; }
        public double MaxTemperature { get; set; }
        public double AvgYieldPerHa { get; set; }
        public decimal SeedPricePerHectareMdl { get; set; }
        public decimal ProductPricePerTonMdl { get; set; }
        public double LikeabilityModifier { get; set; }
        public double MinPh { get; set; }
        public double MaxPh { get; set; }
        public double MinSoc { get; set; }
        public double MaxSoc { get; set; }
        public int SuitableSeasonId { get; set; }
    }

    public class CreateCropDto
    {
        public string Name { get; set; } = null!;
        public int OptimalSoilType { get; set; }
        public double MinTemperature { get; set; }
        public double MaxTemperature { get; set; }
        public double AvgYieldPerHa { get; set; }
        public decimal SeedPricePerHectareMdl { get; set; }
        public decimal ProductPricePerTonMdl { get; set; }
        public double LikeabilityModifier { get; set; }
        public double MinPh { get; set; } = 5.5;
        public double MaxPh { get; set; } = 7.5;
        public double MinSoc { get; set; } = 150;
        public double MaxSoc { get; set; } = 1000;
        public int SuitableSeasonId { get; set; }
    }

    public class UpdateCropDto
    {
        public string Name { get; set; } = null!;
        public int OptimalSoilType { get; set; }
        public double MinTemperature { get; set; }
        public double MaxTemperature { get; set; }
        public double AvgYieldPerHa { get; set; }
        public decimal SeedPricePerHectareMdl { get; set; }
        public decimal ProductPricePerTonMdl { get; set; }
        public double LikeabilityModifier { get; set; }
        public double MinPh { get; set; }
        public double MaxPh { get; set; }
        public double MinSoc { get; set; }
        public double MaxSoc { get; set; }
        public int SuitableSeasonId { get; set; }
    }
}

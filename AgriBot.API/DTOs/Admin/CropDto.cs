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
        public int SuitableSeasonId { get; set; }
    }
}

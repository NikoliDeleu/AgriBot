namespace AgriSense.API.DTOs.YieldPrediction
{
    public class YieldPredictionResponseDto
    {
        public int Id { get; set; }
        public string CropName { get; set; } = null!;
        public string SeasonName { get; set; } = null!;
        public double SeededAreaHectares { get; set; }
        public double EstimatedYieldTons { get; set; }
        public int ConfidencePercent { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

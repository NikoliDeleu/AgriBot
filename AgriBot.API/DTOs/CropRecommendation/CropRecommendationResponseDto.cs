namespace AgriSense.API.DTOs.CropRecommendation
{
    public class CropRecommendationResponseDto
    {
        public string CropName { get; set; } = null!;
        public double ProfitabilityScore { get; set; }
        public double PersonalScore { get; set; }
    }
}

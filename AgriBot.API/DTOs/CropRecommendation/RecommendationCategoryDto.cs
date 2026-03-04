namespace AgriSense.API.DTOs.CropRecommendation
{
    public class CropScoreDto
    {
        public string CropName { get; set; } = null!;
        public double PersonalScore { get; set; }
        public double ProfitabilityScore { get; set; }

        public double GetScore(string purpose)
        {
            return purpose == "personal" ? PersonalScore : ProfitabilityScore;
        }
    }

    public class RecommendationCategory
    {
        public List<CropScoreDto> BestOptions { get; set; } = new();
        public List<CropScoreDto> NormalOptions { get; set; } = new();
        public List<CropScoreDto> WorstOptions { get; set; } = new();
    }
}

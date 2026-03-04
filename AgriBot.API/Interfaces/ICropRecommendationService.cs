using AgriSense.API.DTOs.CropRecommendation;

namespace AgriSense.API.Interfaces
{
    public interface ICropRecommendationService
    {
        Task<IEnumerable<CropRecommendationResponseDto>> GetCropRecommendationsAsync(CropRecommendationRequestDto request);
        Task<RecommendationCategory> GetCategorizedRecommendationsAsync(CropRecommendationRequestDto request);
    }
}

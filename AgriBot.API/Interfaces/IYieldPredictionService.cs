using AgriSense.API.DTOs.YieldPrediction;

namespace AgriSense.API.Interfaces
{
    public interface IYieldPredictionService
    {
        Task<YieldPredictionResponseDto> CreateYieldPredictionAsync(CreateYieldPredictionRequestDto request);
    }
}

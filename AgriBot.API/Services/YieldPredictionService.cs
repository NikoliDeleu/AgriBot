using AgriSense.API.DTOs.YieldPrediction;
using AgriSense.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgriSense.API.Services
{
    public class YieldPredictionService : IYieldPredictionService
    {
        private readonly AgriSenseDbContext _context;
        private readonly IUserHistoryService _historyService;

        public YieldPredictionService(AgriSenseDbContext context, IUserHistoryService historyService)
        {
            _context = context;
            _historyService = historyService;
        }

        public async Task<YieldPredictionResponseDto> CreateYieldPredictionAsync(CreateYieldPredictionRequestDto request)
        {
            var user = await _context.Users.FindAsync(request.UserId);
            if (user == null)
                throw new ArgumentException($"User with ID {request.UserId} not found");

            var crop = await _context.Crops.FindAsync(request.CropId);
            if (crop == null)
                throw new ArgumentException($"Crop with ID {request.CropId} not found");

            var locality = await _context.Localities.FindAsync(request.LocalityId);
            if (locality == null)
                throw new ArgumentException($"Locality with ID {request.LocalityId} not found");

            var season = await _context.Seasons.FindAsync(request.SeasonId);
            if (season == null)
                throw new ArgumentException($"Season with ID {request.SeasonId} not found");

            var soilType = (SoilType)request.SoilTypeId;

            double estimatedYield = CalculateYield(crop, locality, season, soilType, request.SeededAreaHectares);
            int confidence = CalculateConfidence(crop, season, soilType);

            var yieldPrediction = new YieldPrediction
            {
                UserId = request.UserId,
                CropId = request.CropId,
                LocalityId = request.LocalityId,
                SeasonId = request.SeasonId,
                SoilTypeId = request.SoilTypeId,
                SeededAreaHectares = request.SeededAreaHectares,
                EstimatedYield = estimatedYield,
                ConfidencePercent = confidence,
                CreatedAt = DateTime.UtcNow
            };

            await _context.YieldPredictions.AddAsync(yieldPrediction);

            // Automatically register user to locality if not already registered
            bool userLocalityExists = await _context.UserLocalities
                .AnyAsync(ul => ul.UserId == request.UserId && ul.LocalityId == request.LocalityId);
                
            if (!userLocalityExists)
            {
                await _context.UserLocalities.AddAsync(new UserLocality
                {
                    UserId = request.UserId,
                    LocalityId = request.LocalityId,
                    AssignedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();

            await _historyService.AddHistoryAsync(
                request.UserId,
                "YieldPrediction",
                $"Yield Prediction: {crop.Name}",
                $"Predicted {estimatedYield} tons from {request.SeededAreaHectares} hectares in {season.Name}",
                yieldPrediction.Id,
                "YieldPrediction",
                $"{{\"cropId\":{request.CropId},\"seasonId\":{request.SeasonId},\"confidence\":{confidence}}}"
            );

            return new YieldPredictionResponseDto
            {
                Id = yieldPrediction.Id,
                CropName = crop.Name,
                SeasonName = season.Name,
                SeededAreaHectares = request.SeededAreaHectares,
                EstimatedYieldTons = estimatedYield,
                ConfidencePercent = confidence,
                CreatedAt = yieldPrediction.CreatedAt
            };
        }

        private double CalculateYield(Crop crop, Locality locality, Season season, SoilType soilType, double seededAreaHectares)
        {
            double baseYield = crop.AvgYieldPerHa * seededAreaHectares;

            double temperatureSuitability = CalculateTemperatureSuitability(crop, season);
            double soilSuitability = CalculateSoilSuitability(crop, soilType);
            double soilFertilityModifier = locality.AverageSoilFertility;

            double environmentalModifier = (temperatureSuitability + soilSuitability) / 2.0;
            double finalModifier = environmentalModifier * soilFertilityModifier;

            double estimatedYield = baseYield * finalModifier;

            return Math.Round(estimatedYield, 2);
        }

        private int CalculateConfidence(Crop crop, Season season, SoilType soilType)
        {
            double temperatureSuitability = CalculateTemperatureSuitability(crop, season);
            double soilSuitability = CalculateSoilSuitability(crop, soilType);

            int confidencePercent = (int)((temperatureSuitability + soilSuitability) / 2.0 * 100);
            confidencePercent = Math.Max(40, confidencePercent);
            confidencePercent = Math.Min(100, confidencePercent);

            return confidencePercent;
        }

        private double CalculateTemperatureSuitability(Crop crop, Season season)
        {
            if (season.AverageTemperature >= crop.MinTemperature && season.AverageTemperature <= crop.MaxTemperature)
                return 1.0;

            double deviation = 0;
            if (season.AverageTemperature < crop.MinTemperature)
                deviation = crop.MinTemperature - season.AverageTemperature;
            else
                deviation = season.AverageTemperature - crop.MaxTemperature;

            return Math.Max(0.4, 1.0 - (deviation * 0.05));
        }

        private double CalculateSoilSuitability(Crop crop, SoilType soilType)
        {
            if (crop.OptimalSoilType == soilType)
                return 1.0;

            var soilCompatibility = new Dictionary<(SoilType optimal, SoilType available), double>
            {
                { (SoilType.Chernozem, SoilType.Sandy), 0.7 },
                { (SoilType.Chernozem, SoilType.Clay), 0.8 },
                { (SoilType.Chernozem, SoilType.Loamy), 0.85 },

                { (SoilType.Sandy, SoilType.Chernozem), 0.75 },
                { (SoilType.Sandy, SoilType.Clay), 0.5 },
                { (SoilType.Sandy, SoilType.Loamy), 0.7 },

                { (SoilType.Clay, SoilType.Chernozem), 0.75 },
                { (SoilType.Clay, SoilType.Sandy), 0.5 },
                { (SoilType.Clay, SoilType.Loamy), 0.75 },

                { (SoilType.Loamy, SoilType.Chernozem), 0.85 },
                { (SoilType.Loamy, SoilType.Sandy), 0.75 },
                { (SoilType.Loamy, SoilType.Clay), 0.75 }
            };

            if (soilCompatibility.TryGetValue((crop.OptimalSoilType, soilType), out var compatibility))
                return compatibility;

            return 0.6;
        }
    }
}

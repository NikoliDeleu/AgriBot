using AgriSense.API.DTOs.CropRecommendation;
using AgriSense.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgriSense.API.Services
{
    public class CropRecommendationService : ICropRecommendationService
    {
        private readonly AgriSenseDbContext _context;
        private readonly IUserHistoryService _historyService;

        public CropRecommendationService(AgriSenseDbContext context, IUserHistoryService historyService)
        {
            _context = context;
            _historyService = historyService;
        }

        public async Task<IEnumerable<CropRecommendationResponseDto>> GetCropRecommendationsAsync(CropRecommendationRequestDto request)
        {
            var locality = await _context.Localities.FindAsync(request.LocalityId);
            if (locality == null)
                throw new ArgumentException($"Locality with ID {request.LocalityId} not found");

            var season = await _context.Seasons.FindAsync(request.SeasonId);
            if (season == null)
                throw new ArgumentException($"Season with ID {request.SeasonId} not found");

            var crops = await _context.Crops
                .Include(c => c.SuitableSeason)
                .ToListAsync();

            var recommendations = new List<CropRecommendationResponseDto>();

            foreach (var crop in crops)
            {
                var personalScore = CalculatePersonalScore(crop, locality, season, (SoilType)request.SoilTypeId);
                var profitabilityScore = CalculateProfitabilityScore(crop, locality, season, (SoilType)request.SoilTypeId, request.SeededAreaHectares, request.BudgetMdl);

                recommendations.Add(new CropRecommendationResponseDto
                {
                    CropName = crop.Name,
                    PersonalScore = personalScore,
                    ProfitabilityScore = profitabilityScore
                });
            }

            var sortedRecommendations = recommendations.OrderByDescending(r => request.Purpose == "personal" ? r.PersonalScore : r.ProfitabilityScore).ToList();

            await LogRecommendationToHistoryAsync(request, locality, season, sortedRecommendations);

            return sortedRecommendations;
        }

        public async Task<RecommendationCategory> GetCategorizedRecommendationsAsync(CropRecommendationRequestDto request)
        {
            var locality = await _context.Localities.FindAsync(request.LocalityId);
            if (locality == null)
                throw new ArgumentException($"Locality with ID {request.LocalityId} not found");

            var season = await _context.Seasons.FindAsync(request.SeasonId);
            if (season == null)
                throw new ArgumentException($"Season with ID {request.SeasonId} not found");

            var crops = await _context.Crops
                .Include(c => c.SuitableSeason)
                .ToListAsync();

            var cropScores = new List<CropScoreDto>();

            foreach (var crop in crops)
            {
                var personalScore = CalculatePersonalScore(crop, locality, season, (SoilType)request.SoilTypeId);
                var profitabilityScore = CalculateProfitabilityScore(crop, locality, season, (SoilType)request.SoilTypeId, request.SeededAreaHectares, request.BudgetMdl);

                cropScores.Add(new CropScoreDto
                {
                    CropName = crop.Name,
                    PersonalScore = personalScore,
                    ProfitabilityScore = profitabilityScore
                });
            }

            var scoreProperty = request.Purpose == "personal" ? 
                new Func<CropScoreDto, double>(c => c.PersonalScore) : 
                new Func<CropScoreDto, double>(c => c.ProfitabilityScore);

            var sortedCrops = cropScores.OrderByDescending(scoreProperty).ToList();

            var maxScore = sortedCrops.First().GetScore(request.Purpose);
            var minScore = sortedCrops.Last().GetScore(request.Purpose);
            var scoreRange = maxScore - minScore;

            var best15PercentCount = Math.Max(1, (int)Math.Ceiling(sortedCrops.Count * 0.15));
            var best60PercentCount = Math.Max(1, (int)Math.Ceiling(sortedCrops.Count * 0.60));

            var bestOptions = sortedCrops.Take(best15PercentCount).ToList();
            var normalOptions = sortedCrops.Skip(best15PercentCount).Take(best60PercentCount - best15PercentCount).ToList();
            var worstOptions = sortedCrops.Skip(best60PercentCount).ToList();

            var category = new RecommendationCategory
            {
                BestOptions = bestOptions,
                NormalOptions = normalOptions,
                WorstOptions = worstOptions
            };

            await LogCategorizedRecommendationToHistoryAsync(request, locality, season, category);

            return category;
        }

        private async Task LogRecommendationToHistoryAsync(CropRecommendationRequestDto request, Locality locality, Season season, List<CropRecommendationResponseDto> recommendations)
        {
            var topCrop = recommendations.FirstOrDefault();
            if (topCrop == null)
                return;

            var topScore = request.Purpose == "personal" ? topCrop.PersonalScore : topCrop.ProfitabilityScore;
            var purposeLabel = request.Purpose == "personal" ? "Personal" : "Profit";

            var user = await _context.Users.FindAsync(request.UserId);
            if (user == null)
                return;

            await _historyService.AddHistoryAsync(
                request.UserId,
                "MapReport",
                $"Crop Recommendation: {topCrop.CropName} ({purposeLabel})",
                $"Top recommendation in {locality.Name} for {season.Name} with score {topScore}",
                null,
                "CropRecommendation",
                $"{{\"purpose\":\"{request.Purpose}\",\"topCrop\":\"{topCrop.CropName}\",\"topScore\":{topScore},\"locality\":\"{locality.Name}\",\"season\":\"{season.Name}\"}}"
            );
        }

        private async Task LogCategorizedRecommendationToHistoryAsync(CropRecommendationRequestDto request, Locality locality, Season season, RecommendationCategory category)
        {
            var user = await _context.Users.FindAsync(request.UserId);
            if (user == null || category.BestOptions.Count == 0)
                return;

            var topCrop = category.BestOptions.First();
            var topScore = request.Purpose == "personal" ? topCrop.PersonalScore : topCrop.ProfitabilityScore;
            var purposeLabel = request.Purpose == "personal" ? "Personal" : "Profit";

            var bestCropsJson = string.Join(",", category.BestOptions.Select(c => $"\"{c.CropName}\""));
            var normalCropsJson = string.Join(",", category.NormalOptions.Select(c => $"\"{c.CropName}\""));

            await _historyService.AddHistoryAsync(
                request.UserId,
                "MapReport",
                $"Crop Recommendation: {topCrop.CropName} ({purposeLabel})",
                $"Top recommendation in {locality.Name} for {season.Name} with score {topScore}",
                null,
                "CropRecommendation",
                $"{{\"purpose\":\"{request.Purpose}\",\"topCrop\":\"{topCrop.CropName}\",\"topScore\":{topScore},\"locality\":\"{locality.Name}\",\"season\":\"{season.Name}\",\"bestOptionsCount\":{category.BestOptions.Count},\"normalOptionsCount\":{category.NormalOptions.Count},\"worstOptionsCount\":{category.WorstOptions.Count}}}"
            );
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

        private double CalculatePersonalScore(Crop crop, Locality locality, Season season, SoilType soilType)
        {
            double likeabilityScore = crop.LikeabilityModifier * 100;

            double normalizedYield = Math.Min((crop.AvgYieldPerHa / 50.0) * 100, 100);
            double yieldScore = normalizedYield * 0.2;

            double temperatureSuitability = CalculateTemperatureSuitability(crop, season);
            double soilSuitability = CalculateSoilSuitability(crop, soilType);

            double environmentalScore = ((temperatureSuitability + soilSuitability) / 2.0) * 100 * 0.3;

            double baseScore = (likeabilityScore * 0.5) + yieldScore + environmentalScore;

            double personalScore = Math.Min(baseScore, 100);

            return Math.Round(personalScore, 2);
        }

        private double CalculateProfitabilityScore(Crop crop, Locality locality, Season season, SoilType soilType, double seededAreaHectares, decimal? budgetMdl)
        {
            decimal totalSeedCost = crop.SeedPricePerHectareMdl * (decimal)seededAreaHectares;
            double budgetConstraintMultiplier = 1.0;

            if (budgetMdl.HasValue && totalSeedCost > budgetMdl.Value)
                budgetConstraintMultiplier = 0.4;

            double temperatureSuitability = CalculateTemperatureSuitability(crop, season);
            double soilSuitability = CalculateSoilSuitability(crop, soilType);

            double expectedYieldTons = crop.AvgYieldPerHa * seededAreaHectares;
            decimal revenueFromSale = crop.ProductPricePerTonMdl * (decimal)expectedYieldTons;

            decimal grossProfit = revenueFromSale - totalSeedCost;

            double normalizedProfit = Math.Min((double)grossProfit / (seededAreaHectares * 100000) * 100, 100);
            normalizedProfit = Math.Max(normalizedProfit, 0);

            double soilFertilityBonus = locality.AverageSoilFertility * 20;

            double yieldEfficiency = (crop.AvgYieldPerHa / 50.0) * 20;
            yieldEfficiency = Math.Min(yieldEfficiency, 20);

            double environmentalSuitability = ((temperatureSuitability + soilSuitability) / 2.0) * 100;
            environmentalSuitability = Math.Min(environmentalSuitability * 0.3, 30);

            double baseScore = normalizedProfit + soilFertilityBonus + yieldEfficiency + environmentalSuitability;

            baseScore = Math.Min(baseScore, 100);

            double profitabilityScore = baseScore * budgetConstraintMultiplier;

            return Math.Round(profitabilityScore, 2);
        }
    }
}

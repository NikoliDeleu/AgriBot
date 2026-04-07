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
                await _context.SaveChangesAsync();
            }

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
                await _context.SaveChangesAsync();
            }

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
            
            // Amateurs often struggle to achieve maximum yields on poor soil without commercial tools.
            double realisticYieldCapacity = crop.AvgYieldPerHa * locality.AverageSoilFertility;
            double yieldSatisfaction = Math.Min((realisticYieldCapacity / 40.0) * 100, 100);

            double tempSuitability = CalculateTemperatureSuitability(crop, season);
            double soilSuitability = CalculateSoilSuitability(crop, soilType);
            
            // For an amateur, bad soil is harder to fix than for a pro, so soil carries more weight.
            double environmentalScore = ((tempSuitability * 0.35) + (soilSuitability * 0.65)) * 100;

            // Resilience: Crops with wider temperature tolerance are much easier to manage.
            double tempToleranceRange = crop.MaxTemperature - crop.MinTemperature;
            double resilienceBonus = Math.Min(tempToleranceRange * 0.7, 15.0); 

            // Drought/Heat management
            // Southern and Central regions of Moldova frequently face drought.
            // Crops that tolerate high heat are less frustrating for home gardeners who water manually.
            double heatToleranceBonus = 0;
            if (locality.Latitude < 47.3 && crop.MaxTemperature >= 30) 
                heatToleranceBonus = 12;

            // Financial Accessibility
            // Amateurs dislike risking high upfront money. Cheap seeds give a psychological bonus.
            double financialAccessibility = 0;
            if (crop.SeedPricePerHectareMdl < 3000)
                financialAccessibility = 10;
            else if (crop.SeedPricePerHectareMdl > 10000)
                financialAccessibility = -15; // Penalty for overly expensive crops for personal use

            double finalScore = (likeabilityScore * 0.20) + 
                                (yieldSatisfaction * 0.15) + 
                                (environmentalScore * 0.40) + 
                                resilienceBonus + 
                                heatToleranceBonus + 
                                financialAccessibility;

            return Math.Round(Math.Min(Math.Max(finalScore, 0), 100), 2);
        }

        private double CalculateProfitabilityScore(Crop crop, Locality locality, Season season, SoilType soilType, double seededAreaHectares, decimal? budgetMdl)
        {
            decimal totalSeedCost = crop.SeedPricePerHectareMdl * (decimal)seededAreaHectares;
            
            // Limit Economy of scale: Efficiency peaks at optimal large sizes, max +20% output efficiency
            double scaleEfficiency = 1.0 + (Math.Log10(Math.Max(seededAreaHectares, 1)) * 0.06);
            scaleEfficiency = Math.Min(scaleEfficiency, 1.20); 

            // Fertilizer Cost Calculation
            // High-yielding commercial crops deplete soil faster, requiring more base fertilization.
            // Poor soil further multiplies this necessary commercial expense.
            decimal baseFertilizerCostPerTon = 200m; // MDL per ton of expected yield
            decimal soilDeficiencyPenalty = (decimal)(1.0 - locality.AverageSoilFertility) * 3000m; 
            decimal fertilizerCostPerHa = (baseFertilizerCostPerTon * (decimal)crop.AvgYieldPerHa) + soilDeficiencyPenalty;
            decimal totalFertilizerCost = fertilizerCostPerHa * (decimal)seededAreaHectares;

            // Irrigation proxy based on heat resilience
            // Crops that struggle in high heat require expensive irrigation during Moldova's summer
            decimal irrigationCostPerHa = crop.MaxTemperature <= 26 ? 1500m : 400m;
            decimal totalIrrigationCost = irrigationCostPerHa * (decimal)seededAreaHectares;

            decimal totalExpenses = totalSeedCost + totalFertilizerCost + totalIrrigationCost;
            
            double budgetConstraintMultiplier = (budgetMdl.HasValue && totalExpenses > budgetMdl.Value) ? 0.30 : 1.0;

            double tempSuitability = CalculateTemperatureSuitability(crop, season);
            double soilSuitability = CalculateSoilSuitability(crop, soilType);
            double environmentalEfficiency = (tempSuitability * 0.5) + (soilSuitability * 0.5);

            // Catastrophic Risk: Commercial operations face exponential losses if environment is deeply unsuitable
            double yieldRiskMultiplier = environmentalEfficiency < 0.65 
                ? Math.Pow(environmentalEfficiency, 2) 
                : environmentalEfficiency;

            double expectedYieldTons = crop.AvgYieldPerHa * seededAreaHectares * yieldRiskMultiplier * scaleEfficiency;
            decimal revenueFromSale = crop.ProductPricePerTonMdl * (decimal)expectedYieldTons;

            // Volumetric Logistics Cost
            // Distance to main market (Chisinau) directly decreases profit per ton.
            // Bulky/cheap crops (e.g., Sugar Beet) suffer tremendously from long logistics compared to expensive berries.
            double distanceToCapitalKm = Math.Sqrt(Math.Pow(locality.Latitude - 47.01, 2) + Math.Pow(locality.Longitude - 28.86, 2)) * 111.0; // approx distance in Km
            decimal transportCostMdl = (decimal)distanceToCapitalKm * 2.5m * (decimal)expectedYieldTons; // ~2.5 MDL per Km per Ton
            
            decimal netProfit = revenueFromSale - totalExpenses - transportCostMdl;

            // Business metric 1: Return on Investment (ROI)
            double roiPercent = totalExpenses > 0 ? (double)(netProfit / totalExpenses) * 100.0 : 0;
            double roiScore = Math.Min(Math.Max(roiPercent / 3.0, 0), 30); // Caps at 30 points from high capital efficiency

            // Business metric 2: Raw Profitability Volumetric Score (Targeting ~70,000 MDL/ha net profit)
            double profitPerHectare = (double)netProfit / Math.Max(seededAreaHectares, 0.1);
            double rawProfitScore = Math.Min(Math.Max(profitPerHectare / 70000.0 * 100.0, 0), 70); // Caps at 70 points from raw volume

            double finalScore = (roiScore + rawProfitScore) * budgetConstraintMultiplier;

            return Math.Round(Math.Min(Math.Max(finalScore, 0), 100), 2);
        }
    }
}

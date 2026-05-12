using AgriSense.API.DTOs.CropRecommendation;
using AgriSense.API.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Caching.Memory;

namespace AgriSense.API.Services
{
    public class CropRecommendationService : ICropRecommendationService
    {
        private readonly AgriSenseDbContext _context;
        private readonly IUserHistoryService _historyService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _cache;

        public CropRecommendationService(
            AgriSenseDbContext context, 
            IUserHistoryService historyService,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IMemoryCache cache)
        {
            _context = context;
            _historyService = historyService;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _cache = cache;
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

            // Fetch live API data once per batch
            decimal dieselPrice = await GetDieselPriceAsync();
            
            // Use exact frontend coordinates if provided, else use Locality center
            double calcLat = request.Latitude ?? locality.Latitude;
            double calcLon = request.Longitude ?? locality.Longitude;

            double distanceToCapitalKm = await GetDrivingDistanceToChisinauAsync(calcLat, calcLon);
            var soilGridsData = await GetSoilGridsDataAsync(calcLat, calcLon);

            foreach (var crop in crops)
            {
                var personalScore = CalculatePersonalScore(crop, locality, season, (SoilType)request.SoilTypeId, soilGridsData, calcLat);
                var profitabilityScore = CalculateProfitabilityScore(crop, locality, season, (SoilType)request.SoilTypeId, request.SeededAreaHectares, request.BudgetMdl, dieselPrice, distanceToCapitalKm, soilGridsData, calcLat);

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

            // Fetch live API data once per batch
            decimal dieselPrice = await GetDieselPriceAsync();
            
            // Use exact frontend coordinates if provided, else use Locality center
            double calcLat = request.Latitude ?? locality.Latitude;
            double calcLon = request.Longitude ?? locality.Longitude;

            double distanceToCapitalKm = await GetDrivingDistanceToChisinauAsync(calcLat, calcLon);
            var soilGridsData = await GetSoilGridsDataAsync(calcLat, calcLon);

            foreach (var crop in crops)
            {
                var personalScore = CalculatePersonalScore(crop, locality, season, (SoilType)request.SoilTypeId, soilGridsData, calcLat);
                var profitabilityScore = CalculateProfitabilityScore(crop, locality, season, (SoilType)request.SoilTypeId, request.SeededAreaHectares, request.BudgetMdl, dieselPrice, distanceToCapitalKm, soilGridsData, calcLat);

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

        private double CalculatePersonalScore(Crop crop, Locality locality, Season season, SoilType soilType, (double ph, double soc)? soilGridsData, double calcLat)
        {
            double likeabilityScore = crop.LikeabilityModifier * 100;
            
            // Amateurs often struggle to achieve maximum yields on poor soil without commercial tools.
            double realisticYieldCapacity = crop.AvgYieldPerHa * locality.AverageSoilFertility;
            double yieldSatisfaction = Math.Min((realisticYieldCapacity / 40.0) * 100, 100);

            double tempSuitability = CalculateTemperatureSuitability(crop, season);
            double soilSuitability = CalculateSoilSuitability(crop, soilType);
            
            // Integrate SoilGrids exact chemistry if available
            if (soilGridsData.HasValue)
            {
                double ph = soilGridsData.Value.ph;
                double soc = soilGridsData.Value.soc; // Soil Organic Carbon
                
                bool isPhOk = ph >= crop.MinPh && ph <= crop.MaxPh;
                bool isSocOk = soc >= crop.MinSoc; // We just need minimum organic matter

                double chemistryBonus = (isPhOk ? 0.15 : -0.10) + (isSocOk ? 0.15 : -0.10);
                soilSuitability = Math.Min(Math.Max(soilSuitability + chemistryBonus, 0.1), 1.2);
            }
            
            // For an amateur, bad soil is harder to fix than for a pro, so soil carries more weight.
            double environmentalScore = ((tempSuitability * 0.35) + (soilSuitability * 0.65)) * 100;

            // Resilience: Crops with wider temperature tolerance are much easier to manage.
            double tempToleranceRange = crop.MaxTemperature - crop.MinTemperature;
            double resilienceBonus = Math.Min(tempToleranceRange * 0.7, 15.0); 

            // Drought/Heat management
            double heatToleranceBonus = 0;
            if (calcLat < 47.3 && crop.MaxTemperature >= 30) 
                heatToleranceBonus = 12;

            // Financial Accessibility
            double financialAccessibility = 0;
            if (crop.SeedPricePerHectareMdl < 3000)
                financialAccessibility = 10;
            else if (crop.SeedPricePerHectareMdl > 10000)
                financialAccessibility = -15;

            double finalScore = (likeabilityScore * 0.20) + 
                                (yieldSatisfaction * 0.15) + 
                                (environmentalScore * 0.40) + 
                                resilienceBonus + 
                                heatToleranceBonus + 
                                financialAccessibility;

            return Math.Round(Math.Min(Math.Max(finalScore, 0), 100), 2);
        }

        private double CalculateProfitabilityScore(Crop crop, Locality locality, Season season, SoilType soilType, double seededAreaHectares, decimal? budgetMdl, decimal dieselPriceMdl, double distanceToCapitalKm, (double ph, double soc)? soilGridsData, double calcLat)
        {
            decimal totalSeedCost = crop.SeedPricePerHectareMdl * (decimal)seededAreaHectares;
            
            double scaleEfficiency = 1.0 + (Math.Log10(Math.Max(seededAreaHectares, 1)) * 0.06);
            scaleEfficiency = Math.Min(scaleEfficiency, 1.20); 

            // Fertilizer Cost Calculation
            decimal baseFertilizerCostPerTon = 200m;
            decimal soilDeficiencyPenalty = (decimal)(1.0 - locality.AverageSoilFertility) * 3000m; 

            // Commercial SoilGrids Chemical Adjustments: Needs exact chemistry
            if (soilGridsData.HasValue)
            {
                double ph = soilGridsData.Value.ph;
                double soc = soilGridsData.Value.soc;
                
                // If pH is vastly outside acceptable range, user MUST buy pH modifiers (Lime / Sulfur)
                if (ph < crop.MinPh) soilDeficiencyPenalty += 1500m; // Need lime
                if (ph > crop.MaxPh) soilDeficiencyPenalty += 1800m; // Need sulfur
                
                // If soil carbon is low, massive organic fertilizer required
                if (soc < crop.MinSoc) soilDeficiencyPenalty += 2000m;
            }

            decimal fertilizerCostPerHa = (baseFertilizerCostPerTon * (decimal)crop.AvgYieldPerHa) + soilDeficiencyPenalty;
            decimal totalFertilizerCost = fertilizerCostPerHa * (decimal)seededAreaHectares;

            decimal irrigationCostPerHa = crop.MaxTemperature <= 26 ? 1500m : 400m;
            decimal totalIrrigationCost = irrigationCostPerHa * (decimal)seededAreaHectares;

            decimal totalExpenses = totalSeedCost + totalFertilizerCost + totalIrrigationCost;
            
            double budgetConstraintMultiplier = (budgetMdl.HasValue && totalExpenses > budgetMdl.Value) ? 0.30 : 1.0;

            double tempSuitability = CalculateTemperatureSuitability(crop, season);
            double soilSuitability = CalculateSoilSuitability(crop, soilType);
            
            if (soilGridsData.HasValue)
            {
                bool isOptimal = soilGridsData.Value.ph >= crop.MinPh && soilGridsData.Value.ph <= crop.MaxPh;
                soilSuitability = isOptimal ? Math.Min(soilSuitability + 0.2, 1.0) : Math.Max(soilSuitability - 0.2, 0.1);
            }

            double environmentalEfficiency = (tempSuitability * 0.5) + (soilSuitability * 0.5);

            double yieldRiskMultiplier = environmentalEfficiency < 0.65 
                ? Math.Pow(environmentalEfficiency, 2) 
                : environmentalEfficiency;

            double expectedYieldTons = crop.AvgYieldPerHa * seededAreaHectares * yieldRiskMultiplier * scaleEfficiency;
            decimal revenueFromSale = crop.ProductPricePerTonMdl * (decimal)expectedYieldTons;

            int requiredTrips = (int)Math.Max(1, Math.Ceiling(expectedYieldTons / 20.0));
            // Transport cost = (distance / 100) * consumption * price per liter * number of trips
            decimal transportCostPerTripMdl = (decimal)(distanceToCapitalKm / 100.0 * 35.0) * dieselPriceMdl;
            decimal transportCostMdl = transportCostPerTripMdl * requiredTrips;
            
            decimal netProfit = revenueFromSale - totalExpenses - transportCostMdl;

            double roiPercent = totalExpenses > 0 ? (double)(netProfit / totalExpenses) * 100.0 : 0;
            double roiScore = Math.Min(Math.Max(roiPercent / 3.0, 0), 30); 

            double profitPerHectare = (double)netProfit / Math.Max(seededAreaHectares, 0.1);
            double rawProfitScore = Math.Min(Math.Max(profitPerHectare / 70000.0 * 100.0, 0), 70); 

            double finalScore = (roiScore + rawProfitScore) * budgetConstraintMultiplier;

            return Math.Round(Math.Min(Math.Max(finalScore, 0), 100), 2);
        }

        private async Task<(double ph, double soc)?> GetSoilGridsDataAsync(double lat, double lon)
        {
            // Cache by coordinates rounded to ~11km grid (1 decimal place) to avoid spamming SoilGrids API
            string cacheKey = $"soilgrids_{Math.Round(lat, 1)}_{Math.Round(lon, 1)}";
            
            return await _cache.GetOrCreateAsync(cacheKey, async entry => 
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(30); // Soil data rarely changes
                
                try
                {
                    var client = _httpClientFactory.CreateClient();
                    string url = $"https://rest.isric.org/soilgrids/v2.0/properties/query?lon={lon.ToString(System.Globalization.CultureInfo.InvariantCulture)}&lat={lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}&property=phh2o&property=soc&depth=0-5cm&value=mean";
                    
                    var response = await client.GetAsync(url);
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        using var doc = JsonDocument.Parse(json);
                        
                        double ph = 6.5;
                        double soc = 200;

                        var layers = doc.RootElement.GetProperty("properties").GetProperty("layers");
                        foreach (var layer in layers.EnumerateArray())
                        {
                            string name = layer.GetProperty("name").GetString();
                            var depths = layer.GetProperty("depths");
                            if (depths.GetArrayLength() > 0)
                            {
                                var meanValue = depths[0].GetProperty("values").GetProperty("mean").GetDouble();
                                if (name == "phh2o") ph = meanValue / 10.0; // API returns pH * 10
                                if (name == "soc") soc = meanValue; // dg/kg
                            }
                        }
                        
                        return ((double ph, double soc)?)(ph, soc);
                    }
                }
                catch (Exception) { /* Fail silently, fallback to defaults or region data */ }
                
                return null;
            });
        }

        private async Task<decimal> GetDieselPriceAsync()
        {
            string cacheKey = "diesel_price_mdl";
            
            return await _cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(12); // Prices change daily

                try
                {
                    var client = _httpClientFactory.CreateClient();
                    client.Timeout = TimeSpan.FromSeconds(10);
                    
                    // Use the proper ANRE API endpoint with api subdomain
                    var response = await client.GetAsync("https://api.ecarburanti.anre.md/public/");
                    
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        using var doc = JsonDocument.Parse(json);
                        
                        var motorinaPrices = new List<decimal>();
                        
                        // Parse the array of stations and collect diesel prices
                        if (doc.RootElement.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var station in doc.RootElement.EnumerateArray())
                            {
                                // Only consider active stations (station_status == 1)
                                if (station.TryGetProperty("station_status", out var statusEl) && statusEl.GetInt32() == 1)
                                {
                                    // Extract diesel (motorina) price if available
                                    if (station.TryGetProperty("diesel", out var dieselEl))
                                    {
                                        try
                                        {
                                            // Handle different formats: number, string with comma separator
                                            decimal dieselPrice = dieselEl.ValueKind switch
                                            {
                                                JsonValueKind.Number when dieselEl.TryGetDecimal(out decimal d) => d,
                                                JsonValueKind.Number when dieselEl.TryGetDouble(out double dbl) => (decimal)dbl,
                                                // Handle string with comma as decimal separator (common in EU locales)
                                                JsonValueKind.String => decimal.Parse(
                                                    dieselEl.GetString()?.Replace(",", ".") ?? "0", 
                                                    System.Globalization.CultureInfo.InvariantCulture),
                                                _ => 0m
                                            };
                                            
                                            if (dieselPrice > 0)
                                                motorinaPrices.Add(dieselPrice);
                                        }
                                        catch { /* Skip invalid prices */ }
                                    }
                                }
                            }
                        }
                        
                        // Get unique prices and sort to find the lowest
                        if (motorinaPrices.Count > 0)
                        {
                            var uniquePrices = motorinaPrices.Distinct().OrderBy(p => p).ToList();
                            return uniquePrices.First(); // Return the lowest unique price
                        }
                    }
                }
                catch (Exception ex) 
                { 
                    System.Diagnostics.Debug.WriteLine($"ANRE API error: {ex.Message}");
                }
                
                return 22.50m; // Default realistic fallback if ANRE API is down
            });
        }

        private async Task<double> GetDrivingDistanceToChisinauAsync(double lat, double lon)
        {
            // Cache by exact coordinates (rounded to 3 decimals, ~110 meters) to avoid blowing up Mapbox rate limits
            string cacheKey = $"mapbox_{Math.Round(lat, 3)}_{Math.Round(lon, 3)}";
            
            return await _cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(7); // Routes rarely change

                try
                {
                    string apiKeyPath = "secrets/mapbox.txt";
                    string apiKey = string.Empty;
                    if (System.IO.File.Exists(apiKeyPath))
                    {
                        apiKey = await System.IO.File.ReadAllTextAsync(apiKeyPath);
                    }
                    else
                    {
                        apiKey = _configuration["Mapbox:ApiKey"] ?? string.Empty;
                    }

                    apiKey = apiKey.Trim();
                    if (!string.IsNullOrWhiteSpace(apiKey))
                    {
                        var client = _httpClientFactory.CreateClient();
                        // Connect to Mapbox Directions API V5
                        string url = $"https://api.mapbox.com/directions/v5/mapbox/driving/{lon.ToString(System.Globalization.CultureInfo.InvariantCulture)},{lat.ToString(System.Globalization.CultureInfo.InvariantCulture)};28.86,47.01?access_token={apiKey}";
                        
                        var response = await client.GetAsync(url);
                        if (response.IsSuccessStatusCode)
                        {
                            var json = await response.Content.ReadAsStringAsync();
                            using var doc = JsonDocument.Parse(json);
                            if (doc.RootElement.TryGetProperty("routes", out var routes) && routes.GetArrayLength() > 0)
                            {
                                // Mapbox returns distance in meters, convert to KMs
                                var distanceMeters = routes[0].GetProperty("distance").GetDouble();
                                return distanceMeters / 1000.0;
                            }
                        }
                    }
                }
                catch (Exception) { /* Ensure system doesn't crash */ }
                
                // Fallback: Haversine distance approximation mathematically
                return Math.Sqrt(Math.Pow(lat - 47.01, 2) + Math.Pow(lon - 28.86, 2)) * 111.0;
            });
        }
    }
}

using AgriSense.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace AgriSense.API.Services
{
    public class WeatherAlertBackgroundService : BackgroundService
    {
        private readonly ILogger<WeatherAlertBackgroundService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly HttpClient _httpClient;
        private readonly string? _apiKey;

        public WeatherAlertBackgroundService(
            ILogger<WeatherAlertBackgroundService> logger, 
            IServiceProvider serviceProvider, 
            IConfiguration configuration,
            HttpClient httpClient)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _httpClient = httpClient;
            
            var apiKeyPath = "secrets/openweather.txt";
            if (System.IO.File.Exists(apiKeyPath))
            {
                _apiKey = System.IO.File.ReadAllText(apiKeyPath).Trim();
            }
            else
            {
                _apiKey = configuration["OpenWeatherMap:ApiKey"];
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Weather Alert Background Service starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    if (!string.IsNullOrEmpty(_apiKey))
                    {
                        await ProcessWeatherAlertsAsync(stoppingToken);
                    }
                    else
                    {
                        _logger.LogWarning("OpenWeatherMap API Key is missing. Skipping weather alerts.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing weather alerts.");
                }

                // Temporarily reduced to 30 seconds for testing scenarios
                // In production revert to: await Task.Delay(TimeSpan.FromHours(3), stoppingToken);
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }

        private async Task ProcessWeatherAlertsAsync(CancellationToken cancellationToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AgriSenseDbContext>();

            var subscribedUsers = await context.Users
                .Where(u => u.IsSubscribedToNotifications)
                .Select(u => u.Id)
                .ToListAsync(cancellationToken);

            if (!subscribedUsers.Any()) return;

            var activeLocalities = await context.UserLocalities
                .Where(ul => subscribedUsers.Contains(ul.UserId))
                .Include(ul => ul.Locality)
                .GroupBy(ul => ul.Locality)
                .ToListAsync(cancellationToken);

            foreach (var group in activeLocalities)
            {
                var locality = group.Key;
                var usersInLocality = group.Select(ul => ul.UserId).Distinct().ToList();

                // Comment this line in production to use the real API
                //var weatherData = await GetMockWeatherDataAsync();

                // Uncomment this line in production:
                var weatherData = await GetWeatherDataAsync(locality.Latitude, locality.Longitude, cancellationToken);

                // Rate limiting for OpenWeatherMap Free Plan (Max 60 calls / minute)
                // Add a small delay to ensure we do not exceed 1 call per second
                await Task.Delay(TimeSpan.FromSeconds(1.5), cancellationToken);

                if (weatherData != null)
                {
                    double currentTemp = weatherData.Temp;
                    bool isExtremeWeather = weatherData.HasExtremeConditions;

                    foreach (var userId in usersInLocality)
                    {
                        // 1. Extreme weather alerts
                        if (isExtremeWeather)
                        {
                            var conditionName = string.IsNullOrEmpty(weatherData.ExtremeConditionDescription) ? "extreme weather conditions" : weatherData.ExtremeConditionDescription;
                            var evtMsg = $"[AgriBot Alert] Warning: {conditionName} reported in or near {locality.Name}. Please check your crops and take necessary precautions.";
                            await AddAlertAsync(context, userId, "Extreme Weather Alert", evtMsg, cancellationToken);
                        }

                        // 2. Temperature exceeds limits for user's crops
                        var userYieldPredictions = await context.YieldPredictions
                            .Where(yp => yp.UserId == userId && yp.LocalityId == locality.Id)
                            .Include(yp => yp.Crop)
                            .ToListAsync(cancellationToken);

                        foreach (var yp in userYieldPredictions)
                        {
                            var crop = yp.Crop;
                            if (crop != null && (currentTemp < crop.MinTemperature || currentTemp > crop.MaxTemperature))
                            {
                                var direction = currentTemp > crop.MaxTemperature ? "high" : "low";
                                var msg = $"[AgriBot] Hey! Your {crop.Name} crop might be in danger. Current temperature in or near {locality.Name} is {currentTemp}°C, which is dangerously {direction} for {crop.Name} (safe range: {crop.MinTemperature}°C to {crop.MaxTemperature}°C). Consider taking protective measures immediately!";
                                await AddAlertAsync(context, userId, "Crop Temperature Warning", msg, cancellationToken);
                            }
                        }
                    }
                }
            }

            // The alerts are now saved immediately within AddAlertAsync
        }

        private async Task AddAlertAsync(AgriSenseDbContext context, Guid userId, string title, string message, CancellationToken cancellationToken)
        {
            // Deduplication - prevents spamming 999 emails when doing requests constantly. 
            // If the same alert was triggered in the last 24 hours, do nothing.
            // Changed from 12 to 24 hours to ensure only ONE alert per crop/location per day.
            var recentAlert = await context.Alerts
                .Where(a => a.UserId == userId && a.Title == title && a.Message == message && a.CreatedAt >= DateTime.UtcNow.AddHours(-24))
                .AnyAsync(cancellationToken);

            if (!recentAlert)
            {
                var user = await context.Users.FindAsync(new object[] { userId }, cancellationToken);
                
                var alert = new Alert
                {
                    UserId = userId,
                    Title = title,
                    Message = message,
                    CreatedAt = DateTime.UtcNow,
                    IsRead = false
                };
                context.Alerts.Add(alert);
                await context.SaveChangesAsync(cancellationToken);
                
                if (user != null && user.IsSubscribedToNotifications)
                {
                    using var scope = _serviceProvider.CreateScope();
                    var emailService = scope.ServiceProvider.GetRequiredService<AgriSense.API.Interfaces.IEmailService>();
                    var telegramService = scope.ServiceProvider.GetRequiredService<AgriSense.API.Interfaces.ITelegramService>();

                    await emailService.SendEmailAsync(user.Email, title, message);

                    // To send real Telegram alert we need ChatId (can't send to handle directly without ChatId)
                    // If backend recorded exact ChatId, it shoots there immediately.
                    if (!string.IsNullOrWhiteSpace(user.TelegramChatId))
                    {
                        var tMessage = $"?? <b>AgriBot | {title}</b>\n\n{message}";
                        await telegramService.SendMessageAsync(user.TelegramChatId, tMessage);
                    }
                }
            }
        }

        private async Task<WeatherResult?> GetWeatherDataAsync(double lat, double lon, CancellationToken cancellationToken)
        {
            var url = $"https://api.openweathermap.org/data/2.5/weather?lat={lat}&lon={lon}&units=metric&appid={_apiKey}";
            
            var response = await _httpClient.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning($"Failed to get weather data: {response.StatusCode}");
                return null;
            }
            
            var content = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(content);
            
            var temp = doc.RootElement.GetProperty("main").GetProperty("temp").GetDouble();
            
            double windSpeed = 0;
            double windGust = 0;
            if (doc.RootElement.TryGetProperty("wind", out var windElement))
            {
                if (windElement.TryGetProperty("speed", out var speedElement))
                    windSpeed = speedElement.GetDouble();
                    
                if (windElement.TryGetProperty("gust", out var gustElement))
                    windGust = gustElement.GetDouble();
            }
            
            bool hasExtreme = false;
            string extremeDesc = string.Empty;

            // In Moldova, Code Yellow for wind usually means gusts >= 15 m/s (54 km/h)
            // OpenWeatherMap sometimes reports lower base speed, so we MUST check wind.gust as well.
            // Also slightly lowered base speed threshold to 14.0 to account for API inaccuracies compared to local MS.
            if (windSpeed >= 14.0 || windGust >= 15.0)
            {
                hasExtreme = true;
                extremeDesc = "strong wind / wind gusts";
            }

            // Check weather condition codes
            if (doc.RootElement.TryGetProperty("weather", out var weatherArray) && weatherArray.GetArrayLength() > 0)
            {
                foreach (var w in weatherArray.EnumerateArray())
                {
                    int conditionId = w.GetProperty("id").GetInt32();
                    // OpenWeather codes: 
                    // 2xx (Thunderstorm), 5xx (Rain - extreme), 6xx (Snow), 7xx (Atmosphere - extreme like tornado/dust)
                    // Added conditions relevant for Moldova (Freezing rain, squalls, heavy snow)
                    if (conditionId < 300)
                    { hasExtreme = true; extremeDesc = "thunderstorms"; break; }
                    else if (conditionId == 502 || conditionId == 503 || conditionId == 504)
                    { hasExtreme = true; extremeDesc = "heavy rain"; break; }
                    else if (conditionId == 511)
                    { hasExtreme = true; extremeDesc = "freezing rain"; break; } // Very dangerous for crops
                    else if (conditionId == 602 || conditionId == 622)
                    { hasExtreme = true; extremeDesc = "heavy snow"; break; }
                    else if (conditionId == 771 || conditionId == 781)
                    { hasExtreme = true; extremeDesc = "squalls/tornado"; break; }
                }
            }
            
            return new WeatherResult 
            { 
                Temp = temp, 
                HasExtremeConditions = hasExtreme,
                ExtremeConditionDescription = extremeDesc
            };
        }

        //Variable to toggle mock scenarios
        //private static int _testScenarioCounter = 1;

        //Task<WeatherResult?> GetMockWeatherDataAsync()
        //{
        //    _testScenarioCounter++;
        //    int currentScenario = _testScenarioCounter % 4; // Cycles: 1, 2, 3, 0

        //    return Task.FromResult<WeatherResult?>(currentScenario switch
        //    {
        //        1 => new WeatherResult { Temp = -15.0, HasExtremeConditions = false }, // Scenario 1: Frost/Freezing
        //        2 => new WeatherResult { Temp = 45.0, HasExtremeConditions = false },  // Scenario 2: Anomalous heat / Drought
        //        3 => new WeatherResult { Temp = 25.0, HasExtremeConditions = true },   // Scenario 3: Normal temperature, but Extreme conditions (storm, etc.)
        //        _ => new WeatherResult { Temp = 20.0, HasExtremeConditions = false }   // Scenario 4 (0): Everything is normal
        //    });
        //}

        private class WeatherResult
        {
            public double Temp { get; set; }
            public bool HasExtremeConditions { get; set; }
            public string ExtremeConditionDescription { get; set; } = string.Empty;
        }
    }
}

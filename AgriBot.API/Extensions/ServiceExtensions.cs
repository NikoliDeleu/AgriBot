using AgriSense.API.Interfaces;
using AgriSense.API.Repositories;
using AgriSense.API.Services;

namespace AgriSense.API.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<ICultureRepository, CultureRepository>();
            services.AddScoped<ICropRepository, CropRepository>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IRegistrationService, RegistrationService>();
            services.AddScoped<ICropRecommendationService, CropRecommendationService>();
            services.AddScoped<IYieldPredictionService, YieldPredictionService>();
            services.AddScoped<IUserHistoryService, UserHistoryService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IOllamaService, OllamaService>();
            services.AddScoped<ITelegramService, TelegramService>();
            services.AddHostedService<EmailBackgroundService>();
            services.AddHostedService<TelegramPollingService>();
            
            services.AddHttpClient<WeatherAlertBackgroundService>();
            services.AddHostedService<WeatherAlertBackgroundService>();

            return services;
        }
    }
}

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
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}

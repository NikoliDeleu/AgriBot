using AgriSense.API.DTOs.Auth;

namespace AgriSense.API.Interfaces
{
    public interface IRegistrationService
    {
        Task<(bool success, string message, string? token)> RegisterAsync(RegisterRequestDto request);
    }
}

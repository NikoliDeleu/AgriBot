namespace AgriSense.API.Interfaces
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(string email, string password);
        bool VerifyPassword(string password, string passwordHash);
    }
}

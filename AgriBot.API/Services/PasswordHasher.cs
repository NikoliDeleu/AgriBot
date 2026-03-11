using AgriSense.API.Interfaces;

namespace AgriSense.API.Services
{
    public class PasswordHasher : IPasswordHasher
    {
        private readonly ILogger<PasswordHasher> _logger;

        public PasswordHasher(ILogger<PasswordHasher> logger)
        {
            _logger = logger;
        }

        public string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty", nameof(password));

            try
            {
                var hash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
                _logger.LogDebug("Password hashed successfully");
                return hash;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error hashing password");
                throw;
            }
        }
        public bool VerifyPassword(string password, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                _logger.LogWarning("Empty password provided for verification");
                return false;
            }

            if (string.IsNullOrWhiteSpace(passwordHash))
            {
                _logger.LogWarning("Empty password hash provided for verification");
                return false;
            }

            try
            {
                var isValid = BCrypt.Net.BCrypt.Verify(password, passwordHash);
                _logger.LogDebug("Password verification result: {Result}", isValid);
                return isValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying password");
                return false;
            }
        }
    }
}

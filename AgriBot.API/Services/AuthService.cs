using AgriSense.API.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AgriSense.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly AgriSenseDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            AgriSenseDbContext context, 
            IConfiguration configuration,
            IPasswordHasher passwordHasher,
            ILogger<AuthService> logger)
        {
            _context = context;
            _configuration = configuration;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task<string?> LoginAsync(string email, string password)
        {
            try
            {
                _logger.LogInformation("Login attempt for email: {Email}", email);

                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (user == null)
                {
                    _logger.LogWarning("User not found: {Email}", email);
                    return null;
                }

                if (!_passwordHasher.VerifyPassword(password, user.PasswordHash))
                {
                    _logger.LogWarning("Invalid password for user: {Email}", email);
                    return null;
                }

                _logger.LogInformation("Login successful for user: {Email}", email);
                return GenerateJwtToken(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for email: {Email}", email);
                return null;
            }
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            return _passwordHasher.VerifyPassword(password, passwordHash);
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"] ?? "YourSuperSecretKeyForAgriSenseApplication2024!MustBe32CharsMinimum";
            var issuer = jwtSettings["Issuer"] ?? "AgriSenseAPI";
            var audience = jwtSettings["Audience"] ?? "AgriSenseClient";

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(24),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

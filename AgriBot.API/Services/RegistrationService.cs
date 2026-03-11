using AgriSense.API.DTOs.Auth;
using AgriSense.API.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;

namespace AgriSense.API.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly AgriSenseDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILogger<RegistrationService> _logger;

        public RegistrationService(
            AgriSenseDbContext context, 
            IConfiguration configuration,
            IPasswordHasher passwordHasher,
            ILogger<RegistrationService> logger)
        {
            _context = context;
            _configuration = configuration;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task<(bool success, string message, string? token)> RegisterAsync(RegisterRequestDto request)
        {
            try
            {
                if (request == null)
                    return (false, "Request body is required", null);

                if (string.IsNullOrWhiteSpace(request.Email))
                    return (false, "Email is required", null);

                if (string.IsNullOrWhiteSpace(request.Password))
                    return (false, "Password is required", null);

                if (string.IsNullOrWhiteSpace(request.ConfirmPassword))
                    return (false, "Confirm password is required", null);

                if (!IsValidEmail(request.Email))
                    return (false, "Invalid email format", null);

                if (request.Password != request.ConfirmPassword)
                    return (false, "Passwords do not match", null);

                if (!IsValidPassword(request.Password))
                    return (false, "Password must be at least 8 characters and contain uppercase, lowercase, number, and special character", null);

                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == request.Email);

                if (existingUser != null)
                {
                    _logger.LogWarning("Registration attempt with existing email: {Email}", request.Email);
                    return (false, "Email already registered", null);
                }

                _logger.LogInformation("Creating new user: {Email}", request.Email);

                // Hash the password securely
                var passwordHash = _passwordHasher.HashPassword(request.Password);

                var newUser = new User
                {
                    Id = Guid.NewGuid(),
                    Email = request.Email,
                    PasswordHash = passwordHash,  // Store hashed password
                    Role = UserRole.Farmer,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.Users.AddAsync(newUser);
                await _context.SaveChangesAsync();

                _logger.LogInformation("User registered successfully: {Email}", request.Email);

                var token = GenerateJwtToken(newUser);

                return (true, "User registered successfully", token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for email: {Email}", request?.Email);
                return (false, "An error occurred during registration", null);
            }
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool IsValidPassword(string password)
        {
            if (password.Length < 8)
                return false;

            bool hasUpper = Regex.IsMatch(password, @"[A-Z]");
            bool hasLower = Regex.IsMatch(password, @"[a-z]");
            bool hasDigit = Regex.IsMatch(password, @"[\d]");
            bool hasSpecial = Regex.IsMatch(password, @"[\W_]");

            return hasUpper && hasLower && hasDigit && hasSpecial;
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

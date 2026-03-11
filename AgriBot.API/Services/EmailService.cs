using AgriSense.API.Interfaces;
using Microsoft.EntityFrameworkCore;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace AgriSense.API.Services
{
    public class EmailService : IEmailService
    {
        private readonly AgriSenseDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;
        private readonly string _sendGridApiKey;
        private readonly string _senderEmail;
        private readonly string _senderName;

        public EmailService(AgriSenseDbContext context, IConfiguration configuration, ILogger<EmailService> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
            
            // Read email settings from configuration
            _senderEmail = configuration["EmailSettings:SenderEmail"] 
                ?? throw new InvalidOperationException("EmailSettings:SenderEmail is not configured in appsettings.json");
            
            _senderName = configuration["EmailSettings:SenderName"] ?? "AgriBot";
            
            var apiKeyPath = configuration["EmailSettings:ApiKeyPath"] ?? "secrets/sendgrid.txt";
            
            // Read SendGrid API key from secrets file
            var secretsPath = Path.Combine(Directory.GetCurrentDirectory(), apiKeyPath);
            if (File.Exists(secretsPath))
            {
                _sendGridApiKey = File.ReadAllText(secretsPath).Trim();
                _logger.LogInformation("SendGrid API key loaded successfully from {Path}", apiKeyPath);
            }
            else
            {
                _logger.LogError("SendGrid API key file not found at: {Path}", secretsPath);
                throw new FileNotFoundException($"SendGrid API key file not found at: {secretsPath}");
            }
            
            _logger.LogInformation("Email service initialized. Sender: {Email} ({Name})", _senderEmail, _senderName);
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                _logger.LogInformation("Attempting to send email to {Email} with subject: {Subject}", toEmail, subject);
                
                var client = new SendGridClient(_sendGridApiKey);
                var from = new EmailAddress(_senderEmail, _senderName);
                var to = new EmailAddress(toEmail);
                var msg = MailHelper.CreateSingleEmail(from, to, subject, body, body);
                
                var response = await client.SendEmailAsync(msg);
                
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Email sent successfully to {Email}. Status: {Status}", toEmail, response.StatusCode);
                    return true;
                }
                else
                {
                    var responseBody = await response.Body.ReadAsStringAsync();
                    _logger.LogError("Failed to send email to {Email}. Status: {Status}, Response: {Response}", 
                        toEmail, response.StatusCode, responseBody);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while sending email to {Email}", toEmail);
                return false;
            }
        }

        public async Task<bool> SubscribeUserAsync(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return false;

            user.IsSubscribedToNotifications = true;
            await _context.SaveChangesAsync();

            // Send subscription confirmation email
            await SendEmailAsync(
                user.Email,
                "Welcome to AgriBot Notifications!",
                "You have subscribed to AgriBot notifications! You will receive updates about your crop predictions and recommendations."
            );

            // Schedule yield prediction reminder if user has predictions
            await ScheduleYieldPredictionReminderAsync(userId);

            return true;
        }

        public async Task<bool> UnsubscribeUserAsync(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return false;

            user.IsSubscribedToNotifications = false;
            await _context.SaveChangesAsync();

            // Cancel any pending email jobs for this user
            var pendingJobs = await _context.EmailNotificationJobs
                .Where(j => j.UserId == userId && !j.IsSent)
                .ToListAsync();

            _context.EmailNotificationJobs.RemoveRange(pendingJobs);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsUserSubscribedAsync(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId);
            return user?.IsSubscribedToNotifications ?? false;
        }

        public async Task ScheduleYieldPredictionReminderAsync(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null || !user.IsSubscribedToNotifications)
                return;

            // Get the latest yield prediction for this user
            var latestPrediction = await _context.YieldPredictions
                .Include(yp => yp.Crop)
                .Where(yp => yp.UserId == userId)
                .OrderByDescending(yp => yp.CreatedAt)
                .FirstOrDefaultAsync();

            if (latestPrediction == null)
                return;

            // Check if a reminder for this prediction already exists
            var existingJob = await _context.EmailNotificationJobs
                .Where(j => j.UserId == userId && !j.IsSent)
                .OrderByDescending(j => j.CreatedAt)
                .FirstOrDefaultAsync();

            // Only create new job if there isn't a recent pending one
            if (existingJob != null && existingJob.CreatedAt > latestPrediction.CreatedAt)
                return;

            var cropName = latestPrediction.Crop.Name;
            var estimatedYield = latestPrediction.EstimatedYield;

            var emailBody = $"You have recently made a prediction about crop {cropName}, which would be giving you {estimatedYield:F2} tonnes of harvest. " +
                           $"Do not forget to look after your {cropName} in order for that prediction to be true!";

            var emailJob = new AgriSense.API.Models.EmailNotificationJob
            {
                UserId = userId,
                EmailTo = user.Email,
                Subject = $"Reminder: Take care of your {cropName} crop!",
                Body = emailBody,
                ScheduledFor = DateTime.UtcNow.AddDays(7),
                IsSent = false
            };

            _context.EmailNotificationJobs.Add(emailJob);
            await _context.SaveChangesAsync();
        }
    }
}

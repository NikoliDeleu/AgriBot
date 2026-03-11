using Microsoft.EntityFrameworkCore;

namespace AgriSense.API.Services
{
    public class EmailBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<EmailBackgroundService> _logger;

        public EmailBackgroundService(IServiceProvider serviceProvider, ILogger<EmailBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Email Background Service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessPendingEmailsAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while processing emails.");
                }

                // Check every hour for pending emails
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }

            _logger.LogInformation("Email Background Service is stopping.");
        }

        private async Task ProcessPendingEmailsAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AgriSenseDbContext>();
            var emailService = scope.ServiceProvider.GetRequiredService<Interfaces.IEmailService>();

            var now = DateTime.UtcNow;

            // Get all pending emails that are scheduled to be sent
            var pendingJobs = await context.EmailNotificationJobs
                .Where(j => !j.IsSent && j.ScheduledFor <= now)
                .ToListAsync();

            _logger.LogInformation($"Found {pendingJobs.Count} pending email(s) to send.");

            foreach (var job in pendingJobs)
            {
                try
                {
                    var success = await emailService.SendEmailAsync(job.EmailTo, job.Subject, job.Body);

                    if (success)
                    {
                        job.IsSent = true;
                        job.SentAt = DateTime.UtcNow;
                        _logger.LogInformation($"Email sent successfully to {job.EmailTo}");
                    }
                    else
                    {
                        _logger.LogWarning($"Failed to send email to {job.EmailTo}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error sending email to {job.EmailTo}");
                }
            }

            await context.SaveChangesAsync();
        }
    }
}

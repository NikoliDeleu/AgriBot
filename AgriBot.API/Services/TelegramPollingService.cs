using AgriSense.API.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AgriSense.API.Services
{
    public class TelegramPollingService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<TelegramPollingService> _logger;
        private readonly string _botToken;
        private int _lastUpdateId = 0;

        public TelegramPollingService(
            IServiceProvider serviceProvider,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<TelegramPollingService> logger)
        {
            _serviceProvider = serviceProvider;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            
            var tokenPath = "secrets/telegram.txt";
            if (File.Exists(tokenPath))
            {
                _botToken = File.ReadAllText(tokenPath).Trim();
            }
            else
            {
                _botToken = configuration["Telegram:BotToken"] ?? string.Empty;
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (string.IsNullOrWhiteSpace(_botToken))
            {
                _logger.LogWarning("Telegram Bot Token is missing. Polling service disabled.");
                return;
            }

            var client = _httpClientFactory.CreateClient();

            // Webhooks and getUpdates cannot be active at the same time.
            // We ensure any existing webhook is deleted before we start polling.
            try
            {
                await client.GetAsync($"https://api.telegram.org/bot{_botToken}/deleteWebhook", stoppingToken);
                _logger.LogInformation("Deleted existing Telegram webhook to allow long-polling.");
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Failed to delete webhook: {ex.Message}");
            }

            _logger.LogInformation("Telegram Polling Service started (Local Mode).");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // timeout=10 means Telegram will hold the connection open for up to 10 seconds if there are no new messages
                    var url = $"https://api.telegram.org/bot{_botToken}/getUpdates?offset={_lastUpdateId + 1}&timeout=10";
                    
                    var response = await client.GetAsync(url, stoppingToken);
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync(stoppingToken);
                        using var doc = JsonDocument.Parse(json);
                        
                        if (doc.RootElement.TryGetProperty("result", out var results) && results.GetArrayLength() > 0)
                        {
                            foreach (var update in results.EnumerateArray())
                            {
                                int updateId = update.GetProperty("update_id").GetInt32();
                                _lastUpdateId = updateId; // Update our offset tracker

                                if (update.TryGetProperty("message", out var message))
                                {
                                    await ProcessMessageAsync(message, stoppingToken);
                                }
                            }
                        }
                    }
                    else
                    {
                        // Wait a bit on error to avoid spamming the API
                        await Task.Delay(2000, stoppingToken);
                    }
                }
                catch (TaskCanceledException)
                {
                    // Expected when app is shutting down
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while polling Telegram updates.");
                    await Task.Delay(5000, stoppingToken);
                }
            }
        }

        private async Task ProcessMessageAsync(JsonElement message, CancellationToken stoppingToken)
        {
            try
            {
                if (message.TryGetProperty("text", out var textElement) && 
                    message.TryGetProperty("chat", out var chatElement) && 
                    message.TryGetProperty("from", out var fromElement))
                {
                    string text = textElement.GetString()?.Trim() ?? string.Empty;
                    string chatId = chatElement.GetProperty("id").GetRawText();
                    
                    string username = string.Empty;
                    if (fromElement.TryGetProperty("username", out var usernameElement))
                    {
                        username = usernameElement.GetString() ?? string.Empty;
                        if (!string.IsNullOrEmpty(username) && !username.StartsWith("@"))
                            username = "@" + username;
                    }

                    if (text == "/start")
                    {
                        using var scope = _serviceProvider.CreateScope();
                        var context = scope.ServiceProvider.GetRequiredService<AgriSenseDbContext>();
                        var telegramService = scope.ServiceProvider.GetRequiredService<ITelegramService>();

                        if (!string.IsNullOrEmpty(username))
                        {
                            // Find user by their Telegram Handle
                            var user = await context.Users.FirstOrDefaultAsync(u => 
                                u.TelegramHandle != null && 
                                (u.TelegramHandle.ToLower() == username.ToLower() || 
                                 u.TelegramHandle.ToLower() == username.TrimStart('@').ToLower()), stoppingToken);

                            if (user != null)
                            {
                                // Automatically link the ChatId!
                                user.TelegramChatId = chatId;
                                await context.SaveChangesAsync(stoppingToken);

                                await telegramService.SendMessageAsync(chatId, 
                                    $"[SUCCESS] <b>Success!</b> Your profile (<b>{user.Email}</b>) has been successfully linked to Telegram.\n\nYou will now receive weather and crop alerts right here!");
                            }
                            else
                            {
                                await telegramService.SendMessageAsync(chatId, 
                                    $"[WARNING] <b>Welcome!</b>\nWe couldn't find an AgriSense account linked to this Telegram handle.\n\nPlease go to your profile settings on the website and enter your Telegram username (<b>{username}</b>), then send /start here again.");
                            }
                        }
                        else
                        {
                            await telegramService.SendMessageAsync(chatId, 
                                "[WARNING] You don't have a public username set in your Telegram settings. We cannot link your account. Please set a username in Telegram first.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process incoming Telegram message.");
            }
        }
    }
}

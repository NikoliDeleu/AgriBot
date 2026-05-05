using AgriSense.API.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AgriSense.API.Services
{
    public class TelegramService : ITelegramService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<TelegramService> _logger;
        private readonly string _botToken;

        public TelegramService(IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<TelegramService> logger)
        {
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

        public async Task<bool> SendMessageAsync(string? chatId, string message)
        {
            if (string.IsNullOrWhiteSpace(_botToken))
            {
                _logger.LogWarning("Telegram Bot Token is missing. Cannot send message.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(chatId))
            {
                _logger.LogWarning("Telegram Chat ID is required but was empty.");
                return false;
            }

            try
            {
                var client = _httpClientFactory.CreateClient();
                var url = $"https://api.telegram.org/bot{_botToken}/sendMessage";
                
                var payload = new 
                { 
                    chat_id = chatId, 
                    text = message, 
                    parse_mode = "HTML" 
                };
                
                var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);
                
                if (!response.IsSuccessStatusCode)
                {
                    var respError = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning($"Telegram API Error: {respError}");
                    return false;
                }

                _logger.LogInformation($"Telegram message successfully sent to chat {chatId}.");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send Telegram message.");
                return false;
            }
        }
    }
}

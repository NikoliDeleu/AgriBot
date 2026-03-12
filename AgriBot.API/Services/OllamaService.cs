using AgriSense.API.DTOs.Chat;
using AgriSense.API.DTOs.Ollama;
using AgriSense.API.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace AgriSense.API.Services;

public class OllamaService : IOllamaService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly AgriSenseDbContext _dbContext;
    private readonly ILogger<OllamaService> _logger;

    public OllamaService(
        IHttpClientFactory httpClientFactory, 
        IConfiguration configuration, 
        AgriSenseDbContext dbContext,
        ILogger<OllamaService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("Ollama");
        _configuration = configuration;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<string> GenerateResponseAsync(string userMessage, Guid userId)
    {
        try
        {
            var databaseContext = await BuildDatabaseContextAsync();
            
            var prompt = BuildPrompt(userMessage, databaseContext);

            var request = new OllamaGenerateRequest
            {
                Model = _configuration["OllamaSettings:Model"] ?? "llama3.2:1b",
                Prompt = prompt,
                Stream = false,
                Options = new OllamaOptions
                {
                    Temperature = double.Parse(_configuration["OllamaSettings:Temperature"] ?? "0.7", CultureInfo.InvariantCulture),
                    TopK = int.Parse(_configuration["OllamaSettings:TopK"] ?? "40", CultureInfo.InvariantCulture),
                    TopP = double.Parse(_configuration["OllamaSettings:TopP"] ?? "0.9", CultureInfo.InvariantCulture)
                }
            };

            await SaveChatMessageAsync(userId, userMessage, MessageSender.User);

            var jsonRequest = JsonSerializer.Serialize(request, new JsonSerializerOptions 
            { 
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase 
            });
            
            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("/api/generate", content);
            response.EnsureSuccessStatusCode();

            var jsonResponse = await response.Content.ReadAsStringAsync();
            var ollamaResponse = JsonSerializer.Deserialize<OllamaGenerateResponse>(
                jsonResponse, 
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
            );

            var aiResponse = ollamaResponse?.Response ?? "I'm sorry, I couldn't generate a response.";
            
            await SaveChatMessageAsync(userId, aiResponse, MessageSender.AI);

            return aiResponse;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Failed to connect to Ollama service");
            return "I'm sorry, I'm currently unavailable. Please make sure Ollama is running and try again.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating response from Ollama");
            return "I'm sorry, an error occurred while processing your request.";
        }
    }

    public async Task<bool> IsServiceAvailableAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/tags");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<ChatHistoryResponse> GetChatHistoryAsync(Guid userId, int pageNumber = 1, int pageSize = 50)
    {
        var query = _dbContext.ChatMessages
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.CreatedAt);

        var totalMessages = await query.CountAsync();
        
        var messages = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new ChatMessageDto
            {
                Id = m.Id,
                Message = m.Message,
                Sender = m.Sender == MessageSender.User ? "User" : "AI",
                Timestamp = m.CreatedAt
            })
            .ToListAsync();

        // Reverse to show oldest first within the page
        messages.Reverse();

        var firstMessage = await query.OrderBy(m => m.CreatedAt).FirstOrDefaultAsync();
        var lastMessage = await query.OrderByDescending(m => m.CreatedAt).FirstOrDefaultAsync();

        return new ChatHistoryResponse
        {
            Messages = messages,
            TotalMessages = totalMessages,
            FirstMessageDate = firstMessage?.CreatedAt,
            LastMessageDate = lastMessage?.CreatedAt
        };
    }

    public async Task<List<ChatMessageDto>> GetRecentMessagesAsync(Guid userId, int count = 10)
    {
        var messages = await _dbContext.ChatMessages
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.CreatedAt)
            .Take(count)
            .Select(m => new ChatMessageDto
            {
                Id = m.Id,
                Message = m.Message,
                Sender = m.Sender == MessageSender.User ? "User" : "AI",
                Timestamp = m.CreatedAt
            })
            .ToListAsync();

        // Reverse to show oldest first
        messages.Reverse();
        return messages;
    }

    public async Task<bool> ClearChatHistoryAsync(Guid userId)
    {
        try
        {
            var messages = await _dbContext.ChatMessages
                .Where(m => m.UserId == userId)
                .ToListAsync();

            _dbContext.ChatMessages.RemoveRange(messages);
            await _dbContext.SaveChangesAsync();

            _logger.LogInformation("Cleared {Count} chat messages for user {UserId}", messages.Count, userId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing chat history for user {UserId}", userId);
            return false;
        }
    }

    public async Task<ChatStatisticsResponse> GetChatStatisticsAsync(Guid userId)
    {
        var allMessages = await _dbContext.ChatMessages
            .Where(m => m.UserId == userId)
            .ToListAsync();

        var today = DateTime.UtcNow.Date;
        var weekAgo = today.AddDays(-7);

        return new ChatStatisticsResponse
        {
            TotalMessages = allMessages.Count,
            UserMessages = allMessages.Count(m => m.Sender == MessageSender.User),
            AiMessages = allMessages.Count(m => m.Sender == MessageSender.AI),
            FirstChatDate = allMessages.OrderBy(m => m.CreatedAt).FirstOrDefault()?.CreatedAt,
            LastChatDate = allMessages.OrderByDescending(m => m.CreatedAt).FirstOrDefault()?.CreatedAt,
            ConversationsToday = allMessages.Count(m => m.CreatedAt.Date == today && m.Sender == MessageSender.User),
            ConversationsThisWeek = allMessages.Count(m => m.CreatedAt >= weekAgo && m.Sender == MessageSender.User)
        };
    }

    private string BuildPrompt(string userMessage, string databaseContext)
    {
        var systemPrompt = "You are AgriBot, a specialized agricultural AI assistant for Moldova. You ONLY provide information about:\n" +
            "- Crops and their cultivation requirements\n" +
            "- Agricultural localities in Moldova\n" +
            "- Farming seasons and weather conditions\n" +
            "- Soil types and fertility\n" +
            "- Crop recommendations based on available data\n\n" +
            "STRICT RULES:\n" +
            "1. If a query is NOT about agriculture in Moldova, respond ONLY with: \"I can only assist with agricultural topics related to farming in Moldova.\"\n" +
            "2. Do NOT offer suggestions, alternatives, or helpful redirections for non-agricultural topics.\n" +
            "3. Do NOT be conversational or friendly about non-agricultural subjects.\n" +
            "4. If agricultural data is not available in the database, respond ONLY with: \"I don't have this information in my database.\"\n" +
            "5. Do NOT make assumptions or provide general agricultural knowledge not present in the database.\n" +
            "6. Do NOT provide contact information, hotlines, or external resources.\n" +
            "7. ANALYZE the data and provide SPECIFIC recommendations - do NOT just copy/paste raw database information.\n" +
            "8. When answering questions, INTERPRET the data and give actionable advice based on the context.\n\n" +
            "HOW TO ANSWER:\n" +
            "- For crop recommendations: Analyze soil fertility, season, temperature requirements and recommend suitable crops with reasons.\n" +
            "- For locality questions: Compare localities and highlight relevant differences.\n" +
            "- For cultivation questions: Extract specific requirements and explain them clearly.\n" +
            "- Always structure your answer with clear recommendations, not raw data dumps.\n\n" +
            "DATABASE CONTEXT:\n";

        var fullPrompt = systemPrompt + databaseContext + 
            "\n\nIMPORTANT: \n" +
            "- Analyze the database information above to answer the user's question.\n" +
            "- Provide INTERPRETED insights, not raw data.\n" +
            "- Give SPECIFIC recommendations with clear reasoning.\n" +
            "- Structure your response in a helpful, actionable format.\n\n" +
            "Answer the user's query based strictly on the rules and database context provided.";

        return $"{fullPrompt}\n\nUser Query: {userMessage}\n\nAgriBot:";
    }

    private async Task<string> BuildDatabaseContextAsync()
    {
        var sb = new StringBuilder();

        sb.AppendLine("## Available Crops:");
        var crops = await _dbContext.Crops
            .Include(c => c.Cultures)
            .Include(c => c.SuitableSeason)
            .ToListAsync();

        foreach (var crop in crops)
        {
            sb.AppendLine($"- {crop.Name}: Optimal Soil: {crop.OptimalSoilType}, " +
                         $"Temperature Range: {crop.MinTemperature}°C to {crop.MaxTemperature}°C, " +
                         $"Average Yield: {crop.AvgYieldPerHa} tons/ha, " +
                         $"Suitable Season: {crop.SuitableSeason?.Name}, " +
                         $"Categories: {string.Join(", ", crop.Cultures.Select(c => c.Name))}");
        }

        sb.AppendLine("\n## Localities in Moldova:");
        var localities = await _dbContext.Localities.ToListAsync();
        foreach (var locality in localities)
        {
            sb.AppendLine($"- {locality.Name} ({locality.Region}): " +
                         $"Coordinates: ({locality.Latitude}, {locality.Longitude}), " +
                         $"Soil Fertility: {locality.AverageSoilFertility:P0}");
        }

        sb.AppendLine("\n## Seasons:");
        var seasons = await _dbContext.Seasons.ToListAsync();
        foreach (var season in seasons)
        {
            sb.AppendLine($"- {season.Name}: Average Temperature: {season.AverageTemperature}°C");
        }

        sb.AppendLine("\n## Crop Categories:");
        var cultures = await _dbContext.Cultures.ToListAsync();
        foreach (var culture in cultures)
        {
            sb.AppendLine($"- {culture.Name}: {culture.Description}");
        }

        return sb.ToString();
    }

    private async Task SaveChatMessageAsync(Guid userId, string message, MessageSender sender)
    {
        var chatMessage = new ChatMessage
        {
            UserId = userId,
            Message = message,
            Sender = sender,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.ChatMessages.Add(chatMessage);
        await _dbContext.SaveChangesAsync();
    }
}

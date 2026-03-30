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
    private readonly IUserHistoryService _userHistoryService;

    public OllamaService(
        IHttpClientFactory httpClientFactory, 
        IConfiguration configuration, 
        AgriSenseDbContext dbContext,
        ILogger<OllamaService> logger,
        IUserHistoryService userHistoryService)
    {
        _httpClient = httpClientFactory.CreateClient("Ollama");
        _configuration = configuration;
        _dbContext = dbContext;
        _logger = logger;
        _userHistoryService = userHistoryService;
    }

    public async Task<string> GenerateResponseAsync(string userMessage, Guid userId)
    {
        try
        {
            var history = await GetRecentMessagesAsync(userId, 3);
            await SaveChatMessageAsync(userId, userMessage, MessageSender.User);

            // Phase 1: Try to match crops by keyword
            var cropData = await BuildCropContextAsync(userMessage);

            // Phase 2: If no crops found, try to match localities or seasons
            var localityData = await BuildLocalityContextAsync(userMessage);
            
            // Phase 3: Try to match season specifically
            var seasonData = await BuildSeasonContextAsync(userMessage);

            var aggregatedData = cropData + localityData + seasonData;

            // If we found absolutely nothing, give a polite rejection
            if (string.IsNullOrWhiteSpace(aggregatedData))
            {
                var fallbackResponse = "I can only assist with agricultural topics related to farming in Moldova. Please ask me about specific crops (e.g. wheat, corn), localities or seasons (e.g. summer).";
                await SaveChatMessageAsync(userId, fallbackResponse, MessageSender.AI);
                return fallbackResponse;
            }

            var prompt = BuildPrompt(userMessage, aggregatedData, history);
            var response = await SendToOllamaAsync(prompt);

            if (string.IsNullOrWhiteSpace(response))
            {
                response = "I'm sorry, I couldn't generate a response at this time.";
            }

            await SaveChatMessageAsync(userId, response, MessageSender.AI);

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating response from Ollama");
            return "An internal error occurred while processing your request.";
        }
    }

    private async Task<string> SendToOllamaAsync(string prompt)
    {
        var request = new OllamaGenerateRequest
        {
            Model = _configuration["OllamaSettings:Model"] ?? "llama3.2:1b",
            Prompt = prompt,
            Stream = false,
            Options = new OllamaOptions
            {
                Temperature = double.TryParse(_configuration["OllamaSettings:Temperature"], NumberStyles.Float, CultureInfo.InvariantCulture, out var temp) ? temp : 0.5,
                TopK = int.TryParse(_configuration["OllamaSettings:TopK"], out var topk) ? topk : 40,
                TopP = double.TryParse(_configuration["OllamaSettings:TopP"], NumberStyles.Float, CultureInfo.InvariantCulture, out var topp) ? topp : 0.9
            }
        };

        var jsonRequest = JsonSerializer.Serialize(request, new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase 
        });
        
        var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync("/api/generate", content);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync();

        var result = await JsonSerializer.DeserializeAsync<OllamaGenerateResponse>(
            stream, 
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }
        );

        return result?.Response ?? string.Empty;
    }

    private async Task<string> BuildCropContextAsync(string userMessage)
    {
        var keywords = userMessage.ToLower()
            .Split(new[] { ' ', ',', '.', '?', '!' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(k => k.Length > 2)
            .ToList();

        if (!keywords.Any()) return string.Empty;

        var crops = await _dbContext.Crops
            .Include(c => c.SuitableSeason)
            .Where(c => keywords.Any(k => c.Name.ToLower().Contains(k)))
            .Select(c => new
            {
                c.Name,
                c.OptimalSoilType,
                c.MinTemperature,
                c.MaxTemperature,
                c.AvgYieldPerHa,
                Season = c.SuitableSeason.Name
            })
            .Take(5)
            .ToListAsync();

        if (!crops.Any()) return string.Empty;

        var sb = new StringBuilder();
        sb.AppendLine("## MATCHING CROPS DATA:");
        foreach (var c in crops)
        {
            sb.AppendLine($"- {c.Name}: Optimal Soil = {c.OptimalSoilType}, Temperature Range = {c.MinTemperature}C to {c.MaxTemperature}C, Yield = {c.AvgYieldPerHa} tons/ha, Plant in = {c.Season}");
        }

        return sb.ToString();
    }

    private async Task<string> BuildLocalityContextAsync(string userMessage)
    {
        var keywords = userMessage.ToLower()
            .Split(new[] { ' ', ',', '.', '?', '!' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(k => k.Length > 2)
            .Select(NormalizeForSearch)
            .Distinct()
            .ToList();

        if (!keywords.Any()) return string.Empty;

        var localities = await _dbContext.Localities
            .AsNoTracking()
            .Where(l => keywords.Any(k =>
                l.Name.ToLower()
                    .Replace("?", "a")
                    .Replace("?", "i")
                    .Replace("?", "i")
                    .Replace("?", "s")
                    .Replace("?", "s")
                    .Replace("?", "t")
                    .Replace("?", "t")
                    .Contains(k)
                ||
                l.Region.ToLower()
                    .Replace("?", "a")
                    .Replace("?", "i")
                    .Replace("?", "i")
                    .Replace("?", "s")
                    .Replace("?", "s")
                    .Replace("?", "t")
                    .Replace("?", "t")
                    .Contains(k)))
            .Take(3)
            .ToListAsync();

        if (!localities.Any())
        {
            var allLocalities = await _dbContext.Localities
                .AsNoTracking()
                .ToListAsync();

            localities = allLocalities
                .Where(l =>
                {
                    var normalizedName = NormalizeForSearch(l.Name);
                    var normalizedRegion = NormalizeForSearch(l.Region);
                    return keywords.Any(k => normalizedName.Contains(k) || normalizedRegion.Contains(k));
                })
                .Take(3)
                .ToList();
        }

        if (!localities.Any()) return string.Empty;

        // If user asked about a locality, give them top recommended crops based on generic profitability proxy
        var topCrops = await _dbContext.Crops
            .OrderByDescending(c => c.AvgYieldPerHa * (double)c.ProductPricePerTonMdl - (double)c.SeedPricePerHectareMdl)
            .Take(5)
            .Select(c => new 
            { 
                c.Name, 
                c.AvgYieldPerHa, 
                c.MinTemperature, 
                c.MaxTemperature,
                ProfitabilityProxy = c.AvgYieldPerHa * (double)c.ProductPricePerTonMdl - (double)c.SeedPricePerHectareMdl,
                PersonalScoreProxy = c.LikeabilityModifier * 100
            })
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("## MATCHING LOCALITY DATA:");
        foreach (var l in localities)
        {
            sb.AppendLine($"- Locality: {l.Name} ({l.Region} region), Soil Fertility = {l.AverageSoilFertility:P0}");
        }
        
        sb.AppendLine("\n## TOP RECOMMENDED CROPS (High Profit & Personal Score):");
        foreach (var c in topCrops)
        {
            sb.AppendLine($"- {c.Name}: Yield = {c.AvgYieldPerHa} tons/ha, Temp = {c.MinTemperature}C to {c.MaxTemperature}C, Est. Profit = {c.ProfitabilityProxy:N0} MDL, Personal Score = {c.PersonalScoreProxy:N0}");
        }

        return sb.ToString();
    }

    private async Task<string> BuildSeasonContextAsync(string userMessage)
    {
        var keywords = userMessage.ToLower()
            .Split(new[] { ' ', ',', '.', '?', '!' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(k => k.Length > 2)
            .ToList();

        if (!keywords.Any()) return string.Empty;

        var seasons = await _dbContext.Seasons
            .Where(s => keywords.Any(k => s.Name.ToLower().Contains(k)))
            .ToListAsync();

        if (!seasons.Any()) return string.Empty;

        var sb = new StringBuilder();
        sb.AppendLine("## MATCHING SEASON DATA:");
        
        foreach (var season in seasons)
        {
            sb.AppendLine($"- Season: {season.Name}, Average Temp = {season.AverageTemperature}C");
            
            // Get top crops for the season directly ordered by profitability
            var seasonCrops = await _dbContext.Crops
                .Where(c => c.SuitableSeasonId == season.Id)
                .OrderByDescending(c => c.AvgYieldPerHa * (double)c.ProductPricePerTonMdl - (double)c.SeedPricePerHectareMdl)
                .Take(5)
                .Select(c => new 
                { 
                    c.Name, 
                    c.AvgYieldPerHa, 
                    c.MinTemperature, 
                    c.MaxTemperature, 
                    c.OptimalSoilType,
                    ProfitabilityProxy = c.AvgYieldPerHa * (double)c.ProductPricePerTonMdl - (double)c.SeedPricePerHectareMdl,
                    PersonalScoreProxy = c.LikeabilityModifier * 100
                })
                .ToListAsync();

            if (seasonCrops.Any())
            {
                sb.AppendLine($"  Top recommended crops for {season.Name} (High Profit/Personal Score):");
                foreach (var c in seasonCrops)
                {
                    sb.AppendLine($"  * {c.Name}: Yield = {c.AvgYieldPerHa} tons/ha, Temp = {c.MinTemperature}C to {c.MaxTemperature}C, Optimal Soil = {c.OptimalSoilType}, Est. Profit = {c.ProfitabilityProxy:N0} MDL, Personal Score = {c.PersonalScoreProxy:N0}");
                }
            }
        }

        return sb.ToString();
    }

    private string BuildPrompt(string userMessage, string context, List<ChatMessageDto> history)
    {
        var sb = new StringBuilder();

        sb.AppendLine("System: You are AgriBot, a highly knowledgeable agricultural AI assistant strictly dedicated to farming in Moldova.");
        sb.AppendLine("System Instructions:");
        sb.AppendLine("1. You must answer the user's query comprehensively in a conversational, helpful, and natural tone.");
        sb.AppendLine("2. Base your agricultural advice heavily on the provided System Context Data.");
        sb.AppendLine("3. NEVER copy-paste or leak the raw System Context Data into your output. Instead, weave the facts (Yield, Temp, Soil, Profitability) naturally into sentences.");
        sb.AppendLine("4. NEVER output meta-commentary like 'Based on the data', 'Here is the matching data', or 'MATCHING SEASON DATA'. Just give the advice directly.");
        sb.AppendLine("5. Do NOT invent data if it's not present.");
        sb.AppendLine();
        
        sb.AppendLine("--- SYSTEM CONTEXT DATA START (DO NOT LEAK THIS DIRECTLY) ---");
        sb.AppendLine(context.Trim());
        sb.AppendLine("--- SYSTEM CONTEXT DATA END ---");
        sb.AppendLine();

        if (history.Any())
        {
            sb.AppendLine("--- PREVIOUS CHAT HISTORY START ---");
            foreach (var msg in history)
            {
                var sender = msg.Sender == "User" ? "User" : "AgriBot";
                sb.AppendLine($"{sender}: {msg.Message}");
            }
            sb.AppendLine("--- PREVIOUS CHAT HISTORY END ---");
            sb.AppendLine();
        }

        sb.AppendLine($"User: {userMessage}");
        sb.AppendLine("AgriBot:");

        return sb.ToString();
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

    private async Task SaveChatMessageAsync(Guid userId, string message, MessageSender sender)
    {
        try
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

            if (sender == MessageSender.User)
            {
                var messagePreview = message.Length > 100 
                    ? message.Substring(0, 97) + "..." 
                    : message;

                await _userHistoryService.AddHistoryAsync(
                    userId: userId,
                    actionType: "ChatMessage",
                    title: "Chat with AgriBot",
                    description: messagePreview,
                    relatedId: chatMessage.Id,
                    relatedType: "ChatMessage",
                    additionalData: null
                );
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving chat message for user {UserId}", userId);
        }
    }

    private static string NormalizeForSearch(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;

        value = value.Replace('?', '?').Replace('?', '?');

        var normalized = value.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(normalized.Length);

        foreach (var ch in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            sb.Append(char.ToLowerInvariant(ch));
        }

        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}

using AgriSense.API.DTOs.Chat;
using AgriSense.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AgriSense.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChatController : ControllerBase
{
    private readonly IOllamaService _ollamaService;
    private readonly ILogger<ChatController> _logger;

    public ChatController(IOllamaService ollamaService, ILogger<ChatController> logger)
    {
        _ollamaService = ollamaService;
        _logger = logger;
    }

    /// <summary>
    /// Send a message to the AI chatbot
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ChatResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ChatResponse>> SendMessage([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { error = "Message cannot be empty" });
        }

        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return Unauthorized(new { error = "Invalid user" });
        }

        var response = await _ollamaService.GenerateResponseAsync(request.Message, userId.Value);

        return Ok(new ChatResponse
        {
            Response = response,
            Timestamp = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Check if Ollama service is available
    /// </summary>
    [HttpGet("status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> CheckStatus()
    {
        var isAvailable = await _ollamaService.IsServiceAvailableAsync();
        
        return Ok(new
        {
            available = isAvailable,
            message = isAvailable 
                ? "Ollama service is running" 
                : "Ollama service is not available"
        });
    }

    /// <summary>
    /// Get chat history with pagination
    /// </summary>
    [HttpGet("history")]
    [ProducesResponseType(typeof(ChatHistoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ChatHistoryResponse>> GetHistory(
        [FromQuery] int pageNumber = 1, 
        [FromQuery] int pageSize = 50)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return Unauthorized(new { error = "Invalid user" });
        }

        if (pageSize > 100)
        {
            pageSize = 100; // Max 100 messages per page
        }

        var history = await _ollamaService.GetChatHistoryAsync(userId.Value, pageNumber, pageSize);
        return Ok(history);
    }

    /// <summary>
    /// Get recent N messages
    /// </summary>
    [HttpGet("recent")]
    [ProducesResponseType(typeof(List<ChatMessageDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<ChatMessageDto>>> GetRecentMessages([FromQuery] int count = 10)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return Unauthorized(new { error = "Invalid user" });
        }

        if (count > 50)
        {
            count = 50; // Max 50 recent messages
        }

        var messages = await _ollamaService.GetRecentMessagesAsync(userId.Value, count);
        return Ok(messages);
    }

    /// <summary>
    /// Get chat statistics for current user
    /// </summary>
    [HttpGet("statistics")]
    [ProducesResponseType(typeof(ChatStatisticsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ChatStatisticsResponse>> GetStatistics()
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return Unauthorized(new { error = "Invalid user" });
        }

        var statistics = await _ollamaService.GetChatStatisticsAsync(userId.Value);
        return Ok(statistics);
    }

    /// <summary>
    /// Clear chat history for current user
    /// </summary>
    [HttpDelete("history")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> ClearHistory()
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return Unauthorized(new { error = "Invalid user" });
        }

        var success = await _ollamaService.ClearChatHistoryAsync(userId.Value);
        
        if (success)
        {
            return Ok(new { message = "Chat history cleared successfully" });
        }

        return StatusCode(500, new { error = "Failed to clear chat history" });
    }

    private Guid? GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
        {
            return null;
        }
        return userId;
    }
}

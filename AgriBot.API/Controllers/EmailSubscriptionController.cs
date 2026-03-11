using AgriSense.API.DTOs.Email;
using AgriSense.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AgriSense.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmailSubscriptionController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public EmailSubscriptionController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("subscribe")]
        public async Task<ActionResult<SubscriptionResponseDto>> Subscribe()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized(new { message = "Invalid token" });

            var success = await _emailService.SubscribeUserAsync(userId);

            if (!success)
                return NotFound(new { message = "User not found" });

            return Ok(new SubscriptionResponseDto
            {
                IsSubscribed = true,
                Message = "You have been successfully subscribed to AgriBot notifications!"
            });
        }

        [HttpPost("unsubscribe")]
        public async Task<ActionResult<SubscriptionResponseDto>> Unsubscribe()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized(new { message = "Invalid token" });

            var success = await _emailService.UnsubscribeUserAsync(userId);

            if (!success)
                return NotFound(new { message = "User not found" });

            return Ok(new SubscriptionResponseDto
            {
                IsSubscribed = false,
                Message = "You have been unsubscribed from AgriBot notifications."
            });
        }

        [HttpGet("status")]
        public async Task<ActionResult<SubscriptionResponseDto>> GetStatus()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized(new { message = "Invalid token" });

            var isSubscribed = await _emailService.IsUserSubscribedAsync(userId);

            return Ok(new SubscriptionResponseDto
            {
                IsSubscribed = isSubscribed,
                Message = isSubscribed ? "You are subscribed to notifications" : "You are not subscribed to notifications"
            });
        }
    }
}

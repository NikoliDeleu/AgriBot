using AgriSense.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AgriSense.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly AgriSenseDbContext _context;

        public ProfileController(AgriSenseDbContext context)
        {
            _context = context;
        }

        public class UpdateProfileRequest
        {
            public string? TelegramHandle { get; set; }
            public bool IsSubscribedToNotifications { get; set; }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized(new { message = "Invalid token" });

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            
            if (user == null)
                return NotFound(new { message = "User not found" });

            user.TelegramHandle = request.TelegramHandle;
            user.IsSubscribedToNotifications = request.IsSubscribedToNotifications;

            // If user removes their handle, also clear the linked ChatId to stop messages to wrong chat
            if (string.IsNullOrWhiteSpace(request.TelegramHandle))
            {
                user.TelegramChatId = null;
            }

            await _context.SaveChangesAsync();

            return Ok(new 
            { 
                message = "Profile updated successfully.",
                telegramHandle = user.TelegramHandle,
                isSubscribedToNotifications = user.IsSubscribedToNotifications
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized(new { message = "Invalid token" });

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            
            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(new 
            { 
                email = user.Email,
                role = user.Role.ToString(),
                telegramHandle = user.TelegramHandle,
                isSubscribedToNotifications = user.IsSubscribedToNotifications,
                hasLinkedTelegram = !string.IsNullOrEmpty(user.TelegramChatId)
            });
        }
    }
}

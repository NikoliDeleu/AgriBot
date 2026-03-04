using AgriSense.API.DTOs.UserHistory;
using AgriSense.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AgriSense.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserHistoryController : ControllerBase
    {
        private readonly IUserHistoryService _userHistoryService;

        public UserHistoryController(IUserHistoryService userHistoryService)
        {
            _userHistoryService = userHistoryService;
        }

        [HttpGet("me")]
        public async Task<ActionResult<UserHistoryResponseDto>> GetMyHistory([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                    return Unauthorized(new { message = "Invalid or missing user identifier in token" });

                if (pageNumber < 1)
                    return BadRequest(new { message = "PageNumber must be at least 1" });

                if (pageSize < 1 || pageSize > 100)
                    return BadRequest(new { message = "PageSize must be between 1 and 100" });

                var history = await _userHistoryService.GetUserHistoryAsync(userId, pageNumber, pageSize);
                return Ok(history);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred while retrieving user history", error = ex.Message });
            }
        }

        [HttpGet("me/info")]
        public ActionResult GetCurrentUserInfo()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var emailClaim = User.FindFirst(ClaimTypes.Email)?.Value;
                var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;

                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                    return Unauthorized(new { message = "Invalid or missing user identifier in token" });

                return Ok(new
                {
                    userId = userId,
                    email = emailClaim,
                    role = roleClaim
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred while retrieving user info", error = ex.Message });
            }
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<UserHistoryResponseDto>> GetUserHistory(Guid userId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                if (userId == Guid.Empty)
                    return BadRequest(new { message = "UserId cannot be empty" });

                if (pageNumber < 1)
                    return BadRequest(new { message = "PageNumber must be at least 1" });

                if (pageSize < 1 || pageSize > 100)
                    return BadRequest(new { message = "PageSize must be between 1 and 100" });

                var history = await _userHistoryService.GetUserHistoryAsync(userId, pageNumber, pageSize);
                return Ok(history);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred while retrieving user history", error = ex.Message });
            }
        }
    }
}

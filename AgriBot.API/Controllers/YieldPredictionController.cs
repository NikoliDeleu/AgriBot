using AgriSense.API.DTOs.YieldPrediction;
using AgriSense.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AgriSense.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class YieldPredictionController : ControllerBase
    {
        private readonly IYieldPredictionService _yieldPredictionService;

        public YieldPredictionController(IYieldPredictionService yieldPredictionService)
        {
            _yieldPredictionService = yieldPredictionService;
        }

        [HttpPost("predict")]
        public async Task<ActionResult<YieldPredictionResponseDto>> CreatePrediction([FromBody] CreateYieldPredictionRequestDto request)
        {
            try
            {
          
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                    return Unauthorized(new { message = "Invalid or missing user identifier in token" });

                request.UserId = userId;

                if (request.CropId <= 0)
                    return BadRequest(new { message = "CropId must be a positive integer" });

                if (request.LocalityId <= 0)
                    return BadRequest(new { message = "LocalityId must be a positive integer" });

                if (request.SeasonId < 0 || request.SeasonId > 3)
                    return BadRequest(new { message = "SeasonId must be between 0 and 3 (0-Winter, 1-Spring, 2-Summer, 3-Autumn)" });

                if (request.SoilTypeId < 1 || request.SoilTypeId > 4)
                    return BadRequest(new { message = "SoilTypeId must be between 1 and 4 (1-Chernozem, 2-Sandy, 3-Clay, 4-Loamy)" });

                if (request.SeededAreaHectares <= 0)
                    return BadRequest(new { message = "SeededAreaHectares must be greater than 0" });

                var prediction = await _yieldPredictionService.CreateYieldPredictionAsync(request);
                return CreatedAtAction(nameof(CreatePrediction), new { id = prediction.Id }, prediction);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "An error occurred while creating yield prediction", error = ex.Message });
            }
        }
    }
}

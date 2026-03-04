using AgriSense.API.DTOs.CropRecommendation;
using AgriSense.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AgriSense.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CropRecommendationController : ControllerBase
    {
        private readonly ICropRecommendationService _cropRecommendationService;

        public CropRecommendationController(ICropRecommendationService cropRecommendationService)
        {
            _cropRecommendationService = cropRecommendationService;
        }

        /// <summary>
        /// Get crop recommendations based on locality, season, soil type, seeded area, budget, and purpose
        /// </summary>
        /// <param name="request">Recommendation request with purpose, locality, season, soil type, area, and optional budget</param>
        /// <returns>List of crops with their profitability and personal scores</returns>
        [HttpPost("recommend")]
        public async Task<ActionResult<IEnumerable<CropRecommendationResponseDto>>> GetRecommendations([FromBody] CropRecommendationRequestDto request)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                    return Unauthorized(new { message = "Invalid or missing user identifier in token" });

                request.UserId = userId;

                // Validate input
                if (string.IsNullOrWhiteSpace(request.Purpose) || 
                    (request.Purpose != "personal" && request.Purpose != "profit"))
                {
                    return BadRequest(new { message = "Purpose must be either 'personal' or 'profit'" });
                }

                if (request.LocalityId <= 0)
                {
                    return BadRequest(new { message = "LocalityId must be a positive integer" });
                }

                if (request.SeasonId < 0 || request.SeasonId > 3)
                {
                    return BadRequest(new { message = "SeasonId must be between 0 and 3 (0-Winter, 1-Spring, 2-Summer, 3-Autumn)" });
                }

                if (request.SoilTypeId < 1 || request.SoilTypeId > 4)
                {
                    return BadRequest(new { message = "SoilTypeId must be between 1 and 4 (1-Chernozem, 2-Sandy, 3-Clay, 4-Loamy)" });
                }

                if (request.SeededAreaHectares <= 0)
                {
                    return BadRequest(new { message = "SeededAreaHectares must be greater than 0" });
                }

                if (request.BudgetMdl.HasValue && request.BudgetMdl <= 0)
                {
                    return BadRequest(new { message = "BudgetMdl must be greater than 0 if provided" });
                }

                var recommendations = await _cropRecommendationService.GetCropRecommendationsAsync(request);
                return Ok(recommendations);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "An error occurred while processing the request", error = ex.Message });
            }
        }

        /// <summary>
        /// Get categorized crop recommendations based on locality, season, soil type, seeded area, budget, and purpose
        /// </summary>
        /// <param name="request">Recommendation request with purpose, locality, season, soil type, area, and optional budget</param>
        /// <returns>Categories of crops with their respective recommendations</returns>
        [HttpPost("recommend-categorized")]
        public async Task<ActionResult<RecommendationCategory>> GetCategorizedRecommendations([FromBody] CropRecommendationRequestDto request)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                
                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out Guid userId))
                    return Unauthorized(new { message = "Invalid or missing user identifier in token" });

                request.UserId = userId;

                // Validate input
                if (string.IsNullOrWhiteSpace(request.Purpose) || 
                    (request.Purpose != "personal" && request.Purpose != "profit"))
                {
                    return BadRequest(new { message = "Purpose must be either 'personal' or 'profit'" });
                }

                if (request.LocalityId <= 0)
                {
                    return BadRequest(new { message = "LocalityId must be a positive integer" });
                }

                if (request.SeasonId < 0 || request.SeasonId > 3)
                {
                    return BadRequest(new { message = "SeasonId must be between 0 and 3 (0-Winter, 1-Spring, 2-Summer, 3-Autumn)" });
                }

                if (request.SoilTypeId < 1 || request.SoilTypeId > 4)
                {
                    return BadRequest(new { message = "SoilTypeId must be between 1 and 4 (1-Chernozem, 2-Sandy, 3-Clay, 4-Loamy)" });
                }

                if (request.SeededAreaHectares <= 0)
                {
                    return BadRequest(new { message = "SeededAreaHectares must be greater than 0" });
                }

                if (request.BudgetMdl.HasValue && request.BudgetMdl <= 0)
                {
                    return BadRequest(new { message = "BudgetMdl must be greater than 0 if provided" });
                }

                var recommendations = await _cropRecommendationService.GetCategorizedRecommendationsAsync(request);
                return Ok(recommendations);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "An error occurred while processing the request", error = ex.Message });
            }
        }
    }
}

using AgriSense.API.DTOs.Auth;
using AgriSense.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgriSense.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;

        public RegistrationController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<RegisterResponseDto>> Register([FromBody] RegisterRequestDto request)
        {
            try
            {
                var (success, message, token) = await _registrationService.RegisterAsync(request);

                if (!success)
                    return BadRequest(new RegisterResponseDto
                    {
                        Success = false,
                        Message = message,
                        Token = null
                    });

                return Ok(new RegisterResponseDto
                {
                    Success = true,
                    Message = message,
                    Token = token
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new RegisterResponseDto
                {
                    Success = false,
                    Message = $"An error occurred during registration: {ex.Message}",
                    Token = null
                });
            }
        }
    }
}

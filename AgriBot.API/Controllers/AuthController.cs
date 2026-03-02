using AgriSense.API.DTOs.Auth;
using AgriSense.API.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgriSense.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginDto loginDto)
        {
            var token = await _authService.LoginAsync(loginDto.Email, loginDto.Password);

            if (token == null)
                return Unauthorized(new { message = "Invalid email or password" });

            return Ok(new LoginResponseDto
            {
                Token = token,
                Email = loginDto.Email,
                Role = "Admin"
            });
        }
    }
}

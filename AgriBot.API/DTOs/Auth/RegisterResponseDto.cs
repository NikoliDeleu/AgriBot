namespace AgriSense.API.DTOs.Auth
{
    public class RegisterResponseDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Token { get; set; }
    }
}

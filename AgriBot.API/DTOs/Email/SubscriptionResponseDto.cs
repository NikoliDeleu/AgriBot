namespace AgriSense.API.DTOs.Email
{
    public class SubscriptionResponseDto
    {
        public bool IsSubscribed { get; set; }
        public string Message { get; set; } = null!;
    }
}

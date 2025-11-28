namespace ShefaafECommerce.Application.DTOs.Auth
{

    public class AuthResponseDto
    {
        public Guid UserId { get; set; }
        public string ?Email { get; set; }
        public string ?FirstName { get; set; }
        public string ?LastName { get; set; }
        public string ?Role { get; set; }
        public string ?AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}

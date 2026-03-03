namespace BankApp.DTOs
{
    public class RefreshTokenRequestDto
    {
        public string? RefreshToken { get; set; }
    }

    public class RefreshTokenResponseDto
    {
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
    }
}
public class TokenResponse
{
    public string Token { get; set; } = string.Empty; // Access Token (Short-lived)
    public string RefreshToken { get; set; } = string.Empty; // Refresh Token (Long-lived)
    public DateTime ExpiresAt { get; set; }
}

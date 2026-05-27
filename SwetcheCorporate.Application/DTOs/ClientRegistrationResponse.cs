namespace SwetcheCorporate.Application.DTOs;

public class ClientRegistrationResponse
{
    public string AppId { get; set; } = string.Empty;
    public string AppKey { get; set; } = string.Empty; // Plaintext shown ONLY ONCE
    public string Message { get; set; } = "Please store this AppKey securely. It will not be shown again.";
}
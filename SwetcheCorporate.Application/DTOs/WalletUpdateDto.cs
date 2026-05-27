namespace SwetcheCorporate.Application.DTOs;

public class WalletUpdateDto
{
    public string TransactionReference { get; set; } // Your internal reference
    public string ExternalProviderReference { get; set; } // Kredi's reference
    public string ActionStatus { get; set; } // e.g., "SUCCESS", "FAILED", "REVERSED"
    public string Narration { get; set; }
}

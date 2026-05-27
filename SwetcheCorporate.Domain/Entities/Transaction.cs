namespace SwetcheCorporate.Domain.Entities;

public class Transaction
{
    public long Id { get; set; }
    public string TransactionReference { get; set; } = string.Empty;
    public string? SourceAccountName { get; set; } = string.Empty;
    public string? SourceAccountNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal Fee { get; set; }
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "NGN";
    public string TransactionType { get; set; }
    public string Status { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string SenderBank { get; set; } = string.Empty;
    public string DestinationAccountNumber { get; set; } = string.Empty;
    public string ExternalSyncStatus { get; set; } = "Pending";
    public string ExternalReference { get; set; } = string.Empty;
    public string? BeneficiaryName { get; set; }
    public string? BeneficiaryBank { get; set; }
    public string Narration { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

namespace SwetcheCorporate.Domain.Entities;

public class WalletAccounts
{
    public long Id { get; set; }
    public required string SwetcheID { get; set; }
    public required string CustomerId { get; set; }
    public required string CustomerName { get; set; }
    public required string AccountNumber { get; set; }
    public required string AccountReference { get; set; }
    public required string BankName { get; set; }
    public required string? BankCode { get; set; }
    public required string? RoutingCode { get; set; }
    public required string? SwiftCode { get; set; }
    public required string Currency { get; set; }
    public required string Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public string? StatusUpdatedBy { get; set; }
    public DateTime? StatusUpdatedAt { get; set; }
    public string? Remarks { get; set; }
}

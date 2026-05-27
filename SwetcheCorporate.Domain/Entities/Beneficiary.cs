namespace SwetcheCorporate.Domain.Entities;

public class Beneficiary
{
    public long Id { get; set; }
    public required string CustomerId { get; set; } // The owner of the list
    public required string BeneficiaryAlias { get; set; } // User-friendly name for the beneficiary
    public required string BeneficiaryType { get; set; }
    public required string Address { get; set; }
    public required string City { get; set; }
    public required string Country { get; set; }
    public required string Email { get; set; }
    public required string PhoneNumber { get; set; }
    public required string DialCode { get; set; }
    public required string AccountNumber { get; set; }
    public required string AccountName { get; set; }
    public required string? Iban { get; set; }
    public required string? RoutingCode { get; set; }
    public required string? SwiftCode { get; set; }
    public required string? ABACode { get; set; }
    public required string BankCode { get; set; }
    public required string BankName { get; set; }
    public required string CurrencyCode { get; set; }
    public required string? TaxId { get; set; }
    public required string? ExternalId { get; set; }
    public required string? IntermediaryBank { get; set; }
    public required string? IntermediarySWIFTCode { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
}

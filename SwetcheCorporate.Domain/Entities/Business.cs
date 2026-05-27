using System.ComponentModel.DataAnnotations;

namespace SwetcheCorporate.Domain.Entities;

public class Business
{
    [Key]
    public Guid Id { get; set; }
    public string SwetcheID { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public required string EntityType { get; set; }
    public required string Activity { get; set; }
    public required string Address { get; set; }
    public required string State { get; set; }
    public required string Lga { get; set; }
    public required string City { get; set; }
    public required string IncorporationDate { get; set; }
    public required string PostalCode { get; set; }
    public required string LegalBusinessName { get; set; }
    public required string LegalAddress { get; set; }
    public required string LegalCity { get; set; }
    public required string LegalState { get; set; }
    public required string LegalCountry { get; set; }
    public required int KYBStage { get; set; }
    public required string KYBStatus { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? VirtualAccountNumber { get; set; }
    public string? VirtualAccountBank { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? Status { get; set; } = "ACTIVE";
    public Users? User { get; set; }
}

/// <summary>
/// Helper constants to avoid magic strings throughout the application.
/// </summary>
public static class OnboardingStatuses
{
    public const string PendingKYC = "PendingKYC";
    public const string PendingKYB = "PendingKYB";
    public const string UnderReview = "UNDERREVIEW";
    public const string Approved = "APPROVED";
    public const string Rejected = "REJECTED";
}

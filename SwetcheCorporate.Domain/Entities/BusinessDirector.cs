namespace SwetcheCorporate.Domain.Entities;

public class BusinessStakeholders
{
    public Guid Id { get; set; }
    public string SwetcheID { get; set; } = string.Empty;
    public string BusinessID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string BVN { get; set; } = string.Empty;
    public string NIN { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string IDType { get; set; } = string.Empty;
    public string IDFilePath { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public decimal SharePercentage { get; set; }
    public bool IsSignatory { get; set; } = false;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Address { get; set; } = string.Empty;
    public string? ShareholderType { get; set; } = string.Empty;
    public bool IsIdentityVerified { get; set; } = false;

    public string? Nationality { get; set; } = string.Empty;
    public string? CountryOfResidence { get; set; } = string.Empty;
    public string? State { get; set; } = string.Empty;
    public string? City { get; set; } = string.Empty;
    public string? ZipCode { get; set; } = string.Empty;
    public string ProofofAddress { get; set; } = string.Empty;
    public string? IncorporationOfCountry { get; set; } = string.Empty;
    public string? RegNumber { get; set; } = string.Empty;
    public string? IncoprationDate { get; set; } = string.Empty;
    public string? IncoprationDocs { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

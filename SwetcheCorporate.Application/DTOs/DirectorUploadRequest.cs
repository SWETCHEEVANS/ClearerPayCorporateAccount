using System.ComponentModel.DataAnnotations;

namespace SwetcheCorporate.Application.DTOs;

public class DirectorUploadRequest
{
    public string SwetcheID { get; set; } = string.Empty;
    public required string RegistrationNumber { get; set; }

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(11)]
    public string BVN { get; set; } = string.Empty;

    [Required]
    [StringLength(11)]
    public string NIN { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string IDType { get; set; } = string.Empty;
    public string IDFilePath { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public decimal SharePercentage { get; set; }
    public bool IsSignatory { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string ResidentialAddress { get; set; } = string.Empty;
    public string? ShareholderType { get; set; } = string.Empty;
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
    public int KYBStage { get; set; }
}

public class UpdateBusinessRequestDto
{
    public string BusinessId { get; set; }
    public string? BusinessName { get; set; }
    public string? RegistrationNumber { get; set; }
    public string? EntityType { get; set; }
    public string? Activity { get; set; }
    public string? Address { get; set; }
    public string? State { get; set; }
    public string? City { get; set; }
    public string? Lga { get; set; }
    public string? RequireRegulatoryApproval { get; set; }
    public string? SourceOfFunds { get; set; }
    public int KYBStage { get; set; }
    public string? KYBStatus { get; set; }
    public DateTime? DateOfIncorporation { get; set; }
    public LegalIdentity LegalIdentity { get; set; }
}

public class UpdateBusinessStakeholderDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Designation { get; set; } = string.Empty;
    public decimal SharePercentage { get; set; }
    public bool IsSignatory { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? ShareholderType { get; set; }
    public string? Nationality { get; set; }
    public string? CountryOfResidence { get; set; }
    public string? State { get; set; }
    public string? City { get; set; }
    public string? ZipCode { get; set; }
    public string ProofofAddress { get; set; } = string.Empty;
    public string? IncorporationOfCountry { get; set; }
    public string? RegNumber { get; set; }
    public string? IncoprationDate { get; set; }
    public string? IncoprationDocs { get; set; }
}

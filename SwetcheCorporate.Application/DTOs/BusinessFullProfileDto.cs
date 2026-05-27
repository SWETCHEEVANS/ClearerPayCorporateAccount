using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Application.DTOs;

public class BusinessFullProfileDto
{
    public BusinessDetailDto Businessinfo { get; set; }
    public UserProfileResponseDto Ownerinfo { get; set; }
    public WalletDetailDto? Wallet { get; set; }
    public List<KybDocumentDto> Documents { get; set; } = new();
    public List<BusinessStakeholders> Directors { get; set; } = new();
}

public record DirectorDetailDto(
    Guid Id,
    string FullName,
    string Designation,
    string Email,
    string IDType,
    string IDFilePath,
    bool IsSignatory,
    decimal SharePercentage
);

public record BusinessDetailDto(
    Guid Id,
    string Name,
    string RegNumber,
    string Status,
    string Address,
    string City,
    string Lga,
    string State,
    string EntityType,
    string Activity,
    string DateOfIncorporation,
    LegalIdentity LegalIdentity,
    int KYBStage,
    string KYBStatus,
    DateTime CreatedAt
);

public record UserProfileResponseDto(
    string Fristname,
    string Lastname,
    string Email,
    string Phone,
    string SwetcheID,
    string Othername,
    string Gender,
    string BVN,
    string NIN
);

public record WalletDetailDto(
    string AccountNumber,
    string BankName,
    decimal Balance,
    string CustomerId,
    string VustomerName,
    string Currency
);

public record KybDocumentDto(
    string DocumentType,
    string FileName,
    string StoragePath,
    DateTime UploadedAt
);

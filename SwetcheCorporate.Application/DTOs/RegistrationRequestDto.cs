namespace SwetcheCorporate.Application.DTOs;

public class RegistrationRequestDto
{
    // User Personal Info
    public UserDetailDto BusinessOwnerInfo { get; set; }

    // Business Info
    public BusinessInfo businessInfo { get; set; }
    public LegalIdentity LegalIdentity { get; set; }
}

public class BusinessInfo
{
    public required string BusinessName { get; set; } = string.Empty;
    public required string RegistrationNumber { get; set; } = string.Empty;
    public required string EntityType { get; set; }
    public required string Activity { get; set; }
    public required string Address { get; set; }
    public required string State { get; set; }
    public required string Lga { get; set; }
    public required string City { get; set; }
    public required string PostalCode { get; set; }
    public required string DateOfIncorporation { get; set; }
    public required int KybStage { get; set; } = 1;
}

public class UserDetailDto
{
    public required string Firstname { get; set; } = string.Empty;
    public required string Othernames { get; set; } = string.Empty;
    public required string Lastname { get; set; } = string.Empty;
    public required string Email { get; set; } = string.Empty;
    public required string Password { get; set; } = string.Empty;
    public required string PhoneNumber { get; set; } = string.Empty;
     public required string Gender { get; set; } = string.Empty;
    public required string BVN { get; set; } = string.Empty;
    public required string NIN { get; set; } = string.Empty;
    public required string Role { get; set; } = string.Empty;
}

public class LegalIdentity
{
    public required string BusinessName { get; set; }
    public required string Address { get; set; }
    public required string City { get; set; }
    public required string State { get; set; }
    public required string Country { get; set; }
}

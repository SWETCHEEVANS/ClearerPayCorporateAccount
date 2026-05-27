namespace SwetcheCorporate.Application.DTOs;

public class AddBusinessRequestDto
{
    public string SwetcheID { get; set; }
    public string BusinessName { get; set; }
    public string RegistrationNumber { get; set; }
    public string type_of_entity { get; set; }
    public string activity { get; set; }
    public string address { get; set; }
    public string state { get; set; }
    public string lga { get; set; }
    public string city { get; set; }
    public int KYBStage { get; set; }
    public required string date_of_incorporation { get; set; }
    public required string postalCode { get; set; }
    public LegalIdentity LegalIdentity { get; set; }
}

public record BusinessSummaryDto(
    Guid Id,
    string Name,
    string RegistrationNumber,
    string Status,
    string? VirtualAccountNumber
);

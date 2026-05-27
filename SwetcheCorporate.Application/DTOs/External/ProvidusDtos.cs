namespace SwetcheCorporate.Application.DTOs.External;

public class VirtualAccountRequest
{
    public string AccountName { get; set; } = string.Empty; // Usually the Business Name
    public string Bvn { get; set; } = string.Empty; // Required for individual/SME tracking
    public string Email { get; set; } = string.Empty;
}

public class VirtualAccountResponse
{
    public bool RequestStatus { get; set; }
    public string? ResponseMessage { get; set; }
    public string? AccountNumber { get; set; }
    public string? AccountName { get; set; }
    public string BankName { get; set; } = "Providus Bank";
}
namespace SwetcheCorporate.Application.DTOs;

public class BusinessApprovalResponseDto
{
    public string ResponseCode { get; set; } = "00";
    public string ResponseMessage { get; set; } = "Successful";
    public string AccountNumber { get; set; } = string.Empty;
    public string Bank { get; set; } = "Kredi Bank";
}

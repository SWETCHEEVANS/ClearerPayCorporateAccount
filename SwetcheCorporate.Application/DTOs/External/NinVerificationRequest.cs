namespace SwetcheCorporate.Application.DTOs.External;

public class NinVerificationRequest
{
    public string Nin { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

public class NinVerificationResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? VerificationReference { get; set; }
}

public class BusinessVerificationRequest
{
    public string RcNumber { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
}

public class BusinessVerificationResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string? RegistrationDate { get; set; }
    public string? Address { get; set; }
}
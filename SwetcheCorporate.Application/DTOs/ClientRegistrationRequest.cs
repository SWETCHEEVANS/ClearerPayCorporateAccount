namespace SwetcheCorporate.Application.DTOs;

public class ClientRegistrationRequest
{
    public string AppName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class ClientValidationRequest
{
    public string AppId { get; set; } = string.Empty;
    public string AppKey { get; set; } = string.Empty;
}

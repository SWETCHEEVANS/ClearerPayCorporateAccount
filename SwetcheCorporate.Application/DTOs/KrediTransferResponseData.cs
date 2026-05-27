namespace SwetcheCorporate.Application.DTOs;

public class KrediTransferResponseData
{
    public int Code { get; set; }
    public string TransactionId { get; set; } = string.Empty;
    public string TransactionRef { get; set; } = string.Empty;
    public string SessionId { get; set; } = string.Empty;
    public string YourReference { get; set; } = string.Empty;
    public string ResponseStatus { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class KrediApiResponse<T>
{
    public int Status { get; set; }
    public bool IsSuccessful { get; set; }
    public string Message { get; set; } = string.Empty;
    public T Data { get; set; }
}

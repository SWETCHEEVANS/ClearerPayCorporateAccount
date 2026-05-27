namespace SwetcheCorporate.Application.DTOs;

public class ErrorResponse
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Detail { get; set; } // Only show detail in Development mode
    public string TraceId { get; set; } = string.Empty;
}

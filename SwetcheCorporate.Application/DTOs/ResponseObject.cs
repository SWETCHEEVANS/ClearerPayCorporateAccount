namespace SwetcheCorporate.Application.DTOs;

public class ServiceResponse<T>
{
    public int Code { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }
    public bool IsSuccess => Code == 200;
}
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.API.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger, IHostEnvironment env)
    {
        _logger = logger;
        _env = env;
    }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(
            context.Exception,
            "An unhandled exception occurred: {Message}",
            context.Exception.Message
        );

        var response = new ErrorResponse
        {
            StatusCode = (int)HttpStatusCode.InternalServerError,
            Message = "An unexpected error occurred on the Swetche Platform.",
            TraceId = context.HttpContext.TraceIdentifier,
        };

        // If we are in Development, provide the actual error message for Evans to debug
        if (_env.IsDevelopment())
        {
            response.Detail = context.Exception.StackTrace;
            response.Message = context.Exception.Message;
        }

        context.Result = new ObjectResult(response)
        {
            StatusCode = (int)HttpStatusCode.InternalServerError,
        };

        context.ExceptionHandled = true;
    }
}

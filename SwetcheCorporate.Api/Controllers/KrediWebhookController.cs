using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class KrediWebhookController : ControllerBase
{
    private readonly ITransactionService _transactionService;
    private readonly ILogger<KrediWebhookController> _logger;

    public KrediWebhookController(
        ITransactionService transactionService,
        ILogger<KrediWebhookController> logger
    )
    {
        _transactionService = transactionService;
        _logger = logger;
    }

    /// <summary>
    /// Processes incoming pay-in notifications from Kredi
    /// </summary>
    [HttpPost("payin")]
    public async Task<ActionResult<ServiceResponse<bool>>> ProcessPayin(
        [FromBody] KrediWebhookRequest request
    )
    {
        // 1. Log the incoming Request Body as JSON
        var requestJson = JsonSerializer.Serialize(request);
        _logger.LogInformation("Kredi Webhook Received. Payload: {Payload}", requestJson);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invalid Webhook Model State for Request: {Payload}", requestJson);
            return BadRequest(ModelState);
        }

        try
        {
            // 2. Execute Business Logic
            var result = await _transactionService.ProcessPayInWebhookAsync(request);

            // 3. Log the Resulting Response
            var resultJson = JsonSerializer.Serialize(result);
            _logger.LogInformation("Kredi Webhook Processed. Response: {Response}", resultJson);

            // 4. Return appropriate status codes
            return result.Code switch
            {
                200 => Ok(result),
                202 => Accepted(result),
                _ => BadRequest(result),
            };
        }
        catch (Exception ex)
        {
            // 5. Log critical failures
            _logger.LogError(
                ex,
                "Critical Error processing Kredi Webhook for Reference: {Ref}",
                request.Data.Reference
            );
            return StatusCode(
                500,
                new ServiceResponse<bool> { Code = 500, Message = "Internal Server Error" }
            );
        }
    }
}

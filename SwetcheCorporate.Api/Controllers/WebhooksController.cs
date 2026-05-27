using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.External;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WebhooksController : ControllerBase
    {
        private readonly IKorapayService _korapayService;
        private readonly ICorporateAccountService _acctservice;
        private readonly ILogger<WebhooksController> _logger;
        private readonly IConfiguration _configuration;

        public WebhooksController(
            IKorapayService korapayService,
            ILogger<WebhooksController> logger,
            IConfiguration configuration,
            ICorporateAccountService acctservice
        )
        {
            _korapayService = korapayService;
            _logger = logger;
            _configuration = configuration;
            _acctservice = acctservice;
        }

        [HttpPost("korapay-webhook")]
        public async Task<IActionResult> HandleWebhook()
        {
            // 1. Capture the Signature Header
            if (!Request.Headers.TryGetValue("x-signature", out var signature))
            {
                _logger.LogWarning("Webhook received without signature header.");
                return Unauthorized();
            }

            // 2. Read the Raw Body
            string requestBody;
            using (var reader = new StreamReader(Request.Body))
            {
                requestBody = await reader.ReadToEndAsync();
            }

            // 3. Verify Signature
            if (!_korapayService.IsValidWebhookSignature(signature, requestBody))
            {
                _logger.LogWarning(
                    "INVALID Webhook Signature detected from {IP}",
                    Request.HttpContext.Connection.RemoteIpAddress
                );
                return Unauthorized();
            }

            // 4. If valid, Proceed to Process
            var payload = JsonSerializer.Deserialize<KrediWebhookPayload>(
                requestBody,
                _jsonOptions
            );
            var result = await _acctservice.ProcessWebhookUpdateAsync(payload);

            return result.Code == 200 ? Ok() : StatusCode(result.Code);
        }

        [HttpPost("tazapay")]
        public async Task<IActionResult> HandleTazapayWebhook()
        {
            // 1. Get the signature from headers
            if (!Request.Headers.TryGetValue("signature", out var providedSignature))
                return BadRequest("Missing signature");

            // 2. Read the raw body (critical for signature accuracy)
            using var reader = new StreamReader(Request.Body);
            var rawPayload = await reader.ReadToEndAsync();

            // 3. Parse the body to get event_id and timestamp
            var jsonDoc = JsonDocument.Parse(rawPayload);
            string eventId = jsonDoc.RootElement.GetProperty("id").GetString();
            string timestamp = jsonDoc.RootElement.GetProperty("created_at").GetString();

            // 4. Verify Timestamp (Anti-Replay)
            var createdAt = DateTime.Parse(
                timestamp,
                null,
                System.Globalization.DateTimeStyles.RoundtripKind
            );
            if (DateTime.UtcNow - createdAt.ToUniversalTime() > TimeSpan.FromMinutes(10))
                return BadRequest("Webhook expired (Replay Attack detected)");

            // 5. Generate HMAC-SHA256
            string secretToken = _configuration["Tazapay:ApiSecret"];
            string combinedData = $"{eventId}{rawPayload}{timestamp}";

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretToken));
            var hashBytes = hmac.ComputeHash(Encoding.UTF8.GetBytes(combinedData));
            string generatedSignature = Convert.ToBase64String(hashBytes);

            // 6. Compare
            if (generatedSignature != providedSignature)
                return Unauthorized("Invalid signature");

            // Logic for processing the webhook goes here...
            return Ok();
        }

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        };
    }
}

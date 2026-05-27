using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Infrastructure.Data; // Update to match your actual DbContext namespace

namespace SwetcheCorporate.Api.Controllers
{
    [ApiController]
    [Route("api/v1/webhooks/sumsub")]
    public class SumsubWebhookController : ControllerBase
    {
        private readonly ISwetchDbContext _context; // Replace with your actual DbContext name
        private readonly ILogger<SumsubWebhookController> _logger;
        private readonly string _secretKey;

        public SumsubWebhookController(
            ISwetchDbContext context,
            IConfiguration config,
            ILogger<SumsubWebhookController> logger
        )
        {
            _context = context;
            _logger = logger;
            _secretKey = config["SumsubSettings:SecretKey"]!;
        }

        [HttpPost]
        public async Task<IActionResult> HandleWebhook()
        {
            _logger.LogInformation(
                "Incoming webhook event captured from Sumsub gateway notification system."
            );

            // 1. Extract the verification digest signature header
            if (!Request.Headers.TryGetValue("X-Payload-Digest", out var clientDigest))
            {
                _logger.LogWarning(
                    "Webhook request rejected: Missing security 'X-Payload-Digest' validation header."
                );
                return Unauthorized("Missing cryptographic verification token.");
            }

            // 2. Read the raw request body as string for explicit signature recalculation
            using var reader = new StreamReader(Request.Body, Encoding.UTF8);
            var rawRequestBody = await reader.ReadToEndAsync();

            // 3. Verify the signature payload matches your local Secret Key
            if (!VerifySumsubDigest(rawRequestBody, clientDigest.ToString()))
            {
                _logger.LogCritical(
                    "SECURITY ALERT: Invalid payload digest signature matching caught on Sumsub webhook incoming data!"
                );
                return Unauthorized("Cryptographic handshake evaluation mismatch.");
            }

            try
            {
                // 4. Deserialize the confirmed authentic payload body
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var payload = JsonSerializer.Deserialize<SumsubWebhookPayload>(
                    rawRequestBody,
                    options
                );

                if (payload == null)
                    return BadRequest("Unable to evaluate payload context structural objects.");

                _logger.LogInformation(
                    "Processing validated webhook event action type: '{Type}' for External User Id: {ExternalUserId}",
                    payload.Type,
                    payload.ExternalUserId
                );

                // We only care about applicant status reviews completion
                if (payload.Type == "applicantReviewed")
                {
                    if (!Guid.TryParse(payload.ExternalUserId, out var stakeholderGuid))
                    {
                        _logger.LogError(
                            "Parsing failure: Received malformed stakeholder Guid parameter conversion state format: {Id}",
                            payload.ExternalUserId
                        );
                        return BadRequest(
                            "Invalid identity identifier data mapping conversion constraint."
                        );
                    }

                    // Look up the BusinessStakeholder record matching the entity Guid identifier
                    // Note: Referencing table mapping naming conventions assigned previously
                    var stakeholder = await _context.BusinessDirector.FirstOrDefaultAsync(s =>
                        s.Id == stakeholderGuid
                    );

                    if (stakeholder == null)
                    {
                        _logger.LogWarning(
                            "Record mapping synchronization drop: Stakeholder identity {Id} not found in database.",
                            stakeholderGuid
                        );
                        return NotFound("Target data context entity link drop.");
                    }

                    // Check Sumsub verdict decision matrix parameters ("GREEN" = Passed, "RED" = Failed)
                    if (payload.ReviewResult?.ReviewAnswer == "GREEN")
                    {
                        _logger.LogInformation(
                            "Biometric Liveness matches pass criteria! Elevating identity verification state for Stakeholder: {Id}",
                            stakeholderGuid
                        );

                        stakeholder.IsIdentityVerified = true;
                        _context.BusinessDirector.Update(stakeholder);
                        await _context.SaveChangesAsync();

                        _logger.LogInformation(
                            "Stakeholder data mapping persistence complete. IsIdentityVerified marked TRUE for: {Id}",
                            stakeholderGuid
                        );
                    }
                    else
                    {
                        _logger.LogWarning(
                            "Biometric verification failure received for Stakeholder: {Id}. Reason: {Comment}",
                            stakeholderGuid,
                            payload.ReviewResult?.ModerationComment
                        );

                        stakeholder.IsIdentityVerified = false; // explicitly confirm drop flags state
                        _context.BusinessDirector.Update(stakeholder);
                        await _context.SaveChangesAsync();
                    }
                }

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Fatal application crash caught during internal orchestration evaluation parsing within Sumsub webhook."
                );
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "Error logging processed events workflows tracking metrics."
                );
            }
        }

        private bool VerifySumsubDigest(string payload, string clientDigest)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(_secretKey);
            byte[] messageBytes = Encoding.UTF8.GetBytes(payload);

            using var hmac = new HMACSHA256(keyBytes);
            byte[] hashBytes = hmac.ComputeHash(messageBytes);
            var computedSignature = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

            return string.Equals(
                computedSignature,
                clientDigest,
                StringComparison.OrdinalIgnoreCase
            );
        }
    }
}

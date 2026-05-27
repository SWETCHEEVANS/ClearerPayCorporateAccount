using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Infrastructure.Services;

namespace SwetcheCorporate.Api.Controllers
{
    [ApiController]
    [Route("api/v1/verification")]
    public class VerificationController : ControllerBase
    {
        private readonly ISumsubService _sumsubService;
        private readonly IConfiguration _config;

        public VerificationController(ISumsubService sumsubService, IConfiguration config)
        {
            _sumsubService = sumsubService;
            _config = config;
        }

        [HttpPost("sdk-token/{stakeholderId:guid}")]
        public async Task<IActionResult> GetSumsubToken(Guid stakeholderId)
        {
            var levelName = _config["SumsubSettings:LevelName"] ?? "liveness-kyc-level";

            // Passing the stakeholder Guid to track them explicitly
            var token = await _sumsubService.CreateApplicantAndGetTokenAsync(
                stakeholderId.ToString(),
                levelName
            );

            if (string.IsNullOrEmpty(token))
                return BadRequest(
                    new
                    {
                        message = "Could not initialize biometric verification session with identity provider.",
                    }
                );

            return Ok(new { token });
        }
    }
}

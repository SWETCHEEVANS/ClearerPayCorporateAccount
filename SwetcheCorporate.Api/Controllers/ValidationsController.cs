using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs.External;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")] // Route will be: api/v1/validations
public class ValidationsController : ControllerBase
{
    private readonly IKorapayService _korapayService;
    private readonly ILogger<ValidationsController> _logger;

    public ValidationsController(
        IKorapayService korapayService,
        ILogger<ValidationsController> logger
    )
    {
        _korapayService = korapayService;
        _logger = logger;
    }

    [HttpPost("validate-regNumber")]
    public async Task<IActionResult> ValidateBusinessRegistrationNumber([FromBody] IdcheckRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.id))
        {
            return BadRequest(new { message = "RC Number is required" });
        }

        _logger.LogInformation("Initiating CAC Verification for RC: {RcNumber}", req.id);

        try
        {
            var result = await _korapayService.VerifyCacAsync(req);
            if (result.Code == 200)
            {
                return Ok(result);
            }

            return StatusCode(
                result.Code,
                new { message = "Business verification failed", detail = result.Message }
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during CAC validation for {RcNumber}", req.id);
            return StatusCode(
                500,
                new { message = "An internal error occurred during verification" }
            );
        }
    }

    /// <summary>
    /// Verifies Bank Verification Number (BVN)
    /// </summary>
    [HttpGet("validate-bvn")]
    public async Task<IActionResult> ValidateBvn(string bvn)
    {
        if (string.IsNullOrEmpty(bvn) || bvn.Length != 11)
            return BadRequest(new { message = "BVN must be exactly 11 digits." });

        var result = await _korapayService.VerifyBvnAsync(bvn);

        return result.Code == 200 ? Ok(result) : StatusCode(result.Code, result);
    }

    /// <summary>
    /// Verifies National Identification Number (NIN)
    /// </summary>
    [HttpGet("validate-nin")]
    public async Task<IActionResult> ValidateNin(string nin)
    {
        if (string.IsNullOrEmpty(nin) || nin.Length != 11)
            return BadRequest(new { message = "NIN must be exactly 11 digits." });

        var result = await _korapayService.VerifyNinAsync(nin);

        return result.Code == 200 ? Ok(result) : StatusCode(result.Code, result);
    }
}

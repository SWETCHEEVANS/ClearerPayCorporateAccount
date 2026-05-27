using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Infrastructure.Services;

namespace SwetcheCorporate.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OnboardingController : ControllerBase
{
    private readonly OnboardingOrchestrator _orchestrator;
    private readonly IEmailService _emailService;
    private readonly ICorporateAccountService _acctService;
    private readonly IOtpService _otpService;

    public OnboardingController(
        OnboardingOrchestrator orchestrator,
        ICorporateAccountService acctService,
        IEmailService emailService,
        IOtpService otpService
    )
    {
        _orchestrator = orchestrator;
        _emailService = emailService;
        _acctService = acctService;
        _otpService = otpService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ServiceResponse<RegistrationResponseDto>>> Register(
        [FromBody] RegistrationRequestDto request
    )
    {
        var result = await _orchestrator.RegisterNewUserAndBusinessAsync(request);
        return result.Code == 200 ? Ok(result) : BadRequest(result);
    }

    [HttpPut("business/update")]
    public async Task<ActionResult<Guid>> UpdateBusiness(
        [FromBody] UpdateBusinessRequestDto request
    )
    {
        try
        {
            var businessId = await _orchestrator.UpdateBusinessDetailsAsync(request);
            return Ok(businessId);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("business/additional")]
    public async Task<ActionResult<Guid>> AddBusiness([FromBody] AddBusinessRequestDto request)
    {
        try
        {
            var businessId = await _orchestrator.AddAdditionalBusinessAsync(request);
            return Ok(businessId);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Adds operational partners and country details for a registered business.
    /// </summary>
    [HttpPost("add-operational-partners")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddOpsPartners([FromBody] BusinessOpsDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var response = await _orchestrator.AddBusinessOperationalPartnersAsync(request);

        // Dynamically return the status code based on the ServiceResponse
        return response.Code switch
        {
            200 => Ok(response),
            404 => NotFound(response),
            400 => BadRequest(response),
            _ => StatusCode(500, response),
        };
    }

    [HttpGet("business/get-ops-details/{businessId}")]
    public async Task<IActionResult> GetPartners(string businessId, CancellationToken ct)
    {
        var response = await _orchestrator.GetBusinessOpsPartnersAsync(businessId, ct);
        return response.Code == 200 ? Ok(response) : NotFound(response);
    }

    [HttpPatch("update-partner")]
    public async Task<IActionResult> UpdatePartner(UpdateBusinessOpsDto req)
    {
        var response = await _orchestrator.UpdateBusinessOpsPartnerAsync(req);
        return StatusCode(response.Code, response);
    }

    [HttpDelete("remove-partner/{id}")]
    public async Task<IActionResult> RemovePartner(Guid id)
    {
        var response = await _orchestrator.RemoveBusinessOpsPartnerAsync(id);
        return StatusCode(response.Code, response);
    }

    [HttpPost("kyb/upload-metadata")]
    public async Task<ActionResult<ServiceResponse<RegistrationResponseDto>>> UploadKybMetadata(
        [FromBody] KybUploadRequest request
    )
    {
        var result = await _orchestrator.ProcessKybUploadAsync(request);
        return result.Code == 200 ? Ok(result) : StatusCode(result.Code, result);
    }

    [HttpPost("directorOrshareholder/add")]
    public async Task<ActionResult<ServiceResponse<RegistrationResponseDto>>> AddDirector(
        [FromBody] DirectorUploadRequest request
    )
    {
        var result = await _orchestrator.AddBusinessDirectorAsync(request);
        return result.Code == 200 ? Ok(result) : StatusCode(result.Code, result);
    }

    [HttpPost("approve-corporate-account")]
    public async Task<ActionResult<ServiceResponse<BusinessApprovalResponseDto>>> ApproveOnboarding(
        [FromBody] OpenAccountRequestDTO request
    )
    {
        var result = await _acctService.OpenCorporateAccountAsync(request);
        return result.status == 200 ? Ok(result) : BadRequest(result);
    }

    [HttpPost("reject/{businessId}")]
    public async Task<ActionResult> RejectBusiness(string businessId, [FromBody] string reason)
    {
        var success = await _orchestrator.RejectBusinessAsync(businessId, reason);
        return success ? Ok() : NotFound();
    }

    [HttpPost("sendPasswordResetOtp")]
    public async Task<IActionResult> SendPasswordResetOtp([FromBody] SendOtpRequest request)
    {
        if (string.IsNullOrEmpty(request.Email))
            return BadRequest(new { Message = "Email is required." });

        var result = await _otpService.SendPasswordChangeOtpAsync(request.Email);

        if (result.Code == 200)
            return Ok(result);

        return StatusCode(result.Code, result);
    }

    [HttpPost("sendLoginOtp")]
    public async Task<IActionResult> SendOtp([FromBody] SendOtpRequest request)
    {
        if (string.IsNullOrEmpty(request.Email))
            return BadRequest(new { Message = "Email is required." });

        var result = await _otpService.SendLoginOtpAsync(request.Email);

        if (result.Code == 200)
            return Ok(result);

        return StatusCode(result.Code, result);
    }

    [HttpPost("sendEmailValidationOtp")]
    public async Task<IActionResult> SendEmailValidationOtp([FromBody] SendOtpRequest request)
    {
        if (string.IsNullOrEmpty(request.Email))
            return BadRequest(new { Message = "Email is required." });

        var result = await _otpService.SendEmailValidationOtpAsync(request.Email);

        if (result.Code == 200)
            return Ok(result);

        return StatusCode(result.Code, result);
    }

    [HttpPost("validateOtp")]
    public async Task<IActionResult> ValidateOtp([FromBody] ValidateOtpRequest request)
    {
        if (
            string.IsNullOrEmpty(request.Email)
            || string.IsNullOrEmpty(request.Code)
            || string.IsNullOrEmpty(request.Purpose)
        )
            return BadRequest(new { Message = "Email, Code, and Purpose are required." });

        var result = await _otpService.ValidateOtpAsync(
            request.Email,
            request.Code,
            request.Purpose
        );

        if (result.Code == 200)
            return Ok(result);

        return BadRequest(result);
    }

    [HttpGet("profiles/{swetcheId}")]
    public async Task<ActionResult<List<BusinessFullProfileDto>>> GetUserProfiles(string swetcheId)
    {
        var profiles = await _orchestrator.GetBusinessesBySwetcheIdAsync(swetcheId);
        if (profiles == null || !profiles.Any())
            return NotFound("No profiles found for this SwetcheID.");

        return Ok(profiles);
    }

    [HttpPost("sendemail")]
    public async Task<IActionResult> Send([FromBody] EmailRequestDto request)
    {
        var result = await _emailService.EmailSender(request);
        if (result)
            return Ok(new { message = "Email sent successfully via ClearerPay" });

        return BadRequest(new { message = "Failed to send email" });
    }
}

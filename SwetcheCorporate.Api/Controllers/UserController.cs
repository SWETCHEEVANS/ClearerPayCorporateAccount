using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Infrastructure.Services;

namespace SwetcheCorporate.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ICorporateAccountService _accountService;
    private readonly ICompanyTeamService _teamService;

    public UserController(
        IUserService userService,
        ICompanyTeamService teamService,
        ICorporateAccountService accountService
    )
    {
        _userService = userService;
        _accountService = accountService;
        _teamService = teamService;
    }

    /// <summary>
    /// Authenticates a user and returns a session token.
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var clientId = User.FindFirst("client_id")?.Value;
            var authResponse = await _userService.LoginAsync(request, clientId ?? "unknown_client");
            return Ok(authResponse);
        }
        catch (Exception ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Updates a user's personal information (FullName, Phone, Email).
    /// </summary>
    /// <param name="swetcheId">The unique 10-digit User ID</param>
    [HttpPut("profile/{swetcheId}")]
    public async Task<IActionResult> UpdateProfile(
        string swetcheId,
        [FromBody] UpdateUserDto request
    )
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var success = await _userService.UpdateProfileAsync(swetcheId, request);

            if (!success)
                return NotFound(new { message = $"User with SwetcheID {swetcheId} not found." });

            return Ok(new { message = "Profile updated successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("profile/{swetcheId}")]
    public async Task<IActionResult> GetProfile(string swetcheId)
    {
        var profile = await _userService.GetProfileAsync(swetcheId);
        if (profile == null)
            return NotFound("Profile not found.");

        return Ok(profile);
    }

    [HttpPatch("change-password/{swetcheId}")]
    public async Task<IActionResult> ChangePassword(
        string swetcheId,
        [FromBody] ChangePasswordDto request
    )
    {
        try
        {
            await _userService.ChangePasswordAsync(swetcheId, request);
            return Ok(new { message = "Password changed successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("my-wallets/{customerId}")]
    public async Task<IActionResult> GetMyWallets(string customerId)
    {
        var result = await _accountService.GetCustomerWalletsAsync(customerId);
        return StatusCode(result.Code, result);
    }

    [HttpGet("walletaccount-summary/{customerId}")]
    public async Task<IActionResult> GetWalletSummary(string customerId)
    {
        var result = await _accountService.GetCustomerWalletSummaryAsync(customerId);
        return StatusCode(result.Code, result);
    }

    [HttpPost("invite/{businessId:guid}")]
    public async Task<IActionResult> InviteTeammate(
        Guid businessId,
        [FromBody] InviteTeamMemberDto dto,
        CancellationToken ct
    )
    {
        var response = await _teamService.InviteTeamMemberAsync(businessId, dto, ct);
        return StatusCode(response.Code, response);
    }
}

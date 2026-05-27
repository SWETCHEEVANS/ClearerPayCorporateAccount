using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class InternalForeignWalletsController : ControllerBase
{
    private readonly IInternalForeignWallets _walletService;

    public InternalForeignWalletsController(IInternalForeignWallets walletService)
    {
        _walletService = walletService;
    }

    /// <summary>
    /// Create a new internal foreign wallet
    /// </summary>
    [HttpPost("create")]
    public async Task<ActionResult<OpenAccountResponse>> CreateInternalWallet(
        [FromBody] OpenInternalWalletRequestDTO dto,
        CancellationToken ct
    )
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _walletService.CreateInternalWalletAsync(dto);
        return Ok(response);
    }

    /// <summary>
    /// Approve an internal wallet
    /// </summary>
    [HttpPost("approve")]
    public async Task<ActionResult<AccountStatusUpdateResponse>> ApproveInternalWallet(
        [FromBody] ApproveInternalWalletRequestDTO dto,
        CancellationToken ct
    )
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _walletService.ApproveInternalWalletAsync(dto);
        return Ok(response);
    }

    /// <summary>
    /// Reject an internal wallet
    /// </summary>
    [HttpPost("reject")]
    public async Task<ActionResult<AccountStatusUpdateResponse>> RejectInternalWallet(
        [FromBody] RejectInternalWalletRequestDTO dto,
        CancellationToken ct
    )
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _walletService.RejectInternalWalletAsync(dto);
        return Ok(response);
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.Tazapay;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class ExternalForeignWalletController : ControllerBase
{
    private readonly IExternalForeignWallets _externalService;
    private readonly ILogger<ExternalForeignWalletController> _logger;

    public ExternalForeignWalletController(
        IExternalForeignWallets walletService,
        ILogger<ExternalForeignWalletController> logger
    )
    {
        _externalService = walletService;
        _logger = logger;
    }

    /// <summary>
    /// Registers a new Entity (Business/Individual) on Tazapay.
    /// </summary>
    [HttpPost("create-entity")]
    [ProducesResponseType(typeof(ServiceResponse<TazapayEntityResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateEntity(
        [FromBody] CreateEntityRequest dto,
        CancellationToken ct
    )
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _logger.LogInformation(
            "Initiating Tazapay Entity creation for {BusinessName}",
            dto.BusinessID
        );

        var response = await _externalService.CreateTazaEntityAsync(dto, ct);

        if (response.Code != 200)
            return StatusCode(response.Code, response);

        return Ok(response);
    }

    /// <summary>
    /// Provisions a Virtual Foreign Currency Account (USD, EUR, GBP, etc.) for an existing Entity.
    /// </summary>
    [HttpPost("virtual-account")]
    [ProducesResponseType(typeof(OpenForeignWalletResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateVirtualAccount(
        [FromBody] TazapayVirtualWalletRequestDTO dto,
        CancellationToken ct
    )
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _logger.LogInformation(
            "Provisioning {Currency} virtual account for SwetcheID: {SwetcheId}",
            dto.CurrencyCode,
            dto.SwetcheID
        );

        var response = await _externalService.CreateExternalWalletAsync(dto, ct);

        // Note: OpenForeignWalletResponse should ideally contain a status/code field
        // to handle upstream Tazapay failures gracefully.
        return Ok(response);
    }
}

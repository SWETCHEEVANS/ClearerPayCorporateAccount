using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs.SwetchWalletDTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Requires a valid Swetche Corporate JWT
public class CurrenciesController : ControllerBase
{
    private readonly IWalletService _walletService;
    private readonly ILogger<CurrenciesController> _logger;

    public CurrenciesController(IWalletService walletService, ILogger<CurrenciesController> logger)
    {
        _walletService = walletService;
        _logger = logger;
    }

    /// <summary>
    /// Fetches all available currencies from the Wallet System.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CurrencyResponseDto>))]
    public async Task<IActionResult> GetAll()
    {
        var response = await _walletService.GetAllCurrenciesAsync();
        return StatusCode(response.Code, response);
    }

    /// <summary>
    /// Commands the Wallet System to create a new currency.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CurrencyResponseDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateCurrencyDto request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _logger.LogInformation("Admin attempting to create currency: {Code}", request.Code);

        var response = await _walletService.CreateCurrencyAsync(request);
        return StatusCode(response.Code, response);
    }

    /// <summary>
    /// Commands the Wallet System to create a new currency.
    /// </summary>
    [HttpGet("exterenal-token")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CurrencyResponseDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetTokenExternal()
    {
        var response = await _walletService.GetAuthTokenAsync();
        return Ok((response));
    }


    /// <summary>
    /// Updates the exchange rate for a specific currency on the Wallet System.
    /// </summary>
    [HttpPatch("{code}/rate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateRate(
        string code,
        [FromBody] UpdateCurrencyRateDto request
    )
    {
        _logger.LogInformation(
            "Updating exchange rate for {Code} to {Rate}",
            code,
            request.NewRate
        );

        var response = await _walletService.UpdateCurrencyRateAsync(code.ToUpper(), request);
        return StatusCode(response.Code, response);
    }
}

// Controllers/ExchangeRatesController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExchangeRatesController : ControllerBase
{
    private readonly ICurrencyConverterService _exchangeRateService;
    private readonly ILogger<ExchangeRatesController> _logger;

    public ExchangeRatesController(
        ICurrencyConverterService exchangeRateService,
        ILogger<ExchangeRatesController> logger
    )
    {
        _exchangeRateService = exchangeRateService;
        _logger = logger;
    }

    /// <summary>
    /// Get usdt/ngn buy/sell rates
    /// </summary>
    [HttpGet("usdtngn-rates")]
    public async Task<IActionResult> GetUsdtNgnRates(CancellationToken ct)
    {
        try
        {
            var tasks = new Dictionary<string, Task<ExchangeRateResult>>
            {
                ["USDT/NGN"] = _exchangeRateService.GetNGNUSDSellRateAsync(ct),
                ["NGN/USDT"] = _exchangeRateService.GetNGNUSDBuyRateAsync(ct)
            };

            await Task.WhenAll(tasks.Values);

            var result = tasks.ToDictionary(
                t => t.Key,
                t => new
                {
                    t.Value.Result.Status,
                    t.Value.Result.Message,
                    t.Value.Result.ExchangeRate,
                }
            );

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching usdt/ngn buy sell rates");
            return StatusCode(500, new { Status = false, Message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get all sell rates
    /// </summary>
    [HttpGet("sell")]
    public async Task<IActionResult> GetAllSellRates(CancellationToken ct)
    {
        try
        {
            var tasks = new Dictionary<string, Task<ExchangeRateResult>>
            {
                ["NGN/USD"] = _exchangeRateService.GetNGNUSDSellRateAsync(ct),
                ["NGN/EUR"] = _exchangeRateService.GetNGNEURRateAsync(ct),
                ["NGN/GBP"] = _exchangeRateService.GetNGNGBPRateAsync(ct),
                ["NGN/CAD"] = _exchangeRateService.GetNGNCADRateAsync(ct),
                ["NGN/CNY"] = _exchangeRateService.GetNGNCNYRateAsync(ct),
            };

            await Task.WhenAll(tasks.Values);

            var result = tasks.ToDictionary(
                t => t.Key,
                t => new
                {
                    t.Value.Result.Status,
                    t.Value.Result.Message,
                    t.Value.Result.ExchangeRate,
                }
            );

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching all sell rates");
            return StatusCode(500, new { Status = false, Message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get all buy rates
    /// </summary>
    [HttpGet("buy")]
    public async Task<IActionResult> GetAllBuyRates(CancellationToken ct)
    {
        try
        {
            var tasks = new Dictionary<string, Task<ExchangeRateResult>>
            {
                ["NGN/USD"] = _exchangeRateService.GetNGNUSDBuyRateAsync(ct),
                ["NGN/EUR"] = _exchangeRateService.GetNGNEURBuyRateAsync(ct),
                ["NGN/GBP"] = _exchangeRateService.GetNGNGBPBuyRateAsync(ct),
                ["NGN/CAD"] = _exchangeRateService.GetNGNCADBuyRateAsync(ct),
                ["NGN/CNY"] = _exchangeRateService.GetNGNCNYBuyRateAsync(ct),
            };

            await Task.WhenAll(tasks.Values);

            var result = tasks.ToDictionary(
                t => t.Key,
                t => new
                {
                    t.Value.Result.Status,
                    t.Value.Result.Message,
                    t.Value.Result.ExchangeRate,
                }
            );

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching all buy rates");
            return StatusCode(500, new { Status = false, Message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get all rates (both buy and sell)
    /// </summary>
    [HttpGet("all")]
    public async Task<IActionResult> GetAllRates(CancellationToken ct)
    {
        try
        {
            var sellTasks = new Dictionary<string, Task<ExchangeRateResult>>
            {
                ["NGN/USD"] = _exchangeRateService.GetNGNUSDSellRateAsync(ct),
                ["NGN/EUR"] = _exchangeRateService.GetNGNEURRateAsync(ct),
                ["NGN/GBP"] = _exchangeRateService.GetNGNGBPRateAsync(ct),
                ["NGN/CAD"] = _exchangeRateService.GetNGNCADRateAsync(ct),
                ["NGN/CNY"] = _exchangeRateService.GetNGNCNYRateAsync(ct),
            };

            var buyTasks = new Dictionary<string, Task<ExchangeRateResult>>
            {
                ["NGN/USD"] = _exchangeRateService.GetNGNUSDBuyRateAsync(ct),
                ["NGN/EUR"] = _exchangeRateService.GetNGNEURBuyRateAsync(ct),
                ["NGN/GBP"] = _exchangeRateService.GetNGNGBPBuyRateAsync(ct),
                ["NGN/CAD"] = _exchangeRateService.GetNGNCADBuyRateAsync(ct),
                ["NGN/CNY"] = _exchangeRateService.GetNGNCNYBuyRateAsync(ct),
            };

            await Task.WhenAll(sellTasks.Values.Concat(buyTasks.Values));

            var result = new
            {
                SellRates = sellTasks.ToDictionary(
                    t => t.Key,
                    t => new
                    {
                        t.Value.Result.Status,
                        t.Value.Result.Message,
                        t.Value.Result.ExchangeRate,
                    }
                ),
                BuyRates = buyTasks.ToDictionary(
                    t => t.Key,
                    t => new
                    {
                        t.Value.Result.Status,
                        t.Value.Result.Message,
                        t.Value.Result.ExchangeRate,
                    }
                ),
            };

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching all rates");
            return StatusCode(500, new { Status = false, Message = "Internal server error" });
        }
    }

    /// <summary>
    /// Get NGN/USD sell rate
    /// </summary>
    [HttpGet("sell/usd")]
    public async Task<IActionResult> GetNGNUSDSellRate(CancellationToken ct)
    {
        var result = await _exchangeRateService.GetNGNUSDSellRateAsync(ct);
        return result.Status ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get NGN/EUR sell rate
    /// </summary>
    [HttpGet("sell/eur")]
    public async Task<IActionResult> GetNGNEURSellRate(CancellationToken ct)
    {
        var result = await _exchangeRateService.GetNGNEURRateAsync(ct);
        return result.Status ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get NGN/GBP sell rate
    /// </summary>
    [HttpGet("sell/gbp")]
    public async Task<IActionResult> GetNGNGBPSellRate(CancellationToken ct)
    {
        var result = await _exchangeRateService.GetNGNGBPRateAsync(ct);
        return result.Status ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get NGN/CAD sell rate
    /// </summary>
    [HttpGet("sell/cad")]
    public async Task<IActionResult> GetNGNCADSellRate(CancellationToken ct)
    {
        var result = await _exchangeRateService.GetNGNCADRateAsync(ct);
        return result.Status ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get NGN/CNY sell rate
    /// </summary>
    [HttpGet("sell/cny")]
    public async Task<IActionResult> GetNGNCNYSellRate(CancellationToken ct)
    {
        var result = await _exchangeRateService.GetNGNCNYRateAsync(ct);
        if (!result.Status)
            return NotFound(result);
        return Ok(result);
    }

    /// <summary>
    /// Get USDT/NGN buy rate
    /// </summary>
    [HttpGet("buy/usd")]
    public async Task<IActionResult> GetNGNUSDBuyRate(CancellationToken ct)
    {
        var result = await _exchangeRateService.GetNGNUSDBuyRateAsync(ct);
        return result.Status ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get NGN/EUR buy rate
    /// </summary>
    [HttpGet("buy/eur")]
    public async Task<IActionResult> GetNGNEURBuyRate(CancellationToken ct)
    {
        var result = await _exchangeRateService.GetNGNEURBuyRateAsync(ct);
        return result.Status ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get NGN/GBP buy rate
    /// </summary>
    [HttpGet("buy/gbp")]
    public async Task<IActionResult> GetNGNGBPBuyRate(CancellationToken ct)
    {
        var result = await _exchangeRateService.GetNGNGBPBuyRateAsync(ct);
        return result.Status ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get NGN/CAD buy rate
    /// </summary>
    [HttpGet("buy/cad")]
    public async Task<IActionResult> GetNGNCADBuyRate(CancellationToken ct)
    {
        var result = await _exchangeRateService.GetNGNCADBuyRateAsync(ct);
        return result.Status ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Get NGN/CNY buy rate
    /// </summary>
    [HttpGet("buy/cny")]
    public async Task<IActionResult> GetNGNCNYBuyRate(CancellationToken ct)
    {
        var result = await _exchangeRateService.GetNGNCNYBuyRateAsync(ct);
        if (!result.Status)
            return NotFound(result);
        return Ok(result);
    }
}

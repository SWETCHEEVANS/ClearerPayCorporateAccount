using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BeneficiaryController : ControllerBase
{
    private readonly IBeneficiaryService _beneficiaryService;
    private readonly IExternalBeneficiaryService _externalBeneficiaryService;

    public BeneficiaryController(
        IBeneficiaryService beneficiaryService,
        IExternalBeneficiaryService externalBeneficiaryService
    )
    {
        _beneficiaryService = beneficiaryService;
        _externalBeneficiaryService = externalBeneficiaryService;
    }

    [HttpPost("add")]
    public async Task<IActionResult> Add([FromBody] BeneficiaryDto request)
    {
        var result = await _beneficiaryService.AddBeneficiaryAsync(request);
        return StatusCode(result.Code, result);
    }

    [HttpPost("add-foreign")]
    public async Task<IActionResult> AddForeignPaymentBeneficiary([FromBody] BeneficiaryDto request)
    {
        var externalId = await _externalBeneficiaryService.NewExternalBeneficiaryAsync(request);
        if (string.IsNullOrEmpty(externalId))
        {
            return BadRequest("Failed to create external beneficiary.");
        }

        request.ExternalId = externalId;
        var result = await _beneficiaryService.AddBeneficiaryAsync(request);
        return StatusCode(result.Code, result);
    }

    [HttpGet("list/{customerId}")]
    public async Task<IActionResult> GetList(string customerId)
    {
        var result = await _beneficiaryService.GetCustomerBeneficiariesAsync(customerId);
        return StatusCode(result.Code, result);
    }

    [HttpGet("GetbyCurrencyCode/{customerId}")]
    public async Task<IActionResult> GetBeneficariesByCurrencyCode(
        string customerId,
        string currencyCode
    )
    {
        var result = await _beneficiaryService.GetBeneficiaryByCurrencyCodeAsync(
            customerId,
            currencyCode
        );
        return StatusCode(result.Code, result);
    }

    [HttpDelete("remove/{id}/{customerId}")]
    public async Task<IActionResult> Remove(long id, string customerId)
    {
        var result = await _beneficiaryService.RemoveBeneficiaryAsync(id, customerId);
        return StatusCode(result.Code, result);
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromBody] UpdateBeneficiaryDto request)
    {
        var result = await _beneficiaryService.UpdateBeneficiaryAsync(request);
        return StatusCode(result.Code, result);
    }

    [HttpGet("getby-alias")]
    public async Task<IActionResult> GetByAlias(string alias, string customerId)
    {
        var result = await _beneficiaryService.GetBeneficiaryByAliasAsync(alias, customerId);
        return StatusCode(result.Code, result);
    }

    [HttpGet("getby-external-id")]
    public async Task<IActionResult> GetByExternalId(string externalId, string customerId)
    {
        var result = await _beneficiaryService.GetBeneficiaryByExternalIdAsync(
            externalId,
            customerId
        );
        return StatusCode(result.Code, result);
    }

    [HttpGet("getby-id")]
    public async Task<IActionResult> GetById(long id, string customerId)
    {
        var result = await _beneficiaryService.GetBeneficiaryByIdAsync(id, customerId);
        return StatusCode(result.Code, result);
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.External;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TransactionController : ControllerBase
{
    private readonly ITransactionService _transactionService;
    private readonly IKrediService _krediService;
    private readonly IKorapayService _korapayService;

    public TransactionController(
        ITransactionService transactionService,
        IKrediService krediService,
        IKorapayService korapayService
    )
    {
        _transactionService = transactionService;
        _krediService = krediService;
        _korapayService = korapayService;
    }

    [HttpGet("account-holder/{reference}")]
    public async Task<IActionResult> GetAccountHolder(string reference)
    {
        var result = await _korapayService.GetAccountHolderAsync(reference);
        return result.Status ? Ok(result) : BadRequest(result);
    }

    [HttpPost("generate-upload-url")]
    public async Task<IActionResult> GenerateUploadUrl([FromBody] FileUploadRequest request)
    {
        // Supporting both overloads: you can pass the DTO or separate strings
        var result = await _korapayService.GenerateUploadUrlAsync(
            request.FileName,
            request.ContentType
        );
        return result != null && result.Status ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("account-holder/{reference}/kyc")]
    public async Task<IActionResult> UpdateKyc(
        string reference,
        [FromBody] KycUpdateRequest request
    )
    {
        // This maps to your UpdateAccountHolderKycAsync method
        var result = await _korapayService.UpdateAccountHolderKycAsync(reference, request);
        return result.Status ? Ok(result) : BadRequest(result);
    }

    [HttpGet("virtual-account/{accountReference}")]
    public async Task<IActionResult> GetVirtualAccount(string accountReference)
    {
        var result = await _korapayService.GetVirtualAccountAsync(accountReference);
        return result.Status ? Ok(result) : NotFound(result);
    }

    [HttpGet("virtual-account/{accountNumber}/transactions")]
    public async Task<IActionResult> GetTransactions(string accountNumber)
    {
        var result = await _korapayService.GetTransactionsByAccountNumberAsync(accountNumber);
        return result.Status ? Ok(result) : BadRequest(result);
    }

    /// <summary>
    /// Fetches the list of supported banks from Kredi
    /// </summary>
    [HttpGet("banks")]
    public async Task<IActionResult> GetBanks()
    {
        var banks = await _transactionService.GetCachedBanksAsync();
        return Ok(banks);
    }

    /// <summary>
    /// Resolves an account number to a name (Account Enquiry)
    /// </summary>
    [HttpPost("enquiry")]
    public async Task<IActionResult> ResolveAccount([FromBody] NameEnquiryRequest request)
    {
        try
        {
            var result = await _krediService.ResolveAccountAsync(request);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Initiates a payout/transfer
    /// </summary>
    [HttpPost("payout")]
    public async Task<ActionResult<ServiceResponse<TransactionReceiptDto>>> InitiatePayout(
        [FromBody] PayoutRequestDto request
    )
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _transactionService.ProcessOutboundTransferAsync(request);

        if (result.Code == 200)
            return Ok(result);
        if (result.Code == 202)
            return Accepted(result);

        return BadRequest(result);
    }

    [HttpGet("history/{accountNumber}")]
    public async Task<IActionResult> GetHistory(
        string accountNumber,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20
    )
    {
        var result = await _transactionService.GetUserTransactionHistoryAsync(
            accountNumber,
            page,
            pageSize
        );
        return Ok(result);
    }

    [HttpGet("history/filter")]
    public async Task<IActionResult> GetFilteredHistory([FromQuery] TransactionFilterDto filter)
    {
        if (string.IsNullOrEmpty(filter.AccountNumber))
            return BadRequest("Account number is required.");

        var result = await _transactionService.GetFilteredHistoryAsync(filter);
        return Ok(result);
    }
}

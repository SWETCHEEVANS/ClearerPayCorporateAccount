using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Api.Controllers
{
    [Route("[controller]")]
    public class NGNPayoutController : Controller
    {
        private readonly INGNExternalPayoutService _payoutService;

        private readonly ILogger<NGNPayoutController> _logger;

        public NGNPayoutController(
            INGNExternalPayoutService payoutService,
            ILogger<NGNPayoutController> logger
        )
        {
            _payoutService = payoutService;
            _logger = logger;
        }

        /// <summary>
        /// Customer initiates internal payout request.
        /// Status will be set to 'Pending Approval'.
        /// </summary>
        [HttpPost("internal-request")]
        public async Task<IActionResult> InternalPayoutRequest(
            [FromBody] InternalPayoutReqDto request
        )
        {
            var result = await _payoutService.RequestPayoutAsync(request.request, request.User);
            return StatusCode(result.Code, result);
        }

        

        /// <summary>
        /// Get internal payout details.
        /// </summary>
        [HttpPost("get-internal-request")]
        public async Task<IActionResult> InternalPayoutDetailsRequest(
            [FromBody] GetPayoutDto request
        )
        {
            var result = await _payoutService.GetPendingPayoutRequestByTransactionIdAsync(
                request.TransactionReference
            );
            return StatusCode(result.Code, result);
        }

        

        /// <summary>
        /// Operations team approves and executes the payout.
        /// This triggers the external outflow service and wallet debit.
        /// </summary>
        [HttpPatch("approve")]
        // In production, add [Authorize(Roles = "Admin,Operations")]
        public async Task<IActionResult> ApprovePayout([FromBody] PayoutApprovalDto request)
        {
            var result = await _payoutService.ApprovePayoutAsync(request);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Operations team rejects the payout request.
        /// </summary>
        [HttpPatch("reject")]
        public async Task<IActionResult> RejectPayout([FromBody] PayoutRejectionDto request)
        {
            var result = await _payoutService.RejectPayoutAsync(request);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Fetch all payouts with optional status filtering (Admin only).
        /// </summary>
        [HttpGet("all")]
        public async Task<IActionResult> GetAllPayouts(
            [FromQuery] string? status = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50
        )
        {
            var result = await _payoutService.GetAllInternalPayoutsAsync(status, page, pageSize);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Fetch payout history for a specific customer.
        /// </summary>
        [HttpGet("customer/{swetcheId}")]
        public async Task<IActionResult> GetCustomerHistory(string swetcheId)
        {
            var result = await _payoutService.GetCustomerPayoutHistoryAsync(swetcheId);
            return StatusCode(result.Code, result);
        }

        /// <summary>
        /// Get details of a single payout by its unique Guid reference.
        /// </summary>
        [HttpGet("details/{reference}")]
        public async Task<IActionResult> GetByReference(GetPayoutDto reference)
        {
            var result = await _payoutService.GetPendingPayoutRequestByTransactionIdAsync(reference.TransactionReference);
            return StatusCode(result.Code, result);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Api.Controllers
{
    [ApiController]
    [Route("api/v1/wallet-creation")] // Versioned resource routing
    public class WalletCreationController : ControllerBase
    {
        private readonly IWalletCreationService _walletService;

        public WalletCreationController(IWalletCreationService walletService)
        {
            _walletService = walletService;
        }

        // --- POST: api/v1/wallet-creation ---
        [HttpPost]
        public async Task<IActionResult> CreateRequest([FromBody] WalletCreationManagerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _walletService.CreateRequestAsync(dto);

            // Returns 201 Created on success, or matches internal server error status
            return response.Code == 201
                ? StatusCode(StatusCodes.Status201Created, response)
                : StatusCode(response.Code, response);
        }

        // --- GET: api/v1/wallet-creation/{id} ---
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetRequestById(long id)
        {
            var response = await _walletService.GetRequestByIdAsync(id);
            return StatusCode(response.Code, response);
        }

        // --- GET: api/v1/wallet-creation/business/{swetcheId} ---
        [HttpGet("business/{swetcheId}")]
        public async Task<IActionResult> GetRequestsByBusiness(string swetcheId)
        {
            var response = await _walletService.GetRequestsByBusinessAsync(swetcheId);
            return StatusCode(response.Code, response);
        }

        // --- GET: api/v1/wallet-creation/all ---
        [HttpGet("all")]
        public async Task<IActionResult> GetAllRequests()
        {
            var response = await _walletService.GetAllRequestsAsync();
            return StatusCode(response.Code, response);
        }

        // --- GET: api/v1/wallet-creation/pending ---
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingRequests()
        {
            var response = await _walletService.GetPendingRequestsAsync();
            return StatusCode(response.Code, response);
        }

        // --- POST: api/v1/wallet-creation/reject ---
        [HttpPost("reject")]
        public async Task<IActionResult> RejectRequest(
            [FromBody] UpdateWalletCreationManagerDto dto
        )
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _walletService.RejectRequestAsync(dto);
            return StatusCode(response.Code, response);
        }

        // --- DELETE: api/v1/wallet-creation ---
        [HttpDelete]
        public async Task<IActionResult> DeleteRequest(
            [FromBody] DeleteWalletCreationManagerDto dto
        )
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _walletService.DeleteRequestAsync(dto);
            return StatusCode(response.Code, response);
        }
    }
}

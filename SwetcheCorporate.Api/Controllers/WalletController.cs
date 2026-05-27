using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Api.Controllers
{
    [ApiController]
    [Route("api/v1/wallets")] // Resource-oriented versioned routing
    public class WalletController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public WalletController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        // --- GET: api/v1/wallets/requests/Id ---
        [HttpGet("getbyId")]
        public async Task<IActionResult> GetRequestsById(long Id, CancellationToken ct)
        {
            var response = await _accountService.GetRequestsById(Id, ct);
            return StatusCode(response.Code, response);
        }

        // --- GET: api/v1/wallets/requests ---
        [HttpGet("requests")]
        public async Task<IActionResult> GetAllRequests(CancellationToken ct)
        {
            var response = await _accountService.GetAllRequests(ct);
            return StatusCode(response.Code, response);
        }

        // --- POST: api/v1/wallets/external ---
        [HttpPost("create")]
        public async Task<IActionResult> CreateWalletRequest(
            [FromBody] WalletCreationManagerDto dto,
            CancellationToken ct
        )
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _accountService.CreateWalletRequestAsync(dto, ct);

            // Returns 201 Created on true execution, or matches internal failure code
            return response.Code == 201
                ? StatusCode(StatusCodes.Status201Created, response)
                : StatusCode(response.Code, response);
        }

        // --- POST: api/v1/wallets/approve ---
        [HttpPost("approve")]
        public async Task<IActionResult> ApproveWalletCreation(
            [FromBody] ApproveWalletCreationRequestDto request
        )
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _accountService.ApproveWalletCreation(request);

            // OpenAccountResponse uses 'status' integer property explicitly
            return StatusCode(response.status, response);
        }

        // --- POST: api/v1/wallets/decline ---
        [HttpPost("decline")]
        public async Task<IActionResult> DeclineWalletCreation(
            [FromBody] DeclineWalletRequestDTO request
        )
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _accountService.DeclineWalletCreation(request);
            return StatusCode(response.Code, response);
        }
    }
}

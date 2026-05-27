using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Api.Controllers
{
    [ApiController]
    [Route("api/swaps")]
    [Authorize]
    public class CurrencySwapController : ControllerBase
    {
        private readonly ICurrencySwapService _swapService;

        public CurrencySwapController(ICurrencySwapService swapService)
        {
            _swapService = swapService;
        }

        [HttpPost("swapcurrency")]
        public async Task<IActionResult> Execute([FromBody] CurrencySwapRequest request)
        {
            var result = await _swapService.ExecuteSwapAsync(request);
            return StatusCode(result.Code, result);
        }

        [HttpGet("history/{swetcheId}")]
        public async Task<IActionResult> GetHistory(string swetcheId)
        {
            var result = await _swapService.GetCustomerSwapHistoryAsync(swetcheId);
            return StatusCode(result.Code, result);
        }

        [HttpGet("all")]
        // Accessible only by Admins/Staff
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20
        )
        {
            var result = await _swapService.GetAllSwapsAsync(page, pageSize);
            return StatusCode(result.Code, result);
        }
    }
}

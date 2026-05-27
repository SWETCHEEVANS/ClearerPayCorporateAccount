using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Api.Controllers
{
    [ApiController]
    [Route("api/user-secrets")]
    public class UserSecretController : ControllerBase
    {
        private readonly IUserSecretService _secretService;
        public UserSecretController(IUserSecretService secretService) =>
            _secretService = secretService;

        [HttpPost("initialize")]
        public async Task<IActionResult> Initialize([FromBody] CreateSecretRequest request)
        {
            var result = await _secretService.InitializeSecretAsync(request);
            return StatusCode(result.Code, result);
        }

        [HttpPost("verify")]
        public async Task<IActionResult> Verify([FromBody] VerifySecretRequest request)
        {
            var result = await _secretService.VerifySecretAsync(request);
            return StatusCode(result.Code, result);
        }

        [HttpPatch("change")]
        public async Task<IActionResult> UpdateSecret([FromBody] UpdateSecretRequest request)
        {
            // Basic model validation
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _secretService.ChangeSecretAsync(request);
            return StatusCode(result.Code, result);
        }
    }
}

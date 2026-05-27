using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Api.Controllers
{
    [Route("[controller]")]
    public class WalletAccountTestController : Controller
    {
        private readonly ILogger<WalletAccountTestController> _logger;
        private readonly IWalletService _accountService;
        private readonly IKrediService _acctService;

        public WalletAccountTestController(
            ILogger<WalletAccountTestController> logger,
            IWalletService accountService,
            IKrediService acctService
        )
        {
            _logger = logger;
            _accountService = accountService;
            _acctService = acctService;
        }

        [HttpPost("open-customer-account")]
        public async Task<IActionResult> OpenKrediAccount(
            [FromBody] KrediCustomerAccountOpen request
        )
        {
            var account = await _acctService.OpenCorporateAccount(request);

            return Ok(account);
        }

        [HttpPost("open-account")]
        public async Task<IActionResult> OpenAccount([FromBody] OpenWalletRequest request)
        {
            var account = await _accountService.RegisterNewAccountAsync(request);

            return Ok(account);
        }

        [HttpPost("inflow")]
        public async Task<IActionResult> Inflow([FromBody] WalletTransRequest request)
        {
            var txId = await _accountService.CreditCustomerWalletAsync(request);

            return Ok(new { transactionId = txId });
        }

        [HttpPost("outflow")]
        public async Task<IActionResult> Outflow([FromBody] WalletTransRequest request)
        {
            var txId = await _accountService.DebitCustomerWalletAsync(request);

            return Ok(new { transactionId = txId });
        }

        [HttpPost("balance-by-account")]
        public async Task<IActionResult> GetBalance([FromBody] ExternalBalanceRequest request)
        {
            return Ok(await _accountService.GetCustomerBalanceAsync(request));
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Infrastructure.Data;

namespace SwetcheCorporate.Infrastructure.Services
{
    public class CurrencyConverterService : ICurrencyConverterService
    {
        private readonly ILogger<CurrencyConverterService> _logger;
        private readonly SwetchDbContext _context;
        private readonly IBybitRateService _rateService;
        private readonly IFiatCurrencyConverter _fiatCurrencyConverter;

        public CurrencyConverterService(
            SwetchDbContext context,
            IBybitRateService rateService,
            ILogger<CurrencyConverterService> logger,
            IFiatCurrencyConverter fiatCurrencyConverter
        )
        {
            _context = context;
            _rateService = rateService;
            _logger = logger;
            _fiatCurrencyConverter = fiatCurrencyConverter;
        }

        public async Task<ExchangeRateResult> GetNGNCNYRateAsync(CancellationToken ct)
        {
            try
            {
                var req = new ByBitUSDTRateRequest { CurrencyCode = "CNY", Exratetype = "1" };
                decimal? usdtNgn = await _rateService.GetNGNUSDTRateAsync("1", ct);

                if (usdtNgn == null)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve NGN/USDT rate from Bybit"
                    );

                var usdtCny = await _fiatCurrencyConverter.GetUSDCNYRatesFromFrankfurterAsync(ct);

                if (usdtCny == null || usdtCny == 0)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve USDT/CNY rate from Bybit"
                    );

                // Cross rate: NGN per CNY
                var ngnCny = usdtNgn.Value / usdtCny.Value;
                decimal markup = await GetRateMarkup("NGN/CNY") ?? 0;
                ngnCny += markup;

                _logger.LogInformation("NGN/CNY rate retrieved and markup applied: {Rate}", ngnCny);
                return ExchangeRateResult.Success("NGN/CNY", "", ngnCny);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching NGN/CNY rate: {Message}", ex.Message);
                return ExchangeRateResult.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ExchangeRateResult> GetNGNCADRateAsync(CancellationToken ct)
        {
            try
            {
                var req = new ByBitUSDTRateRequest { CurrencyCode = "CAD", Exratetype = "1" };
                decimal? usdtNgn = await _rateService.GetNGNUSDTRateAsync("1", ct);

                if (usdtNgn == null)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve NGN/USDT rate from Bybit"
                    );

                var usdtCad = await _rateService.GetCurrencyRateAsync(req, ct);

                if (usdtCad == null || usdtCad == 0)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve USDT/CAD rate from Bybit"
                    );

                // Cross rate: NGN per CAD
                var ngnCad = usdtNgn.Value / usdtCad.Value;
                decimal markup = await GetRateMarkup("NGN/CAD") ?? 0;
                ngnCad += markup;

                _logger.LogInformation("NGN/CAD rate retrieved and markup applied: {Rate}", ngnCad);
                return ExchangeRateResult.Success("NGN/CAD", "", ngnCad);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching NGN/CAD rate: {Message}", ex.Message);
                return ExchangeRateResult.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ExchangeRateResult> GetNGNEURRateAsync(CancellationToken ct)
        {
            try
            {
                var req = new ByBitUSDTRateRequest { CurrencyCode = "EUR", Exratetype = "1" };
                decimal? usdtNgn = await _rateService.GetNGNUSDTRateAsync("1", ct);

                if (usdtNgn == null)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve NGN/USDT rate from Bybit"
                    );

                var usdtEur = await _rateService.GetCurrencyRateAsync(req, ct);

                if (usdtEur == null || usdtEur == 0)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve USDT/EUR rate from Bybit"
                    );

                // Cross rate: NGN per EUR
                var ngnEur = usdtNgn.Value / usdtEur.Value;
                decimal markup = await GetRateMarkup("NGN/EUR") ?? 0;
                ngnEur += markup;

                _logger.LogInformation("NGN/EUR rate retrieved and markup applied: {Rate}", ngnEur);
                return ExchangeRateResult.Success("NGN/EUR", "", ngnEur);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching NGN/EUR rate: {Message}", ex.Message);
                return ExchangeRateResult.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ExchangeRateResult> GetNGNGBPRateAsync(CancellationToken ct)
        {
            try
            {
                var req = new ByBitUSDTRateRequest { CurrencyCode = "GBP", Exratetype = "1" };
                decimal? usdtNgn = await _rateService.GetNGNUSDTRateAsync("1", ct);

                if (usdtNgn == null)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve NGN/USDT rate from Bybit"
                    );

                var usdtGbp = await _rateService.GetCurrencyRateAsync(req, ct);

                if (usdtGbp == null || usdtGbp == 0)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve USDT/GBP rate from Bybit"
                    );

                // Cross rate: NGN per GBP
                var ngnGbp = usdtNgn.Value / usdtGbp.Value;
                decimal markup = await GetRateMarkup("NGN/GBP") ?? 0;
                ngnGbp += markup;

                _logger.LogInformation("NGN/GBP rate retrieved and markup applied: {Rate}", ngnGbp);
                return ExchangeRateResult.Success("NGN/GBP", "", ngnGbp);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching NGN/GBP rate: {Message}", ex.Message);
                return ExchangeRateResult.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ExchangeRateResult> GetNGNUSDSellRateAsync(CancellationToken ct)
        {
            try
            {
                decimal? rate = await _rateService.GetUSDTNGNSellAveragePrice(ct);
                if (rate == null)
                {
                    _logger.LogWarning("Failed to retrieve NGN/USDT rate from Bybit.");
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve NGN/USDT rate from Bybit"
                    );
                }

                decimal markup = await GetRateMarkup("NGN/USD") ?? 0;
                rate += markup;

                _logger.LogInformation("NGN/USDT rate retrieved and markup applied: {Rate}", rate);
                return ExchangeRateResult.Success("USDT/NGN", "SELL", rate.Value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching NGN/USDT rate: {Message}", ex.Message);
                return ExchangeRateResult.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ExchangeRateResult> GetNGNCNYBuyRateAsync(CancellationToken ct)
        {
            try
            {
                var req = new ByBitUSDTRateRequest { CurrencyCode = "CNY", Exratetype = "0" };
                decimal? usdtNgn = await _rateService.GetNGNUSDTRateAsync("0", ct);

                if (usdtNgn == null)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve NGN/USDT buy rate from Bybit"
                    );

                var usdtCny = await _rateService.GetCurrencyRateAsync(req, ct);

                if (usdtCny == null || usdtCny == 0)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve USDT/CNY buy rate from Bybit"
                    );

                // Cross rate: NGN per CNY
                var ngnCny = usdtNgn.Value / usdtCny.Value;
                decimal markup = await GetRateMarkup("NGN/CNY") ?? 0;
                ngnCny += markup;

                _logger.LogInformation(
                    "NGN/CNY buy rate retrieved and markup applied: {Rate}",
                    ngnCny
                );
                return ExchangeRateResult.Success("NGN/CNY", "", ngnCny);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching NGN/CNY buy rate: {Message}", ex.Message);
                return ExchangeRateResult.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ExchangeRateResult> GetNGNCADBuyRateAsync(CancellationToken ct)
        {
            try
            {
                var req = new ByBitUSDTRateRequest { CurrencyCode = "CAD", Exratetype = "0" };
                decimal? usdtNgn = await _rateService.GetNGNUSDTRateAsync("0", ct);

                if (usdtNgn == null)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve NGN/USDT buy rate from Bybit"
                    );

                var usdtCad = await _rateService.GetCurrencyRateAsync(req, ct);

                if (usdtCad == null || usdtCad == 0)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve USDT/CAD buy rate from Bybit"
                    );

                // Cross rate: NGN per CAD
                var ngnCad = usdtNgn.Value / usdtCad.Value;
                decimal markup = await GetRateMarkup("NGN/CAD") ?? 0;
                ngnCad += markup;

                _logger.LogInformation(
                    "NGN/CAD buy rate retrieved and markup applied: {Rate}",
                    ngnCad
                );
                return ExchangeRateResult.Success("NGN/CAD", "", ngnCad);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching NGN/CAD buy rate: {Message}", ex.Message);
                return ExchangeRateResult.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ExchangeRateResult> GetNGNEURBuyRateAsync(CancellationToken ct)
        {
            try
            {
                var req = new ByBitUSDTRateRequest { CurrencyCode = "EUR", Exratetype = "0" };
                decimal? usdtNgn = await _rateService.GetNGNUSDTRateAsync("0", ct);

                if (usdtNgn == null)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve NGN/USDT buy rate from Bybit"
                    );

                var usdtEur = await _rateService.GetCurrencyRateAsync(req, ct);

                if (usdtEur == null || usdtEur == 0)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve USDT/EUR buy rate from Bybit"
                    );

                // Cross rate: NGN per EUR
                var ngnEur = usdtNgn.Value / usdtEur.Value;
                decimal markup = await GetRateMarkup("NGN/EUR") ?? 0;
                ngnEur += markup;

                _logger.LogInformation(
                    "NGN/EUR buy rate retrieved and markup applied: {Rate}",
                    ngnEur
                );
                return ExchangeRateResult.Success("USDT/EUR", "", ngnEur);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching NGN/EUR buy rate: {Message}", ex.Message);
                return ExchangeRateResult.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ExchangeRateResult> GetNGNGBPBuyRateAsync(CancellationToken ct)
        {
            try
            {
                var req = new ByBitUSDTRateRequest { CurrencyCode = "GBP", Exratetype = "0" };
                decimal? usdtNgn = await _rateService.GetNGNUSDTRateAsync("0", ct);

                if (usdtNgn == null)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve NGN/USDT buy rate from Bybit"
                    );

                var usdtGbp = await _rateService.GetCurrencyRateAsync(req, ct);

                if (usdtGbp == null || usdtGbp == 0)
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve USDT/GBP buy rate from Bybit"
                    );

                // Cross rate: NGN per GBP
                var ngnGbp = usdtNgn.Value / usdtGbp.Value;
                decimal markup = await GetRateMarkup("NGN/GBP") ?? 0;
                ngnGbp += markup;

                _logger.LogInformation(
                    "NGN/GBP buy rate retrieved and markup applied: {Rate}",
                    ngnGbp
                );
                return ExchangeRateResult.Success("NGN/GBP", "", ngnGbp);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching NGN/GBP buy rate: {Message}", ex.Message);
                return ExchangeRateResult.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<ExchangeRateResult> GetNGNUSDBuyRateAsync(CancellationToken ct)
        {
            try
            {
                decimal? rate = await _rateService.GetUSDTNGNBuyAverageRate(ct);
                if (rate == null)
                {
                    _logger.LogWarning("Failed to retrieve NGN/USDT buy rate from Bybit.");
                    return ExchangeRateResult.Failure(
                        "Failed to retrieve NGN/USDT buy rate from Bybit"
                    );
                }

                decimal markup = await GetRateMarkup("USDT/NGN") ?? 0;
                rate += markup;

                _logger.LogInformation(
                    "NGN/USDT buy rate retrieved and markup applied: {Rate}",
                    rate
                );
                return ExchangeRateResult.Success("NGN/USDT", "BUY", rate.Value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching NGN/USDT buy rate: {Message}", ex.Message);
                return ExchangeRateResult.Failure($"Error: {ex.Message}");
            }
        }

        public async Task<decimal?> GetRateMarkup(string currencyPair)
        {
            try
            {
                // Fetch the latest exchange rate from the database
                var exchangeRate = await _context
                    .ExchangeRateMarkup.Where(er => er.Alias == currencyPair)
                    .FirstOrDefaultAsync();

                if (exchangeRate == null)
                {
                    _logger.LogWarning(
                        "No exchange rate markup found for this currency pair: {CurrencyPair}",
                        currencyPair
                    );
                    return null; // Or throw an exception if you prefer
                }

                return exchangeRate.RateMarkup;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error fetching exchange rate markup for {currencyPair}. error details: {Message}",
                    currencyPair,
                    ex.Message
                );
                throw; // Rethrow or handle as needed
            }
        }
    }
}

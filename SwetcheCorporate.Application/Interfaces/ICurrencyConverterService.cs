using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface ICurrencyConverterService
    {
        // Sell rates (Exratetype = "1")
        Task<ExchangeRateResult> GetNGNCNYRateAsync(CancellationToken ct);
        Task<ExchangeRateResult> GetNGNCADRateAsync(CancellationToken ct);
        Task<ExchangeRateResult> GetNGNEURRateAsync(CancellationToken ct);
        Task<ExchangeRateResult> GetNGNGBPRateAsync(CancellationToken ct);
       // Task<ExchangeRateResult> GetNGNUSDRateAsync(CancellationToken ct);

        // Buy rates (Exratetype = "0")
        Task<ExchangeRateResult> GetNGNCNYBuyRateAsync(CancellationToken ct);
        Task<ExchangeRateResult> GetNGNCADBuyRateAsync(CancellationToken ct);
        Task<ExchangeRateResult> GetNGNEURBuyRateAsync(CancellationToken ct);
        Task<ExchangeRateResult> GetNGNGBPBuyRateAsync(CancellationToken ct);
        Task<ExchangeRateResult> GetNGNUSDBuyRateAsync(CancellationToken ct);
        Task<ExchangeRateResult> GetNGNUSDSellRateAsync(CancellationToken ct);
    }
}

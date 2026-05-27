using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.External;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface IBybitRateService
    {
        Task<decimal?> GetNGNUSDTRateAsync(string transtype, CancellationToken ct);
        Task<decimal?> GetCurrencyRateAsync(ByBitUSDTRateRequest req, CancellationToken ct);
        Task<FilteredResult> GetFilteredRateAsync(decimal minNgn, CancellationToken ct);
        Task<List<FilteredAd>> GetUSDTNGNBuyRates(CancellationToken ct);
        Task<decimal> GetUSDTNGNBuyAverageRate(CancellationToken ct);
        Task<decimal> GetUSDTNGNSellAverageRate(CancellationToken ct);
        Task<decimal> GetUSDTNGNSellAveragePrice(CancellationToken ct);
    }
}

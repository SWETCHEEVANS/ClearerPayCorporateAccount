using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface IFiatCurrencyConverter
    {
        Task<FiatConversionResult> ConvertAsync(
            string fromCurrency,
            decimal amount,
            string toCurrency
        );
        Task<decimal?> GetUSDCNYRatesFromFrankfurterAsync(CancellationToken ct);
        Task<List<FiatCurrency>> GetAvailableCurrenciesAsync();
        Task<Dictionary<string, decimal>> GetLatestRatesAsync(
            string baseCurrency,
            params string[] targetCurrencies
        );
        Task<FiatConversionResult> ConvertNgnToUsdAsync(decimal ngnAmount);
        Task<Dictionary<string, FiatConversionResult>> ConvertNgnToMultipleAsync(
            decimal ngnAmount,
            params string[] targetCurrencies
        );
        Task<FiatConversionResult> ConvertWithExchangeRateApi(CurrencyConversionRequest req);
    }
}

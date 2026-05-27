using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Infrastructure.Services;

public class FrankfurterCurrencyConverter : IFiatCurrencyConverter
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly IConfiguration _configuration;
    private readonly string BaseUrl;

    public FrankfurterCurrencyConverter(
        HttpClient httpClient,
        IConfiguration configuration,
        IMemoryCache cache = null
    )
    {
        _httpClient = httpClient;
        _cache = cache;
        _configuration = configuration;
        BaseUrl = _configuration["Frankfurther:BaseUrl"] ?? "https://api.frankfurter.app";
    }

    public async Task<decimal?> GetUSDCNYRatesFromFrankfurterAsync(CancellationToken ct)
    {
        string baseCurrency = "USD";
        string targetCurrency = "CNY";
        var url =
            $"https://api.frankfurter.app/latest?base={baseCurrency}&symbols={targetCurrency}";

        var response = await _httpClient.GetAsync(url, ct);

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync(ct);
        var data = JsonSerializer.Deserialize<FrankfurterResponse>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        if (data?.Rates == null || !data.Rates.TryGetValue(targetCurrency, out var rate))
            return null;

        return rate;
    }

    public async Task<FiatConversionResult> ConvertWithExchangeRateApi(
        CurrencyConversionRequest req
    )
    {
        var result = new FiatConversionResult
        {
            FromCurrency = req.BaseCurrency?.ToUpper() ?? "",
            ToCurrency = req.QuoteCurrency?.ToUpper() ?? "",
            Amount = req.BaseAmount,
            Timestamp = DateTime.UtcNow,
            Success = false,
        };

        try
        {
            // Validate input
            if (
                string.IsNullOrEmpty(result.FromCurrency) || string.IsNullOrEmpty(result.ToCurrency)
            )
            {
                result.ErrorMessage = "Invalid currency codes provided";
                return result;
            }

            var url = "https://open.er-api.com/v6/latest/USD";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                result.ErrorMessage = $"ExchangeRate-API error: {response.StatusCode}";
                return result;
            }

            var json = await response.Content.ReadAsStringAsync();

            // Deserialize with System.Text.Json
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true, // This handles snake_case to PascalCase mapping
            };

            var data = JsonSerializer.Deserialize<ExchangeRateApiResponse>(json, options);

            if (data?.Rates == null)
            {
                result.ErrorMessage = "Failed to parse ExchangeRate-API response";
                return result;
            }

            // Check if currencies exist in the rates dictionary
            if (!data.Rates.TryGetValue(result.FromCurrency, out var fromRate))
            {
                result.ErrorMessage =
                    $"Currency '{result.FromCurrency}' not supported by ExchangeRate-API";
                return result;
            }

            if (!data.Rates.TryGetValue(result.ToCurrency, out var toRate))
            {
                result.ErrorMessage =
                    $"Currency '{result.ToCurrency}' not supported by ExchangeRate-API";
                return result;
            }

            result.Rate = toRate / fromRate;
            result.ConvertedAmount = req.BaseAmount * result.Rate;
            result.Success = true;
            result.Timestamp = DateTime.UtcNow;
        }
        catch (Exception ex)
        {
            result.ErrorMessage = $"Conversion failed: {ex.Message}";
        }

        return result;
    }

    public async Task<FiatConversionResult> ConvertWithExchangeRateApi2(
        CurrencyConversionRequest req
    )
    {
        var result = new FiatConversionResult
        {
            FromCurrency = req.BaseCurrency,
            ToCurrency = req.QuoteCurrency,
            Amount = req.BaseAmount,
        };
        try
        {
            // Open access endpoint uses USD as the base currency for free requests
            var url = "https://open.er-api.com/v6/latest/USD";
            var response = await _httpClient.GetAsync(url);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                result.ErrorMessage = $"ExchangeRate-API error: {response.StatusCode}";
                return result;
            }

            var data = JsonSerializer.Deserialize<ExchangeRateApiResponse>(json);

            // Extract rates from the USD base to perform a cross-rate calculation
            if (
                data?.Rates.TryGetValue(req.BaseCurrency, out var fromRate) == true
                && data.Rates.TryGetValue(req.QuoteCurrency, out var toRate) == true
            )
            {
                // Cross rate: e.g., for NGN→EUR, it's (EUR/USD) / (NGN/USD)
                result.Rate = toRate / fromRate;
                result.ConvertedAmount = req.BaseAmount * result.Rate;
                result.Success = true;
            }
            else
            {
                result.ErrorMessage = "Currency not supported by ExchangeRate-API.";
            }
        }
        catch (Exception ex)
        {
            result.ErrorMessage = $"Request failed: {ex.Message}";
        }
        return result;
    }

    /// <summary>
    /// Converts any amount between two fiat currencies
    /// </summary>
    public async Task<FiatConversionResult> ConvertAsync(
        string fromCurrency,
        decimal amount,
        string toCurrency
    )
    {
        fromCurrency = fromCurrency.ToUpper();
        toCurrency = toCurrency.ToUpper();

        var result = new FiatConversionResult
        {
            FromCurrency = fromCurrency,
            ToCurrency = toCurrency,
            Amount = amount,
            Timestamp = DateTime.UtcNow,
        };

        try
        {
            // Same currency = rate of 1
            if (fromCurrency == toCurrency)
            {
                result.Rate = 1;
                result.ConvertedAmount = amount;
                result.Success = true;
                return result;
            }

            // Try cache first
            var cacheKey = $"FRANKFURTER_{fromCurrency}_{toCurrency}";
            if (_cache != null && _cache.TryGetValue(cacheKey, out decimal cachedRate))
            {
                result.Rate = cachedRate;
                result.ConvertedAmount = amount * cachedRate;
                result.Success = true;
                return result;
            }

            // Call Frankfurter API
            var url = $"https://api.frankfurter.app/latest?from={fromCurrency}&to={toCurrency}";

            Console.WriteLine($"Calling Frankfurter: {url}"); // Debug logging

            var response = await _httpClient.GetAsync(url);
            var json = await response.Content.ReadAsStringAsync();

            Console.WriteLine($"Frankfurter response: {json}"); // Debug logging

            if (!response.IsSuccessStatusCode)
            {
                result.Success = false;
                result.ErrorMessage = $"Frankfurter API returned {response.StatusCode}";
                return result;
            }

            // CORRECTED: Use proper Frankfurter response model
            var data = JsonSerializer.Deserialize<FrankfurterResponse>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            if (data?.Rates == null)
            {
                result.Success = false;
                result.ErrorMessage = "Failed to parse Frankfurter response";
                return result;
            }

            if (!data.Rates.TryGetValue(toCurrency, out var rate))
            {
                result.Success = false;
                result.ErrorMessage = $"Rate not found for {toCurrency}";
                return result;
            }

            result.Rate = rate;
            result.ConvertedAmount = amount * rate;
            result.Success = true;

            // Cache for 1 hour
            if (_cache != null)
            {
                _cache.Set(cacheKey, rate, TimeSpan.FromHours(1));
            }

            return result;
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.ErrorMessage = $"Conversion failed: {ex.Message}";
            return result;
        }
    }

    /// <summary>
    /// Gets all available fiat currencies from Frankfurter
    /// </summary>
    public async Task<List<FiatCurrency>> GetAvailableCurrenciesAsync()
    {
        try
        {
            var cacheKey = "FRANKFURTER_CURRENCIES";
            if (
                _cache != null
                && _cache.TryGetValue(cacheKey, out List<FiatCurrency> cachedCurrencies)
            )
            {
                return cachedCurrencies;
            }

            var url = $"{BaseUrl}/currencies";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return new List<FiatCurrency>();

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

            var currencies =
                data?.Select(kvp => new FiatCurrency { Code = kvp.Key, Name = kvp.Value }).ToList()
                ?? new List<FiatCurrency>();

            if (_cache != null)
            {
                _cache.Set(cacheKey, currencies, TimeSpan.FromDays(1));
            }

            return currencies;
        }
        catch
        {
            return new List<FiatCurrency>();
        }
    }

    /// <summary>
    /// Gets the latest rates for a base currency against multiple target currencies
    /// </summary>
    public async Task<Dictionary<string, decimal>> GetLatestRatesAsync(
        string baseCurrency,
        params string[] targetCurrencies
    )
    {
        var result = new Dictionary<string, decimal>();

        if (targetCurrencies.Length == 0)
            return result;

        try
        {
            var targets = string.Join(",", targetCurrencies);
            var url = $"{BaseUrl}/latest?from={baseCurrency}&to={targets}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return result;

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<FrankfurterLatestResponse>(json);

            if (data?.Rates != null)
            {
                foreach (var target in targetCurrencies)
                {
                    if (data.Rates.TryGetValue(target, out var rate))
                    {
                        result[target] = rate;
                    }
                }
            }

            return result;
        }
        catch
        {
            return result;
        }
    }

    /// <summary>
    /// Convenience method: Convert NGN to USD
    /// </summary>
    public async Task<FiatConversionResult> ConvertNgnToUsdAsync(decimal ngnAmount)
    {
        return await ConvertAsync("NGN", ngnAmount, "USD");
    }

    /// <summary>
    /// Convenience method: Convert NGN to multiple currencies
    /// </summary>
    public async Task<Dictionary<string, FiatConversionResult>> ConvertNgnToMultipleAsync(
        decimal ngnAmount,
        params string[] targetCurrencies
    )
    {
        var results = new Dictionary<string, FiatConversionResult>();

        foreach (var currency in targetCurrencies)
        {
            results[currency] = await ConvertAsync("NGN", ngnAmount, currency);
        }

        return results;
    }
}

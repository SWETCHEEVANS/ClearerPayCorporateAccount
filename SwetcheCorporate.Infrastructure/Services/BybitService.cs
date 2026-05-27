using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;

public class BybitService : IBybitService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly string _apiKey;
    private readonly string _apiSecret;
    private readonly IConfiguration _configuration;
    private readonly IMemoryCache _cache;

    public BybitService(HttpClient httpClient, IConfiguration configuration)
    {
        _configuration = configuration;
        _httpClient = httpClient;
        _baseUrl = configuration["Bybit:BaseUrl"] ?? "https://api-testnet.bybit.com";
        _apiKey = configuration["Bybit:ApiKey"];
        _apiSecret = configuration["Bybit:ApiSecret"];
    }

    public async Task<CurrencyConversionResult> ConvertCurrencyAsync(
       CurrencyConversionRequest reqobj
    )
    {
        var result = new CurrencyConversionResult
        {
            BaseCurrency = reqobj.BaseCurrency.ToUpper(),
            QuoteCurrency = reqobj.QuoteCurrency,
            BaseAmount = reqobj.BaseAmount,
            Timestamp = DateTime.UtcNow,
        };

        try
        {
            // If both currencies are the same, rate is 1
            if (result.BaseCurrency == result.QuoteCurrency)
            {
                result.ExchangeRate = 1;
                result.ConvertedAmount = reqobj.BaseAmount;
                result.Success = true;
                return result;
            }

            // Get USDT rates for both currencies
            var baseRateInUsdt = await GetUsdtRateAsync(result.BaseCurrency);
            var quoteRateInUsdt = await GetUsdtRateAsync(result.QuoteCurrency);

            if (baseRateInUsdt <= 0 || quoteRateInUsdt <= 0)
            {
                result.Success = false;
                result.ErrorMessage =
                    $"Could not retrieve valid rates for {(baseRateInUsdt <= 0 ? reqobj.BaseCurrency : reqobj.QuoteCurrency)}";
                return result;
            }

            // Calculate cross rate: How many QuoteCurrency for 1 BaseCurrency
            // Formula: Base/USDT ÷ Quote/USDT = Base/Quote
            result.ExchangeRate = baseRateInUsdt / quoteRateInUsdt;
            result.ConvertedAmount = reqobj.BaseAmount * result.ExchangeRate;
            result.Success = true;

            return result;
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.ErrorMessage = $"Conversion failed: {ex.Message}";
            return result;
        }
    }

    public async Task<decimal> CalculateUsdtFromNgnAsync(decimal ngnAmount)
    {
        var cacheKey = "NGN_USDT_RATE";
        if (!_cache.TryGetValue(cacheKey, out decimal ngnPerUsdt))
        {
            var rates = await GetExchangeRatesAsync(new List<string> { "NGN" });
            ngnPerUsdt = rates["NGN"];
            _cache.Set(cacheKey, ngnPerUsdt, TimeSpan.FromSeconds(30));
        }

        return ngnAmount / ngnPerUsdt;
    }

    // Helper method: Get how many USDT for 1 unit of any currency
    private async Task<decimal> GetUsdtRateAsync(string currency)
    {
        currency = currency.ToUpper();

        // If currency is already USDT, rate is 1
        if (currency == "USDT")
            return 1;

        // Try to get from cache if available
        var cacheKey = $"USDT_RATE_{currency}";
        if (_cache != null && _cache.TryGetValue(cacheKey, out decimal cachedRate))
        {
            return cachedRate;
        }

        decimal rate = 0;

        try
        {
            // Try USDT/CURRENCY pair (e.g., USDTNGN)
            var ticker = await GetTickerAsync($"USDT{currency}");
            if (ticker != null && decimal.TryParse(ticker.LastPrice, out var price) && price > 0)
            {
                rate = price; // How many currency units for 1 USDT
            }
            else
            {
                // Try CURRENCY/USDT pair (e.g., BTCUSDT, NGNUSDT)
                var inverseTicker = await GetTickerAsync($"{currency}USDT");
                if (
                    inverseTicker != null
                    && decimal.TryParse(inverseTicker.LastPrice, out var inversePrice)
                    && inversePrice > 0
                )
                {
                    rate = 1 / inversePrice; // Inverse to get USDT per currency
                }
                else
                {
                    // Try BTC bridge for fiat currencies
                    rate = await GetRateViaBTCAsync(currency);
                }
            }

            // Cache the rate for 30 seconds
            if (rate > 0 && _cache != null)
            {
                _cache.Set(cacheKey, rate, TimeSpan.FromSeconds(30));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting USDT rate for {currency}: {ex.Message}");
        }

        return rate;
    }

    public async Task<Dictionary<string, decimal>> GetExchangeRatesAsync(List<string> fiatSymbols)
    {
        var rates = new Dictionary<string, decimal>();

        foreach (var fiatSymbol in fiatSymbols)
        {
            try
            {
                var symbol = $"USDT{fiatSymbol}";
                var ticker = await GetTickerAsync(symbol);

                if (ticker != null && decimal.TryParse(ticker.LastPrice, out var price))
                {
                    rates[fiatSymbol] = price;
                }
                else
                {
                    rates[fiatSymbol] = await GetRateViaBTCAsync(fiatSymbol);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching {fiatSymbol}: {ex.Message}");
                rates[fiatSymbol] = 0;
            }
        }

        return rates;
    }

    public async Task<TickerData> GetTickerAsync(string symbol, string category = "spot")
    {
        var url = $"{_baseUrl}/v5/market/tickers?category={category}&symbol={symbol}";
        try
        {
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<BybitResponse<TickerResult>>(json);

            if (result?.RetCode == 0 && result.Result?.List != null && result.Result.List.Any())
            {
                return result.Result.List[0];
            }

            return null;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"API request failed: {ex.Message}");
            throw;
        }
    }

    public async Task<Dictionary<string, decimal>> CalculateUsdtFromFiatAsync(
        Dictionary<string, decimal> fiatAmounts
    )
    {
        var results = new Dictionary<string, decimal>();
        var rates = await GetExchangeRatesAsync(fiatAmounts.Keys.ToList());

        foreach (var (currency, amount) in fiatAmounts)
        {
            if (rates.TryGetValue(currency, out var rate) && rate > 0)
            {
                results[currency] = amount / rate;
            }
        }

        return results;
    }

    private async Task<decimal> GetRateViaBTCAsync(string fiatSymbol)
    {
        var btcUsdt = await GetTickerAsync("BTCUSDT");
        var btcFiat = await GetTickerAsync($"BTC{fiatSymbol}");

        if (btcUsdt != null && btcFiat != null)
        {
            var btcPriceInUsdt = decimal.Parse(btcUsdt.LastPrice);
            var btcPriceInFiat = decimal.Parse(btcFiat.LastPrice);
            return btcPriceInFiat / btcPriceInUsdt;
        }
        return 0;
    }
}

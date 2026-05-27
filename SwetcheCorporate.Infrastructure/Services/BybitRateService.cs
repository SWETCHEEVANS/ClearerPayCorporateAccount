using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.External;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Infrastructure.Services
{
    public class BybitRateService : IBybitRateService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<BybitRateService> _logger;

        public BybitRateService(HttpClient httpClient, ILogger<BybitRateService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<decimal?> GetNGNUSDTRateAsync(string transtype, CancellationToken ct)
        {
            var rates = await GetNGNUSDTRates(transtype, ct);

            if (rates == null || !rates.Any())
                return null;

            return rates.Average(x => x.Price);
        }

        /// <summary>
        /// Fetches the average price for BUYING USDT with NGN (User is Buyer -> Merchant is Seller).
        /// </summary>
        public async Task<decimal> GetUSDTNGNBuyAverageRate(CancellationToken ct)
        {
            _logger.LogInformation(
                "Scraping live order book to calculate wholesale BUY average rate..."
            );

            var payload = new
            {
                tokenId = "USDT",
                currencyId = "NGN",
                side = "1", // "1" = User Buys / Merchant Sells order book
                size = "20",
                page = "1",
                sortType = "1", // 🔥 "1" = Ascending (Cheapest First)
                amount = "10000000", // Direct 10M API liquidity filter
                authMaker = false,
                canTrade = true,
                payment = new string[] { },
            };

            return await FetchAndAverageRates(payload, ct);
        }

        /// <summary>
        /// Fetches the average price for SELLING USDT for NGN (User is Seller -> Merchant is Buyer).
        /// </summary>
        public async Task<decimal> GetUSDTNGNSellAverageRate(CancellationToken ct)
        {
            _logger.LogInformation(
                "Scraping live order book to calculate wholesale SELL average rate..."
            );

            var payload = new
            {
                tokenId = "USDT",
                currencyId = "NGN",
                side = "0", // "0" = User Sells / Merchant Buys order book
                size = "20",
                page = "1",
                sortType = "0", // 🔥 "0" = Descending (Highest Price First)
                amount = "10000000", // Direct 10M API liquidity filter
                authMaker = false,
                canTrade = true,
                payment = new string[] { },
            };

            return await FetchAndAverageRates(payload, ct);
        }

        /// <summary>
        /// Core calculation worker processing data streams from Bybit P2P
        /// </summary>
        private async Task<decimal> FetchAndAverageRates(object payload, CancellationToken ct)
        {
            try
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    "https://api2.bybit.com/fiat/otc/item/online"
                )
                {
                    Content = JsonContent.Create(payload),
                };

                request.Headers.Add(
                    "User-Agent",
                    "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36"
                );
                request.Headers.Add("Origin", "https://www.bybit.com");
                request.Headers.Add("Referer", "https://www.bybit.com/");

                using var response = await _httpClient.SendAsync(request, ct);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "Bybit connection failed with HTTP Status: {StatusCode}",
                        response.StatusCode
                    );
                    return decimal.Zero;
                }

                var json = await response.Content.ReadAsStringAsync(ct);

                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (
                    !root.TryGetProperty("result", out var resultNode)
                    || !resultNode.TryGetProperty("items", out var itemsNode)
                    || itemsNode.ValueKind != JsonValueKind.Array
                )
                {
                    _logger.LogWarning("Bybit returned an unexpected JSON structure.");
                    return decimal.Zero;
                }

                var validPrices = new List<decimal>();

                foreach (var item in itemsNode.EnumerateArray())
                {
                    string priceStr = item.GetProperty("price").GetString() ?? "0";
                    string maxAmountStr = item.GetProperty("maxAmount").GetString() ?? "0";
                    int successRate = item.GetProperty("recentExecuteRate").GetInt32();

                    if (
                        decimal.TryParse(priceStr, out var parsedPrice)
                        && decimal.TryParse(maxAmountStr, out var parsedMaxAmount)
                    )
                    {
                        if (successRate >= 99 && parsedMaxAmount >= 10000000m)
                        {
                            validPrices.Add(parsedPrice);
                        }
                    }
                }

                // Pull the top 3 items. Because the payload sort is fixed, this correctly captures the targeted optimal rates.
                var topThreePrices = validPrices.Take(3).ToList();

                if (!topThreePrices.Any())
                {
                    _logger.LogWarning(
                        "No ads found matching the 10M volume and 98% success parameters."
                    );
                    return decimal.Zero;
                }

                decimal averagePrice = topThreePrices.Average();
                return Math.Round(averagePrice, 2, MidpointRounding.AwayFromZero);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Exception thrown while calculating P2P rate processing window."
                );
                return decimal.Zero;
            }
        }

        /// <summary>
        /// Fetches the average price for SELLING USDT for NGN (User is Seller -> Merchant is Buyer).
        /// Returns the average of the first three qualifying prices matching all filter criteria.
        /// </summary>
        public async Task<decimal> GetUSDTNGNSellAveragePrice(CancellationToken ct)
        {
            _logger.LogInformation(
                "Scraping live order book to calculate wholesale SELL average rate..."
            );

            var payload = new
            {
                tokenId = "USDT",
                currencyId = "NGN",
                side = "0", // "0" = User Sells / Merchant Buys order book
                size = "20",
                page = "1",
                sortType = "0", // "0" = Descending (Highest Price First)
                amount = "10000000", // Direct 10M API liquidity filter
                authMaker = false,
                canTrade = true,
                payment = new string[] { },
            };

            return await FetchAndAverageFirstThreeQualifyingRates(payload, ct);
        }

        /// <summary>
        /// Fetches rates from Bybit P2P and averages the first three prices that pass all quality filters.
        /// Maintains the original sort order from the API response.
        /// </summary>
        private async Task<decimal> FetchAndAverageFirstThreeQualifyingRates(
            object payload,
            CancellationToken ct
        )
        {
            try
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    "https://api2.bybit.com/fiat/otc/item/online"
                )
                {
                    Content = JsonContent.Create(payload),
                };

                request.Headers.Add(
                    "User-Agent",
                    "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36"
                );
                request.Headers.Add("Origin", "https://www.bybit.com");
                request.Headers.Add("Referer", "https://www.bybit.com/");

                using var response = await _httpClient.SendAsync(request, ct);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "Bybit connection failed with HTTP Status: {StatusCode}",
                        response.StatusCode
                    );
                    return decimal.Zero;
                }

                var json = await response.Content.ReadAsStringAsync(ct);

                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (
                    !root.TryGetProperty("result", out var resultNode)
                    || !resultNode.TryGetProperty("items", out var itemsNode)
                    || itemsNode.ValueKind != JsonValueKind.Array
                )
                {
                    _logger.LogWarning("Bybit returned an unexpected JSON structure.");
                    return decimal.Zero;
                }

                var qualifyingPrices = new List<decimal>(capacity: 3);

                foreach (var item in itemsNode.EnumerateArray())
                {
                    // Stop once we have 3 qualifying prices
                    if (qualifyingPrices.Count >= 3)
                        break;

                    string priceStr = item.GetProperty("price").GetString() ?? "0";
                    string maxAmountStr = item.GetProperty("maxAmount").GetString() ?? "0";
                    int successRate = item.GetProperty("recentExecuteRate").GetInt32();

                    if (
                        decimal.TryParse(priceStr, out var parsedPrice)
                        && decimal.TryParse(maxAmountStr, out var parsedMaxAmount)
                    )
                    {
                        if (successRate >= 99 && parsedMaxAmount >= 10000000m)
                        {
                            qualifyingPrices.Add(parsedPrice);
                            _logger.LogDebug(
                                "Qualifying price found: {Price} NGN (Position: {Position})",
                                parsedPrice,
                                qualifyingPrices.Count
                            );
                        }
                    }
                }

                if (qualifyingPrices.Count == 0)
                {
                    _logger.LogWarning(
                        "No ads found matching the 10M volume and 98% success parameters."
                    );
                    return decimal.Zero;
                }

                if (qualifyingPrices.Count < 3)
                {
                    _logger.LogWarning(
                        "Only {Count} qualifying prices found instead of the requested 3. Averaging available prices.",
                        qualifyingPrices.Count
                    );
                }

                decimal averagePrice = qualifyingPrices.Average();
                return Math.Round(averagePrice, 2, MidpointRounding.AwayFromZero);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Exception thrown while calculating P2P rate processing window."
                );
                return decimal.Zero;
            }
        }

        public async Task<decimal?> GetCurrencyRateAsync(
            ByBitUSDTRateRequest req,
            CancellationToken ct
        )
        {
            var payload = new
            {
                tokenId = "USDT",
                currencyId = req.CurrencyCode,
                side = req.Exratetype,
                size = "50",
                page = "1",
            };

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api2.bybit.com/fiat/otc/item/online"
            )
            {
                Content = new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json"
                ),
            };

            request.Headers.Add("User-Agent", "Mozilla/5.0");
            request.Headers.Add("Origin", "https://www.bybit.com");
            request.Headers.Add("Referer", "https://www.bybit.com/");

            var response = await _httpClient.SendAsync(request, ct);

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync(ct);

            var data = JsonSerializer.Deserialize<USDTNGNResponse>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            if (data?.Result?.Items == null || !data.Result.Items.Any())
                return null;

            var prices = data
                .Result.Items.Where(ad => ad.RecentExecuteRate >= 90)
                .Select(ad =>
                {
                    if (!decimal.TryParse(ad.Price, out var price))
                        return (decimal?)null;
                    return price;
                })
                .Where(x => x.HasValue)
                .Select(x => x.Value)
                .ToList();

            if (!prices.Any())
                return null;

            return prices.Average();
        }

        public async Task<List<FilteredAd>> GetNGNUSDTRates(string transtype, CancellationToken ct)
        {
            _logger.LogInformation(
                "Fetching live Bybit P2P NGN/USDT rates. Type: {TransactionType}",
                transtype
            );

            var payload = new
            {
                tokenId = "USDT",
                currencyId = "NGN",
                side = transtype, // "0" for buy, "1" for sell
                size = "3",
                page = "1",
            };

            try
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    "https://api2.bybit.com/fiat/otc/item/online"
                )
                {
                    Content = new StringContent(
                        JsonSerializer.Serialize(payload),
                        Encoding.UTF8,
                        "application/json"
                    ),
                };

                // Anti-bot footprint headers setup
                request.Headers.Add(
                    "User-Agent",
                    "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36"
                );
                request.Headers.Add("Origin", "https://www.bybit.com");
                request.Headers.Add("Referer", "https://www.bybit.com/");

                using var response = await _httpClient.SendAsync(request, ct);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "Bybit P2P request failed with Status Code: {StatusCode}",
                        response.StatusCode
                    );
                    return new List<FilteredAd>();
                }

                var json = await response.Content.ReadAsStringAsync(ct);

                var data = JsonSerializer.Deserialize<USDTNGNResponse>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (data?.Result?.Items == null || !data.Result.Items.Any())
                {
                    _logger.LogWarning(
                        "Bybit P2P payload returned an empty directory or invalid response structure."
                    );
                    return new List<FilteredAd>();
                }

                // Clean, ultra-fast data mapping pipeline execution
                var sortedRates = data
                    .Result.Items.Select(ad =>
                    {
                        // 1. Price is still a string coming from Bybit, keep TryParse here
                        if (!decimal.TryParse(ad.Price, out var parsedPrice))
                            return null;

                        // 2. MaxAmount is still a string, keep TryParse here
                        decimal.TryParse(ad.MaxAmount, out var parsedMaxAmount);

                        // 3. 🔥 FIX: RecentExecuteRate is already a number!
                        // Simply cast it directly to a decimal, or use ad.RecentExecuteRate if it's an int.
                        decimal parsedRate = ad.RecentExecuteRate;

                        return new FilteredAd
                        {
                            Price = parsedPrice,
                            MaxAmount = parsedMaxAmount > 0 ? parsedMaxAmount : 10000000,
                            SuccessRate = (int)(parsedRate > 0 ? parsedRate : 100),
                        };
                    })
                    .OfType<FilteredAd>()
                    .OrderBy(x => x.Price)
                    .ToList();

                _logger.LogInformation(
                    "Successfully parsed and filtered {Count} active P2P ads from Bybit ledger.",
                    sortedRates.Count
                );
                return sortedRates;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An unhandled engine exception hit while compiling live peer rates parameters calculations."
                );
                return new List<FilteredAd>();
            }
        }

        public async Task<List<FilteredAd>> GetUSDTNGNBuyRates(CancellationToken ct)
        {
            _logger.LogInformation("Fetching live Bybit P2P USDT/NGN BUY rates.");

            // "0" explicitly target advertisements where users can BUY crypto with fiat cash
            var payload = new
            {
                tokenId = "USDT",
                currencyId = "NGN",
                side = "0",
                size = "3",
                page = "1",
            };

            try
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    "https://api2.bybit.com/fiat/otc/item/online"
                )
                {
                    Content = JsonContent.Create(payload), // Optimized serialization helper mapping
                };

                // Anti-bot mitigation footprints configuration headers
                request.Headers.Add(
                    "User-Agent",
                    "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36"
                );
                request.Headers.Add("Origin", "https://www.bybit.com");
                request.Headers.Add("Referer", "https://www.bybit.com/");

                using var response = await _httpClient.SendAsync(request, ct);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "Bybit P2P Buy rates request failed with Status Code: {StatusCode}",
                        response.StatusCode
                    );
                    return new List<FilteredAd>();
                }

                var json = await response.Content.ReadAsStringAsync(ct);

                var data = JsonSerializer.Deserialize<USDTNGNResponse>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (data?.Result?.Items == null || !data.Result.Items.Any())
                {
                    _logger.LogWarning(
                        "Bybit P2P Buy ledger payload returned an empty directory layout entry."
                    );
                    return new List<FilteredAd>();
                }

                // Processing the ad listings via the precise mapping rules verified earlier
                var sortedBuyRates = data
                    .Result.Items.Select(ad =>
                    {
                        // Discard item if price serialization values are corrupted
                        if (!decimal.TryParse(ad.Price, out var parsedPrice))
                            return null;

                        // Safely interpret limit thresholds parameters
                        decimal.TryParse(ad.MaxAmount, out var parsedMaxAmount);

                        // Direct numeric evaluation (no TryParse needed since it's already an int/numeric)
                        decimal parsedRate = ad.RecentExecuteRate;

                        return new FilteredAd
                        {
                            Price = parsedPrice,
                            MaxAmount = parsedMaxAmount > 0 ? parsedMaxAmount : 10000000,
                            SuccessRate = (int)(parsedRate > 0 ? parsedRate : 100),
                        };
                    })
                    .OfType<FilteredAd>() // Instantly extracts valid instances and drops null references
                    .OrderBy(x => x.Price) // Sorts lowest price up front (best execution rate for buyers)
                    .ToList();

                _logger.LogInformation(
                    "Successfully parsed {Count} active P2P Buy ads from Bybit exchange matrix ledger.",
                    sortedBuyRates.Count
                );
                return sortedBuyRates;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "A critical engine exception interrupted the Bybit P2P Buy rates parsing transaction channel loop."
                );
                return new List<FilteredAd>();
            }
        }

        public async Task<FilteredResult> GetFilteredRateAsync(decimal minNgn, CancellationToken ct)
        {
            var payload = new
            {
                tokenId = "USDT",
                currencyId = "NGN",
                side = "1", // sell
                size = "50",
                page = "1",
            };

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api2.bybit.com/fiat/otc/item/online"
            )
            {
                Content = new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json"
                ),
            };

            request.Headers.Add("User-Agent", "Mozilla/5.0");
            request.Headers.Add("Origin", "https://www.bybit.com");
            request.Headers.Add("Referer", "https://www.bybit.com/");

            var response = await _httpClient.SendAsync(request, ct);

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync(ct);

            var data = JsonSerializer.Deserialize<USDTNGNResponse>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            if (data?.Result?.Items == null || !data.Result.Items.Any())
                return null;

            return FilterAndCompute(data, minNgn);
        }

        private FilteredResult FilterAndCompute(USDTNGNResponse data, decimal minNgn)
        {
            if (data?.Result?.Items == null)
                return new FilteredResult();

            var validAds = data
                .Result.Items.Select(ad =>
                {
                    if (!decimal.TryParse(ad.Price, out var price))
                        return null;

                    if (!decimal.TryParse(ad.MaxAmount, out var maxAmount))
                        return null;

                    return new FilteredAd
                    {
                        Price = price,
                        MaxAmount = maxAmount,
                        SuccessRate = ad.RecentExecuteRate,
                    };
                })
                .Where(x => x != null && x.SuccessRate >= 90 && x.MaxAmount >= minNgn)
                .OrderBy(x => x.Price) // cheapest first
                .ToList();

            if (validAds.Count == 0)
                return new FilteredResult();

            // 🔥 Pick top 3 most relevant ads
            var topAds = validAds.Take(3).ToList();

            // 🔥 Compute average price
            var averagePrice = topAds.Average(x => x.Price);

            return new FilteredResult { TopAds = topAds, AveragePrice = averagePrice };
        }
    }
}

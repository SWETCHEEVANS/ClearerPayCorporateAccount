using System.Text.Json.Serialization;

namespace SwetcheCorporate.Application.DTOs.External
{
    public class BybitResponse
    {
        public BybitResult Result { get; set; }
    }

    public class BybitResult
    {
        public List<BybitAd> Items { get; set; }
    }

    public class BybitAd
    {
        public string Price { get; set; }
        public string MinOrderAmount { get; set; }
        public string MaxOrderAmount { get; set; }
        public double RecentExecuteRate { get; set; }
    }

    public class USDTNGNResponse
    {
        [JsonPropertyName("result")]
        public Result Result { get; set; }
    }

    public class Result
    {
        [JsonPropertyName("items")]
        public List<Item> Items { get; set; }
    }

    public class Item
    {
        public string Id { get; set; }
        public string Price { get; set; }
        public string MinAmount { get; set; }
        public string MaxAmount { get; set; }
        public int RecentExecuteRate { get; set; }
        public string Quantity { get; set; }
        public string TokenId { get; set; }
        public string CurrencyId { get; set; }
    }

    public class FilteredAd
    {
        public decimal Price { get; set; }
        public decimal MaxAmount { get; set; }
        public int SuccessRate { get; set; }
    }

    public class RateResponse
    {
        public string Pair { get; set; } = "NGN/USDT";
        public decimal MinAmount { get; set; }
        public List<FilteredAd> Ads { get; set; } = new();
        public decimal? AveragePrice { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class FilteredResult
    {
        public List<FilteredAd> TopAds { get; set; } = new();
        public decimal? AveragePrice { get; set; }
    }
}

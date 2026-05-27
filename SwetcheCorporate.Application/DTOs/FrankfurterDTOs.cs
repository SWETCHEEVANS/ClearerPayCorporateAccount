using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SwetcheCorporate.Application.DTOs
{
    public class FrankfurterDTOs { }

    public class FrankfurterLatestResponse
    {
        public decimal Amount { get; set; }
        public string Base { get; set; }
        public string Date { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }
    }

    public class FiatConversionResult
    {
        public bool Success { get; set; }
        public string FromCurrency { get; set; }
        public string ToCurrency { get; set; }
        public decimal Amount { get; set; }
        public decimal Rate { get; set; }
        public decimal ConvertedAmount { get; set; }
        public DateTime Timestamp { get; set; }
        public string ErrorMessage { get; set; }

        public string Description =>
            Success
                ? $"{Amount:N2} {FromCurrency} = {ConvertedAmount:N2} {ToCurrency} (Rate: 1 {FromCurrency} = {Rate:N6} {ToCurrency})"
                : $"Conversion failed: {ErrorMessage}";
    }

    public class FrankfurterResponse
    {
        public decimal Amount { get; set; }
        public string Base { get; set; }
        public string Date { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }
    }

    public class FiatCurrency
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }

    public class ExchangeRateApiResponse1
    {
        [JsonPropertyName("result")]
        public string Result { get; set; }

        [JsonPropertyName("provider")]
        public string Provider { get; set; }

        [JsonPropertyName("documentation")]
        public string Documentation { get; set; }

        [JsonPropertyName("terms_of_use")]
        public string TermsOfUse { get; set; }

        [JsonPropertyName("time_last_update_unix")]
        public long TimeLastUpdateUnix { get; set; }

        [JsonPropertyName("time_last_update_utc")]
        public string TimeLastUpdateUtc { get; set; }

        [JsonPropertyName("time_next_update_unix")]
        public long TimeNextUpdateUnix { get; set; }

        [JsonPropertyName("time_next_update_utc")]
        public string TimeNextUpdateUtc { get; set; }

        [JsonPropertyName("time_eol_unix")]
        public long TimeEolUnix { get; set; }

        [JsonPropertyName("base_code")]
        public string BaseCode { get; set; }

        [JsonPropertyName("rates")]
        public Dictionary<string, decimal> Rates { get; set; }
    }

    public class ExchangeRateApiResponse
{
    [JsonPropertyName("result")]
    public string Result { get; set; }
    
    [JsonPropertyName("base_code")]
    public string BaseCode { get; set; }
    
    [JsonPropertyName("rates")]
    public Dictionary<string, decimal> Rates { get; set; }
}
}

namespace SwetcheCorporate.Application.DTOs
{
    public class CurrencyConversionResult
    {
        public bool Success { get; set; }
        public string BaseCurrency { get; set; }
        public string QuoteCurrency { get; set; }
        public decimal BaseAmount { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal ConvertedAmount { get; set; }
        public DateTime Timestamp { get; set; }
        public string ErrorMessage { get; set; }

        // Human-readable description
        public string Description =>
            Success
                ? $"{BaseAmount:N2} {BaseCurrency} = {ConvertedAmount:N2} {QuoteCurrency} (Rate: 1 {BaseCurrency} = {ExchangeRate:N6} {QuoteCurrency})"
                : $"Conversion failed: {ErrorMessage}";
    }

    public class CurrencyConversionRequest
    {
        public required string BaseCurrency { get; set; }
        public required decimal BaseAmount { get; set; }
        public string QuoteCurrency { get; set; }
    }
}

namespace SwetcheCorporate.Application.DTOs
{
    public record CurrencySwapRequest(
        string SwetcheID,
        string BaseCurrency,
        decimal ExchangeRate,
        string QuotedCurrency,
        decimal Volume
    );

    public record CurrencySwapResponse
    {
        public long Id { get; init; }
        public string Reference { get; init; } = string.Empty;
        public decimal AmountCredited { get; init; }
        public decimal RateUsed { get; init; }
    }
}

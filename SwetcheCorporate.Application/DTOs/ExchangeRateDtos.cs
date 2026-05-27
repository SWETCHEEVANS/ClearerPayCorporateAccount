namespace SwetcheCorporate.Application.DTOs;

public class ExchangeRateDtos
{
    public required string BaseCurrency { get; set; }
    public required string TargetCurrency { get; set; }
    public required decimal RateMarkup { get; set; }
    public required string Alias { get; set; }
}

public class CreateExchangeRateMarkup : ExchangeRateDtos
{
    public required string User { get; set; }
}

public class UpdateExchangeRateMarkup : ExchangeRateDtos
{
    public required string UpdateBy { get; set; }
}

public class ByBitUSDTRateRequest 
{
    public required string CurrencyCode { get; set; }
    public required string Exratetype { get; set; }
}

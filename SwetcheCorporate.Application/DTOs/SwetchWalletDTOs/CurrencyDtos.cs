namespace SwetcheCorporate.Application.DTOs.SwetchWalletDTOs
{
    public record CreateCurrencyDto(string Code, string Name, decimal ExchangeRateToNGN);

    public record CurrencyResponseDto(
        string Code,
        string Name,
        decimal ExchangeRateToNGN,
        bool IsActive
    );

    public record UpdateCurrencyRateDto(decimal NewRate);
}

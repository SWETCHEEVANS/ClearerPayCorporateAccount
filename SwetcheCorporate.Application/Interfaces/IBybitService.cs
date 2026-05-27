using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface IBybitService
    {
        Task<CurrencyConversionResult> ConvertCurrencyAsync(CurrencyConversionRequest reqobj);
    }
}

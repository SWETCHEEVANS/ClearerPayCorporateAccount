using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface IExchangeRateService
    {
        Task<ServiceResponse<bool>> CreateMarkup(
            CreateExchangeRateMarkup request,
            CancellationToken ct = default
        );

        Task<ServiceResponse<List<ExchangeRateMarkup>>> GetAllExchangeRateMarkupAsync(
            CancellationToken ct = default
        );

        Task<ServiceResponse<bool>> RemoveMarkupAsync(string alias, CancellationToken ct = default);

        Task<ServiceResponse<ExchangeRateMarkup>> GetExchangeRateByAliasAsync(
            string alias,
            CancellationToken ct = default
        );

        Task<ServiceResponse<bool>> UpdateExchangeRateMarkupAsync(
            string alias,
            UpdateExchangeRateMarkup request,
            CancellationToken ct = default
        );
    }
}

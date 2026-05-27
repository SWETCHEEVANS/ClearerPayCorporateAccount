using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface ICurrencySwapService
    {
        Task<ServiceResponse<CurrencySwapResponse>> ExecuteSwapAsync(CurrencySwapRequest request);
        Task<ServiceResponse<List<CurrencySwap>>> GetAllSwapsAsync(int page = 1, int pageSize = 20);
        Task<ServiceResponse<List<CurrencySwap>>> GetCustomerSwapHistoryAsync(string swetcheId);
    }
}

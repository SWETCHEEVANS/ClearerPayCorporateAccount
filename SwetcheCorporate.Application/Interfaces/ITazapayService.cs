using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.Tazapay;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface ITazapayService
    {
        Task<ServiceResponse<TazapayEntityResponse>> CreateTazapayEntityAsync(
            TazapayEntityRequest payload
        );
        Task<ServiceResponse<TazapayCollectionResponse>> CreateVirtualAccountAsync(
            TazapayCollectionRequest request
        );
        Task<ServiceResponse<TazapayBalanceResponse>> GetTazapayBalanceAsync(
            TazapayBalanceRequest request
        );
        Task<ServiceResponse<TazapayPayoutResponse>> ProcessExternalPayoutAsync(
            TazapayPayoutRequest req
        );
        Task<ServiceResponse<PayoutQuoteResponse>> GetPayoutQuoteAsync(TazapayQuoteRequest request);
        Task<ServiceResponse<TazapayConfirmResponse>> ConfirmPayoutAsync(TazapayConfirmRequest req);
        Task<ServiceResponse<GetTazapayBeneficiaryResponse>> GetBeneficiaryAsync(
            string beneficiaryId,
            CancellationToken ct
        );
        Task<ServiceResponse<CreateTazapayBeneficiaryResponse>> CreateBeneficiaryAsync(
            CreateTazapayBeneficiaryRequest dto,
            CancellationToken ct
        );
        Task<ServiceResponse<TazapayPayoutQuoteResponse>> CreatePayoutQuoteAsync(
            CreateTazapayBeneficiaryRequest dto,
            CancellationToken ct
        );
    }
}

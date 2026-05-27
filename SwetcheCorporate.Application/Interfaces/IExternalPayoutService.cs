using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface IExternalPayoutService
    {
        Task<ServiceResponse<Guid>> RequestPayoutAsync(ExternalPayoutDto request, string User);
        Task<ServiceResponse<bool>> ComplianceApprovePayoutAsync(PayoutApprovalDto request);
        Task<ServiceResponse<bool>> RejectPayoutAsync(PayoutRejectionDto request);
        Task<ServiceResponse<ExternalPayouts>> GetPendingPayoutRequestByTransactionIdAsync(
            Guid reference
        );
        Task<ServiceResponse<List<ExternalPayouts>>> GetCustomerPayoutHistoryAsync(
            string swetcheId
        );
        Task<ServiceResponse<bool>> OperationsApprovedPayoutAsync(PayoutApprovalDto request);
        Task<ServiceResponse<bool>> CancelPayoutRequestAsync(CancelPayoutDto request);
        Task<ServiceResponse<List<ExternalPayouts>>> GetAllExternalPayoutsAsync(
            string? status = null,
            int page = 1,
            int pageSize = 50
        );
    }
}

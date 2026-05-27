using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface INGNExternalPayoutService
    {
        Task<ServiceResponse<Guid>> RequestPayoutAsync(InternalPayoutDto request, string User);
        Task<ServiceResponse<bool>> ApprovePayoutAsync(PayoutApprovalDto request);
        Task<ServiceResponse<bool>> RejectPayoutAsync(PayoutRejectionDto request);
        Task<ServiceResponse<InternalPayouts>> GetPendingPayoutRequestByTransactionIdAsync(
            Guid reference
        );
        Task<ServiceResponse<List<InternalPayouts>>> GetCustomerPayoutHistoryAsync(
            string swetcheId
        );
        Task<ServiceResponse<bool>> CancelPayoutRequestAsync(CancelPayoutDto request);
        Task<ServiceResponse<List<InternalPayouts>>> GetAllInternalPayoutsAsync(
            string? status = null,
            int page = 1,
            int pageSize = 50
        );
    }
}

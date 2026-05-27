using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface IPayoutMasterService
    {
        Task<ServiceResponse<List<PayoutMgr>>> GetAllPayoutsRequests();
        Task<ServiceResponse<bool>> CancelPayoutRequest(CancelPayoutDto request);
        Task<ServiceResponse<PayoutMgr>> GetPayoutDetailsByTransactionId(GetPayoutDto request);
        Task<ServiceResponse<bool>> RejectPayoutAsync(PayoutRejectionDto request);
        Task<ServiceResponse<bool>> ComplianceApprovedPayoutAsync(PayoutApprovalDto request);
        Task<ServiceResponse<bool>> OperationApprovedPayoutAsync(PayoutApprovalDto request);
    }
}

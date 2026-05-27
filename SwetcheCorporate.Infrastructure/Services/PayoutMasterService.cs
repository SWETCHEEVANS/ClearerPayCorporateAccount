using Microsoft.EntityFrameworkCore;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Infrastructure.Services
{
    public class PayoutMasterService : IPayoutMasterService
    {
        public readonly IInternalPayoutService _internalPayoutService;
        public readonly IExternalPayoutService _externalPayoutService;
        public readonly ISwetchDbContext _context;

        public PayoutMasterService(
            ISwetchDbContext context,
            IInternalPayoutService internalPayoutService,
            IExternalPayoutService externalPayoutService
        )
        {
            _context = context;
            _internalPayoutService = internalPayoutService;
            _externalPayoutService = externalPayoutService;
        }

        public async Task<ServiceResponse<List<PayoutMgr>>> GetAllPayoutsRequests()
        {
            try
            {
                var payoutdetails = await _context.PayoutMgrs.ToListAsync();
                if (payoutdetails == null || payoutdetails.Count == 0)
                {
                    return new ServiceResponse<List<PayoutMgr>>
                    {
                        Code = 404,
                        Message = "Payout not found",
                        Data = null,
                    };
                }
                return new ServiceResponse<List<PayoutMgr>>
                {
                    Code = 200,
                    Message = "Payout details fetch successfully!",
                    Data = payoutdetails,
                };
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return new ServiceResponse<List<PayoutMgr>>
                {
                    Code = 500,
                    Message = $"An error occurred while processing the payout: {ex.Message}",
                    Data = null,
                };
            }
        }

        public async Task<ServiceResponse<bool>> CancelPayoutRequest(CancelPayoutDto request)
        {
            try
            {
                var payoutdetails = await GetPayoutDetails(request.TransactionReference.ToString());
                if (request.TransactionReference == null || payoutdetails.Data == null)
                {
                    return new ServiceResponse<bool>
                    {
                        Code = 404,
                        Message = "Payout not found",
                        Data = false,
                    };
                }
                if (payoutdetails.Data.PayoutType == "EXTERNAL") // Assuming IsInternal is a property to distinguish payout types
                {
                    var result = await _externalPayoutService.CancelPayoutRequestAsync(request);
                    return result;
                }
                else
                {
                    var result = await _internalPayoutService.CancelPayoutRequestAsync(request);
                    return result;
                }
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return new ServiceResponse<bool>
                {
                    Code = 500,
                    Message = $"An error occurred while processing the payout: {ex.Message}",
                    Data = false,
                };
            }
        }

        public async Task<ServiceResponse<PayoutMgr>> GetPayoutDetailsByTransactionId(
            GetPayoutDto request
        )
        {
            try
            {
                var payoutdetails = await GetPayoutDetails(request.TransactionReference.ToString());
                if (request.TransactionReference == null || payoutdetails.Data == null)
                {
                    return new ServiceResponse<PayoutMgr>
                    {
                        Code = 404,
                        Message = "Payout not found",
                        Data = null,
                    };
                }
                return new ServiceResponse<PayoutMgr>
                {
                    Code = 200,
                    Message = "Payout details fetch successfully!",
                    Data = payoutdetails.Data,
                };
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return new ServiceResponse<PayoutMgr>
                {
                    Code = 500,
                    Message = $"An error occurred while processing the payout: {ex.Message}",
                    Data = null,
                };
            }
        }

        public async Task<ServiceResponse<bool>> RejectPayoutAsync(PayoutRejectionDto request)
        {
            try
            {
                var payoutdetails = await GetPayoutDetails(request.TransactionReference.ToString());
                if (request.TransactionReference == null || payoutdetails.Data == null)
                {
                    return new ServiceResponse<bool>
                    {
                        Code = 404,
                        Message = "Payout not found",
                        Data = false,
                    };
                }
                if (payoutdetails.Data.PayoutType == "EXTERNAL") // Assuming IsInternal is a property to distinguish payout types
                {
                    var result = await _externalPayoutService.RejectPayoutAsync(request);
                    return result;
                }
                else
                {
                    var result = await _internalPayoutService.RejectPayoutAsync(request);
                    return result;
                }
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return new ServiceResponse<bool>
                {
                    Code = 500,
                    Message = $"An error occurred while processing the payout: {ex.Message}",
                    Data = false,
                };
            }
        }

        public async Task<ServiceResponse<bool>> OperationApprovedPayoutAsync(
            PayoutApprovalDto request
        )
        {
            try
            {
                var payoutdetails = await GetPayoutDetails(request.TransactionReference.ToString());
                if (request.TransactionReference == null || payoutdetails.Data == null)
                {
                    return new ServiceResponse<bool>
                    {
                        Code = 404,
                        Message = "Payout not found",
                        Data = false,
                    };
                }
                if (payoutdetails.Data.PayoutType == "EXTERNAL") // Assuming IsInternal is a property to distinguish payout types
                {
                    var result = await _externalPayoutService.OperationsApprovedPayoutAsync(
                        request
                    );
                    return result;
                }
                else
                {
                    var result = await _internalPayoutService.OperationsApprovedPayoutAsync(
                        request
                    );
                    return result;
                }
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return new ServiceResponse<bool>
                {
                    Code = 500,
                    Message =
                        $"An error occurred while processing the payout approval: {ex.Message}",
                    Data = false,
                };
            }
        }

        public async Task<ServiceResponse<bool>> ComplianceApprovedPayoutAsync(
            PayoutApprovalDto request
        )
        {
            try
            {
                var payoutdetails = await GetPayoutDetails(request.TransactionReference.ToString());
                if (request.TransactionReference == null || payoutdetails.Data == null)
                {
                    return new ServiceResponse<bool>
                    {
                        Code = 404,
                        Message = "Payout not found",
                        Data = false,
                    };
                }
                if (payoutdetails.Data.PayoutType == "EXTERNAL") // Assuming IsInternal is a property to distinguish payout types
                {
                    var result = await _externalPayoutService.ComplianceApprovePayoutAsync(request);
                    return result;
                }
                else
                {
                    var result = await _internalPayoutService.ComplianceApprovePayoutAsync(request);
                    return result;
                }
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return new ServiceResponse<bool>
                {
                    Code = 500,
                    Message =
                        $"An error occurred while processing the payout approval: {ex.Message}",
                    Data = false,
                };
            }
        }

        public async Task<ServiceResponse<PayoutMgr>> GetPayoutDetails(string payoutId)
        {
            try
            {
                var payout = await _context.PayoutMgrs.FindAsync(payoutId);
                if (payout == null)
                {
                    return new ServiceResponse<PayoutMgr>
                    {
                        Code = 404,
                        Message = "Payout not found",
                        Data = null,
                    };
                }

                return new ServiceResponse<PayoutMgr>
                {
                    Code = 200,
                    Message = "Payout details fetch successfully!",
                    Data = payout,
                };
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return new ServiceResponse<PayoutMgr>
                {
                    Code = 500,
                    Message = $"An error occurred while processing the payout: {ex.Message}",
                    Data = null,
                };
            }
        }
    }
}

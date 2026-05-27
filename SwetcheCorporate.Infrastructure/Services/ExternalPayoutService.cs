using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.Tazapay;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;
using SwetcheCorporate.Infrastructure.Data;

namespace SwetcheCorporate.Infrastructure.Services
{
    public class ExternalPayoutService : IExternalPayoutService
    {
        private readonly IWalletService _walletService;
        private readonly ITazapayService _tazapayService;
        private readonly ITransactionService _ngnPayoutservice;
        private readonly SwetchDbContext _context;
        private readonly ILogger<ExternalPayoutService> _logger;

        public ExternalPayoutService(
            IWalletService walletService,
            ITazapayService tazapayService,
            SwetchDbContext context,
            ITransactionService ngnPayoutservice,
            ILogger<ExternalPayoutService> logger
        )
        {
            _walletService = walletService;
            _tazapayService = tazapayService;
            _ngnPayoutservice = ngnPayoutservice;
            _context = context;
            _logger = logger;
        }

        public async Task<ServiceResponse<Guid>> RequestPayoutAsync(
            ExternalPayoutDto request,
            string User
        )
        {
            try
            {
                var externalref = _context
                    .ExternalReferences.Where(x => x.SwetcheID == request.SwetcheID)
                    .FirstOrDefaultAsync();

                if (externalref == null)
                {
                    return new ServiceResponse<Guid>
                    {
                        Code = 404,
                        Message = "No Entity ID Found for this Customer",
                    };
                }

                // 1. Validate Balance before allowing the request
                var wallet = await _tazapayService.GetTazapayBalanceAsync(
                    new TazapayBalanceRequest { currency = request.currency }
                );

                if (wallet == null)
                    return new ServiceResponse<Guid>
                    {
                        Code = 404,
                        Message =
                            $"Unable to fetch {request.currency} walelt account balance for this User",
                    };

                if (wallet.Data.data.net.amount < request.TotalDebitAmount)
                    return new ServiceResponse<Guid>
                    {
                        Code = 400,
                        Message = "Insufficient wallet balance to request payout.",
                    };

                var transactionid = Guid.NewGuid();
                DateTime Date = DateTime.UtcNow;
                // 2. Create Payout Record
                var payout = new ExternalPayouts
                {
                    TransactionId = transactionid,
                    Date = Date,
                    SwetcheID = request.SwetcheID,
                    SourceWalletAccount = request.SourceWalletAccount,
                    currency = request.currency,
                    beneficiary = request.beneficiary,
                    beneficiary_details = request.beneficiary_details,
                    on_behalf_of = request.on_behalf_of,
                    amount = request.amount,
                    charge_type = request.charge_type,
                    holding_currency = request.holding_currency,
                    purpose = request.purpose,
                    reference_id = transactionid.ToString(),
                    transaction_description = request.transaction_description,
                    quote = request.quote,
                    type = request.type,
                    TotalDebitAmount = request.TotalDebitAmount,
                };
                _context.ExternalPayouts.Add(payout);

                var payoutMgr = new PayoutMgr
                {
                    TransactionId = transactionid,
                    Date = Date,
                    PayoutType = "EXTERNAL",
                    RequestAt = DateTime.UtcNow,
                    RequestedBy = User,
                    TransactionStatus = "PENDING APPROVAL",
                };
                _context.PayoutMgrs.Add(payoutMgr);

                await _context.SaveChangesAsync();

                return new ServiceResponse<Guid>
                {
                    Code = 200,
                    Data = transactionid,
                    Message = "Payout request submitted for approval.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error creating payout request for user {User}",
                    request.SwetcheID
                );
                return new ServiceResponse<Guid> { Code = 500, Message = "Internal server error." };
            }
        }

        public async Task<ServiceResponse<TazapayPayoutResponse>> ProcessTazapayPayoutAsync(
            ExternalPayoutsDTO dto,
            CancellationToken ct = default
        )
        {
            try
            {
                // 1. Internal Validation & Debit
                // This calls the balanced OutflowAsync we refactored earlier.
                // It ensures the Master Wallet is credited while the User is debited.
                var internalTxId = await _walletService.DebitCustomerWalletAsync(
                    new WalletTransRequest
                    {
                        accountNumber = dto.SourceWalletAccount,
                        amount = dto.amount,
                        reference = dto.reference_id,
                    } // Your internal unique ID for this request
                );

                // 2. Prepare Tazapay Payout Request
                var tazapayRequest = new TazapayPayoutRequest
                {
                    beneficiary = dto.beneficiary,
                    amount = dto.amount,
                    beneficiary_details = dto.beneficiary_details,
                    charge_type = dto.charge_type,
                    currency = dto.currency,
                    holding_currency = dto.holding_currency,
                    purpose = dto.purpose,
                    quote = dto.quoteId,
                    transaction_description = dto.transaction_description,
                    reference_id = dto.reference_id,
                    on_behalf_of = dto.on_behalf_of, // Required if FX is involved
                };

                // 3. Call Tazapay API
                var tazapayResponse = await _tazapayService.ProcessExternalPayoutAsync(
                    tazapayRequest
                );

                if (tazapayResponse.Code == 200 && tazapayResponse.Data != null)
                {
                    return new ServiceResponse<TazapayPayoutResponse>
                    {
                        Code = 200,
                        Data = tazapayResponse.Data,
                        Message = "Payout initiated successfully.",
                    };
                }

                // 5. ERROR HANDLING: If Tazapay fails, we must decide to Rollback or Flag for Admin
                _logger.LogError(
                    "Tazapay Payout Failed for Tx: {Id}. Manual reconciliation required.",
                    internalTxId
                );

                // Note: In a production environment, you might trigger a 'Refund' inflow
                // here if the API failure is definitive (e.g., validation error).
                return new ServiceResponse<TazapayPayoutResponse>
                {
                    Code = tazapayResponse.Code,
                    Message = $"External Provider Error: {tazapayResponse.Message}",
                    Data = tazapayResponse.Data,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Payout processing crashed for {Acc}",
                    dto.SourceWalletAccount
                );
                return new ServiceResponse<TazapayPayoutResponse>
                {
                    Code = 500,
                    Message = "Internal System Error during payout.",
                };
            }
        }

        public async Task<ServiceResponse<bool>> OperationsApprovedPayoutAsync(
            PayoutApprovalDto request
        )
        {
            var payout = await _context.PayoutMgrs.FirstOrDefaultAsync(p =>
                p.TransactionId == request.TransactionReference
            );

            if (payout == null)
                return new ServiceResponse<bool>
                {
                    Code = 404,
                    Message =
                        $"No payout request found with this reference ({request.TransactionReference})",
                };

            payout.TransactionStatus = "PCA";
            payout.UpdatedBy = request.User;
            payout.UpdatedAt = DateTime.UtcNow;
            payout.Remark = "OPERATION APPROVED";
            await _context.SaveChangesAsync();
            return new ServiceResponse<bool>
            {
                Code = 200,
                Message = "Payout request approved successfully! Now pending Compliance Approval.",
            };
        }

        // STAGE 2: Approval & Execution (Checker)
        public async Task<ServiceResponse<bool>> ComplianceApprovePayoutAsync(
            PayoutApprovalDto request
        )
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var payout = await _context.PayoutMgrs.FirstOrDefaultAsync(p =>
                    p.TransactionId == request.TransactionReference
                );
                // 1. Fetch record
                var pd = await _context.ExternalPayouts.FirstOrDefaultAsync(p =>
                    p.TransactionId == request.TransactionReference
                );

                if (payout == null)
                    return new ServiceResponse<bool>
                    {
                        Code = 404,
                        Message = "Payout record not found.",
                    };

                if (payout.TransactionStatus != "Pending Approval")
                    return new ServiceResponse<bool>
                    {
                        Code = 400,
                        Message = "Only pending transactions can be approved.",
                    };

                // 2. Final Balance Check (Immediate before outflow)
                var wallet = await _walletService.GetCustomerBalanceAsync(
                    new ExternalBalanceRequest { accountNumber = pd.SourceWalletAccount }
                );

                if (wallet.Data.Balance < pd.TotalDebitAmount)
                {
                    payout.TransactionStatus = "Failed: Insufficient Funds";
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return new ServiceResponse<bool>
                    {
                        Code = 400,
                        Message = "User no longer has sufficient funds.",
                    };
                }

                // 4. Debit Wallet
                var debitSuccess = await _walletService.DebitCustomerWalletAsync(
                    new WalletTransRequest
                    {
                        accountNumber = wallet.Data.AccountNumber,
                        amount = pd.TotalDebitAmount,
                        reference = payout.TransactionId.ToString(),
                    }
                );
                if (!debitSuccess.IsSuccess)
                {
                    return new ServiceResponse<bool>
                    {
                        Code = 400,
                        Data = false,
                        Message = "Wallet debit failed! Customer wallet could not be debited!",
                    };
                }

                var tazapayRequest = new ExternalPayoutsDTO
                {
                    beneficiary = pd.beneficiary,
                    amount = pd.amount,
                    beneficiary_details = pd.beneficiary_details,
                    charge_type = pd.charge_type,
                    currency = pd.currency,
                    holding_currency = pd.holding_currency,
                    purpose = pd.purpose,
                    quoteId = pd.quote,
                    transaction_description = pd.transaction_description,
                    reference_id = pd.reference_id,
                    on_behalf_of = pd.on_behalf_of, // Required if FX is involved
                };

                var exepayoutresp = await ProcessTazapayPayoutAsync(tazapayRequest);
                if (exepayoutresp.Code == 200)
                {
                    // 5. Finalize record
                    payout.TransactionStatus = "Completed";
                    payout.UpdatedBy = request.User;
                    payout.UpdatedAt = DateTime.UtcNow;
                    payout.Remark = "COMPLIANCE APPROVED";

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return new ServiceResponse<bool>
                    {
                        Code = 200,
                        Data = true,
                        Message = "Payout approved and funds dispatched.",
                    };
                }
                else
                {
                    // refund the customer
                    var creditSuccess = await _walletService.CreditCustomerWalletAsync(
                        new WalletTransRequest
                        {
                            accountNumber = wallet.Data.AccountNumber,
                            amount = pd.TotalDebitAmount,
                            reference = payout.TransactionId.ToString(),
                        }
                    );
                    if (!creditSuccess.IsSuccess)
                    {
                        return new ServiceResponse<bool>
                        {
                            Code = 400,
                            Data = false,
                            Message =
                                "Wallet refund failed! Customer wallet could not be refunded!",
                        };
                    }
                }
                return new ServiceResponse<bool>
                {
                    Code = 401,
                    Data = false,
                    Message = "Payout request approval Failed! Please retry the approval",
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(
                    ex,
                    "Payout approval failed for ref {Ref}",
                    request.TransactionReference
                );
                return new ServiceResponse<bool>
                {
                    Code = 500,
                    Message = "Payout execution failed. Transaction rolled back.",
                };
            }
        }

        public async Task<ServiceResponse<bool>> CancelPayoutRequestAsync(CancelPayoutDto request)
        {
            var payout = await _context.PayoutMgrs.FirstOrDefaultAsync(p =>
                p.TransactionId == request.TransactionReference
            );

            if (payout == null)
                return new ServiceResponse<bool>
                {
                    Code = 404,
                    Message = "this payout request deos not exist!",
                };

            payout.TransactionStatus = "Cancelled";
            payout.UpdatedAt = DateTime.UtcNow;
            payout.Remark = "Cancelled By the Customer";

            await _context.SaveChangesAsync();
            return new ServiceResponse<bool> { Code = 200, Message = "Payout request rejected." };
        }

        public async Task<ServiceResponse<bool>> RejectPayoutAsync(PayoutRejectionDto request)
        {
            var payout = await _context.PayoutMgrs.FirstOrDefaultAsync(p =>
                p.TransactionId == request.TransactionReference
            );

            if (payout == null)
                return new ServiceResponse<bool>
                {
                    Code = 404,
                    Message =
                        $"No payout request found with this reference ({request.TransactionReference})",
                };

            payout.TransactionStatus = "Rejected";
            payout.UpdatedBy = request.User;
            payout.UpdatedAt = DateTime.UtcNow;
            payout.Remark = request.Reason;

            await _context.SaveChangesAsync();
            return new ServiceResponse<bool> { Code = 200, Message = "Payout request rejected." };
        }

        // --- Retrieval Methods ---

        public async Task<ServiceResponse<List<ExternalPayouts>>> GetCustomerPayoutHistoryAsync(
            string swetcheId
        )
        {
            var history = await _context
                .ExternalPayouts.AsNoTracking()
                .Where(p => p.SwetcheID == swetcheId)
                .OrderByDescending(p => p.Date)
                .ToListAsync();

            return new ServiceResponse<List<ExternalPayouts>> { Code = 200, Data = history };
        }

        public async Task<
            ServiceResponse<ExternalPayouts>
        > GetPendingPayoutRequestByTransactionIdAsync(Guid reference)
        {
            var payout = await _context
                .ExternalPayouts.AsNoTracking()
                .FirstOrDefaultAsync(p => p.TransactionId == reference);
            return payout == null
                ? new ServiceResponse<ExternalPayouts> { Code = 404 }
                : new ServiceResponse<ExternalPayouts> { Code = 200, Data = payout };
        }

        public async Task<ServiceResponse<List<ExternalPayouts>>> GetAllExternalPayoutsAsync(
            string? status = null,
            int page = 1,
            int pageSize = 50
        )
        {
            try
            {
                // 1. Start with the base query
                var query = _context.ExternalPayouts.AsNoTracking().AsQueryable();

                // 3. Apply Pagination and Sorting (Newest first)
                var payouts = await query
                    .OrderByDescending(p => p.Date)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return new ServiceResponse<List<ExternalPayouts>>
                {
                    Code = 200,
                    Data = payouts,
                    Message = $"Retrieved {payouts.Count} payout records.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving all payouts with status filter: {Status}",
                    status
                );
                return new ServiceResponse<List<ExternalPayouts>>
                {
                    Code = 500,
                    Message = "Internal server error while fetching payouts.",
                };
            }
        }
    }
}

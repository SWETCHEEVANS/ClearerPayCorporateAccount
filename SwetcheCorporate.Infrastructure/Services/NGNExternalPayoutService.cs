using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;
using SwetcheCorporate.Infrastructure.Data;

namespace SwetcheCorporate.Infrastructure.Services
{
    public class NGNExternalPayoutService : INGNExternalPayoutService
    {
        private readonly SwetchDbContext _context;
        private readonly IWalletService _walletService;
        private readonly ILogger<NGNExternalPayoutService> _logger;
        private readonly ITransactionService _transactionService;

        public NGNExternalPayoutService(
            SwetchDbContext context,
            IWalletService walletService,
            ILogger<NGNExternalPayoutService> logger,
            ITransactionService transactionService
        )
        {
            _context = context;
            _walletService = walletService;
            _logger = logger;
            _transactionService = transactionService;
        }

        // STAGE 1: The Request (Maker)
        public async Task<ServiceResponse<Guid>> RequestPayoutAsync(
            InternalPayoutDto request,
            string User
        )
        {
            try
            {
                // 1. Validate Balance before allowing the request
                var wallet = await _walletService.GetCustomerBalanceAsync(
                    new ExternalBalanceRequest { accountNumber = request.AccountNumber }
                );

                if (wallet == null)
                    return new ServiceResponse<Guid> { Code = 404, Message = "Wallet not found." };

                if (wallet.Data.Balance < request.Amount)
                    return new ServiceResponse<Guid>
                    {
                        Code = 400,
                        Message = "Insufficient wallet balance to request payout.",
                    };

                var transactionid = Guid.NewGuid();
                DateTime Date = DateTime.UtcNow;
                // 2. Create Payout Record
                var payout = new InternalPayouts
                {
                    TransactionId = transactionid,
                    Date = Date,
                    SwetcheID = request.SwetcheID,
                    SourceWalletAccount = request.AccountNumber,
                    CurrencyCode = request.CurrencyCode,
                    BeneficiaryName = request.BeneficiaryName,
                    BeneficiaryAccountNumber = request.BeneficiaryAccount,
                    BeneficiaryBankName = request.BeneficiaryBankName,
                    Amount = request.Amount,
                    Narration = request.Narration,
                    ServiceFee = request.ServiceFee,
                    TotalDebitAmount = request.TotalDebitAmount,
                    BeneficiaryBankCode = request.BankCode,
                };
                _context.LocalPayoutMgrs.Add(payout);

                var payoutMgr = new PayoutMgr
                {
                    TransactionId = transactionid,
                    Date = Date,
                    PayoutType = "INTERNAL",
                    RequestAt = DateTime.UtcNow,
                    RequestedBy = User,
                    TransactionStatus = "PENDING APPROVAL",
                };
                _context.PayoutMgrs.Add(payoutMgr);
                await _context.SaveChangesAsync();

                return new ServiceResponse<Guid>
                {
                    Code = 201,
                    Data = payout.TransactionId,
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

        // STAGE 2: Approval & Execution (Checker)
        public async Task<ServiceResponse<bool>> ApprovePayoutAsync(PayoutApprovalDto request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var payout = await _context.PayoutMgrs.FirstOrDefaultAsync(p =>
                    p.TransactionId == request.TransactionReference
                );
                // 1. Fetch record
                var payoutdetails = await _context.LocalPayoutMgrs.FirstOrDefaultAsync(p =>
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
                    new ExternalBalanceRequest { accountNumber = payoutdetails.SourceWalletAccount }
                );
                if (wallet.Data.Balance < payoutdetails.TotalDebitAmount)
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
                        amount = payoutdetails.TotalDebitAmount,
                        reference = payout.TransactionId.ToString(),
                    }
                );
                if (!debitSuccess.IsSuccess)
                {
                    return new ServiceResponse<bool>
                    {
                        Code = 200,
                        Data = false,
                        Message = "Wallet debit failed! Customer wallet could not be debited!",
                    };
                }

                //Execute Payout via Transaction Service
                var payoutResult = await _transactionService.ProcessOutboundTransferAsync(
                    new PayoutRequestDto
                    {
                        SourceAccountNumber = payoutdetails.SourceWalletAccount,
                        BankCode = payoutdetails.BeneficiaryBankCode,
                        BeneficiaryAccountName = payoutdetails.BeneficiaryName,
                        BeneficiaryAccountNo = payoutdetails.BeneficiaryAccountNumber,
                        Amount = payoutdetails.Amount,
                        Narration = payoutdetails.Narration,
                        SwetcheID = payoutdetails.SwetcheID,
                        ClientReference = payout.TransactionId.ToString(),
                    }
                );
                if (payoutResult.Code != 200)
                {
                    // If payout execution fails, we should ideally credit back the wallet to maintain consistency
                    await _walletService.CreditCustomerWalletAsync(
                        new WalletTransRequest
                        {
                            accountNumber = wallet.Data.AccountNumber,
                            amount = payoutdetails.TotalDebitAmount,
                            reference = payout.TransactionId.ToString(),
                        }
                    );

                    payout.TransactionStatus = "Failed: Payout Execution Error";
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return new ServiceResponse<bool>
                    {
                        Code = 500,
                        Data = false,
                        Message =
                            "Payout execution failed! Customer wallet has been credited back.",
                    };
                }
                // 5. Finalize record
                payout.TransactionStatus = "Completed";
                payout.UpdatedBy = request.User;
                payout.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ServiceResponse<bool>
                {
                    Code = 200,
                    Data = true,
                    Message = "Payout approved and funds dispatched.",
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
                return new ServiceResponse<bool> { Code = 404 };

            payout.TransactionStatus = "Cancelled";
            payout.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return new ServiceResponse<bool> { Code = 200, Message = "Payout request rejected." };
        }

        public async Task<ServiceResponse<bool>> RejectPayoutAsync(PayoutRejectionDto request)
        {
            var payout = await _context.PayoutMgrs.FirstOrDefaultAsync(p =>
                p.TransactionId == request.TransactionReference
            );

            if (payout == null)
                return new ServiceResponse<bool> { Code = 404 };

            payout.TransactionStatus = "Rejected";
            payout.UpdatedBy = request.User;
            payout.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return new ServiceResponse<bool> { Code = 200, Message = "Payout request rejected." };
        }

        // --- Retrieval Methods ---

        public async Task<ServiceResponse<List<InternalPayouts>>> GetCustomerPayoutHistoryAsync(
            string swetcheId
        )
        {
            var history = await _context
                .LocalPayoutMgrs.AsNoTracking()
                .Where(p => p.SwetcheID == swetcheId)
                .OrderByDescending(p => p.Date)
                .ToListAsync();

            return new ServiceResponse<List<InternalPayouts>> { Code = 200, Data = history };
        }

        public async Task<
            ServiceResponse<InternalPayouts>
        > GetPendingPayoutRequestByTransactionIdAsync(Guid reference)
        {
            var payout = await _context
                .LocalPayoutMgrs.AsNoTracking()
                .FirstOrDefaultAsync(p => p.TransactionId == reference);
            return payout == null
                ? new ServiceResponse<InternalPayouts> { Code = 404 }
                : new ServiceResponse<InternalPayouts> { Code = 200, Data = payout };
        }

        public async Task<ServiceResponse<List<InternalPayouts>>> GetAllInternalPayoutsAsync(
            string? status = null,
            int page = 1,
            int pageSize = 50
        )
        {
            try
            {
                // 1. Start with the base query
                var query = _context.LocalPayoutMgrs.AsNoTracking().AsQueryable();

                // 2. Filter by NGN only (Mechanical Requirement)
                query = query.Where(p => p.CurrencyCode == "NGN");

                // 4. Apply Pagination and Sorting (Newest first)
                var payouts = await query
                    .OrderByDescending(p => p.Date)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return new ServiceResponse<List<InternalPayouts>>
                {
                    Code = 200,
                    Data = payouts,
                    Message = $"Retrieved {payouts.Count} NGN payout records.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error retrieving NGN payouts with status filter: {Status}",
                    status
                );
                return new ServiceResponse<List<InternalPayouts>>
                {
                    Code = 500,
                    Message = "Internal server error while fetching payouts.",
                };
            }
        }
    }
}

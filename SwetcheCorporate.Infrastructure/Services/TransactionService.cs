using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Infrastructure.Services;

public class TransactionService : ITransactionService
{
    private readonly ISwetchDbContext _context;
    private readonly ILogger<TransactionService> _logger;
    private readonly IWalletService _externalWalletService;
    private readonly IKrediService _krediService;
    private readonly IMemoryCache _cache;
    private const string BanksCacheKey = "Kredi_BankList";

    public TransactionService(
        ISwetchDbContext context,
        ILogger<TransactionService> logger,
        IWalletService externalWalletService,
        IKrediService krediService,
        IMemoryCache cache
    )
    {
        _context = context;
        _logger = logger;
        _externalWalletService = externalWalletService;
        _krediService = krediService;
        _cache = cache;
    }

    public async Task<List<BankData>> GetCachedBanksAsync()
    {
        if (!_cache.TryGetValue(BanksCacheKey, out List<BankData> banks))
        {
            banks = await _krediService.GetBankListAsync();
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromHours(24))
                .SetSlidingExpiration(TimeSpan.FromHours(6))
                .SetPriority(CacheItemPriority.Normal);

            _cache.Set(BanksCacheKey, banks, cacheOptions);
        }

        return banks;
    }

    public async Task<ServiceResponse<bool>> ProcessPayInWebhookAsync(KrediWebhookRequest request)
    {
        var existingTxn = await _context.Transactions.FirstOrDefaultAsync(t =>
            t.TransactionReference == request.Data.Reference
        );

        if (existingTxn != null && existingTxn.ExternalSyncStatus == "Success")
            return new ServiceResponse<bool>
            {
                Code = 200,
                Message = "Already synchronized",
                Data = true,
            };

        _logger.LogInformation(
            "Notifying External Wallet System for Ref: {Ref}",
            request.Data.Reference
        );

        var walletUpdateResult = await _externalWalletService.CreditCustomerWalletAsync(
            new WalletTransRequest
            {
                accountNumber = request.Data.BeneficiaryAccountNumber,
                amount = request.Data.Amount,
                reference = request.Data.Reference,
            }
        );
        if (!walletUpdateResult.IsSuccess)
        {
            _logger.LogError(
                "External Wallet Update FAILED for Ref: {Ref}. Error: {Err}",
                request.Data.Reference,
                walletUpdateResult.Message
            );

            return new ServiceResponse<bool>
            {
                Code = 500,
                Message = "External System Unreachable",
            };
        }
        try
        {
            if (existingTxn == null)
            {
                existingTxn = new Transaction
                {
                    TransactionReference = request.Data.Reference,
                    SourceAccountNumber = request.Data.SenderAccountNumber,
                    Amount = request.Data.Amount,
                    ExternalSyncStatus = "Success",
                    ExternalReference = walletUpdateResult.Data.TransactionId,
                    BeneficiaryBank = "Kredi",
                    DestinationAccountNumber = request.Data.BeneficiaryAccountNumber,
                    Currency = request.Data.Currency,
                    BeneficiaryName = request.Data.BeneficiaryName,
                    SenderBank = request.Data.SenderBank,
                    SenderName = request.Data.SenderName,
                    TransactionType = "Credit",
                    Narration = request.Data.Narration,
                    CreatedAt = DateTime.UtcNow,
                };
                _context.Transactions.Add(existingTxn);
            }
            else
            {
                existingTxn.ExternalSyncStatus = "Success";
                existingTxn.ExternalReference = walletUpdateResult.Data.TransactionId;
            }

            await _context.SaveChangesAsync();
            return new ServiceResponse<bool>
            {
                Code = 200,
                Message = "Successful",
                Data = true,
            };
        }
        catch (Exception ex)
        {
            _logger.LogCritical(
                ex,
                "CRITICAL: External Wallet credited but Local Log FAILED for Ref: {Ref}",
                request.Data.Reference
            );
            return new ServiceResponse<bool>
            {
                Code = 200,
                Message = "Manual Reconciliation Required",
            };
        }
    }

    public async Task<ServiceResponse<TransactionReceiptDto>> ProcessOutboundTransferAsync(
        PayoutRequestDto request
    )
    {
        try
        {
            var isApproved = await _context.Beneficiaries.AnyAsync(b =>
                b.CustomerId == request.SwetcheID
                && b.AccountNumber == request.BeneficiaryAccountNo
                && b.IsActive
            );

            if (!isApproved)
            {
                return new ServiceResponse<TransactionReceiptDto>
                {
                    Code = 403,
                    Message = "Transfer failed: The recipient is not a registered beneficiary.",
                    Data = null,
                };
            }

            decimal fee = CalculateTransferFee(request.Amount);
            decimal totalDeduction = request.Amount + fee;

            var balanceCheck = await _externalWalletService.GetCustomerBalanceAsync(
                new ExternalBalanceRequest { accountNumber = request.SourceAccountNumber }
            );
            if (balanceCheck.Data.Balance < totalDeduction)
            {
                return new ServiceResponse<TransactionReceiptDto>
                {
                    Code = 400,
                    Message =
                        $"Insufficient funds. Total required: ₦{totalDeduction:N2} (Amount + Fee).",
                };
            }

            string internalRef = !string.IsNullOrEmpty(request.ClientReference)
                ? request.ClientReference
                : Guid.NewGuid().ToString("N");

            var transferRequest = new TransferRequestDto
            {
                Reference = internalRef,
                Amount = request.Amount,
                BeneficiaryAccountNumber = request.BeneficiaryAccountNo,
                BeneficiaryAccountName = request.BeneficiaryAccountName,
                BeneficiaryBankCode = request.BankCode,
                BeneficiaryKycLevel = request.KycLevel ?? "1",
                Narration = request.Narration ?? $"Transfer to {request.BeneficiaryAccountName}",
            };

            var debitResult = await _externalWalletService.DebitCustomerWalletAsync(
                new WalletTransRequest
                {
                    accountNumber = request.SourceAccountNumber,
                    amount = totalDeduction,
                    reference = internalRef,
                }
            );
            if (debitResult.IsSuccess)
            {
                _logger.LogInformation(
                    "Wallet debited successfully for Ref: {Ref}. Proceeding with Kredi transfer.",
                    internalRef
                );

                var krediResponse = await _krediService.InitiateTransferAsync(transferRequest);
                if (krediResponse.status != 200)
                {
                    var refund = await _externalWalletService.CreditCustomerWalletAsync(
                        new WalletTransRequest
                        {
                            accountNumber = request.SourceAccountNumber,
                            amount = totalDeduction,
                            reference = internalRef,
                        }
                    );
                    return new ServiceResponse<TransactionReceiptDto>
                    {
                        Code = 400,
                        Message = krediResponse.message,
                    };
                }
                else
                {
                    var txnRecord = new Transaction
                    {
                        TransactionReference = internalRef,
                        ExternalReference = krediResponse.data.transactionRef,
                        SourceAccountNumber = request.SourceAccountNumber,
                        Amount = request.Amount,
                        Fee = fee,
                        TotalAmount = totalDeduction,
                        TransactionType = "Debit",
                        Status =
                            krediResponse.data.responseStatus == "Success" ? "Success" : "Pending",
                        ExternalSyncStatus = debitResult.IsSuccess
                            ? "Success"
                            : "Failed-Requires-Manual-Sync",
                        BeneficiaryName = request.BeneficiaryAccountName,
                        BeneficiaryBank = request.BankCode,
                        CreatedAt = DateTime.UtcNow,
                        Narration = request.Narration,
                    };

                    _context.Transactions.Add(txnRecord);
                    await _context.SaveChangesAsync();

                    var receipt = new TransactionReceiptDto
                    {
                        TransactionReference = internalRef,
                        ExternalReference = krediResponse.data.transactionRef,
                        TransactionDate = txnRecord.CreatedAt,
                        PrincipalAmount = request.Amount,
                        TransactionFee = fee,
                        TotalDebited = totalDeduction,
                        BeneficiaryName = request.BeneficiaryAccountName,
                        BeneficiaryAccount = request.BeneficiaryAccountNo,
                        BeneficiaryBank = request.BankCode,
                        Narration = transferRequest.Narration,
                        Status = txnRecord.Status,
                    };

                    return new ServiceResponse<TransactionReceiptDto>
                    {
                        Code = 200,
                        Message = "Transfer Processed",
                        Data = receipt,
                    };
                }
            }
            else
            {
                _logger.LogError(
                    "Wallet debit FAILED for Ref: {Ref}. Error: {Err}",
                    internalRef,
                    debitResult.Message
                );

                return new ServiceResponse<TransactionReceiptDto>
                {
                    Code = 400,
                    Message = "Transfer failed: Unable to debit wallet. Please try again.",
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CRITICAL: Payout failed for Ref: {Ref}", request.ClientReference);
            return new ServiceResponse<TransactionReceiptDto>
            {
                Code = 500,
                Message =
                    "A system error occurred. Please check your transaction history before retrying.",
            };
        }
    }

    public async Task<ServiceResponse<KrediTransferResponseData>> ProcessPayoutAsync(
        PayoutRequestDto request
    )
    {
        // 1. Pre-Check: Verify Local Wallet exists and has sufficient balance (Optional but safe)
        var wallet = await _context.WalletAccounts.FirstOrDefaultAsync(w =>
            w.AccountNumber == request.SourceAccountNumber
        );
        if (wallet == null)
            return new ServiceResponse<KrediTransferResponseData>
            {
                Code = 404,
                Message = "Source wallet not found",
            };

        // 2. Execute Kredi Transfer
        _logger.LogInformation(
            "Initiating Payout of {Amt} to {Acc}",
            request.Amount,
            request.BeneficiaryAccountNo
        );

        var krediResult = await _krediService.TransferAsync(
            new KrediTransferRequest
            {
                Transaction_reference = Guid.NewGuid().ToString("N"), // Unique ref for Kredi
                transaction_amount = request.Amount.ToString(),
                beneficiary_account_no = request.BeneficiaryAccountNo,
                beneficiary_account_name = request.BeneficiaryAccountName,
                beneficiary_entity_code = request.BankCode,
                beneficiary_kyc_level = request.KycLevel,
                narration = request.Narration,
            }
        );

        if (!krediResult.IsSuccessful || krediResult.Data.Message != "Success")
        {
            return new ServiceResponse<KrediTransferResponseData>
            {
                Code = 400,
                Message = krediResult.Message,
            };
        }

        // 3. STEP TWO: Update External Wallet System (Debit the customer)
        var debitResult = await _externalWalletService.DebitCustomerWalletAsync(
            new WalletTransRequest
            {
                accountNumber = request.SourceAccountNumber,
                amount = request.Amount,
                reference = krediResult.Data.TransactionRef,
            }
        );

        // 4. STEP THREE: Log Transaction Locally
        var txn = new Transaction
        {
            TransactionReference = krediResult.Data.TransactionRef,
            SourceAccountNumber = request.SourceAccountNumber,
            Amount = request.Amount,
            TransactionType = "Debit",
            Status = debitResult.IsSuccess ? "Success" : "DebitPendingSync",
            ExternalSyncStatus = debitResult.IsSuccess ? "Success" : "Failed",
            SenderName = "Swetche Wallet", // Or Business Name
            CreatedAt = DateTime.UtcNow,
        };

        _context.Transactions.Add(txn);
        await _context.SaveChangesAsync();

        return new ServiceResponse<KrediTransferResponseData>
        {
            Code = 200,
            Message = "Transaction successful",
            Data = krediResult.Data,
        };
    }

    public async Task<ServiceResponse<List<TransactionHistoryDto>>> GetUserTransactionHistoryAsync(
        string accountNumber,
        int page = 1,
        int pageSize = 20
    )
    {
        var transactions = await _context
            .Transactions.Where(t => t.SourceAccountNumber == accountNumber)
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TransactionHistoryDto
            {
                Reference = t.TransactionReference,
                Amount = t.Amount,
                Fee = t.Fee,
                BeneficiaryName = t.BeneficiaryName,
                Status = t.Status,
                Date = t.CreatedAt,
                TransactionType = t.TransactionType,
            })
            .ToListAsync();

        return new ServiceResponse<List<TransactionHistoryDto>>
        {
            Code = 200,
            Message = "History retrieved successfully",
            Data = transactions,
        };
    }

    public async Task<ServiceResponse<List<TransactionHistoryDto>>> GetFilteredHistoryAsync(
        TransactionFilterDto filter
    )
    {
        // Start with a base query
        var query = _context
            .Transactions.Where(t => t.SourceAccountNumber == filter.AccountNumber)
            .AsQueryable();

        // Apply Date Filters if they exist
        if (filter.StartDate.HasValue)
        {
            query = query.Where(t => t.CreatedAt >= filter.StartDate.Value);
        }

        if (filter.EndDate.HasValue)
        {
            // We add .AddDays(1) to include the entire 'End Date' day
            query = query.Where(t => t.CreatedAt < filter.EndDate.Value.AddDays(1));
        }

        // Apply Pagination and Project to DTO
        var data = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(t => new TransactionHistoryDto
            {
                Reference = t.TransactionReference,
                Amount = t.Amount,
                Fee = t.Fee,
                BeneficiaryName = t.BeneficiaryName,
                Status = t.Status,
                Date = t.CreatedAt,
                TransactionType = t.TransactionType,
            })
            .ToListAsync();

        return new ServiceResponse<List<TransactionHistoryDto>>
        {
            Code = 200,
            Message = "Filtered history retrieved",
            Data = data,
        };
    }

    private decimal CalculateTransferFee(decimal amount)
    {
        return amount switch
        {
            <= 5000 => 10.00m,
            <= 50000 => 25.00m,
            _ => 50.00m,
        };
    }

    private Transaction CreateTransactionRecord(
        PayoutRequestDto req,
        TransferResponse kredi,
        decimal fee,
        decimal total,
        string iRef,
        string status,
        string syncStatus
    )
    {
        return new Transaction
        {
            TransactionReference = iRef,
            ExternalReference = kredi.data.transactionRef,
            SourceAccountNumber = req.SourceAccountNumber,
            Amount = req.Amount,
            Fee = fee,
            TotalAmount = total,
            TransactionType = "Debit",
            Status = status,
            ExternalSyncStatus = syncStatus,
            BeneficiaryName = req.BeneficiaryAccountName,
            BeneficiaryBank = req.BankCode,
            CreatedAt = DateTime.UtcNow,
        };
    }

    private TransactionReceiptDto MapToReceipt(Transaction txn, PayoutRequestDto req, decimal total)
    {
        return new TransactionReceiptDto
        {
            TransactionReference = txn.TransactionReference,
            ExternalReference = txn.ExternalReference,
            TransactionDate = txn.CreatedAt,
            PrincipalAmount = txn.Amount,
            TransactionFee = txn.Fee,
            TotalDebited = total,
            BeneficiaryName = txn.BeneficiaryName,
            BeneficiaryAccount = req.BeneficiaryAccountNo,
            BeneficiaryBank = txn.BeneficiaryBank,
            Narration = req.Narration,
            Status = txn.Status,
        };
    }
}

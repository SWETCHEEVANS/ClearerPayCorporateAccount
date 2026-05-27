using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;
using SwetcheCorporate.Infrastructure.Data;

namespace SwetcheCorporate.Infrastructure.Services;

public class CurrencySwapService : ICurrencySwapService
{
    private readonly SwetchDbContext _context;
    private readonly IWalletService _walletService;
    private readonly ILogger<CurrencySwapService> _logger;

    public CurrencySwapService(
        SwetchDbContext context,
        IWalletService walletService,
        ILogger<CurrencySwapService> logger
    )
    {
        _context = context;
        _walletService = walletService;
        _logger = logger;
    }

    public async Task<ServiceResponse<CurrencySwapResponse>> ExecuteSwapAsync(
        CurrencySwapRequest request
    )
    {
        // 1. Start a DB Transaction to ensure "All or Nothing"
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            _logger.LogInformation(
                "Initiating Swap: {Base} to {Quote} for User {User}",
                request.BaseCurrency,
                request.QuotedCurrency,
                request.SwetcheID
            );

            var req = new GetCustomerWalletDto { SwetcheID = request.SwetcheID };
            //get all customer walltets
            var resp = await _walletService.GetAllCustomerWalletsAsync(req);
            if (resp.Code != 200)
            {
                return new ServiceResponse<CurrencySwapResponse>
                {
                    Code = resp.Code,
                    Message = $"Failed to retrieve customer wallets: {resp.Message}",
                };
            }
            var wallets = resp.Data;

            // 2. Check if customer has BOTH wallets
            var baseWallet = wallets.FirstOrDefault(w => w.Currency == request.BaseCurrency);
            var quoteWallet = wallets.FirstOrDefault(w => w.Currency == request.QuotedCurrency);

            if (baseWallet == null || quoteWallet == null)
            {
                return new ServiceResponse<CurrencySwapResponse>
                {
                    Code = 404,
                    Message =
                        $"Required wallets missing. Ensure user has both {request.BaseCurrency} and {request.QuotedCurrency} wallets.",
                };
            }

            // 3. Check if Base Wallet has enough funds
            if (baseWallet.Balance < request.Volume)
            {
                return new ServiceResponse<CurrencySwapResponse>
                {
                    Code = 400,
                    Message = "Insufficient balance in base currency wallet.",
                };
            }

            decimal totalAmount = Math.Round(request.Volume * request.ExchangeRate, 2);

            // 5. Execute Wallet Movements
            // Debit Base
            var debitResult = await _walletService.DebitCustomerWalletAsync(
                new WalletTransRequest
                {
                    accountNumber = baseWallet.AccountNumber,
                    amount = request.Volume,
                    reference = $"SWP-{Guid.NewGuid()}",
                }
            );

            // Credit Quote
            var creditResult = await _walletService.CreditCustomerWalletAsync(
                new WalletTransRequest
                {
                    accountNumber = quoteWallet.AccountNumber,
                    amount = totalAmount,
                    reference = $"SWP-{Guid.NewGuid()}",
                }
            );

            if (!debitResult.IsSuccess || !creditResult.IsSuccess)
            {
                throw new Exception("Wallet update failed during swap execution.");
            }

            // 6. Record the Swap in the Database
            var swapEntry = new CurrencySwap
            {
                SwetcheID = request.SwetcheID,
                BaseAccountNumber = baseWallet.AccountNumber, // Assuming you track by the source account
                QuoteAccountNumber = quoteWallet.AccountNumber,
                BaseCurrency = request.BaseCurrency,
                QuotedCurrency = request.QuotedCurrency,
                Rate = request.ExchangeRate,
                Volume = request.Volume,
                TotalAmount = totalAmount,
                CreatedAt = DateTime.UtcNow,
            };

            _context.CurrencySwaps.Add(swapEntry);
            await _context.SaveChangesAsync();

            // 7. Commit Transaction
            await transaction.CommitAsync();

            return new ServiceResponse<CurrencySwapResponse>
            {
                Code = 200,
                Message = "Swap successful",
                Data = new CurrencySwapResponse
                {
                    Id = swapEntry.Id,
                    Reference = $"SWP-{swapEntry.Id}-{DateTime.UtcNow:yyyyMMdd}",
                    AmountCredited = totalAmount,
                    RateUsed = request.ExchangeRate,
                },
            };
        }
        catch (Exception ex)
        {
            // Rollback everything if any step fails
            await transaction.RollbackAsync();
            _logger.LogError(
                ex,
                "Critical failure during Currency Swap for {User}",
                request.SwetcheID
            );

            return new ServiceResponse<CurrencySwapResponse>
            {
                Code = 500,
                Message = "An internal error occurred during the swap. No funds were moved.",
            };
        }
    }

    public async Task<ServiceResponse<List<CurrencySwap>>> GetAllSwapsAsync(
        int page = 1,
        int pageSize = 20
    )
    {
        try
        {
            var swaps = await _context
                .CurrencySwaps.AsNoTracking()
                .OrderByDescending(s => s.Date)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new ServiceResponse<List<CurrencySwap>>
            {
                Code = 200,
                Data = swaps,
                Message = "All swap records retrieved successfully.",
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching all currency swaps.");
            return new ServiceResponse<List<CurrencySwap>>
            {
                Code = 500,
                Message = "Internal server error.",
            };
        }
    }

    public async Task<ServiceResponse<List<CurrencySwap>>> GetCustomerSwapHistoryAsync(
        string swetcheId
    )
    {
        try
        {
            var history = await _context
                .CurrencySwaps.AsNoTracking()
                .Where(s => s.SwetcheID == swetcheId)
                .OrderByDescending(s => s.Date)
                .ToListAsync();

            if (history == null || !history.Any())
            {
                return new ServiceResponse<List<CurrencySwap>>
                {
                    Code = 200,
                    Data = new List<CurrencySwap>(),
                    Message = "No swap history found for this user.",
                };
            }

            return new ServiceResponse<List<CurrencySwap>>
            {
                Code = 200,
                Data = history,
                Message = $"Found {history.Count} swap records.",
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching swap history for user: {Id}", swetcheId);
            return new ServiceResponse<List<CurrencySwap>>
            {
                Code = 500,
                Message = "Error retrieving transaction history.",
            };
        }
    }
}

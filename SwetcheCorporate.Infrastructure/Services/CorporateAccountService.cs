using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.External;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Infrastructure.Services;

public class CorporateAccountService : ICorporateAccountService
{
    private readonly IKrediService _krediService;
    private readonly ILogger<CorporateAccountService> _logger;
    private readonly IWalletService _walletService;
    private readonly ISwetchDbContext _context;
    private readonly IKorapayService _korapayService;
    private readonly IConfiguration _config;

    public CorporateAccountService(
        IKrediService krediService,
        IWalletService walletService,
        ISwetchDbContext context,
        IKorapayService korapayService,
        IConfiguration config,
        ILogger<CorporateAccountService> logger
    )
    {
        _krediService = krediService;
        _context = context;
        _korapayService = korapayService;
        _logger = logger;
        _walletService = walletService;
        _config = config;
    }

    /// <summary>
    /// Phase 1: Create the Korapay Account Holder
    /// This must happen before a virtual bank account can be generated.
    /// </summary>
    public async Task<ServiceResponse<AccountHolderDetails>> RegisterKoraAccountHolderAsync(
        string swetcheId
    )
    {
        try
        {
            // 1. Fetch the corporate record from your DB
            var corporate = await _context.Users.FirstOrDefaultAsync(c => c.SwetcheID == swetcheId);

            if (corporate == null)
                return new ServiceResponse<AccountHolderDetails>
                {
                    Code = 404,
                    Message = "Corporate record not found.",
                };

            var request = new AccountHolderRequest
            {
                First_Name = corporate.FirstName,
                Last_Name = corporate.LastName,
                Email = corporate.Email,
                Phone = corporate.PhoneNumber,
                Address = corporate.Address,
                Account_Holder_Reference = corporate.SwetcheID,
                Type = "corporate",
            };

            var koraResult = await _korapayService.CreateAccountHolderAsync(request);

            if (koraResult.Status)
            {
                // Save the Kora reference to your local DB
                corporate.SwetcheID = koraResult.Data.AccountHolderReference;
                await _context.SaveChangesAsync();

                return new ServiceResponse<AccountHolderDetails>
                {
                    Code = 200,
                    Message = "Korapay Account Holder created successfully.",
                    Data = koraResult.Data,
                };
            }

            return new ServiceResponse<AccountHolderDetails>
            {
                Code = 422,
                Message = koraResult.Message,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kora Account Holder Registration Failed for {Id}", swetcheId);
            return new ServiceResponse<AccountHolderDetails> { Code = 500, Message = ex.Message };
        }
    }

    /// <summary>
    /// Phase 2: Generate the Actual NGN Bank Account
    /// </summary>
    public async Task<ServiceResponse<VirtualAccountDetails>> GenerateKoraVirtualAccountAsync(
        string corporateId
    )
    {
        try
        {
            var corporate = await _context.WalletAccounts.FirstOrDefaultAsync(c =>
                c.CustomerId == corporateId
            );

            if (string.IsNullOrEmpty(corporate?.SwetcheID))
                return new ServiceResponse<VirtualAccountDetails>
                {
                    Code = 400,
                    Message = "Account Holder must be registered first.",
                };

            var request = new VirtualAccountRequestDto
            {
                AccountReference = corporate.SwetcheID,
                AccountName = corporate.CustomerName,
                AccountHolderReference = corporate.SwetcheID,
                BankCode = _config.GetSection("ExternalServices:KoraPayAPI:BankCode").Value,
            };

            var koraResult = await _korapayService.CreateVirtualAccountAsync(request);

            if (koraResult.Status)
            {
                // Update Local DB with the new Bank Details
                corporate.AccountNumber = koraResult.Data.AccountNumber;
                corporate.BankName = koraResult.Data.BankName;
                await _context.SaveChangesAsync();

                // Sync with the Wallet Platform
                await _walletService.RegisterNewAccountAsync(
                    new OpenWalletRequest
                    {
                        CustomerId = corporate.SwetcheID,
                        AccountNumber = koraResult.Data.AccountNumber,
                        CurrencyCode = "NGN",
                    }
                );

                return new ServiceResponse<VirtualAccountDetails>
                {
                    Code = 200,
                    Message = "Virtual Bank Account generated successfully.",
                    Data = koraResult.Data,
                };
            }

            return new ServiceResponse<VirtualAccountDetails>
            {
                Code = 422,
                Message = koraResult.Message,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate Kora Virtual Account for {Id}", corporateId);
            return new ServiceResponse<VirtualAccountDetails> { Code = 500, Message = ex.Message };
        }
    }

    public async Task<OpenAccountResponse> OpenCorporateAccountAsync(OpenAccountRequestDTO dto)
    {
        try
        {
            _logger.LogInformation(
                "Initiating Corporate Account Opening for: {BusinessName}",
                dto.SwetcheID
            );
            // var uniqueSwetcheId = StringGenerator.GenerateSwetcheID();
            var bizdetails = await _context
                .Businesses.Where(x =>
                    x.SwetcheID == dto.SwetcheID && x.RegistrationNumber == dto.RegNumber
                )
                .FirstOrDefaultAsync();

            var krediresponse = await _krediService.OpenCorporateAccount(dto.details);
            string accountRef = GetAccountReference(
                krediresponse.data.externalId,
                bizdetails.BusinessName
            );
            if (krediresponse.status == 200)
            {
                var walletSync = await _walletService.RegisterNewAccountAsync(
                    new OpenWalletRequest
                    {
                        CustomerId = dto.SwetcheID,
                        AccountNumber = krediresponse.data.nuban.ToString(),
                        AccountReference = accountRef,
                        CurrencyCode = "NGN",
                    }
                );
                if (!walletSync.IsSuccess)
                {
                    _logger.LogCritical(
                        "Kredi account created ({Nuban}) but failed to sync to Wallet Platform!",
                        krediresponse.data.nuban
                    );
                }

                var walletReg = new WalletAccounts
                {
                    SwetcheID = dto.SwetcheID,
                    CustomerId = dto.RegNumber,
                    AccountNumber = krediresponse.data.nuban.ToString(),
                    AccountReference = accountRef,
                    CustomerName =
                        $"{krediresponse.data.firstName} {krediresponse.data.lastName} ({bizdetails.BusinessName})",
                    BankName = "KREDI",
                    Currency = "NGN",
                    Status = "ACTIVE",
                    BankCode = null,
                    RoutingCode = null,
                    SwiftCode = null,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = bizdetails.BusinessName,
                    StatusUpdatedBy = dto.ApprovedBy,
                    StatusUpdatedAt = DateTime.UtcNow,
                };

                _context.WalletAccounts.Add(walletReg);

                bizdetails.Status = OnboardingStatuses.Approved;
                bizdetails.KYBStatus = "Completed"; 
                _context.Businesses.Update(bizdetails);

                await _context.SaveChangesAsync();
                return new OpenAccountResponse
                {
                    status = 200,
                    message = "Corporate account approved and NGN wallet created successfully.",
                    data = new VirtualAccountDetails()
                    {
                        AccountName =
                            $"{krediresponse.data.firstName} {krediresponse.data.lastName} ({bizdetails.BusinessName})",
                        AccountNumber = krediresponse.data.nuban.ToString(),
                        AccountReference = accountRef,
                        BankName = "KREDI",
                        Status = "ACTIVE"
                    },
                };
            }

            return new OpenAccountResponse
            {
                status = krediresponse.status,
                message = krediresponse.message,
                data = null,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to open corporate account for {Business}", dto.RegNumber);
            return new OpenAccountResponse
            {
                status = 500,
                message = $"Account Opening Failed: {ex.Message}",
            };
        }
    }

    public async Task<ServiceResponse<bool>> ProcessKoraPayInWebhookAsync(
        KoraWebhookPayload payload
    )
    {
        try
        {
            var koraRef = payload.Data.Reference;
            var verification = await _korapayService.VerifyTransactionAsync(koraRef);

            if (!verification.Status || verification.Data.Status != "success")
            {
                _logger.LogWarning(
                    "Kora Webhook Verification FAILED for Ref: {Ref}. API says: {Msg}",
                    koraRef,
                    verification.Message
                );
                return new ServiceResponse<bool>
                {
                    Code = 400,
                    Message = "Transaction could not be verified with Korapay",
                };
            }
            if (payload.Event != "charge.success" || payload.Data.Status != "success")
            {
                return new ServiceResponse<bool>
                {
                    Code = 200,
                    Message = "Ignored non-success event",
                };
            }

            var internalRef = payload
                .Data
                .Virtual_Bank_Account_Details
                .Virtual_Bank_Account
                .Account_Reference;

            var corporate = await _context.WalletAccounts.FirstOrDefaultAsync(c =>
                c.SwetcheID == internalRef
            );

            if (corporate == null)
            {
                _logger.LogError("Received Kora Pay-in for unknown reference: {Ref}", internalRef);
                return new ServiceResponse<bool> { Code = 404, Message = "Account not found" };
            }

            var walletResult = await _walletService.CreditCustomerWalletAsync(
                new WalletTransRequest
                {
                    accountNumber = payload
                        .Data
                        .Virtual_Bank_Account_Details
                        .Virtual_Bank_Account
                        .Account_Number,
                    amount = payload.Data.Amount,
                    reference = payload.Data.Payment_Reference,
                }
            );

            if (!walletResult.IsSuccess)
            {
                _logger.LogWarning(
                    "Pay-in synced failed for {Ref}: {Msg}",
                    internalRef,
                    walletResult.Message
                );
                //return walletResult;
            }
            var newTransaction = new Transaction
            {
                TransactionReference =
                    $"SWT-{Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper()}",
                ExternalReference = payload.Data.Reference, // Kora's unique ID
                SourceAccountName = payload
                    .Data
                    .Virtual_Bank_Account_Details
                    .Payer_Bank_Account
                    .Account_Name,
                SenderName = payload
                    .Data
                    .Virtual_Bank_Account_Details
                    .Payer_Bank_Account
                    .Account_Name,
                SenderBank = payload.Data.Virtual_Bank_Account_Details.Payer_Bank_Account.Bank_Name,

                DestinationAccountNumber = payload
                    .Data
                    .Virtual_Bank_Account_Details
                    .Virtual_Bank_Account
                    .Account_Number,
                BeneficiaryName = corporate.CustomerName,

                Amount = payload.Data.Amount,
                Fee = payload.Data.Fee,
                TotalAmount = payload.Data.Amount + payload.Data.Fee,
                Currency = payload.Data.Currency,
                TransactionType = "Credit",
                Status = "Success",
                Narration =
                    $"Kora Inflow: {payload.Data.Virtual_Bank_Account_Details.Payer_Bank_Account.Account_Name}",
                CreatedAt = DateTime.UtcNow,
                ExternalSyncStatus = "Completed",
            };

            _context.Transactions.Add(newTransaction);
            return new ServiceResponse<bool>
            {
                Code = 200,
                Message = "Wallet Credited",
                Data = true,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing Kora Webhook");
            return new ServiceResponse<bool> { Code = 500, Message = "Internal Error" };
        }
    }

    public async Task<ServiceResponse<NameEnquiryData>> GetAccountNameAsync(
        NameEnquiryDto enquiryDto
    )
    {
        try
        {
            var request = new NameEnquiryRequest(enquiryDto.BankCode, enquiryDto.AccountNumber);
            var result = await _krediService.ResolveAccountAsync(request);
            return new ServiceResponse<NameEnquiryData>
            {
                Code = result.status,
                Message = result.message,
                Data = result.data,
            };
        }
        catch (Exception ex)
        {
            return new ServiceResponse<NameEnquiryData>
            {
                Code = 500,
                Message = $"Enquiry failed: {ex.Message}",
                Data = null,
            };
        }
    }

    public async Task<ServiceResponse<TransferData>> ExecuteTransferAsync(TransferRequestDto dto)
    {
        try
        {
            var result = await _krediService.InitiateTransferAsync(dto);
            return new ServiceResponse<TransferData>
            {
                Code = result.status,
                Message = result.message,
                Data = result.data,
            };
        }
        catch (Exception ex)
        {
            return new ServiceResponse<TransferData>
            {
                Code = 500,
                Message = $"Transfer Execution Failed: {ex.Message}",
                Data = null,
            };
        }
    }

    public async Task<ServiceResponse<TransactionDetail>> VerifyTransactionStatusAsync(
        string nuban,
        string yourReference
    )
    {
        try
        {
            var result = await _krediService.VerifyByNubanAsync(nuban);
            if (result.status == 200 && result.data?.data != null)
            {
                var txn = result.data.data.FirstOrDefault(t => t.yourReference == yourReference);
                if (txn != null)
                {
                    return new ServiceResponse<TransactionDetail>
                    {
                        Code = 200,
                        Message = "Transaction found",
                        Data = txn,
                    };
                }
            }

            return new ServiceResponse<TransactionDetail>
            {
                Code = 404,
                Message = "Transaction not found.",
            };
        }
        catch (Exception ex)
        {
            return new ServiceResponse<TransactionDetail> { Code = 500, Message = ex.Message };
        }
    }

    public async Task<ServiceResponse<List<TransactionDetail>>> GetRecentActivityAsync(
        string nuban,
        int count = 5
    )
    {
        try
        {
            var result = await _krediService.VerifyByNubanAsync(nuban);
            if (result.status == 200 && result.data?.data != null)
            {
                var recentTxns = result
                    .data.data.OrderByDescending(t => t.created_at)
                    .Take(count)
                    .ToList();

                return new ServiceResponse<List<TransactionDetail>>
                {
                    Code = 200,
                    Message = "Recent activity retrieved successfully",
                    Data = recentTxns,
                };
            }
            return new ServiceResponse<List<TransactionDetail>>
            {
                Code = result.status,
                Message = result.message,
                Data = new List<TransactionDetail>(),
            };
        }
        catch (Exception ex)
        {
            return new ServiceResponse<List<TransactionDetail>>
            {
                Code = 500,
                Message = $"Could not retrieve activity: {ex.Message}",
                Data = null,
            };
        }
    }

    public async Task<ServiceResponse<bool>> ProcessWebhookUpdateAsync(KrediWebhookPayload payload)
    {
        try
        {
            string walletStatus = payload.event_type.Contains(
                "success",
                StringComparison.OrdinalIgnoreCase
            )
                ? "SUCCESS"
                : "FAILED";

            var walletUpdate = new WalletUpdateDto
            {
                TransactionReference = payload.data.yourReference,
                ExternalProviderReference = payload.data.transactionRef,
                ActionStatus = walletStatus,
                Narration = $"Kredi Payout Update: {payload.data.status_message}",
            };

            var walletResult = await _walletService.SynchronizeBalanceAsync(walletUpdate);

            if (!walletResult.IsSuccess)
            {
                _logger.LogWarning(
                    "Wallet synchronization delayed for Ref: {Ref}. Reason: {Msg}",
                    payload.data.yourReference,
                    walletResult.Message
                );
                return walletResult;
            }

            return new ServiceResponse<bool>
            {
                Code = 200,
                Message = "Wallet successfully notified",
                Data = true,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error processing webhook for reference {Ref}",
                payload.data.yourReference
            );
            return new ServiceResponse<bool>
            {
                Code = 500,
                Message = "Processing Error",
                Data = false,
            };
        }
    }

    public async Task<ServiceResponse<List<WalletAccounts>>> GetCustomerWalletsAsync(
        string customerId
    )
    {
        try
        {
            _logger.LogInformation("Fetching wallet accounts for Customer: {Id}", customerId);

            var accounts = await _context
                .WalletAccounts.Where(w => w.CustomerId == customerId)
                .ToListAsync();

            if (accounts == null || !accounts.Any())
            {
                return new ServiceResponse<List<WalletAccounts>>
                {
                    Code = 404,
                    Message = "No wallet accounts found for this customer.",
                    Data = new List<WalletAccounts>(),
                };
            }

            return new ServiceResponse<List<WalletAccounts>>
            {
                Code = 200,
                Message = "Wallets retrieved successfully.",
                Data = accounts,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving wallet accounts for {Id}", customerId);
            return new ServiceResponse<List<WalletAccounts>>
            {
                Code = 500,
                Message = "An error occurred while fetching your wallets.",
                Data = null,
            };
        }
    }

    public async Task<ServiceResponse<List<WalletSummaryDto>>> GetCustomerWalletSummaryAsync(
        string customerId
    )
    {
        try
        {
            // 1. Get local wallet metadata
            var localWallets = await _context
                .WalletAccounts.Where(w => w.CustomerId == customerId)
                .ToListAsync();

            if (localWallets == null || !localWallets.Any())
            {
                return new ServiceResponse<List<WalletSummaryDto>>
                {
                    Code = 404,
                    Message = "No wallets found.",
                    Data = new(),
                };
            }

            var summaryList = new List<WalletSummaryDto>();

            // 2. Loop and fetch live balances from the external system
            foreach (var wallet in localWallets)
            {
                var balanceRequest = new ExternalBalanceRequest
                {
                    accountNumber = wallet.AccountNumber,
                };
                var balanceResult = await _walletService.GetCustomerBalanceAsync(balanceRequest);

                summaryList.Add(
                    new WalletSummaryDto
                    {
                        AccountNumber = wallet.AccountNumber,
                        BankName = wallet.BankName,
                        Currency = wallet.Currency,
                        // If the external call fails, we show 0 but keep the metadata
                        Balance = balanceResult.Code == 200 ? balanceResult.Data.Balance : 0,
                    }
                );
            }

            return new ServiceResponse<List<WalletSummaryDto>>
            {
                Code = 200,
                Message = "Wallet summaries retrieved successfully.",
                Data = summaryList,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to aggregate wallet summary for {Id}", customerId);
            return new ServiceResponse<List<WalletSummaryDto>> { Code = 500, Message = ex.Message };
        }
    }

    public async Task<ServiceResponse<List<TransactionHistoryDto>>> GetRecentTransactionsAsync(
        string accountNumber,
        int limit = 20
    )
    {
        try
        {
            _logger.LogInformation(
                "Fetching last {Limit} transactions for Account: {Acc}",
                limit,
                accountNumber
            );

            var history = await _context
                .Transactions.Where(t =>
                    t.SourceAccountNumber == accountNumber
                    || t.DestinationAccountNumber == accountNumber
                )
                .OrderByDescending(t => t.CreatedAt) // Newest first
                .Take(limit)
                .Select(t => new TransactionHistoryDto
                {
                    Reference = t.TransactionReference,
                    Amount = t.Amount,
                    TransactionType = t.SourceAccountNumber == accountNumber ? "Debit" : "Credit",
                    Status = t.Status,
                    Narration = t.Narration,
                    Date = t.CreatedAt,
                    BeneficiaryAccountNumber = t.DestinationAccountNumber,
                })
                .ToListAsync();

            return new ServiceResponse<List<TransactionHistoryDto>>
            {
                Code = 200,
                Message = "Transaction history retrieved.",
                Data = history,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching history for {Acc}", accountNumber);
            return new ServiceResponse<List<TransactionHistoryDto>>
            {
                Code = 500,
                Message = "Could not load history.",
            };
        }
    }

    /// <summary>
    /// New: Fetch transactions specifically from the Korapay side
    /// </summary>
    public async Task<ServiceResponse<List<KoraTransaction>>> GetKoraTransactionHistoryAsync(
        string accountNumber
    )
    {
        try
        {
            var result = await _korapayService.GetAccountTransactionsAsync(accountNumber);
            return new ServiceResponse<List<KoraTransaction>>
            {
                Code = result.Status ? 200 : 400,
                Message = result.Message,
                Data = result.Data,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching Kora History for {Acc}", accountNumber);
            return new ServiceResponse<List<KoraTransaction>> { Code = 500, Message = ex.Message };
        }
    }

    public string GetAccountReference(string? reference, string orgName)
    {
        // 1. Use provided reference if valid
        if (!string.IsNullOrWhiteSpace(reference))
            return reference;

        // 2. Get AppName from appsettings.json
        var appName = _config["AppName"];

        if (string.IsNullOrWhiteSpace(appName))
            throw new InvalidOperationException("AppName is not configured in appsettings.json");

        // 3. Generate random 2-digit number (10–99)
        var random = Random.Shared.Next(10, 100);

        // 4. Build reference
        return $"{orgName.ToUpper()}{appName}{random}";
    }
}

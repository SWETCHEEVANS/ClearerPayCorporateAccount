using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.External;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Infrastructure.Services;

public class InternalForeignWallets : IInternalForeignWallets
{
    private readonly IUserService _userService;
    private readonly ILogger<InternalForeignWallets> _logger;
    private readonly IWalletService _walletService;
    private readonly ISwetchDbContext _context;
    private readonly IConfiguration _config;
    private readonly OnboardingOrchestrator _orchestrator;

    public InternalForeignWallets(
        IUserService userService,
        IWalletService walletService,
        ISwetchDbContext context,
        IConfiguration config,
        OnboardingOrchestrator orchestrator,
        ILogger<InternalForeignWallets> logger
    )
    {
        _userService = userService;
        _context = context;
        _logger = logger;
        _walletService = walletService;
        _config = config;
        _orchestrator = orchestrator;
    }

    public async Task<OpenAccountResponse> CreateInternalWalletAsync(
        OpenInternalWalletRequestDTO dto
    )
    {
        try
        {
            _logger.LogInformation(
                "Initiating Internal Corporate Account Opening for: {BusinessName}",
                dto.SwetcheID
            );
            // var uniqueSwetcheId = StringGenerator.GenerateSwetcheID();
            var bizdetails = await _orchestrator.GetBusinessesBySwetcheIdAsync(dto.SwetcheID);
            if (bizdetails.Count() > 0)
            {
                return new OpenAccountResponse
                {
                    status = 404,
                    message = "Swetche ID does not exist!",
                    data = null,
                };
            }

            var business = bizdetails
                .Where(x => x.Businessinfo.RegNumber == dto.RcNumber)
                .FirstOrDefault();

            var userDetails = await _userService.GetProfileAsync(dto.SwetcheID);

            if (userDetails == null)
                throw new InvalidOperationException(
                    $"No user found for SwetcheID: {dto.SwetcheID}"
                );

            if (string.IsNullOrWhiteSpace(userDetails.PhoneNumber))
                throw new InvalidOperationException($"User does not have a valid phone number");

            var accountNumber = await GenerateAccountNumberAsync(userDetails.PhoneNumber);
            string accountRef = GetAccountReference(business.Businessinfo.Name);
            var walletReg = new WalletAccounts
            {
                SwetcheID = dto.SwetcheID,
                CustomerId = dto.RcNumber,
                AccountNumber = accountNumber,
                AccountReference = accountRef,
                CustomerName = business.Businessinfo.Name,
                BankName = "SWETCHE",
                RoutingCode = null,
                SwiftCode = null,
                BankCode = null,
                Currency = dto.Currency,
                Status = "PENDING APPROVAL",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = $"{userDetails.FirstName} {userDetails.LastName}",
            };
            _context.WalletAccounts.Add(walletReg);

            _context.WalletCreationManager.Add(
                new WalletCreationManager
                {
                    CurrencyCode = dto.Currency,
                    RegNumber = dto.RcNumber,
                    Status = "Pending Approval",
                    SwetcheID = dto.SwetcheID,
                    WalletType = "INTERNAL",
                }
            );
            await _context.SaveChangesAsync();

            return new OpenAccountResponse
            {
                status = 200,
                message = "Corporate account opened and registered successfully.",
                data = new VirtualAccountDetails()
                {
                    AccountName = business.Businessinfo.Name,
                    AccountNumber = accountNumber,
                    AccountReference = accountRef,
                    BankName = "SWETCHE",
                    Status = "PENDING APPROVAL",
                },
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to open corporate account for {Business}", dto.RcNumber);
            return new OpenAccountResponse
            {
                status = 500,
                message = $"Account Opening Failed: {ex.Message}",
            };
        }
    }

    public async Task<AccountStatusUpdateResponse> ApproveInternalWalletAsync(
        ApproveInternalWalletRequestDTO dto
    )
    {
        try
        {
            _logger.LogInformation(
                "Initiating Internal Corporate Account Approval for: {BusinessName}",
                dto.SwetcheID
            );
            // var uniqueSwetcheId = StringGenerator.GenerateSwetcheID();
            var acctdetails = await _context
                .WalletAccounts.Where(w =>
                    w.SwetcheID == dto.SwetcheID && w.AccountNumber == dto.AccountNumber
                )
                .FirstOrDefaultAsync();

            var request = await _context
                .WalletCreationManager.Where(w =>
                    w.SwetcheID == dto.SwetcheID && w.CurrencyCode == acctdetails.Currency
                )
                .FirstOrDefaultAsync();
            if (acctdetails == null)
            {
                return new AccountStatusUpdateResponse
                {
                    status = "FAILED",
                    message = "Account with the specified details does not exist!",
                };
            }

            var walletSync = await _walletService.RegisterNewAccountAsync(
                new OpenWalletRequest
                {
                    CustomerId = dto.SwetcheID,
                    AccountNumber = acctdetails.AccountNumber,
                    AccountReference = acctdetails.AccountReference,
                    CurrencyCode = acctdetails.Currency,
                }
            );
            if (!walletSync.IsSuccess)
            {
                _logger.LogCritical(
                    "Internal wallet Account ({Nuban}) failed to sync to Wallet Platform!",
                    acctdetails.AccountNumber
                );
            }

            acctdetails.Remarks = "APPROVED";
            acctdetails.Status = "ACTIVE";
            acctdetails.StatusUpdatedAt = DateTime.UtcNow;
            acctdetails.StatusUpdatedBy = dto.UpdatedBy;

            _context.WalletAccounts.Update(acctdetails);

            request.Status = "APPROVED";
            request.Remark = "COMPLETED";
            _context.WalletCreationManager.Update(request);

            await _context.SaveChangesAsync();

            return new AccountStatusUpdateResponse
            {
                status = "SUCCESS",
                message =
                    $"{acctdetails.AccountNumber} account approved and successfully activated for transaction.",
                AccountNumber = acctdetails.AccountNumber,
                AccountReference = acctdetails.AccountReference,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to approve corporate account for {Business}",
                dto.AccountNumber
            );
            return new AccountStatusUpdateResponse
            {
                status = "FAILED",
                message = $"Account Approval Failed: {ex.Message}",
            };
        }
    }

    public async Task<AccountStatusUpdateResponse> RejectInternalWalletAsync(
        RejectInternalWalletRequestDTO dto
    )
    {
        try
        {
            _logger.LogInformation(
                "Initiating Internal Corporate Account Rejection for: {BusinessName}",
                dto.SwetcheID
            );
            // var uniqueSwetcheId = StringGenerator.GenerateSwetcheID();
            var acctdetails = await _context
                .WalletAccounts.Where(w =>
                    w.SwetcheID == dto.SwetcheID && w.AccountNumber == dto.AccountNumber
                )
                .FirstOrDefaultAsync();

            var request = await _context
                .WalletCreationManager.Where(w =>
                    w.SwetcheID == dto.SwetcheID && w.CurrencyCode == acctdetails.Currency
                )
                .FirstOrDefaultAsync();

            if (acctdetails == null)
            {
                return new AccountStatusUpdateResponse
                {
                    status = "FAILED",
                    message = "Account with the specified details does not exist!",
                };
            }

            acctdetails.Remarks = dto.Remark;
            acctdetails.Status = "REJECTED";
            acctdetails.StatusUpdatedAt = DateTime.UtcNow;
            acctdetails.StatusUpdatedBy = dto.UpdatedBy;

            _context.WalletAccounts.Update(acctdetails);

            request.Status = "REJECTED";
            request.Remark = dto.Remark;
            _context.WalletCreationManager.Update(request);

            await _context.SaveChangesAsync();

            return new AccountStatusUpdateResponse
            {
                status = "SUCCESS",
                message =
                    $"{acctdetails.AccountNumber} account rejected and successfully deactivated for transaction.",
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to approve corporate account for {Business}",
                dto.AccountNumber
            );
            return new AccountStatusUpdateResponse
            {
                status = "FAILED",
                message = $"Account Approval Failed: {ex.Message}",
            };
        }
    }

    public async Task<string> GenerateAccountNumberAsync(
        string userphonenumber,
        CancellationToken ct = default
    )
    {
        // 🔹 Sanitize phone number (remove +, spaces, etc.)
        var digitsOnly = new string(userphonenumber.Where(char.IsDigit).ToArray());

        if (digitsOnly.Length < 8)
            throw new InvalidOperationException("Phone number must contain at least 8 digits");

        var last8 = digitsOnly[^8..];

        const int maxAttempts = 10;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            var prefix = Random.Shared.Next(10, 100); // 10–99
            var accountNumber = $"{prefix}{last8}";

            var exists = await _context
                .WalletAccounts.AsNoTracking()
                .AnyAsync(w => w.AccountNumber == accountNumber, ct);

            if (!exists)
                return accountNumber;
        }

        throw new InvalidOperationException(
            "Failed to generate a unique account number after multiple attempts"
        );
    }

    public string GetAccountReference(string orgName)
    {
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

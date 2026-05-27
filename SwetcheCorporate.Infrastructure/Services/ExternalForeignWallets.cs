using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.External;
using SwetcheCorporate.Application.DTOs.Tazapay;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Infrastructure.Services
{
    public class ExternalForeignWallets : IExternalForeignWallets
    {
        private readonly ILogger<ExternalForeignWallets> _logger;
        private readonly IWalletService _walletService;
        private readonly ISwetchDbContext _context;
        private readonly IConfiguration _config;
        private readonly OnboardingOrchestrator _orchestrator;
        private readonly ITazapayService _tazapayService;

        public ExternalForeignWallets(
            IWalletService walletService,
            ISwetchDbContext context,
            IConfiguration config,
            ITazapayService tazapayService,
            OnboardingOrchestrator orchestrator,
            ILogger<ExternalForeignWallets> logger
        )
        {
            _context = context;
            _logger = logger;
            _walletService = walletService;
            _config = config;
            _tazapayService = tazapayService;
            _orchestrator = orchestrator;
        }

        public async Task<ServiceResponse<TazapayEntityResponse>> CreateTazaEntityAsync(
            CreateEntityRequest dto,
            CancellationToken ct
        )
        {
            try
            {
                _logger.LogInformation(
                    "Initiating Tazapay Entity Creation for: {SwetcheID} via Tazapay API",
                    dto.BusinessID
                );
                // var uniqueSwetcheId = StringGenerator.GenerateSwetcheID();
                var bizdetails = await _orchestrator.GetBusinessByRegistrationNumberAsync(
                    dto.BusinessID
                );
                if (bizdetails == null)
                {
                    return new ServiceResponse<TazapayEntityResponse>
                    {
                        Code = 404,
                        Message = "Business with this ID does not exist!",
                        Data = null,
                    };
                }

                var tazaEntityResp = await _tazapayService.CreateTazapayEntityAsync(dto.details);
                if (tazaEntityResp.Data.status == "success")
                {
                    _logger.LogInformation(
                        "Tazapay Entity Creation successful for Business ID: {BusinessId}. Tazapay Entity ID: {TazapayEntityId}",
                        dto.BusinessID,
                        tazaEntityResp.Data.data.id
                    );

                    var extlRef = new ExternalReferences
                    {
                        SwetcheID = bizdetails.SwetcheID,
                        BusinessId = dto.BusinessID,
                        ServiceProvider = "Tazapay",
                        ExternalId = tazaEntityResp.Data.data.id,
                        CreatedAt = DateTime.UtcNow,
                    };
                    _context.ExternalReferences.Add(extlRef);
                    await _context.SaveChangesAsync();

                    return new ServiceResponse<TazapayEntityResponse>
                    {
                        Code = 200,
                        Message = "Tazapay entity created successfully.",
                        Data = tazaEntityResp.Data,
                    };
                }
                else
                {
                    _logger.LogError(
                        "Tazapay Entity Creation failed for Business: {businessId}. Error: {Error}",
                        dto.BusinessID,
                        tazaEntityResp.Data.message
                    );
                    return new ServiceResponse<TazapayEntityResponse>
                    {
                        Code = 200,
                        Message = tazaEntityResp.Data.message ?? "Failed to create Tazapay entity.",
                        Data = null,
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to Create Tazapay corporate entity for {Business}",
                    dto.BusinessID
                );
                return new ServiceResponse<TazapayEntityResponse>
                {
                    Code = 200,
                    Message = ex.Message,
                    Data = null,
                };
            }
        }

        public async Task<OpenForeignWalletResponse> CreateExternalWalletAsync(
            TazapayVirtualWalletRequestDTO dto,
            CancellationToken ct
        )
        {
            try
            {
                _logger.LogInformation(
                    "Initiating External {currencyCode} Wallet creation for: {BusinessName} via Tazapay API",
                    dto.CurrencyCode,
                    dto.BusinessID
                );
                // var uniqueSwetcheId = StringGenerator.GenerateSwetcheID();
                var bizdetails = await _orchestrator.GetBusinessByRegistrationNumberAsync(
                    dto.BusinessID
                );
                if (bizdetails == null)
                {
                    return new OpenForeignWalletResponse
                    {
                        status = 404,
                        message = "No Business was found with this Business ID!",
                        data = null,
                    };
                }

                var externalRef = await GetExternalReferenceAsync(dto.BusinessID, ct);
                if (externalRef == null)
                {
                    return new OpenForeignWalletResponse
                    {
                        status = 404,
                        message =
                            $"No Tazapay entity Id found for SwetcheID: {dto.BusinessID}. Please create the Tazapay entity before opening a {dto.CurrencyCode} wallet.",
                        data = null,
                    };
                }
                var cadwalletResp = await _tazapayService.CreateVirtualAccountAsync(
                    new TazapayCollectionRequest
                    {
                        alias = $"{dto.CurrencyCode} Collection Account",
                        country = dto.CountryCode,
                        description =
                            $"{dto.CurrencyCode} Virtual Account for {bizdetails.BusinessName}",
                        payment_method_type = $"local_bank_transfer_{dto.CurrencyCode.ToLower()}",
                        type = "virtual_account",
                        currencies = new List<string> { dto.CurrencyCode },
                    }
                );

                if (cadwalletResp.Code == 200)
                {
                    _logger.LogInformation(
                        "{currencyCode} Wallet via Tazapay API for SwetcheID: {SwetcheID}. was successful",
                        dto.CurrencyCode,
                        dto.BusinessID
                    );
                    var exwalletresp = await _walletService.RegisterNewAccountAsync(
                        new OpenWalletRequest
                        {
                            AccountNumber = cadwalletResp.Data.virtual_account.account_number,
                            AccountReference = cadwalletResp.Data.virtual_account.iban,
                            CurrencyCode = dto.CurrencyCode,
                            CustomerId = dto.BusinessID,
                        }
                    );
                    if (!exwalletresp.IsSuccess)
                    {
                        _logger.LogWarning(
                            "{currencyCode} Wallet via Tazapay API for SwetcheID: {SwetcheID}. was successful, But sync to Swetche Wallet failed",
                            dto.CurrencyCode,
                            dto.BusinessID
                        );
                    }
                    var walletaccount = new WalletAccounts
                    {
                        SwetcheID = bizdetails.SwetcheID,
                        CustomerId = dto.BusinessID,
                        AccountNumber = cadwalletResp.Data.virtual_account.account_number,
                        AccountReference = cadwalletResp.Data.virtual_account.iban,
                        CustomerName = cadwalletResp.Data.virtual_account.account_holder_name,
                        BankName = cadwalletResp.Data.virtual_account.bank_name,
                        RoutingCode = cadwalletResp.Data.virtual_account.bank_codes.routing_code,
                        SwiftCode = cadwalletResp.Data.virtual_account.bank_codes.swift_code,
                        Currency = dto.CurrencyCode,
                        Status = "ACTIVE",
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = bizdetails.SwetcheID,
                        BankCode = null,
                    };
                    _context.WalletAccounts.Add(walletaccount);

                    _context.WalletCreationManager.Add(
                        new WalletCreationManager
                        {
                            CurrencyCode = dto.CurrencyCode,
                            RegNumber = dto.BusinessID,
                            Status = "Pending Approval",
                            SwetcheID = dto.SwetcheID,
                            WalletType = "INTERNAL",
                        }
                    );

                    await _context.SaveChangesAsync();

                    return new OpenForeignWalletResponse
                    {
                        status = 200,
                        message = "Corporate account opened and registered successfully.",
                        data = new ForeignVirtualWalletDetails()
                        {
                            ServiceProvider = "Tazapay",
                            AccountName = cadwalletResp.Data.virtual_account.account_holder_name,
                            AccountNumber = cadwalletResp.Data.virtual_account.account_number,
                            AccountReference = cadwalletResp.Data.virtual_account.iban,
                            RoutingCode = cadwalletResp
                                .Data
                                .virtual_account
                                .bank_codes
                                .routing_code,
                            SwiftCode = cadwalletResp.Data.virtual_account.bank_codes.swift_code,
                            Status = "ACTIVE",
                        },
                    };
                }

                _logger.LogError(
                    "CAD Wallet creation via Tazapay API for SwetcheID: {SwetcheID}. failed. Error: {Error}",
                    dto.BusinessID,
                    cadwalletResp.Message
                );
                return new OpenForeignWalletResponse
                {
                    status = 200,
                    message =
                        cadwalletResp.Message
                        ?? $"Failed to create {dto.CurrencyCode} wallet via Tazapay.",
                    data = null,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to open corporate {CurrencyCode} wallet via Tazapay for {Business}",
                    dto.CurrencyCode,
                    dto.BusinessID
                );
                return new OpenForeignWalletResponse
                {
                    status = 500,
                    message = $"Account Opening Failed: {ex.Message}",
                };
            }
        }

        public async Task<AccountStatusUpdateResponse> ApproveExternalWalletAsync(
            ApproveInternalWalletRequestDTO dto
        )
        {
            try
            {
                _logger.LogInformation(
                    "Initiating Internal Corporate Account Approval for: {BusinessName}",
                    dto.SwetcheID
                );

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
                List<string> currencies = new List<string>();
                currencies.Add(acctdetails.Currency);

                var resp = await _tazapayService.CreateVirtualAccountAsync(
                    new TazapayCollectionRequest
                    {
                        alias = acctdetails.CustomerName,
                        country = "NG",
                        currencies = currencies,
                        description =
                            $"This account is used for {acctdetails.Currency} collections",
                        payment_method_type = $"local_bank_transfer_{acctdetails.Currency}",
                        type = "virtual_account",
                    }
                );
                if (resp.Code == 200)
                {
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
                    };
                }
                else
                {
                    return new AccountStatusUpdateResponse
                    {
                        status = "FAILED",
                        message =
                            $"{acctdetails.AccountNumber} account activation for transactions failed.",
                    };
                }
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

        public async Task<ExternalReferences?> GetExternalReferenceAsync(
            string swetcheId,
            CancellationToken ct = default
        )
        {
            // 1. Await the call and pass the CancellationToken (best practice)
            var externalRef = await _context
                .ExternalReferences.Where(w => w.SwetcheID == swetcheId)
                .FirstOrDefaultAsync(ct);

            // 2. Return the result
            return externalRef;
        }

        public string GetAccountReference(string orgName)
        {
            // 2. Get AppName from appsettings.json
            var appName = _config["AppName"];

            if (string.IsNullOrWhiteSpace(appName))
                throw new InvalidOperationException(
                    "AppName is not configured in appsettings.json"
                );

            // 3. Generate random 2-digit number (10–99)
            var random = Random.Shared.Next(10, 100);

            // 4. Build reference
            return $"{orgName.ToUpper()}{appName}{random}";
        }
    }
}

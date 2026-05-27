using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.Tazapay;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Infrastructure.Services
{
    public class AccountService : IAccountService
    {
        private readonly IExternalForeignWallets _extWallet;
        private readonly ILogger<AccountService> _logger;
        private readonly ISwetchDbContext _context;
        private readonly IWalletCreationService _walletManager;
        private readonly ICorporateAccountService _acctService;
        private readonly IInternalForeignWallets _internalForeignWallets;

        public AccountService(
            IExternalForeignWallets extWallet,
            ISwetchDbContext context,
            IWalletCreationService walletManager,
            ICorporateAccountService acctService,
            IInternalForeignWallets internalForeignWallets,
            ILogger<AccountService> logger
        )
        {
            _logger = logger;
            _context = context;
            _extWallet = extWallet;
            _walletManager = walletManager;
            _acctService = acctService;
            _internalForeignWallets = internalForeignWallets;
        }

        public async Task<ServiceResponse<WalletCreationManager>> GetRequestsById(
            long Id,
            CancellationToken ct
        )
        {
            try
            {
                var walletreqResponse = await _walletManager.GetRequestByIdAsync(Id);

                return walletreqResponse;
            }
            catch (Exception ex)
            {
                return new ServiceResponse<WalletCreationManager>
                {
                    Code = 500,
                    Message = $"Error getting all requests: {ex.Message}",
                };
            }
        }

        public async Task<ServiceResponse<List<WalletCreationManager>>> GetAllRequests(
            CancellationToken ct
        )
        {
            try
            {
                var walletreqResponse = await _walletManager.GetAllRequestsAsync();

                return walletreqResponse;
            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<WalletCreationManager>>
                {
                    Code = 500,
                    Message = $"Error getting all requests: {ex.Message}",
                };
            }
        }

        public async Task<ServiceResponse<bool>> CreateWalletRequestAsync(
            WalletCreationManagerDto dto,
            CancellationToken ct // Token respected here
        )
        {
            _logger.LogInformation(
                "Initiating external Tazapay workflow for RegNumber: {RegNumber}, Asset: {Currency}",
                dto.RegNumber,
                dto.CurrencyCode
            );

            try
            {
                var walletreqResponse = await _walletManager.CreateRequestAsync(dto);

                _logger.LogInformation(
                    "External Tazapay wallet request logged successfully with Code: {Code} for {RegNumber}",
                    walletreqResponse.Code,
                    dto.RegNumber
                );

                return walletreqResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to open corporate {CurrencyCode} wallet via Tazapay for RegNumber: {RegNumber}",
                    dto.CurrencyCode,
                    dto.RegNumber
                );

                return new ServiceResponse<bool>
                {
                    Code = 500,
                    Message = $"Account Opening Failed at gateway init: {ex.Message}",
                    Data = false,
                };
            }
        }

        public async Task<OpenAccountResponse> ApproveWalletCreation(
            ApproveWalletCreationRequestDto request
        )
        {
            _logger.LogInformation(
                "Orchestrating administrative wallet approval sequence for Request ID: {RequestId} by Admin: {AdminUser}",
                request.Id,
                request.ApprovedBy
            );

            try
            {
                // 1. Fetch and Validate the Request Meta-Record
                var walletRequest = await _walletManager.GetRequestByIdAsync(request.Id);

                if (walletRequest?.Data == null)
                {
                    _logger.LogWarning(
                        "Approval blocked. Wallet request verification failed for ID: {RequestId}",
                        request.Id
                    );
                    return new OpenAccountResponse
                    {
                        status = 404,
                        message = $"Wallet Creation request with ID {request.Id} does not exist!",
                    };
                }

                var requestData = walletRequest.Data;

                if (requestData.Status == "Completed" || requestData.Status == "Approved")
                {
                    _logger.LogWarning(
                        "Bypass attempt dropped. Request ID: {RequestId} is already processed with Status: {Status}",
                        request.Id,
                        requestData.Status
                    );
                    return new OpenAccountResponse
                    {
                        status = 400,
                        message =
                            $"Wallet Creation request with ID {request.Id} has already been processed!",
                    };
                }

                // 2. Load Core Context Entities in Parallel
                var userDetailsTask = _context.Users.FirstOrDefaultAsync(x =>
                    x.SwetcheID == requestData.SwetcheID
                );

                var accountDetailsTask = _context.WalletAccounts.FirstOrDefaultAsync(w =>
                    w.Currency == requestData.CurrencyCode && w.CustomerId == requestData.RegNumber
                );

                await Task.WhenAll(userDetailsTask, accountDetailsTask);

                var userdetails = await userDetailsTask;
                var acct = await accountDetailsTask;

                if (acct == null)
                {
                    _logger.LogWarning(
                        "Approval aborted. Missing tracking row in WalletAccounts for RegNumber: {RegNum}, Currency: {Currency}",
                        requestData.RegNumber,
                        requestData.CurrencyCode
                    );
                    return new OpenAccountResponse
                    {
                        status = 404,
                        message =
                            "Wallet Creation request failed! No corresponding account profile record found.",
                    };
                }

                if (userdetails == null)
                {
                    _logger.LogWarning(
                        "Approval aborted. Core SwetcheID user profile not found for: {SwetcheID}",
                        requestData.SwetcheID
                    );
                    return new OpenAccountResponse
                    {
                        status = 404,
                        message =
                            "Wallet Creation request failed! Core user details could not be verified.",
                    };
                }

                // 3. Routing Engine Based on Currency and Deployment Topology

                // --- CASE A: NIGERIAN NAIRA ENVELOPE (KREDI INTEGRATION) ---
                if (requestData.CurrencyCode == "NGN")
                {
                    _logger.LogInformation(
                        "Routing processing path: Opening Kredi Corporate Account for Registration Number: {RegNumber}",
                        requestData.RegNumber
                    );

                    var krereq = new KrediCustomerAccountOpen
                    {
                        first_name = userdetails.FirstName,
                        last_name = userdetails.LastName,
                        middle_name = userdetails.Othernames,
                        address = userdetails.Address,
                        bvn = userdetails.BVN,
                        phone = userdetails.PhoneNumber,
                        email = userdetails.Email,
                        country = "NGA",
                        gender = null,
                    };

                    var openaccountresponse = await _acctService.OpenCorporateAccountAsync(
                        new OpenAccountRequestDTO
                        {
                            SwetcheID = requestData.SwetcheID,
                            details = krereq,
                            RegNumber = requestData.RegNumber,
                            ApprovedBy = request.ApprovedBy, // Fixed: Passed the tracking admin instead of null
                        }
                    );

                    if (openaccountresponse.status != 200)
                    {
                        _logger.LogError(
                            "Third-party core banking provider account generation failed for {RegNumber}. Message: {Msg}",
                            requestData.RegNumber,
                            openaccountresponse.message
                        );

                        // CRITICAL FIX: Removed the status update to "Completed" on failure.
                        // We keep it pending so it can be retried or inspected.
                        return new OpenAccountResponse
                        {
                            status = 400,
                            message = $"Core Banking Provider Error: {openaccountresponse.message}",
                        };
                    }

                    // Success Path
                    _logger.LogInformation(
                        "Kredi Corporate Account initialized successfully for RegNumber: {RegNumber}",
                        requestData.RegNumber
                    );

                    return openaccountresponse;
                }

                // --- CASE B: FX FOREIGN BALANCES - INTERNAL WALLETS ---
                if (requestData.WalletType == "INTERNAL")
                {
                    _logger.LogInformation(
                        "Routing processing path: Activating Internal Foreign Wallet for SwetcheID: {SwetcheID}, Asset: {Currency}",
                        requestData.SwetcheID,
                        requestData.CurrencyCode
                    );

                    var respt = await _internalForeignWallets.ApproveInternalWalletAsync(
                        new ApproveInternalWalletRequestDTO
                        {
                            AccountNumber = acct.AccountNumber,
                            SwetcheID = acct.SwetcheID,
                            UpdatedBy = request.ApprovedBy,
                        }
                    );

                    if (respt.status == "SUCCESS")
                    {
                        _logger.LogInformation(
                            "Internal foreign ledger layer successfully linked for SwetcheID: {SwetcheID}",
                            requestData.SwetcheID
                        );

                        return new OpenAccountResponse
                        {
                            status = 200,
                            message = "Internal Wallet activated successfully",
                            data = new Application.DTOs.External.VirtualAccountDetails
                            {
                                AccountName = acct.CustomerName,
                                AccountNumber = acct.AccountNumber,
                                AccountReference = acct.AccountReference,
                                BankName = acct.BankName,
                                Status = acct.Status,
                            },
                        };
                    }

                    _logger.LogError(
                        "Internal ledger validation engine rejected activation for SwetcheID: {SwetcheID}",
                        requestData.SwetcheID
                    );
                    return new OpenAccountResponse
                    {
                        status = 400,
                        message = "Internal Wallet activation failed at ledger provisioning phase.",
                    };
                }

                // --- CASE C: FX FOREIGN BALANCES - EXTERNAL WALLETS ---
                _logger.LogInformation(
                    "Routing processing path: Provisioning External Foreign Provider Wallet for SwetcheID: {SwetcheID}, Asset: {Currency}",
                    requestData.SwetcheID,
                    requestData.CurrencyCode
                );

                var resp = await _extWallet.ApproveExternalWalletAsync(
                    new ApproveInternalWalletRequestDTO
                    {
                        AccountNumber = acct.AccountNumber,
                        SwetcheID = acct.SwetcheID,
                        UpdatedBy = request.ApprovedBy,
                    }
                );

                if (resp.status == "SUCCESS")
                {
                    _logger.LogInformation(
                        "External currency gateway provider provisioned wallet successfully for SwetcheID: {SwetcheID}",
                        requestData.SwetcheID
                    );

                    return new OpenAccountResponse
                    {
                        status = 200,
                        message = "External Wallet activated successfully", // Fixed typo statement context
                        data = new Application.DTOs.External.VirtualAccountDetails
                        {
                            AccountName = acct.CustomerName,
                            AccountNumber = acct.AccountNumber,
                            AccountReference = acct.AccountReference,
                            BankName = acct.BankName,
                            Status = acct.Status,
                        },
                    };
                }

                _logger.LogError(
                    "External global wallet provider failed to allocate account for SwetcheID: {SwetcheID}",
                    requestData.SwetcheID
                );
                return new OpenAccountResponse
                {
                    status = 400,
                    message =
                        "Processing external foreign wallet creation failed via partner gateway link.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogCritical(
                    ex,
                    "Fatal crash intercepted during execution pipeline optimization block for request: {Id}",
                    request.Id
                );
                return new OpenAccountResponse
                {
                    status = 500,
                    message =
                        "Internal System Error processing banking profile assignment execution.",
                };
            }
        }

        public async Task<ServiceResponse<bool>> DeclineWalletCreation(
            DeclineWalletRequestDTO request
        )
        {
            try
            {
                // 1. Fetch and Validate the Request Meta-Record

                var walletRequest = await _context
                    .WalletCreationManager.Where(x =>
                        x.Id == request.Id && x.SwetcheID == request.SwetcheID
                    )
                    .FirstOrDefaultAsync();

                if (walletRequest == null)
                {
                    _logger.LogWarning(
                        "Wallet request verification failed for ID: {RequestId}",
                        request.Id
                    );
                    return new ServiceResponse<bool>
                    {
                        Code = 404,
                        Message = $"Wallet Creation request with ID {request.Id} does not exist!",
                    };
                }

                if (walletRequest.Status == "Completed" || walletRequest.Status == "Approved")
                {
                    _logger.LogWarning(
                        "Bypass attempt dropped. Request ID: {RequestId} is already processed with Status: {Status}",
                        request.Id,
                        walletRequest.Status
                    );
                    return new ServiceResponse<bool>
                    {
                        Code = 400,
                        Message =
                            $"Wallet Creation request with ID {request.Id} has already been processed!",
                    };
                }

                walletRequest.Status = "REJECTED";
                walletRequest.Remark = request.Remark;
                _context.WalletCreationManager.Update(walletRequest);

                await _context.SaveChangesAsync();
                return new ServiceResponse<bool>
                {
                    Code = 200,
                    Message =
                        $"Wallet Creation request with ID {request.Id} has been marked as Declined!",
                    Data = true,
                };
            }
            catch (Exception ex)
            {
                _logger.LogCritical(
                    ex,
                    "Fatal crash intercepted during execution pipeline optimization block for request: {Id}",
                    request.Id
                );
                return new ServiceResponse<bool>
                {
                    Code = 500,
                    Message =
                        "Internal System Error processing banking profile assignment execution.",
                };
            }
        }
    }
}

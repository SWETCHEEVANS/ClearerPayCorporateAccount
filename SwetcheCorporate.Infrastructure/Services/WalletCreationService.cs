using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;
using SwetcheCorporate.Infrastructure.Data;

namespace SwetcheCorporate.Infrastructure.Services
{
    public class WalletCreationService : IWalletCreationService
    {
        private readonly SwetchDbContext _context;
        private readonly ILogger<WalletCreationService> _logger;

        public WalletCreationService(
            SwetchDbContext context,
            ILogger<WalletCreationService> logger // Fixed parameter naming collision
        )
        {
            _context = context;
            _logger = logger; // Corrected field assignment
        }

        // --- CREATE ---
        public async Task<ServiceResponse<bool>> CreateRequestAsync(
            WalletCreationManagerDto request
        )
        {
            _logger.LogInformation(
                "Initiating wallet creation request for Business SwetcheID: {SwetcheID}, Type: {WalletType}",
                request.SwetcheID,
                request.WalletType
            );

            try
            {
                var walletdetails = new WalletCreationManager
                {
                    SwetcheID = request.SwetcheID,
                    RegNumber = request.RegNumber,
                    CurrencyCode = request.CurrencyCode,
                    WalletType = request.WalletType,
                    Status = "Pending Approval",
                    CreatedAt = DateTime.UtcNow,
                };

                await _context.WalletCreationManager.AddAsync(walletdetails);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Successfully logged wallet creation request. Generated ID: {Id} for SwetcheID: {SwetcheID}",
                    walletdetails.Id,
                    request.SwetcheID
                );

                return new ServiceResponse<bool>
                {
                    Code = 201,
                    Data = true,
                    Message = "Wallet creation request logged successfully.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to create wallet request for Business: {SwetcheID}. Currency: {Currency}",
                    request.SwetcheID,
                    request.CurrencyCode
                );

                return new ServiceResponse<bool>
                {
                    Code = 500,
                    Data = false,
                    Message = "Internal server error logging request.",
                };
            }
        }

        // --- READ (BY ID) ---
        public async Task<ServiceResponse<WalletCreationManager>> GetRequestByIdAsync(long id)
        {
            _logger.LogInformation("Fetching wallet request details for ID: {Id}", id);

            var request = await _context.WalletCreationManager.FindAsync(id);
            if (request == null)
            {
                _logger.LogWarning(
                    "Wallet creation request look up failed. ID: {Id} not found.",
                    id
                );
                return new ServiceResponse<WalletCreationManager>
                {
                    Code = 404,
                    Message = "Wallet request record not found.",
                };
            }

            return new ServiceResponse<WalletCreationManager>
            {
                Code = 200,
                Data = request,
                Message = "Success",
            };
        }

        // --- READ (BY BUSINESS) ---
        public async Task<ServiceResponse<List<WalletCreationManager>>> GetRequestsByBusinessAsync(
            string swetcheId
        )
        {
            _logger.LogInformation(
                "Retrieving all wallet history records for SwetcheID: {SwetcheID}",
                swetcheId
            );

            var requests = await _context
                .WalletCreationManager.Where(w => w.SwetcheID == swetcheId)
                .OrderByDescending(w => w.CreatedAt)
                .ToListAsync();

            _logger.LogInformation(
                "Found {Count} wallet records for SwetcheID: {SwetcheID}",
                requests.Count,
                swetcheId
            );

            return new ServiceResponse<List<WalletCreationManager>>
            {
                Code = 200,
                Data = requests,
                Message = requests.Any()
                    ? "Success"
                    : "No wallet requests found for this business.",
            };
        }

        //---- GET ALL RECORDS ----
        public async Task<ServiceResponse<List<WalletCreationManager>>> GetAllRequestsAsync()
        {
            _logger.LogInformation(
                "Admin data fetch requested: Retrieving all logged wallet creation records."
            );

            var requests = await _context
                .WalletCreationManager.OrderByDescending(w => w.CreatedAt) // Changed to descending to keep latest requests on top
                .ToListAsync();

            return new ServiceResponse<List<WalletCreationManager>>
            {
                Code = 200,
                Data = requests,
                Message = "Success",
            };
        }

        // --- READ (PENDING APPROVALS) ---
        public async Task<ServiceResponse<List<WalletCreationManager>>> GetPendingRequestsAsync()
        {
            _logger.LogInformation(
                "Fetching active queue of pending wallet requests for processing."
            );

            var pendingRequests = await _context
                .WalletCreationManager.Where(w => w.Status == "Pending Approval")
                .OrderBy(w => w.CreatedAt)
                .ToListAsync();

            return new ServiceResponse<List<WalletCreationManager>>
            {
                Code = 200,
                Data = pendingRequests,
                Message = "Success",
            };
        }

        // --- UPDATE (APPROVE ACTION) ---
        public async Task<ServiceResponse<WalletCreationManager>> ApproveRequestAsync(
            UpdateWalletCreationManagerDto req
        )
        {
            _logger.LogInformation(
                "Admin action triggered: Approving wallet request ID: {Id} by Admin User: {AdminUser}",
                req.Id,
                req.AdminUser
            );

            try
            {
                var request = await _context.WalletCreationManager.FindAsync(req.Id);
                if (request == null)
                {
                    _logger.LogWarning(
                        "Approval aborted. Wallet request ID: {Id} does not exist.",
                        req.Id
                    );
                    return new ServiceResponse<WalletCreationManager>
                    {
                        Code = 404,
                        Message = "Record not found.",
                    };
                }

                if (request.Status != "Pending Approval")
                {
                    _logger.LogWarning(
                        "Concurrancy or multi-click bypass detected: Wallet request ID: {Id} is already status: {Status}. Admin: {AdminUser} blocked.",
                        req.Id,
                        request.Status,
                        req.AdminUser
                    );

                    return new ServiceResponse<WalletCreationManager>
                    {
                        Code = 400,
                        Message = $"Cannot approve a request that is already {request.Status}.",
                    };
                }

                request.Status = "Approved";
                request.Remark = "Approved for Creation";
                request.ReviewedBy = req.AdminUser;
                request.ReviewedAt = DateTime.UtcNow;

                _context.WalletCreationManager.Update(request);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Wallet request ID: {Id} for SwetcheID: {SwetcheID} successfully APPROVED by {AdminUser}",
                    request.Id,
                    request.SwetcheID,
                    req.AdminUser
                );

                return new ServiceResponse<WalletCreationManager>
                {
                    Code = 200,
                    Data = request,
                    Message = "Wallet creation request approved.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Critical database failure during approval update context for Request ID: {Id} by Admin: {AdminUser}",
                    req.Id,
                    req.AdminUser
                );

                return new ServiceResponse<WalletCreationManager>
                {
                    Code = 500,
                    Message = "Internal server error during approval phase.",
                };
            }
        }

        // --- UPDATE (REJECT ACTION) ---
        public async Task<ServiceResponse<WalletCreationManager>> RejectRequestAsync(
            UpdateWalletCreationManagerDto req
        )
        {
            _logger.LogInformation(
                "Admin action triggered: Rejecting wallet request ID: {Id} by Admin User: {AdminUser}. Reason: {Reason}",
                req.Id,
                req.AdminUser,
                req.Reason
            );

            try
            {
                var request = await _context.WalletCreationManager.FindAsync(req.Id);
                if (request == null)
                {
                    _logger.LogWarning(
                        "Rejection aborted. Wallet request ID: {Id} does not exist.",
                        req.Id
                    );
                    return new ServiceResponse<WalletCreationManager>
                    {
                        Code = 404,
                        Message = "Record not found.",
                    };
                }

                if (request.Status != "Pending Approval")
                {
                    _logger.LogWarning(
                        "Rejection blocked. Wallet request ID: {Id} is already processed as status: {Status}. Admin context: {AdminUser}",
                        req.Id,
                        request.Status,
                        req.AdminUser
                    );

                    return new ServiceResponse<WalletCreationManager>
                    {
                        Code = 400,
                        Message = $"Cannot process request status context: {request.Status}.",
                    };
                }

                request.Status = "Rejected";
                request.Remark = req.Reason;
                request.ReviewedBy = req.AdminUser;
                request.ReviewedAt = DateTime.UtcNow;

                _context.WalletCreationManager.Update(request);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Wallet request ID: {Id} for SwetcheID: {SwetcheID} successfully REJECTED by {AdminUser}.",
                    request.Id,
                    request.SwetcheID,
                    req.AdminUser
                );

                return new ServiceResponse<WalletCreationManager>
                {
                    Code = 200,
                    Data = request,
                    Message = "Wallet creation request rejected.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Critical database failure during execution phase for Rejection Request ID: {Id}",
                    req.Id
                );
                return new ServiceResponse<WalletCreationManager>
                {
                    Code = 500,
                    Message = "Internal server error processing execution drop.",
                };
            }
        }

        // --- DELETE ---
        public async Task<ServiceResponse<bool>> DeleteRequestAsync(
            DeleteWalletCreationManagerDto req
        )
        {
            _logger.LogWarning(
                "Destructive operation invoked: Attempting to remove wallet logs index ID: {Id}",
                req.Id
            );

            try
            {
                var request = await _context.WalletCreationManager.FindAsync(req.Id);
                if (request == null)
                {
                    _logger.LogWarning(
                        "Delete drop failed. Record index key target: {Id} was not found.",
                        req.Id
                    );
                    return new ServiceResponse<bool>
                    {
                        Code = 404,
                        Data = false,
                        Message = "Record not found.",
                    };
                }

                _context.WalletCreationManager.Remove(request);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Record index key target: {Id} successfully purged from management log pipeline queue.",
                    req.Id
                );

                return new ServiceResponse<bool>
                {
                    Code = 200,
                    Data = true,
                    Message = "Record dropped from manager logging queue.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Critical processing failure removing record target index entity: {Id}",
                    req.Id
                );
                return new ServiceResponse<bool>
                {
                    Code = 500,
                    Data = false,
                    Message = "Internal processing failure.",
                };
            }
        }
    }
}

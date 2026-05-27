using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Infrastructure.Services
{
    public class AdminManagementService : IAdminManagementService
    {
        private readonly ISwetchDbContext _context;
        private readonly ILogger<AdminManagementService> _logger;

        public AdminManagementService(
            ISwetchDbContext context,
            ILogger<AdminManagementService> logger
        )
        {
            _logger = logger;
            _context = context;
        }

        public async Task<ServiceResponse<List<Business>>> GetAdminCustomerDirectoryAsync(
            string? statusFilter,
            CancellationToken ct
        )
        {
            _logger.LogInformation(
                "Admin data directory query invoked with filter parameter: '{Filter}'",
                statusFilter
            );

            try
            {
                var query = _context.Businesses.AsNoTracking();

                // 2. Conditionally apply filters directly to the database expression tree
                if (!string.IsNullOrWhiteSpace(statusFilter))
                {
                    var upperFilter = statusFilter.ToUpper();

                    if (upperFilter == "ONBOARDED")
                    {
                        // Show only fully processed clients
                        query = query.Where(c => c.Status == "APPROVED");
                    }
                    else if (upperFilter == "ONBOARDING")
                    {
                        // Show clients still moving through the pipeline (e.g., pending registration or Sumsub liveness)
                        query = query.Where(c => c.Status != "APPROVED");
                    }
                }

                // 3. Apply sorting and execute the final optimized SQL query statement
                var customers = await query.OrderByDescending(c => c.CreatedAt).ToListAsync(ct);

                _logger.LogInformation(
                    "Successfully compiled {Count} records for admin directory inspection pipeline.",
                    customers.Count
                );

                return new ServiceResponse<List<Business>>
                {
                    Code = 200,
                    Message = "Customer directory retrieved successfully.",
                    Data = customers,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Fatal system drop compiling administrative customer management lists."
                );
                return new ServiceResponse<List<Business>>
                {
                    Code = 500,
                    Message =
                        $"Internal processing fault generating directory records: {ex.Message}",
                    Data = new List<Business>(),
                };
            }
        }

        public async Task<
            ServiceResponse<List<AdminBusinessWithUserDto>>
        > GetBusinessDirectoryWithOwnersAsync(string? statusFilter, CancellationToken ct)
        {
            _logger.LogInformation(
                "Admin business directory view requested with status filtering option: '{Filter}'",
                statusFilter
            );

            try
            {
                // 1. Initialize deferred query execution tree including the navigation property join
                var query = _context.Businesses.Include(b => b.User).AsNoTracking();

                // 2. Wire status inputs to match your class constants: OnboardingStatuses
                if (!string.IsNullOrWhiteSpace(statusFilter))
                {
                    var upperFilter = statusFilter.ToUpper();

                    if (upperFilter == "ONBOARDED")
                    {
                        // Business accounts completely processed and passed onboarding checks
                        query = query.Where(b => b.KYBStatus == OnboardingStatuses.Approved);
                    }
                    else if (upperFilter == "ONBOARDING")
                    {
                        // Any accounts still actively moving through validation stages or rejected
                        query = query.Where(b => b.KYBStatus != OnboardingStatuses.Approved);
                    }
                }

                // 3. Project the joined tables cleanly into the data summary structures
                var result = await query
                    .OrderByDescending(b => b.CreatedAt)
                    .Select(b => new AdminBusinessWithUserDto
                    {
                        BusinessId = b.Id,
                        SwetcheID = b.SwetcheID,
                        BusinessName = b.BusinessName,
                        RegistrationNumber = b.RegistrationNumber,
                        EntityType = b.EntityType,
                        KYBStage = b.KYBStage,
                        KYBStatus = b.KYBStatus,
                        VirtualAccountNumber = b.VirtualAccountNumber,
                        BusinessCreatedAt = b.CreatedAt,

                        // Safely extraction strings from the parent Users domain object structure via navigation references
                        OwnerFirstName = b.User != null ? b.User.FirstName : "N/A",
                        OwnerOtherNames = b.User != null ? b.User.Othernames : "N/A",
                        OwnerLastName = b.User != null ? b.User.LastName : "N/A",
                        OwnerEmail = b.User != null ? b.User.Email : "N/A",
                        OwnerPhoneNumber = b.User != null ? b.User.PhoneNumber : "N/A",
                    })
                    .ToListAsync(ct);

                return new ServiceResponse<List<AdminBusinessWithUserDto>>
                {
                    Code = 200,
                    Message = "Administrative corporate business records compiled successfully.",
                    Data = result,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "A fatal application processing exception occurred parsing business directory lists."
                );
                return new ServiceResponse<List<AdminBusinessWithUserDto>>
                {
                    Code = 500,
                    Message = $"Internal engine fault processing directory tables: {ex.Message}",
                    Data = new List<AdminBusinessWithUserDto>(),
                };
            }
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;
using SwetcheCorporate.Infrastructure.Data;

namespace SwetcheCorporate.Infrastructure.Services;

public class BeneficiaryService : IBeneficiaryService
{
    private readonly SwetchDbContext _context;
    private readonly ILogger<BeneficiaryService> _logger;

    public BeneficiaryService(SwetchDbContext context, ILogger<BeneficiaryService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ServiceResponse<bool>> AddBeneficiaryAsync(BeneficiaryDto request)
    {
        try
        {
            // 1. Check if beneficiary already exists for this customer
            var exists = await _context.Beneficiaries.AnyAsync(b =>
                b.CustomerId == request.CustomerId && b.AccountNumber == request.AccountNumber
            );

            if (exists)
            {
                return new ServiceResponse<bool>
                {
                    Code = 409,
                    Message = "Beneficiary already exists.",
                    Data = false,
                };
            }

            // 2. Map DTO to Entity
            var beneficiary = new Beneficiary
            {
                CustomerId = request.CustomerId,
                AccountNumber = request.AccountNumber,
                Address = request.Address,
                AccountName = request.AccountName,
                BankCode = request.BankCode,
                BankName = request.BankName,
                CreatedAt = DateTime.UtcNow,
                BeneficiaryAlias = request.BeneficiaryAlias,
                BeneficiaryType = request.BeneficiaryType,
                Country = request.Country,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                DialCode = request.DialCode,
                Iban = request.Iban,
                RoutingCode = request.RoutingCode,
                SwiftCode = request.SwiftCode,
                TaxId = request.TaxId,
                ABACode = request.ABACode,
                City = request.City,
                ExternalId = request.ExternalId,
                IsActive = true,
                IntermediaryBank = request.IntermediaryBank,
                IntermediarySWIFTCode = request.IntermediarySWIFTCode,
                CurrencyCode = request.CurrencyCode,
            };

            _context.Beneficiaries.Add(beneficiary);
            await _context.SaveChangesAsync();

            return new ServiceResponse<bool>
            {
                Code = 200,
                Message = "Beneficiary added successfully.",
                Data = true,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding beneficiary for Customer: {Id}", request.CustomerId);
            return new ServiceResponse<bool>
            {
                Code = 500,
                Message = "Internal Server Error",
                Data = false,
            };
        }
    }

    public async Task<ServiceResponse<List<Beneficiary>>> GetCustomerBeneficiariesAsync(
        string customerId
    )
    {
        try
        {
            var beneficiaries = await _context
                .Beneficiaries.Where(b => b.CustomerId == customerId && b.IsActive)
                .ToListAsync();

            return new ServiceResponse<List<Beneficiary>>
            {
                Code = 200,
                Message = "Beneficiaries retrieved successfully.",
                Data = beneficiaries,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving beneficiaries for Customer: {Id}", customerId);
            return new ServiceResponse<List<Beneficiary>>
            {
                Code = 500,
                Message = "Internal Server Error",
                Data = null,
            };
        }
    }

    public async Task<ServiceResponse<bool>> RemoveBeneficiaryAsync(long id, string customerId)
    {
        try
        {
            // 1. Find the specific beneficiary owned by this customer
            var beneficiary = await _context.Beneficiaries.FirstOrDefaultAsync(b =>
                b.Id == id && b.CustomerId == customerId
            );

            if (beneficiary == null)
            {
                _logger.LogWarning(
                    "Remove attempt failed: Beneficiary {Id} not found for Customer {Cust}",
                    id,
                    customerId
                );
                return new ServiceResponse<bool>
                {
                    Code = 404,
                    Message = "Beneficiary not found or you do not have permission to remove it.",
                    Data = false,
                };
            }

            // 2. Perform a "Soft Delete"
            beneficiary.IsActive = false;

            _context.Beneficiaries.Update(beneficiary);
            await _context.SaveChangesAsync();

            return new ServiceResponse<bool>
            {
                Code = 200,
                Message = "Beneficiary removed successfully.",
                Data = true,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing beneficiary {Id}", id);
            return new ServiceResponse<bool>
            {
                Code = 500,
                Message = "Internal Server Error",
                Data = false,
            };
        }
    }

    public async Task<ServiceResponse<Beneficiary>> GetBeneficiaryByAliasAsync(
        string alias,
        string customerId
    )
    {
        try
        {
            var beneficiaryDetails = await _context
                .Beneficiaries.Where(b =>
                    b.CustomerId == customerId && b.BeneficiaryAlias == alias && b.IsActive
                )
                .FirstOrDefaultAsync();

            return new ServiceResponse<Beneficiary>
            {
                Code = 200,
                Message = "Beneficiary retrieved successfully.",
                Data = beneficiaryDetails,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving beneficiary for Customer: {Id}", customerId);
            return new ServiceResponse<Beneficiary>
            {
                Code = 500,
                Message = "Internal Server Error",
                Data = null,
            };
        }
    }

    public async Task<ServiceResponse<Beneficiary>> GetBeneficiaryByExternalIdAsync(
        string externalId,
        string customerId
    )
    {
        try
        {
            var beneficiaryDetails = await _context
                .Beneficiaries.Where(b =>
                    b.CustomerId == customerId && b.ExternalId == externalId && b.IsActive
                )
                .FirstOrDefaultAsync();

            return new ServiceResponse<Beneficiary>
            {
                Code = 200,
                Message = "Beneficiary retrieved successfully.",
                Data = beneficiaryDetails,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving beneficiary for Customer: {Id}", customerId);
            return new ServiceResponse<Beneficiary>
            {
                Code = 500,
                Message = "Internal Server Error",
                Data = null,
            };
        }
    }

    public async Task<ServiceResponse<List<Beneficiary>>> GetBeneficiaryByCurrencyCodeAsync(
        string customerId,
        string Currency
    )
    {
        try
        {
            var beneficiaryDetails = await _context
                .Beneficiaries.Where(b =>
                    b.CustomerId == customerId && b.CurrencyCode == Currency && b.IsActive
                )
                .ToListAsync();

            return new ServiceResponse<List<Beneficiary>>
            {
                Code = 200,
                Message = "Beneficiary retrieved successfully.",
                Data = beneficiaryDetails,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving beneficiary for Customer: {Id}", customerId);
            return new ServiceResponse<List<Beneficiary>>
            {
                Code = 500,
                Message = "Internal Server Error",
                Data = null,
            };
        }
    }

    public async Task<ServiceResponse<Beneficiary>> GetBeneficiaryByIdAsync(
        long id,
        string customerId
    )
    {
        try
        {
            var beneficiaryDetails = await _context
                .Beneficiaries.Where(b => b.CustomerId == customerId && b.Id == id && b.IsActive)
                .FirstOrDefaultAsync();

            return new ServiceResponse<Beneficiary>
            {
                Code = 200,
                Message = "Beneficiary retrieved successfully.",
                Data = beneficiaryDetails,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving beneficiary for Customer: {Id}", customerId);
            return new ServiceResponse<Beneficiary>
            {
                Code = 500,
                Message = "Internal Server Error",
                Data = null,
            };
        }
    }

    public async Task<ServiceResponse<bool>> UpdateBeneficiaryAsync(UpdateBeneficiaryDto request)
    {
        try
        {
            // 1. Fetch the existing beneficiary for this specific customer
            var beneficiary = await _context.Beneficiaries.FirstOrDefaultAsync(b =>
                b.Id == request.Id && b.CustomerId == request.CustomerId
            );

            if (beneficiary == null)
            {
                return new ServiceResponse<bool>
                {
                    Code = 404,
                    Message = "Beneficiary not found.",
                    Data = false,
                };
            }

            // 2. Update Fields
            // Note: We don't update CustomerId or CreatedAt.
            beneficiary.AccountName = request.AccountName ?? beneficiary.AccountName;
            beneficiary.AccountNumber = request.AccountNumber ?? beneficiary.AccountNumber;
            beneficiary.BeneficiaryAlias = request.BeneficiaryAlias ?? beneficiary.BeneficiaryAlias;
            beneficiary.BankName = request.BankName ?? beneficiary.BankName;
            beneficiary.BankCode = request.BankCode ?? beneficiary.BankCode;
            beneficiary.SwiftCode = request.SwiftCode ?? beneficiary.SwiftCode;
            beneficiary.Iban = request.Iban ?? beneficiary.Iban;
            beneficiary.RoutingCode = request.RoutingCode ?? beneficiary.RoutingCode;
            beneficiary.ABACode = request.ABACode ?? beneficiary.ABACode;
            beneficiary.Country = request.Country ?? beneficiary.Country;
            beneficiary.City = request.City ?? beneficiary.City;
            beneficiary.Address = request.Address ?? beneficiary.Address;
            beneficiary.Email = request.Email ?? beneficiary.Email;
            beneficiary.PhoneNumber = request.PhoneNumber ?? beneficiary.PhoneNumber;
            beneficiary.TaxId = request.TaxId ?? beneficiary.TaxId;

            beneficiary.CurrencyCode = request.CurrencyCode ?? beneficiary.CurrencyCode;
            beneficiary.IntermediaryBank = request.IntermediaryBank ?? beneficiary.IntermediaryBank;
            beneficiary.IntermediarySWIFTCode =
                request.IntermediarySWIFTCode ?? beneficiary.IntermediarySWIFTCode;
            beneficiary.UpdatedAt = DateTime.UtcNow; // Update the timestamp for the audit trail

            // Update the timestamp for the audit trail
            // If your entity has an 'UpdatedAt' field, use that.
            // Otherwise, updating the properties is tracked by EF Change Tracker.

            _context.Beneficiaries.Update(beneficiary);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Beneficiary {Id} updated for Customer {Cust}",
                request.Id,
                request.CustomerId
            );

            return new ServiceResponse<bool>
            {
                Code = 200,
                Message = "Beneficiary details updated successfully.",
                Data = true,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error updating beneficiary {Id} for Customer: {Cust}",
                request.Id,
                request.CustomerId
            );
            return new ServiceResponse<bool>
            {
                Code = 500,
                Message = "Internal Server Error",
                Data = false,
            };
        }
    }
}

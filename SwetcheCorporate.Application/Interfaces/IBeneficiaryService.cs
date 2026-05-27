using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Application.Interfaces;

public interface IBeneficiaryService
{
    Task<ServiceResponse<bool>> AddBeneficiaryAsync(BeneficiaryDto request);
    Task<ServiceResponse<List<Beneficiary>>> GetCustomerBeneficiariesAsync(string customerId);
    Task<ServiceResponse<bool>> RemoveBeneficiaryAsync(long id, string customerId);
    Task<ServiceResponse<Beneficiary>> GetBeneficiaryByAliasAsync(string alias, string customerId);
    Task<ServiceResponse<Beneficiary>> GetBeneficiaryByExternalIdAsync(
        string externalId,
        string customerId
    );
    Task<ServiceResponse<bool>> UpdateBeneficiaryAsync(UpdateBeneficiaryDto request);
    Task<ServiceResponse<Beneficiary>> GetBeneficiaryByIdAsync(long id, string customerId);
    Task<ServiceResponse<List<Beneficiary>>> GetBeneficiaryByCurrencyCodeAsync(
        string customerId,
        string Currency
    );
}

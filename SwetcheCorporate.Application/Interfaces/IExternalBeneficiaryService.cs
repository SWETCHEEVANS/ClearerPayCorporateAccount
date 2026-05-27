using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface IExternalBeneficiaryService
    {
        /// <summary>
        /// Orchestrates the creation of a beneficiary on Tazapay and 
        /// persists the record to the local database with the generated ExternalId.
        /// </summary>
        /// <param name="dto">The beneficiary data transfer object.</param>
        /// <returns>The Tazapay Beneficiary ID (external_id) if successful; otherwise, an empty string.</returns>
        Task<string> NewExternalBeneficiaryAsync(BeneficiaryDto dto);
    }
}
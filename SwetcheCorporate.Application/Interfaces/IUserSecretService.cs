using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface IUserSecretService
    {
        Task<ServiceResponse<SecretResponse>> InitializeSecretAsync(CreateSecretRequest request);
        Task<ServiceResponse<bool>> VerifySecretAsync(VerifySecretRequest request);
        Task<ServiceResponse<bool>> ChangeSecretAsync(UpdateSecretRequest request);
        //Task<ServiceResponse<SecretResponse>> GetSecretMetadataAsync(string swetcheId);
    }
}

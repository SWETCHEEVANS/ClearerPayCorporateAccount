using SwetcheCorporate.Application.DTOs.External;

namespace SwetcheCorporate.Application.Interfaces;
public interface INibssService
{
    Task<NinVerificationResponse> VerifyNinAsync(NinVerificationRequest request);
    Task<BusinessVerificationResponse> VerifyBusinessAsync(BusinessVerificationRequest request);
}
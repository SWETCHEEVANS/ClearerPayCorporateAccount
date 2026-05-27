using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.External;

namespace SwetcheCorporate.Application.Interfaces;

public interface IKorapayService
{
    //Task<ServiceResponse<KoraPayIdentityResponse>> VerifyCacAsync(string rcNumber);

    Task<ServiceResponse<KoraPayBVNResponse>> VerifyBvnAsync(string bvn);
    Task<ServiceResponse<KoraPayNINResponse>> VerifyNinAsync(string nin);
    Task<ServiceResponse<KoraPayIdentityResponse>> VerifyCacAsync(IdcheckRequest req);
    Task<KoraResponse<AccountHolderDetails>> CreateAccountHolderAsync(AccountHolderRequest request);
    bool IsValidWebhookSignature(string signature, string rawBody);
    Task<KoraResponse<VirtualAccountDetails>> CreateVirtualAccountAsync(
        VirtualAccountRequestDto request
    );

    // 3. Transactions & Files
    Task<KoraResponse<List<KoraTransaction>>> GetAccountTransactionsAsync(string accountNumber);

    Task<KoraResponse<UploadUrlResponse>> GenerateUploadUrlAsync(FileUploadRequest request);

    Task<KoraResponse<object>> UpdateKycAsync(string reference, object kycData);

    Task<KoraResponse<VirtualAccountDetails>> GetVirtualAccountAsync(string accountReference);

    Task<KoraResponse<List<object>>> GetTransactionsByAccountNumberAsync(string accountNumber);

    Task<KoraResponse<UploadUrlResponse>?> GenerateUploadUrlAsync(
        string fileName,
        string contentType
    );

    Task<KoraResponse<KoraTransaction>> VerifyTransactionAsync(string transactionReference);
    Task<KoraResponse<AccountHolderDetails>> GetAccountHolderAsync(string reference);
    Task<KoraResponse<object>> UpdateAccountHolderKycAsync(
        string reference,
        KycUpdateRequest request
    );
    Task<KoraResponse<List<KoraBank>>> GetBanksAsync(string countryCode = "NG");

    Task<KoraResponse<NameEnquiryData>> ResolveAccountAsync(KoraResolveRequest request);

    Task<KoraResponse<KoraTransaction>> InitiatePayoutAsync(KoraDisburseRequest request);

    Task<KoraResponse<KoraTransaction>> VerifyPayoutAsync(string transactionReference);
}

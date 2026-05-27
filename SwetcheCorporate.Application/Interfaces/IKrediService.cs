using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Interfaces;

public interface IKrediService
{
    /// <summary>
    /// Communicates with Kredi Bank to register a customer and generate a NUBAN.
    /// </summary>
    Task<KrediCustomerAccountOpenResponse> OpenCorporateAccount(KrediCustomerAccountOpen request);
    Task<List<BankData>> GetBankListAsync();
    Task<NameEnquiryResponse> ResolveAccountAsync(NameEnquiryRequest request);
    Task<TransferResponse> InitiateTransferAsync(TransferRequestDto request);
    Task<VerifyTransactionResponse> VerifyByNubanAsync(string nuban);

    // The Actual Transfer
    Task<KrediApiResponse<KrediTransferResponseData>> TransferAsync(KrediTransferRequest request);
}

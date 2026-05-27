using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.External;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Application.Interfaces;

public interface ICorporateAccountService
{
    Task<OpenAccountResponse> OpenCorporateAccountAsync(OpenAccountRequestDTO dto);
    Task<ServiceResponse<NameEnquiryData>> GetAccountNameAsync(NameEnquiryDto enquiryDto);
    Task<ServiceResponse<TransferData>> ExecuteTransferAsync(TransferRequestDto dto);
    Task<ServiceResponse<TransactionDetail>> VerifyTransactionStatusAsync(
        string nuban,
        string yourReference
    );
    Task<ServiceResponse<List<TransactionDetail>>> GetRecentActivityAsync(
        string nuban,
        int count = 5
    );

    Task<ServiceResponse<bool>> ProcessWebhookUpdateAsync(KrediWebhookPayload payload);
    Task<ServiceResponse<List<WalletAccounts>>> GetCustomerWalletsAsync(string customerId);

    Task<ServiceResponse<List<WalletSummaryDto>>> GetCustomerWalletSummaryAsync(string customerId);

    Task<ServiceResponse<bool>> ProcessKoraPayInWebhookAsync(KoraWebhookPayload payload);
}

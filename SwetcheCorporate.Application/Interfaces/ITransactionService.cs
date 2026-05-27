using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Interfaces;

public interface ITransactionService
{
    /// <summary>
    /// Processes the incoming webhook from Kredi, updates the external wallet,
    /// and logs the transaction locally.
    /// </summary>
    Task<ServiceResponse<bool>> ProcessPayInWebhookAsync(KrediWebhookRequest request);

    Task<ServiceResponse<TransactionReceiptDto>> ProcessOutboundTransferAsync(
        PayoutRequestDto request
    );

    Task<ServiceResponse<List<TransactionHistoryDto>>> GetUserTransactionHistoryAsync(
        string accountNumber,
        int page = 1,
        int pageSize = 20
    );

    Task<ServiceResponse<List<TransactionHistoryDto>>> GetFilteredHistoryAsync(TransactionFilterDto filter);

    Task<List<BankData>> GetCachedBanksAsync();
}

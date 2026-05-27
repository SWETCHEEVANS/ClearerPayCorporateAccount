using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.SwetchWalletDTOs;

namespace SwetcheCorporate.Application.Interfaces;

public interface IWalletService
{
    // For syncing new Kredi accounts to the Wallet Platform
    Task<ServiceResponse<bool>> RegisterNewAccountAsync(OpenWalletRequest request);
    Task<ServiceResponse<bool>> SynchronizeBalanceAsync(WalletUpdateDto updateDto);
    Task<ServiceResponse<WalletTransResponse>> CreditCustomerWalletAsync(
        WalletTransRequest request
    );
    Task<ServiceResponse<WalletTransResponse>> DebitCustomerWalletAsync(WalletTransRequest request);
    Task<ServiceResponse<ExternalBalanceResponse>> GetCustomerBalanceAsync(
        ExternalBalanceRequest request
    );
    Task<ServiceResponse<IEnumerable<CurrencyResponseDto>>> GetAllCurrenciesAsync();
    Task<ServiceResponse<CurrencyResponseDto>> CreateCurrencyAsync(CreateCurrencyDto request);
    Task<ServiceResponse<bool>> UpdateCurrencyRateAsync(string code, UpdateCurrencyRateDto request);
    Task<ServiceResponse<List<WalletDetailDto>>> GetAllCustomerWalletsAsync(
        GetCustomerWalletDto req
    );

    Task<string> GetAuthTokenAsync();
}

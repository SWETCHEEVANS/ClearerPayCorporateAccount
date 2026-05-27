using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Interfaces;

public interface IInternalForeignWallets
{
    Task<OpenAccountResponse> CreateInternalWalletAsync(OpenInternalWalletRequestDTO dto);
    Task<AccountStatusUpdateResponse> ApproveInternalWalletAsync(
        ApproveInternalWalletRequestDTO dto
    );
    Task<AccountStatusUpdateResponse> RejectInternalWalletAsync(RejectInternalWalletRequestDTO dto);
}

using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.Tazapay;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface IExternalForeignWallets
    {
        Task<ServiceResponse<TazapayEntityResponse>> CreateTazaEntityAsync(
            CreateEntityRequest dto,
            CancellationToken ct
        );
        Task<OpenForeignWalletResponse> CreateExternalWalletAsync(
            TazapayVirtualWalletRequestDTO dto,
            CancellationToken ct
        );
        Task<AccountStatusUpdateResponse> ApproveExternalWalletAsync(
            ApproveInternalWalletRequestDTO dto
        );
    }
}

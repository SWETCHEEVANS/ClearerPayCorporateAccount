using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface IAccountService
    {
        Task<ServiceResponse<List<WalletCreationManager>>> GetAllRequests(CancellationToken ct);
        Task<ServiceResponse<WalletCreationManager>> GetRequestsById(long Id, CancellationToken ct);
        Task<ServiceResponse<bool>> CreateWalletRequestAsync(
            WalletCreationManagerDto dto,
            CancellationToken ct
        );
        Task<OpenAccountResponse> ApproveWalletCreation(ApproveWalletCreationRequestDto request);
        Task<ServiceResponse<bool>> DeclineWalletCreation(DeclineWalletRequestDTO request);
    }
}

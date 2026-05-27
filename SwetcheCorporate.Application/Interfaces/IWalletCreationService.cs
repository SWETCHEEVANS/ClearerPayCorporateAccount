using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface IWalletCreationService
    {
        Task<ServiceResponse<bool>> CreateRequestAsync(WalletCreationManagerDto request);
        Task<ServiceResponse<List<WalletCreationManager>>> GetAllRequestsAsync();
        Task<ServiceResponse<WalletCreationManager>> GetRequestByIdAsync(long id);
        Task<ServiceResponse<List<WalletCreationManager>>> GetRequestsByBusinessAsync(
            string swetcheId
        );
        Task<ServiceResponse<List<WalletCreationManager>>> GetPendingRequestsAsync();
        Task<ServiceResponse<WalletCreationManager>> ApproveRequestAsync(
            UpdateWalletCreationManagerDto req
        );
        Task<ServiceResponse<WalletCreationManager>> RejectRequestAsync(
            UpdateWalletCreationManagerDto req
        );
        Task<ServiceResponse<bool>> DeleteRequestAsync(DeleteWalletCreationManagerDto req);
    }
}

using SwetcheCorporate.Application.DTOs.External;

namespace SwetcheCorporate.Application.Interfaces;

public interface IProvidusService
{
    Task<VirtualAccountResponse> CreateVirtualAccountAsync(VirtualAccountRequest request);
}
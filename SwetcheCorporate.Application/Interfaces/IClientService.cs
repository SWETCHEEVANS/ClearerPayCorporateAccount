using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Application.Interfaces;

public interface IClientService
{
    Task<ClientRegistrationResponse> RegisterClientAsync(string appName, string description);
    Task<Client?> ValidateClientAsync(string appId, string appKey);
    Task<bool> UpdateClientStatusAsync(string appId, string status);
}

using Microsoft.AspNetCore.Identity.Data;
using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Interfaces;

public interface IAuthService
{
    Task<TokenResponse?> AuthenticateAsync(TokenRequest request);
    Task<TokenResponse?> RefreshTokenAsync(RefreshRequest request);
    string GenerateUserToken(
        string userId,
        string email,
        string firstName,
        string lastName,
        string phoneNumber,
        string swetcheId,
        string clientId,
        string role
    );
}
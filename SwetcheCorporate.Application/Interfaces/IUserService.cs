using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Interfaces;

public interface IUserService
{
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request, string clientId);
    Task<bool> UpdateProfileAsync(string swetcheId, UpdateUserDto update);
    Task<UserProfileDto?> GetProfileAsync(string swetcheId);
    Task<bool> ChangePasswordAsync(string swetcheId, ChangePasswordDto request);
}
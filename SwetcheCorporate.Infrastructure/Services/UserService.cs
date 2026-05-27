using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly ISwetchDbContext _context;
    private readonly ILogger<UserService> _logger;
    private readonly IAuthService _tokenService;

    public UserService(
        ISwetchDbContext context,
        ILogger<UserService> logger,
        IAuthService tokenService
    )
    {
        _context = context;
        _logger = logger;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, string clientId)
    {
        try
        {
            // 1. Fetch user and their login credentials
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            var userlogin = await _context.UserLogins.FirstOrDefaultAsync(u =>
                u.Email == request.Email
            );

            // 2. Validate existence and password
            // We use a general error message for security to prevent email enumeration
            if (
                user == null
                || userlogin == null
                || !BCrypt.Net.BCrypt.Verify(request.Password, userlogin.PasswordHash)
            )
            {
                _logger.LogWarning("Failed login attempt for email: {Email}", request.Email);
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            // 3. Generate the user-specific JWT
            string generatedToken = _tokenService.GenerateUserToken(
                user.Id.ToString(),
                user.Email,
                user.FirstName,
                user.LastName,
                user.PhoneNumber ?? "",
                user.SwetcheID,
                clientId,
                user.Role ?? "Business Owner"
            );

            _logger.LogInformation(
                "User {Email} logged in successfully from Client {ClientId}.",
                user.Email,
                clientId
            );
            userlogin.LastLogin = DateTime.UtcNow;
            _context.UserLogins.Update(userlogin);
            await _context.SaveChangesAsync();

            // 4. Construct response
            //string fullname = $"{user.FirstName} {user.LastName}";
            return new AuthResponseDto(
                user.SwetcheID,
                user.FirstName,
                user.LastName,
                user.Othernames,
                user.Email,
                generatedToken,
                user.Role ?? "Business Owner"
            );
        }
        catch (UnauthorizedAccessException ex)
        {
            // Rethrow specialized exceptions so the Controller can return a 401 Unauthorized
            throw;
        }
        catch (Exception ex)
        {
            // Log the actual technical error (e.g., DB Connection failed)
            _logger.LogError(
                ex,
                "An unexpected error occurred during Login for {Email}",
                request.Email
            );

            // Throw a generic message to the user/frontend
            throw new Exception("An internal error occurred during login. Please try again later.");
        }
    }

    public async Task<bool> UpdateProfileAsync(string swetcheId, UpdateUserDto update)
    {
        try
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.SwetcheID == swetcheId);

            if (user == null)
            {
                _logger.LogWarning(
                    "Update failed: User with SwetcheID {SwetcheId} not found.",
                    swetcheId
                );
                return false;
            }

            // 1. Check if the new email is already taken by someone ELSE
            if (!string.Equals(user.Email, update.Email, StringComparison.OrdinalIgnoreCase))
            {
                var emailExists = await _context.Users.AnyAsync(u => u.Email == update.Email);
                if (emailExists)
                {
                    throw new InvalidOperationException("This email address is already in use.");
                }
            }

            // 2. Apply updates
            user.FirstName = update.FirstName;
            user.LastName = update.LastName;
            user.Othernames = update.Othernames; // Fixed the self-assignment typo
            user.PhoneNumber = update.PhoneNumber;
            user.Email = update.Email; 
            user.Role = update.Role;
            user.UpdatedAt = DateTime.UtcNow; // Good practice to track modification time

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Profile updated successfully for SwetcheID: {SwetcheId}",
                swetcheId
            );
            return true;
        }
        catch (InvalidOperationException ex)
        {
            // Rethrow logic-based exceptions so the caller can handle the specific message
            _logger.LogWarning(
                ex,
                "Validation error during profile update for {SwetcheId}",
                swetcheId
            );
            throw;
        }
        catch (Exception ex)
        {
            // Catch database errors or unexpected failures
            _logger.LogError(
                ex,
                "An error occurred while updating profile for SwetcheID: {SwetcheId}",
                swetcheId
            );
            throw new Exception("An unexpected error occurred while saving your profile changes.");
        }
    }

    public async Task<UserProfileDto?> GetProfileAsync(string swetcheId)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.SwetcheID == swetcheId);

        if (user == null)
            return null;

        return new UserProfileDto(
            user.SwetcheID,
            user.FirstName,
            user.LastName,
            user.Email,
            user.PhoneNumber,
            user.BVN,
            user.NIN,
            user.Role,
            user.CreatedAt
        );
    }

    public async Task<bool> ChangePasswordAsync(string swetcheId, ChangePasswordDto request)
    {
        try
        {
            // 1. Fetch the user profile first
            var user = await _context.Users.FirstOrDefaultAsync(u => u.SwetcheID == swetcheId);
            if (user == null)
            {
                _logger.LogWarning(
                    "ChangePassword failed: SwetcheID {SwetcheId} not found.",
                    swetcheId
                );
                throw new KeyNotFoundException("User profile not found.");
            }

            // 2. Fetch the corresponding login credentials
            var userlogin = await _context.UserLogins.FirstOrDefaultAsync(u =>
                u.Email == user.Email
            );
            if (userlogin == null)
            {
                _logger.LogError(
                    "Integrity Error: User {Email} exists but has no UserLogin record.",
                    user.Email
                );
                throw new Exception("Security credentials could not be located.");
            }

            // 3. Verify the current password
            if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, userlogin.PasswordHash))
            {
                _logger.LogWarning(
                    "Invalid current password attempt for SwetcheID: {SwetcheId}",
                    swetcheId
                );
                throw new UnauthorizedAccessException(
                    "The current password you entered is incorrect."
                );
            }

            // 4. Hash the new password and update
            userlogin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            userlogin.UpdatedAt = DateTime.UtcNow; // Tracking when the password was last changed

            _context.UserLogins.Update(userlogin);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Password successfully changed for SwetcheID: {SwetcheId}",
                swetcheId
            );
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            // Re-throw to be caught by a 401/403 handler in the API
            throw;
        }
        catch (KeyNotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Critical error during password change for SwetcheID: {SwetcheId}",
                swetcheId
            );
            throw new Exception(
                "An internal error occurred while updating your password. Please try again later."
            );
        }
    }
}

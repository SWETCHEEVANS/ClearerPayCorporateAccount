using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Infrastructure.Services
{
    public class UserSecretService : IUserSecretService
    {
        private readonly ISwetchDbContext _context;
        private readonly ILogger<UserSecretService> _logger;

        public UserSecretService(ISwetchDbContext context, ILogger<UserSecretService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ServiceResponse<SecretResponse>> InitializeSecretAsync(
            CreateSecretRequest request
        )
        {
            var existing = await _context.UserSecretMgr.AnyAsync(u =>
                u.SwetcheID == request.SwetcheId
            );
            if (existing)
                return new ServiceResponse<SecretResponse>
                {
                    Code = 400,
                    Message = "Secret already exists for this user.",
                };

            var newUserSecret = new UserSecretMgr
            {
                SwetcheID = request.SwetcheId,
                TransactionSecret = BCrypt.Net.BCrypt.HashPassword(request.TransactionSecret),
            };

            _context.UserSecretMgr.Add(newUserSecret);
            await _context.SaveChangesAsync();

            return new ServiceResponse<SecretResponse>
            {
                Code = 201,
                Data = MapToResponse(newUserSecret),
                Message = "Transaction secret set successfully.",
            };
        }

        public async Task<ServiceResponse<bool>> VerifySecretAsync(VerifySecretRequest request)
        {
            var secretEntry = await _context.UserSecretMgr.FirstOrDefaultAsync(u =>
                u.SwetcheID == request.SwetcheId
            );
            if (secretEntry == null)
                return new ServiceResponse<bool>
                {
                    Code = 404,
                    Message = "User secret record not found.",
                };

            bool isValid = BCrypt.Net.BCrypt.Verify(
                request.InputSecret,
                secretEntry.TransactionSecret
            );

            return new ServiceResponse<bool>
            {
                Code = isValid ? 200 : 401,
                Data = isValid,
                Message = isValid ? "Authorized" : "Invalid transaction secret.",
            };
        }

        private SecretResponse MapToResponse(UserSecretMgr model) =>
            new()
            {
                SwetcheID = model.SwetcheID,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt,
            };

        public async Task<ServiceResponse<bool>> ChangeSecretAsync(UpdateSecretRequest request)
        {
            try
            {
                var secretEntry = await _context.UserSecretMgr.FirstOrDefaultAsync(u =>
                    u.SwetcheID == request.SwetcheId
                );

                if (secretEntry == null)
                {
                    return new ServiceResponse<bool>
                    {
                        Code = 404,
                        Message = "User secret record not found.",
                    };
                }

                // 2. Verify the CURRENT secret
                bool isCurrentValid = BCrypt.Net.BCrypt.Verify(
                    request.CurrentSecret,
                    secretEntry.TransactionSecret
                );
                if (!isCurrentValid)
                {
                    _logger.LogWarning(
                        "Failed secret change attempt for User: {Id}",
                        request.SwetcheId
                    );
                    return new ServiceResponse<bool>
                    {
                        Code = 401,
                        Message = "The current secret provided is incorrect.",
                    };
                }

                if (BCrypt.Net.BCrypt.Verify(request.NewSecret, secretEntry.TransactionSecret))
                {
                    return new ServiceResponse<bool>
                    {
                        Code = 400,
                        Message = "The new secret cannot be the same as the old one.",
                    };
                }

                // 4. Hash and Update
                secretEntry.TransactionSecret = BCrypt.Net.BCrypt.HashPassword(request.NewSecret);
                await _context.SaveChangesAsync();

                return new ServiceResponse<bool>
                {
                    Code = 200,
                    Data = true,
                    Message = "Transaction secret updated successfully.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing secret for {Id}", request.SwetcheId);
                return new ServiceResponse<bool>
                {
                    Code = 500,
                    Message = "An error occurred while updating the secret.",
                };
            }
        }
    }
}

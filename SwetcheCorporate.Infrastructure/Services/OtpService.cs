using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;
using SwetcheCorporate.Infrastructure.Data;

namespace SwetcheCorporate.Infrastructure.Services
{
    public class OtpService : IOtpService
    {
        private readonly ISwetchDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ILogger<OtpService> _logger;

        public OtpService(
            ISwetchDbContext context,
            IEmailService emailService,
            ILogger<OtpService> logger
        )
        {
            _context = context;
            _emailService = emailService;
            _logger = logger;
        }

        // --- GENERATION METHODS ---

        public async Task<ServiceResponse<bool>> SendEmailValidationOtpAsync(string email)
        {
            return await GenerateAndSendOtp(email, "EmailValidation", "Verify your Email", 10);
        }

        public async Task<ServiceResponse<bool>> SendLoginOtpAsync(string email)
        {
            return await GenerateAndSendOtp(email, "Login", "Your Login Code", 5);
        }

        public async Task<ServiceResponse<bool>> SendPasswordChangeOtpAsync(string email)
        {
            return await GenerateAndSendOtp(email, "PasswordChange", "Reset Your Password", 5);
        }

        // --- THE PRIVATE ENGINE (DRY Principle) ---

        private async Task<ServiceResponse<bool>> GenerateAndSendOtp(
            string email,
            string purpose,
            string subject,
            int expiryMinutes
        )
        {
            try
            {
                // 1. Invalidate any existing unused OTPs for this specific purpose
                var existingOtps = await _context
                    .OtpRecords.Where(x => x.Email == email && x.Purpose == purpose && !x.IsUsed)
                    .ToListAsync();

                foreach (var oldOtp in existingOtps)
                    oldOtp.IsUsed = true;

                // 2. Generate secure 6-digit code
                var code = System
                    .Security.Cryptography.RandomNumberGenerator.GetInt32(100000, 999999)
                    .ToString();

                var otp = new OtpRecord
                {
                    Email = email,
                    Code = code,
                    Expiry = DateTime.UtcNow.AddMinutes(expiryMinutes),
                    IsUsed = false,
                    Purpose = purpose,
                };

                // 3. Save to DB first
                _context.OtpRecords.Add(otp);
                await _context.SaveChangesAsync();

                // 4. Send Email
                string body =
                    $"Your {purpose} code is: <b>{code}</b>. It expires in {expiryMinutes} minutes.";
                await _emailService.SendEmailAsync(email, subject, body);

                return new ServiceResponse<bool>
                {
                    Code = 200,
                    Data = true,
                    Message = $"OTP for {purpose} sent.",
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending {Purpose} OTP to {Email}", purpose, email);
                return new ServiceResponse<bool>
                {
                    Code = 500,
                    Message = "Failed to send verification code.",
                };
            }
        }

        // --- VALIDATION METHOD ---

        public async Task<ServiceResponse<bool>> ValidateOtpAsync(
            string email,
            string code,
            string purpose
        )
        {
            var record = await _context
                .OtpRecords.Where(x =>
                    x.Email == email && x.Code == code && x.Purpose == purpose && !x.IsUsed
                )
                .OrderByDescending(x => x.Expiry)
                .FirstOrDefaultAsync();

            if (record == null || record.Expiry < DateTime.UtcNow)
            {
                return new ServiceResponse<bool>
                {
                    Code = 400,
                    Message = "Invalid or expired code.",
                };
            }

            record.IsUsed = true;
            await _context.SaveChangesAsync();

            return new ServiceResponse<bool>
            {
                Code = 200,
                Data = true,
                Message = "Verified successfully.",
            };
        }
    }
}

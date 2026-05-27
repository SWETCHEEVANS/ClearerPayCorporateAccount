using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface IOtpService
    {
        /// <summary>
        /// Generates a 6-digit OTP, saves it to the database, and sends it to the user's email.
        /// </summary>
        /// <param name="email">The recipient's email address.</param>
        /// <returns>A service response indicating success or failure.</returns>
        Task<ServiceResponse<bool>> SendEmailValidationOtpAsync(string email);
        Task<ServiceResponse<bool>> SendLoginOtpAsync(string email);
        Task<ServiceResponse<bool>> SendPasswordChangeOtpAsync(string email);

        /// <summary>
        /// Validates the provided OTP against the stored record for the given email.
        /// </summary>
        /// <param name="email">The email address being verified.</param>
        /// <param name="code">The 6-digit code provided by the user.</param>
        /// <returns>A service response containing true if valid, or error details if invalid/expired.</returns>
        Task<ServiceResponse<bool>> ValidateOtpAsync(string email, string code, string purpose);
    }
}

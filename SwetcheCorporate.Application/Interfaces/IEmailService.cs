using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string body);
    Task SendOnboardingUpdateAsync(string toEmail, string status, string? reason = null);
    Task<bool> EmailSender(EmailRequestDto request);
    Task SendTeamInvitationEmailAsync(string email, string name, string businessName, string rawTemporaryPassword);
}
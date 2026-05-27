using System.Net;
using System.Net.Http.Json;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Config;
using SwetcheCorporate.Infrastructure.Configuration;

namespace SwetcheCorporate.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly EmailConfig _config;
    private readonly EmailSettings _settings;
    private readonly HttpClient _httpClient;
    private readonly ILogger<EmailService> _logger;
 private readonly IConfiguration _cfg;
    public EmailService(
        ILogger<EmailService> logger,
        IOptions<EmailConfig> options,
        HttpClient httpClient,
        IOptions<EmailSettings> settings,
        IConfiguration cfg
    )
    {
        _config = options.Value;
        _settings = settings.Value;
        _httpClient = httpClient;
        _logger = logger;_cfg = cfg;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        try
        {
            using var client = new SmtpClient(_config.Host, _config.Port)
            {
                Credentials = new NetworkCredential(_config.Username, _config.Password),
                EnableSsl = true,
            };
            client.Send(_config.FromEmail, toEmail, subject, body);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex.Message,
                "SMTP error occurred while sending email to {ToEmail}. Status Code: {StatusCode}",
                toEmail,
                ex.StackTrace
            );
            Console.WriteLine($"Error sending email: {ex.Message}");
        }
    }

    public async Task SendTeamInvitationEmailAsync(
        string email,
        string name,
        string businessName,
        string rawTemporaryPassword
    )
    {
        _logger.LogInformation(
            "Initializing out-of-band transactional SMTP handshake transmission to client destination: {Email}",
            email
        );

        try
        {
            // 1. Configure the underlying standard .NET SmtpClient network channel instance
            using var client = new SmtpClient(_config.Host, _config.Port)
            {
                Credentials = new NetworkCredential(_config.Username, _config.Password),
                EnableSsl = true,
            };

            // 2. Assign the engine sender module globally to FluentEmail factory
            // client.DefaultSender = new SmtpSender(smtpClient);

            // 3. Compile the clean corporate HTML email interface visual canvas layout
            var htmlBodyTemplate =
                $@"
                <div style='font-family: Arial, sans-serif; line-height: 1.6; color: #333; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e4e4e4; border-radius: 8px;'>
                    <div style='text-align: center; margin-bottom: 20px;'>
                        <h2 style='color: #4F46E5; margin: 0;'>Swetche Corporate Workspace</h2>
                    </div>
                    <hr style='border: 0; border-top: 1px solid #eee; margin-bottom: 20px;' />
                    
                    <p>Hello <strong>{name}</strong>,</p>
                    <p>You have been officially added as a team member to the <strong>{businessName}</strong> corporate workspace on Swetche.</p>
                    
                    <div style='background-color: #F9FAFB; border-left: 4px solid #4F46E5; padding: 15px; margin: 20px 0; border-radius: 4px;'>
                        <p style='margin: 0 0 10px 0;'><strong>Your Security Login Access Passports:</strong></p>
                        <p style='margin: 5px 0;'><strong>Portal Username:</strong> {email}</p>
                        <p style='margin: 5px 0;'><strong>Temporary Password:</strong> <code style='background: #E5E7EB; padding: 2px 6px; border-radius: 4px; font-weight: bold;'>{rawTemporaryPassword}</code></p>
                    </div>

                    <p style='color: #EF4444; font-size: 0.85em;'>* Note: For strict security compliance parameters control tracking, you will be forced to change this password instantly upon your initial entry checkpoint authentication.</p>
                    
                    <div style='text-align: center; margin: 30px 0;'>
                        <a href='{_cfg["AppUrl"]}' style='background-color: #4F46E5; color: white; padding: 12px 24px; text-decoration: none; font-weight: bold; border-radius: 6px; display: inline-block;'>Access Corporate Dashboard</a>
                    </div>

                    <hr style='border: 0; border-top: 1px solid #eee; margin-top: 30px;' />
                    <p style='font-size: 0.8em; color: #6B7280; text-align: center; margin-top: 20px;'>
                        This is an automated operational pipeline transmission. Please do not reply directly to this mail system tracking service.
                    </p>
                </div>";

            // 4. Dispatch the compiled package structure asynchronously over network gates

            client.Send(
                _config.FromEmail,
                email,
                $"Invitation to join {businessName} on ClearerPay",
                htmlBodyTemplate
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "A fatal exception dropped the underlying SMTP transport stream matrix configuration for destination: {Email}",
                email
            );
        }
    }

    // public async Task SendEmailAsync(string toEmail, string subject, string body)
    // {
    //     try
    //     {
    //         using var client = new SmtpClient(_config.Host, _config.Port)
    //         {
    //             Credentials = new NetworkCredential(_config.Username, _config.Password),
    //             EnableSsl = true,
    //             // Adding a timeout (e.g., 10 seconds) prevents the thread from hanging indefinitely
    //             Timeout = 10000,
    //         };

    //         var mailMessage = new MailMessage
    //         {
    //             From = new MailAddress(_config.FromEmail, "Swetche Corporate"),
    //             Subject = subject,
    //             Body = body,
    //             IsBodyHtml = true,
    //         };
    //         mailMessage.To.Add(toEmail);

    //         _logger.LogInformation(
    //             "Attempting to send email to {ToEmail} with subject: {Subject}",
    //             toEmail,
    //             subject
    //         );

    //         await client.SendMailAsync(mailMessage);

    //         _logger.LogInformation("Email sent successfully to {ToEmail}", toEmail);
    //     }
    //     catch (SmtpException smtpEx)
    //     {
    //         // Specifically catch SMTP-related issues (Auth failure, host unreachable)
    //         _logger.LogError(
    //             smtpEx,
    //             "SMTP error occurred while sending email to {ToEmail}. Status Code: {StatusCode}",
    //             toEmail,
    //             smtpEx.StatusCode
    //         );
    //         throw new Exception(
    //             "Could not connect to the email server. Please check your SMTP configuration."
    //         );
    //     }
    //     catch (Exception ex)
    //     {
    //         // Catch general exceptions (Network issues, invalid email format, etc.)
    //         _logger.LogError(ex, "Unexpected error sending email to {ToEmail}", toEmail);
    //         throw new Exception("An error occurred while processing your email request.");
    //     }
    // }

    public async Task<bool> EmailSender(EmailRequestDto request)
    {
        var payload = new
        {
            From = _settings.From,
            To = request.To,
            Subject = request.Subject,
            HtmlBody = request.IsHtml ? request.Body : null,
            TextBody = !request.IsHtml ? request.Body : null,
            MessageStream = "outbound",
        };

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, _settings.BaseUrl);
        httpRequest.Headers.Add(_settings.Key, _settings.Value); // X-Postmark-Server-Token
        httpRequest.Content = JsonContent.Create(payload);

        var response = await _httpClient.SendAsync(httpRequest);
        return response.IsSuccessStatusCode;
    }

    public async Task SendOnboardingUpdateAsync(
        string toEmail,
        string status,
        string? reason = null
    )
    {
        string subject = $"Swetch Update: Your account is {status}";
        string body =
            status == "Approved"
                ? "<h1>Congratulations!</h1><p>Your business account is now active.</p>"
                : $"<h1>Attention Required</h1><p>Your application was rejected. Reason: {reason}</p>";

        await SendEmailAsync(toEmail, subject, body);
    }
}

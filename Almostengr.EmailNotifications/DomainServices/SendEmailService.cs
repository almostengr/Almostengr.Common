using Almostengr.Common.DomainServices.Results;
using Almostengr.EmailNotifications.DomainServices.Interfaces;
using Almostengr.EmailNotifications.Shared;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Almostengr.EmailNotifications.DomainServices;

public class SendEmailService : ISendEmailService
{
    private readonly EmailSettings _emailSettings;
    private readonly ILogger<SendEmailService> _logger;
    private readonly ISmtpClient _client;

    public SendEmailService(
        IOptions<EmailSettings> emailSettings,
        ILogger<SendEmailService> logger,
        ISmtpClient smtpClient
    )
    {
        _emailSettings = emailSettings.Value;
        _logger = logger;
        _client = smtpClient;
    }

    public async Task<Result<string>> ExecuteAsync(List<string> toEmails, string subject, string body)
    {
        return await ExecuteAsync(toEmails, subject, body, [], []);
    }

    public async Task<Result<string>> ExecuteAsync(
        List<string> toEmails, string subject, string body, List<string> ccEmails)
    {
        return await ExecuteAsync(toEmails, subject, body, ccEmails, []);
    }

    public async Task<Result<string>> ExecuteAsync(
        List<string> toEmails, string subject, string body, List<string> ccEmails, List<string> bccEmails)
    {
        try
        {
            Result<string> result = Result<string>.Create();

            if (string.IsNullOrWhiteSpace(_emailSettings?.Hostname) ||
                string.IsNullOrWhiteSpace(_emailSettings?.UserName) ||
                string.IsNullOrWhiteSpace(_emailSettings?.Password))
            {
                result.AddError("Email settings are not properly configured.");
                return result;
            }

            await _client.ConnectAsync(_emailSettings.Hostname, _emailSettings.SmtpPortNumber, _emailSettings.UseSsl);
            await _client.AuthenticateAsync(_emailSettings.UserName, _emailSettings.Password);

            if (toEmails.Count == 0 && ccEmails.Count == 0 && bccEmails.Count == 0)
            {
                result.AddError("At least one recepient email address needs to be provided.");
            }

            if (string.IsNullOrWhiteSpace(subject))
            {
                result.AddError("Subject is required.");
            }

            if (result.Failed)
            {
                return result;
            }

            var message = new MimeMessage();

            if (toEmails.Count > 0)
            {
                message.To.AddRange(toEmails.Select(e => new MailboxAddress(null, e)));
            }

            if (ccEmails.Count > 0)
            {
                message.Cc.AddRange(ccEmails.Select(e => new MailboxAddress(null, e)));
            }

            if (bccEmails.Count > 0)
            {
                message.Bcc.AddRange(bccEmails.Select(e => new MailboxAddress(null, e)));
            }

            message.Subject = subject;
            message.Body = new TextPart("plain")
            {
                Text = body
            };

            ISendRequest request = new SendRequest(message);

            var sendResult = await _client.SendAsync(request);
            if (sendResult.RejectedRecipients.Count > 0)
            {
                result.AddError(sendResult.ResponseText);
            }

            await _client.DisconnectAsync(true);

            return result;
        }
        catch (Exception ex)
        {
            await _client?.DisconnectAsync(true);
            _logger.LogError(ex, ex.Message);
            return Result<string>.Failure(ex.Message);
        }
    }
}

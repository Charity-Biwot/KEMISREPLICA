using KemisOnboarding.Api.Services;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace KemisOnboarding.Api.Services;

public class SmtpEmailSender : IInstitutionEmailSender
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailSender> _logger;

    public SmtpEmailSender(
        IConfiguration configuration,
        ILogger<SmtpEmailSender> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendAsync(
        string to,
        string subject,
        string body,
        CancellationToken ct = default)
    {
        var senderEmail = _configuration["EmailSettings:SenderEmail"];
        var smtpUser = _configuration["EmailSettings:SmtpUser"];
        var appPassword = _configuration["EmailSettings:AppPassword"];
        var smtpHost = _configuration["EmailSettings:SmtpHost"];
        var smtpPort = _configuration.GetValue<int>("EmailSettings:SmtpPort");

        if (string.IsNullOrWhiteSpace(senderEmail) ||
            string.IsNullOrWhiteSpace(appPassword) ||
            string.IsNullOrWhiteSpace(smtpHost))
        {
            throw new InvalidOperationException("Email settings are incomplete.");
        }

        var loginUser = string.IsNullOrWhiteSpace(smtpUser)
            ? senderEmail
            : smtpUser.Trim();

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("KEMIS Notifications", senderEmail));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart("plain")
        {
            Text = body
        };

        using var client = new SmtpClient();

        try
        {
            await client.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls, ct);
            await client.AuthenticateAsync(loginUser, appPassword.Replace(" ", ""), ct);
            await client.SendAsync(message, ct);
            await client.DisconnectAsync(true, ct);

            _logger.LogInformation("Email successfully sent to {Recipient}", to);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {Recipient}", to);
            throw;
        }
    }
}
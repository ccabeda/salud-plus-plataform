using Application.Interfaces;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Infrastructure.Services.Email;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(IOptions<EmailSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendEmailAsync(
        string to,
        string subject,
        string body,
        string attachmentName,
        byte[] attachmentData)
    {
        if (string.IsNullOrWhiteSpace(_settings.Email) || string.IsNullOrWhiteSpace(_settings.Password))
        {
            throw new InvalidOperationException("EmailSettings:Email y EmailSettings:Password deben estar configurados.");
        }

        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(_settings.Email));
        email.To.Add(MailboxAddress.Parse(to));
        email.Subject = subject;

        var builder = new BodyBuilder
        {
            TextBody = body
        };

        builder.Attachments.Add(attachmentName, attachmentData);
        email.Body = builder.ToMessageBody();

        using var smtp = new SmtpClient();

        await smtp.ConnectAsync(
            _settings.SmtpHost,
            _settings.SmtpPort,
            MailKit.Security.SecureSocketOptions.StartTls);

        await smtp.AuthenticateAsync(_settings.Email, _settings.Password);
        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);
    }
}

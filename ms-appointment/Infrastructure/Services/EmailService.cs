using Microsoft.Extensions.Configuration;
using MimeKit;
using MailKit.Net.Smtp;
using Application.Interfaces.IService;

namespace Infrastructure.Services.Email
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(
            string to,
            string subject,
            string body)
        {
            await SendEmailWithAttachmentAsync(to, subject, body, null, null);
        }

        public async Task SendEmailWithAttachmentAsync(
            string to,
            string subject,
            string body,
            byte[]? attachmentBytes,
            string? attachmentFileName)
        {
            var email = new MimeMessage();

            email.From.Add(
                MailboxAddress.Parse(
                    _configuration["EmailSettings:Email"]!));

            email.To.Add(
                MailboxAddress.Parse(to));

            email.Subject = subject;

            var builder = new BodyBuilder
            {
                TextBody = body
            };

            if (attachmentBytes != null && !string.IsNullOrEmpty(attachmentFileName))
            {
                builder.Attachments.Add(attachmentFileName, attachmentBytes);
            }

            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();

            await smtp.ConnectAsync(
                "smtp.gmail.com",
                587,
                MailKit.Security.SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(
                _configuration["EmailSettings:Email"]!,
                _configuration["EmailSettings:Password"]!);

            await smtp.SendAsync(email);

            await smtp.DisconnectAsync(true);
        }
    }
}

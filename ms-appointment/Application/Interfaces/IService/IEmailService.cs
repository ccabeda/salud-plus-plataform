namespace Application.Interfaces.IService
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
        public Task SendEmailWithAttachmentAsync(string to, string subject, string body, byte[]? attachmentBytes, string? attachmentFileName);
    }
}

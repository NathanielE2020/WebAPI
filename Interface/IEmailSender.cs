namespace WebAPI.Interface
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string to, string subject, string message, CancellationToken ct = default);
        Task SendHtmlEmailAsync(string to, string subject, string htmlBody, CancellationToken ct = default);
    }
}

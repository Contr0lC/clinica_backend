namespace Infrastructure.Mail
{
    public interface IEmailSender
    {
        Task<bool> SendHtmlAsync(string to, string subject, string htmlBody);
    }
}

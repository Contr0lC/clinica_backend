using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Infrastructure.Mail
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly EmailSettings _settings;
        private readonly IHostEnvironment _hostEnvironment;

        public SmtpEmailSender(
            IOptions<EmailSettings> options,
            IHostEnvironment hostEnvironment)
        {
            _settings = options.Value;
            _hostEnvironment = hostEnvironment;
        }

        public async Task<bool> SendHtmlAsync(string to, string subject, string htmlBody)
        {
            if (string.IsNullOrWhiteSpace(_settings.EMAIL) || string.IsNullOrWhiteSpace(_settings.HOST))
                return false;

            var auditoria = _settings.BCC_AUDITORIA?.Trim() ?? "";
            var isDevelopment = _hostEnvironment.IsDevelopment();

            if (isDevelopment)
            {
                if (string.IsNullOrWhiteSpace(auditoria))
                    return false;
            }
            else if (string.IsNullOrWhiteSpace(to))
                return false;

            try
            {
                using var message = new MailMessage
                {
                    From = new MailAddress(_settings.EMAIL.Trim()),
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true,
                };

                if (isDevelopment)
                {
                    message.Bcc.Add(auditoria);
                }
                else
                {
                    message.To.Add(to.Trim());
                    if (!string.IsNullOrWhiteSpace(auditoria))
                        message.Bcc.Add(auditoria);
                }

                var email = _settings.EMAIL.Trim();
                var password = (_settings.PASSWORD ?? string.Empty).Replace(" ", string.Empty).Trim();

                using var client = new SmtpClient(_settings.HOST.Trim(), _settings.PORT)
                {
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(email, password),
                };

                await client.SendMailAsync(message);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

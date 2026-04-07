using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Mail
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<SmtpEmailSender> _logger;

        public SmtpEmailSender(IOptions<EmailSettings> options, ILogger<SmtpEmailSender> logger)
        {
            _settings = options.Value;
            _logger = logger;
        }

        public async Task<bool> SendHtmlAsync(string to, string subject, string htmlBody)
        {
            if (string.IsNullOrWhiteSpace(to))
            {
                _logger.LogWarning("Envío de correo omitido: destinatario vacío.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(_settings.EMAIL) || string.IsNullOrWhiteSpace(_settings.HOST))
            {
                _logger.LogWarning("Envío de correo omitido: EMAIL_SETTINGS incompleto.");
                return false;
            }

            try
            {
                using var message = new MailMessage
                {
                    From = new MailAddress(_settings.EMAIL.Trim()),
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true,
                };
                message.To.Add(to.Trim());

                using var client = new SmtpClient(_settings.HOST.Trim(), _settings.PORT)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(_settings.EMAIL.Trim(), _settings.PASSWORD ?? ""),
                };

                await client.SendMailAsync(message);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar correo SMTP a {To}", to);
                return false;
            }
        }
    }
}

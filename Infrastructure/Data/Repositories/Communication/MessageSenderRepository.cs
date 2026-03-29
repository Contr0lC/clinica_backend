using System.Net;
using System.Net.Mail;
using Domain.Messaging.Models;
using Domain.Messaging.Repositories;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Data.Repositories.Communication
{
    public class MessageSenderRepository : IMessageSenderRepository
    {
        private readonly IConfiguration _configuration;

        public MessageSenderRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendAsync<T>(Message<T> message)
        {
            var senderEmail = _configuration.GetValue<string>("EMAIL_SETTINGS:EMAIL");
            var password = _configuration.GetValue<string>("EMAIL_SETTINGS:PASSWORD");
            var host = _configuration.GetValue<string>("EMAIL_SETTINGS:HOST");
            var port = _configuration.GetValue<int>("EMAIL_SETTINGS:PORT");

            using var smtpClient = new SmtpClient(host, port)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(senderEmail, password)
            };

            var mailMessage = new MailMessage(senderEmail!, message.To)
            {
                Subject = message.Subject,
                Body = message.Body,
                IsBodyHtml = true
            };

            try
            {
                await smtpClient.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SMTP error: {ex.Message}");
                throw;
            }
        }
    }
}

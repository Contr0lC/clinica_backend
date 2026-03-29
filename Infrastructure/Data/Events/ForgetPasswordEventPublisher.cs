using Domain.Shared.Events;
using Domain.Messaging.Models;
using Domain.Messaging.Repositories;
using Infrastructure.Services.Builders;
using Domain.ModuleIdentity.Authentication.Events;

namespace Infrastructure.Data.Events
{
    public class ForgetPasswordEventPublisher : IEventPublisher<ForgotPasswordEvent>
    {
        private readonly IMessageSenderRepository _emailService;
        private readonly ForgotPasswordEmailBuilder _emailBuilder;

        public ForgetPasswordEventPublisher(
            IMessageSenderRepository emailService,
            ForgotPasswordEmailBuilder emailBuilder)
        {
            _emailService = emailService;
            _emailBuilder = emailBuilder;
        }

        public async Task PublishAsync(ForgotPasswordEvent eventMessage)
        {
            var subject = "Restablecimiento de Contraseña";
            var body = _emailBuilder.Build(eventMessage.Token);

            var message = new Message<object>(
                to: eventMessage.Email,
                subject: subject,
                body: body
            );

            await _emailService.SendAsync(message);
        }
    }
}

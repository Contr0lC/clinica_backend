using Domain.Shared.Events;
using Domain.Shared.Exceptions;

namespace Application.Shared.Utils
{
    public static class EmailUtils<T>
    {
        public static async Task SendEmailsCreateAsync(IEventPublisher<T> publisher, T emailEvent)
        {
            try
            {
                await publisher.PublishAsync(emailEvent);
            }
            catch (Exception ex)
            {
                throw new BusinessRuleViolationException("No se pudo enviar el correo electrónico.");
            }
        }
    }
}

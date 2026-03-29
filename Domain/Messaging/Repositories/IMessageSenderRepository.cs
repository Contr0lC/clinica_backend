using Domain.Messaging.Models;

namespace Domain.Messaging.Repositories
{
    public interface IMessageSenderRepository
    {
        Task SendAsync<T>(Message<T> message);
    }
}

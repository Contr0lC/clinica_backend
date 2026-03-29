namespace Domain.Shared.Events
{
    public interface IEventPublisher<TEvent>
    {
        Task PublishAsync(TEvent eventMessage);
    }
}

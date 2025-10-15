using EventStore.ClientAPI;

namespace Tech.EventSourcing
{
    public interface IEventStoreService
    {
        IEventStoreConnection GetConnection();
    }
}

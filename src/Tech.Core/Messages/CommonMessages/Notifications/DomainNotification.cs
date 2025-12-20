using MediatR;

namespace Tech.Core.Messages.CommonMessages.Notifications
{
    public class DomainNotification : Message, INotification
    {
        public Guid RaizAgregacao { get; internal set; }
        public DateTime Timestamp { get; private set; }
        public Guid DomainNotificationId { get; private set; }
        public string Key { get; private set; }
        public string Value { get; private set; }
        public int Version { get; private set; }

        public DomainNotification(Guid raizAgregacao, string key, string value)
        {
            RaizAgregacao = raizAgregacao;
            Timestamp = DateTime.Now;
            DomainNotificationId = Guid.NewGuid();
            Version = 1;
            Key = key;
            Value = value;
        }
    }
}

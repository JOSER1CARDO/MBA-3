using System.Threading.Tasks;
using Tech.Core.Messages;

namespace Tech.Core.DomainObjects
{
    public class Entity
    {
        public Guid Id { get; set; }

        private List<Event> _notificacoes;
        public IReadOnlyCollection<Event> Notificacoes => _notificacoes?.AsReadOnly();

        protected Entity()
        {
            Id = Guid.NewGuid();
        }
    }
}

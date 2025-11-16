using MediatR;
using FluentValidation.Results;

namespace Tech.Core.Messages
{
    public abstract class Command : Message, IRequest<bool>
    {
        public Guid RaizAgregacao { get; internal set; }
        public DateTime Timestamp { get; private set; }
        public ValidationResult ValidationResult { get; set; }

        protected Command()
        {
            Timestamp = DateTime.Now;
        }

        public void DefinirRaizAgregacao(Guid raizAgregacao)
        {
            RaizAgregacao = raizAgregacao;
        }

        public void DefinirValidacao(ValidationResult validacao)
        {
            ValidationResult = validacao;
        }
        public ICollection<string> Erros => ValidationResult?.Errors?.Select(e => e.ErrorMessage).ToList() ?? new List<string>();
        public virtual bool EhValido() => ValidationResult == null || ValidationResult.IsValid;
    }
}

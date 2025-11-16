using MediatR;
using Tech.Aluno.Domain.Interface;
using Tech.Core.Communication.Mediator;
using Tech.Core.Communication.Mediator.AlunoCommands;
using Tech.Core.Messages.CommonMessages.Notifications;

namespace Tech.Aluno.Application.Commands.CadastroAluno
{
    public class CadastroAlunoCommandHandler : IRequestHandler<CadastroAlunoCommand, bool>
    {
        private readonly IAlunoRepository _alunoRepository;
        private readonly IMediatorHandler _mediatorHandler;
        private Guid _raizAgregacao;

        public CadastroAlunoCommandHandler(IAlunoRepository alunoRepository, IMediatorHandler mediatorHandler)
        {
            _alunoRepository = alunoRepository;
            _mediatorHandler = mediatorHandler;
        }

        public async Task<bool> Handle(CadastroAlunoCommand request, CancellationToken cancellationToken)
        {
            _raizAgregacao = request.RaizAgregacao;
            if (!ValidarRequisicao(request)) { return false; }

            var aluno = new Domain.Entities.Aluno(request.AlunoId, request.Nome, request.Email, request.Ativo, request.Adm, request.DataCriacao);
            aluno.Id = request.AlunoId;
            await _alunoRepository.AdicionarAsync(aluno);

            return await _alunoRepository.UnitOfWork.Commit();
        }
         
        private bool ValidarRequisicao(CadastroAlunoCommand request)
        {
            request.DefinirValidacao(new CadastroAlunoCommandValidator().Validate(request));
            if (!request.EhValido())
            {
                foreach (var erro in request.Erros)
                {
                    _mediatorHandler.PublicarNotificacao(new DomainNotification(_raizAgregacao, nameof(Domain.Entities.Aluno), erro)).GetAwaiter().GetResult();
                }
                return false;
            }

            return true;
        }

    }


}

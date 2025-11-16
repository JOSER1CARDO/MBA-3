using MediatR;
using Tech.Aluno.Application.Commands.Matricular;
using Tech.Aluno.Domain.Entities;
using Tech.Aluno.Domain.Interface;
using Tech.Conteudo.Domain.Entities;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.Communication.Mediator;
using Tech.Core.Communication.Mediator.AlunoCommands;
using Tech.Core.Messages.CommonMessages.Notifications;
using Tech.Core.SharedDTO.Aluno.Enum;

namespace Tech.Aluno.Application.Commands.RegistrarAulaAssistida
{
    public class RegistrarAulaAssistidaCommandHandler : IRequestHandler<RegistrarAulaAssistidaCommand, bool>
    {
        private readonly IMatriculaRepository _matriculaRepository;
        private readonly IAlunoRepository _alunoRepository;
        private readonly IMediatorHandler _mediatorHandler;
        private readonly ICursoRepository _cursoRepository;
        private readonly IAulaRepository _aulaRepository;
        private Guid _raizAgregacao;

        public RegistrarAulaAssistidaCommandHandler(IMatriculaRepository matriculaRepository,
                                IMediatorHandler mediatorHandler,
                                ICursoRepository cursoRepository,
                                IAlunoRepository alunoRepository,
                                IAulaRepository aulaRepository)
        {
            _matriculaRepository = matriculaRepository;
            _mediatorHandler = mediatorHandler;
            _cursoRepository = cursoRepository;
            _alunoRepository = alunoRepository;
            _aulaRepository = aulaRepository;
        }


        public async Task<bool> Handle(RegistrarAulaAssistidaCommand request, CancellationToken cancellationToken)
        {
            _raizAgregacao = request.RaizAgregacao;
            if (!ValidarRequisicao(request)) { return false; }
            if (!ObterAluno(request.AlunoId, out Domain.Entities.Aluno aluno)) { return false; }
            if (!ObterAula(request.AulaId, out Aula aula)) { return false; }
            if (!ObterMatricula(request.MatriculaCursoId, out Matricula matricula)) { return false; }

            var aulaAssistida = new AulaAssistida(request.MatriculaCursoId, request.AulaId, DateTime.Now);

            await _alunoRepository.AdicionarAulaAssistidaAsync(aulaAssistida);

            return await _alunoRepository.UnitOfWork.Commit();
        }





        private bool ValidarRequisicao(RegistrarAulaAssistidaCommand request)
        {
            request.DefinirValidacao(new RegistrarAulaAssistidaCommandValidator().Validate(request));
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

        private bool ObterAluno(Guid alunoId, out Domain.Entities.Aluno aluno)
        {
            aluno = _alunoRepository.ObterPorIdAsync(alunoId).Result;
            if (aluno == null)
            {
                _mediatorHandler.PublicarNotificacao(new DomainNotification(_raizAgregacao, nameof(Domain.Entities.Aluno), "Aluno não encontrado.")).GetAwaiter().GetResult();
                return false;
            }

            return true;
        }

        private bool ObterAula(Guid auoaId, out Aula aula)
        {
            aula = _aulaRepository.ObterPorIdAsync(auoaId).Result;
            if (aula == null)
            {
                _mediatorHandler.PublicarNotificacao(new DomainNotification(_raizAgregacao, nameof(Domain.Entities.Aluno), "aula não encontrado.")).GetAwaiter().GetResult();
                return false;
            }

            return true;
        }


        private bool ObterMatricula(Guid matriculaId, out Matricula matricula)
        {
            matricula = _matriculaRepository.ObterPorIdAsync(matriculaId).Result;
            if (matricula == null)
            {
                _mediatorHandler.PublicarNotificacao(new DomainNotification(_raizAgregacao, nameof(Domain.Entities.Aluno), "matricula não encontrado.")).GetAwaiter().GetResult();
                return false;
            }
            if(matricula.Status != StatusMatricula.PagamentoRealizado)
            {
                _mediatorHandler.PublicarNotificacao(new DomainNotification(_raizAgregacao, nameof(Domain.Entities.Aluno), "Voce precisa realizar o pagamento do curso.")).GetAwaiter().GetResult();
                return false;
            }

            return true;
        }







    }
}

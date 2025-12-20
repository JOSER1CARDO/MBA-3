using MediatR;
using Tech.Aluno.Domain.Entities;
using Tech.Aluno.Domain.Interface;
using Tech.Conteudo.Domain.Entities;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.Communication.Mediator;
using Tech.Core.Communication.Mediator.AlunoCommands;
using Tech.Core.Messages.CommonMessages.Notifications;
using Tech.Core.SharedDTO.Aluno.Enum;

namespace Tech.Aluno.Application.Commands.Matricular
{
    public class MatricularAlunoCommandHandler : IRequestHandler<MatricularAlunoCommand, bool>
    {
        private readonly IMatriculaRepository _matriculaRepository;
        private readonly IAlunoRepository _alunoRepository;
        private readonly IMediatorHandler _mediatorHandler;
        private readonly ICursoRepository _cursoRepository;
        private Guid _raizAgregacao;

        public MatricularAlunoCommandHandler(IMatriculaRepository matriculaRepository,
            IMediatorHandler mediatorHandler,
            ICursoRepository cursoRepository,
            IAlunoRepository alunoRepository)
        {
            _matriculaRepository = matriculaRepository;
            _mediatorHandler = mediatorHandler;
            _cursoRepository = cursoRepository;
            _alunoRepository = alunoRepository;
        }




        public async Task<bool> Handle(MatricularAlunoCommand request, CancellationToken cancellationToken)
        {
            _raizAgregacao = request.RaizAgregacao;
            if (!ValidarRequisicao(request)) { return false; } 
            if (!ObterAluno(request.AlunoId, out Domain.Entities.Aluno aluno)) { return false; }
            if (!ObterCurso(request.CursoId, out Curso curso)) { return false; }
            if (!await ValidarAlunoJaMatriculado(request.AlunoId, request.CursoId)) return false;

            var matricula = new Matricula( request.CursoId, request.AlunoId, DateTime.Now, StatusMatricula.PendentePagamento);
            await _matriculaRepository.AdicionarAsync(matricula);

            return await _matriculaRepository.UnitOfWork.Commit();
        }

        private bool ValidarRequisicao(MatricularAlunoCommand request)
        {
            request.DefinirValidacao(new MatricularAlunoCommandValidator().Validate(request));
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
                _mediatorHandler.PublicarNotificacao(
                    new DomainNotification(_raizAgregacao, nameof(Aluno), "Aluno não encontrado.")
                ).GetAwaiter().GetResult();
                return false;
            }

            if (!aluno.Ativo)
            {
                _mediatorHandler.PublicarNotificacao(
                    new DomainNotification(_raizAgregacao, nameof(Aluno), "Aluno inativo não pode ser matriculado.")
                ).GetAwaiter().GetResult();
                return false; // <- interrompe fluxo
            }

            return true;
        }

        private async Task<bool> ValidarAlunoJaMatriculado(Guid alunoId, Guid cursoId)
        {
            var jaMatriculado = await _matriculaRepository.CheckAlunoJaMatriculado(alunoId, cursoId);
            if (jaMatriculado)
            {
                await _mediatorHandler.PublicarNotificacao(new DomainNotification(_raizAgregacao, "Aluno", "Aluno já matriculado neste curso"));
                return false;
            }
            return true;
        }

        private bool ObterCurso(Guid cursoId, out Curso curso)
        {
            curso = _cursoRepository.ObterPorIdAsync(cursoId).Result;
            if (curso == null)
            {
                _mediatorHandler.PublicarNotificacao(
                    new DomainNotification(_raizAgregacao, nameof(Curso), "Curso não encontrado.")
                ).GetAwaiter().GetResult();
                return false;
            }

            if (!curso.Ativo)
            {
                _mediatorHandler.PublicarNotificacao(
                    new DomainNotification(_raizAgregacao, nameof(Curso), "Não pode matricular alunos em cursos inativos.")
                ).GetAwaiter().GetResult();
                return false; 
            }

            return true;
        }


    }
}

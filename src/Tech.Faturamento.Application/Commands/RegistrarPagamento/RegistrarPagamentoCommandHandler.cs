using MediatR;
using Tech.Aluno.Domain.Entities;
using Tech.Aluno.Domain.Interface;
using Tech.Conteudo.Domain.Entities;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.Communication.Mediator;
using Tech.Core.Communication.Mediator.AlunoCommands;
using Tech.Core.Messages.CommonMessages.Notifications;
using Tech.Core.SharedDTO.Aluno.Enum;
using Tech.Faturamento.Domain.Entities;
using Tech.Faturamento.Domain.Interface;

namespace Tech.Faturamento.Application.Commands.RegistrarPagamento
{
    public class RegistrarPagamentoCommandHandler : IRequestHandler<RegistrarPagamentoCommand, bool>
    {
        private readonly IDadosPagamentoRepository _dadosPagamentoRepository;
        private readonly ICursoRepository _cursoRepository;
        private readonly IMatriculaRepository _matriculaRepository;
        private readonly IMediatorHandler _mediatorHandler;
        private readonly Random _random = new Random();
        private Guid _raizAgregacao;

        public RegistrarPagamentoCommandHandler(IDadosPagamentoRepository dadosPagamentoRepository,  ICursoRepository cursoRepository, IMediatorHandler mediatorHandler, IMatriculaRepository matriculaRepository)
        {
            _matriculaRepository = matriculaRepository;
            _dadosPagamentoRepository = dadosPagamentoRepository;
            _cursoRepository = cursoRepository;
            _mediatorHandler = mediatorHandler;
        }

        public async Task<bool> Handle(RegistrarPagamentoCommand request, CancellationToken cancellationToken)
        {
            _raizAgregacao = request.RaizAgregacao;
            if (!ValidarRequisicao(request)) { return false; }
            if (!ObterMatricula(request.MatriculaId, out Matricula matricula)) { return false; }
            if (!ObterCurso(matricula.CursoId,request.Valor, out Curso curso)) { return false; }

            var status = SimularUmaApiDePagamento();
            if (status != StatusPagamento.Aprovado)
            {
                _mediatorHandler.PublicarNotificacao(new DomainNotification(_raizAgregacao, nameof(DadosPagamento), "PAGAMENTO NAO APROVADO. CODIGO: " + status)).GetAwaiter().GetResult();
                return false;
            }

            var pagamento = new DadosPagamento(request.MatriculaId, status, DateTime.Now, request.Valor, request.NumeroCartao, request.NomeTitularCartao, request.ValidadeCartao, request.CVVCartao);
            await _dadosPagamentoRepository.AdicionarAsync(pagamento);

            matricula.statusPagamentoRealizado();
            await _matriculaRepository.AtualizarAsync(matricula);
            await _matriculaRepository.UnitOfWork.Commit();
            return await _dadosPagamentoRepository.UnitOfWork.Commit();


        }

        private bool ValidarRequisicao(RegistrarPagamentoCommand request)
        {
            request.DefinirValidacao(new RegistrarPagamentoCommandValidator().Validate(request));
            if (!request.EhValido())
            {
                foreach (var erro in request.Erros)
                {
                    _mediatorHandler.PublicarNotificacao(new DomainNotification(_raizAgregacao, nameof(DadosPagamento), erro)).GetAwaiter().GetResult();
                }
                return false;
            }

            return true;
        }

        private bool ObterMatricula(Guid matriculaId, out Matricula matricula)
        {
            matricula = _matriculaRepository.ObterPorIdAsync(matriculaId).Result;
            if (matricula == null)
            {
                _mediatorHandler.PublicarNotificacao(new DomainNotification(_raizAgregacao, nameof(Matricula), "Matricula não encontrado.")).GetAwaiter().GetResult();
                return false;
            }
            if (matricula.Status == StatusMatricula.PagamentoRealizado)
            {
                _mediatorHandler.PublicarNotificacao(new DomainNotification(_raizAgregacao, nameof(Matricula), "Pagamento Ja Efetuado.")).GetAwaiter().GetResult();
                return false;
            }

            return true;
        }

        private bool ObterCurso(Guid cursoId, decimal valor, out Curso curso)
        {
            curso = _cursoRepository.ObterPorIdAsync(cursoId).Result;
            if (curso == null)
            {
                _mediatorHandler.PublicarNotificacao(new DomainNotification(_raizAgregacao, nameof(Curso), "Curso não encontrado.")).GetAwaiter().GetResult();
                return false;
            }
            if(curso.Preco != valor)
            {
                _mediatorHandler.PublicarNotificacao(new DomainNotification(_raizAgregacao, nameof(Curso), "Os valores do curso e do pagamento nao conferem  CURSO : " + curso.Preco + "PAGAMENTO : " + valor)).GetAwaiter().GetResult();
                return false;
            }

            return true;
        }

        public StatusPagamento SimularUmaApiDePagamento()
        {
            var valores = (StatusPagamento[])Enum.GetValues(typeof(StatusPagamento));
            return valores[_random.Next(valores.Length)];


        }

    }
}

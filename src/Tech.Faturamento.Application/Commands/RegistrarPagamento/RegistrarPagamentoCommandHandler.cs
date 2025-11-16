using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Aluno.Domain.Interface;
using Tech.Conteudo.Domain.Interface;
using Tech.Core.Communication.Mediator;
using Tech.Core.Communication.Mediator.AlunoCommands;
using Tech.Core.Messages.CommonMessages.Notifications;
using Tech.Faturamento.Domain.Entities;
using Tech.Faturamento.Domain.Interface;

namespace Tech.Faturamento.Application.Commands.RegistrarPagamento
{
    internal class RegistrarPagamentoCommandHandler : IRequestHandler<RegistrarPagamentoCommand, bool>
    {
        private readonly IDadosPagamentoRepository _dadosPagamentoRepository;
        private readonly IAlunoRepository _alunoRepository;
        private readonly ICursoRepository _cursoRepository;
        private readonly IMediatorHandler _mediatorHandler;
        private Guid _raizAgregacao;

        public RegistrarPagamentoCommandHandler(IDadosPagamentoRepository dadosPagamentoRepository, IAlunoRepository alunoRepository, ICursoRepository cursoRepository, IMediatorHandler mediatorHandler, Guid raizAgregacao)
        {
            _dadosPagamentoRepository = dadosPagamentoRepository;
            _alunoRepository = alunoRepository;
            _cursoRepository = cursoRepository;
            _mediatorHandler = mediatorHandler;
            _raizAgregacao = raizAgregacao;
        }

        public async Task<bool> Handle(RegistrarPagamentoCommand request, CancellationToken cancellationToken)
        {
            _raizAgregacao = request.RaizAgregacao;
            if (!ValidarRequisicao(request)) { return false; }
            if (!await ObterEvolucaoAsync(request.MatriculaId)) { return false; }

            Matricula matricula = await _matriculaRepository.ObterPorIdAsync(request.MatriculaId);
            matricula.statuConcluido();
            matricula.CriarDataConcluido();

            var certificado = new Certificado(request.MatriculaId);
            certificado.CriarData();
            certificado.Path();
            await _matriculaRepository.AtualizarAsync(matricula);
            await _matriculaRepository.AdicionarAsync(certificado);

            return await _matriculaRepository.UnitOfWork.Commit();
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
    }
}
